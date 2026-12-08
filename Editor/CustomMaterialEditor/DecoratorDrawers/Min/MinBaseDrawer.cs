#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Min
{
    public abstract class MinBaseDrawer: ISaintsMaterialDecorator
    {
        protected abstract int Index();

        protected string ErrorMessage = "";
        protected ShaderNumberSpec MinValue;

        protected enum PropType
        {
            Int,
            Float,
            Vector,
            Color,
        }

        protected PropType PropTypeValue;

        private readonly string _propName;
        private readonly SaintsMaterialEditor _editor;
        private readonly BuiltinTypeDrawer _drawer;
        private HelpBox _helpBox;

        protected MinBaseDrawer(Init init)
        {
            if (string.IsNullOrEmpty(init.AttrArgs?.Trim()))
            {
                ErrorMessage = "Requires number or property name, got empty";
            }

            _propName = init.Prop.name;
            _editor = init.Editor;
            _drawer = init.Drawer;
        }

        public bool IsBelow() => false;

        public void Tick(IReadOnlyDictionary<string, MaterialProperty> propsLookup)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return;
            }

            (bool ok, float minValue, string error) = MinValue.Resolve(propsLookup);
            if (!ok)
            {
                if (_helpBox != null)
                {
                    UIToolkitUtils.SetHelpBox(_helpBox, error);
                }
                return;
            }

            if (_helpBox != null)
            {
                UIToolkitUtils.SetHelpBox(_helpBox, "");
            }

            if (propsLookup.TryGetValue(_propName, out MaterialProperty prop))
            {
                DoApply(_editor, prop, NeedUpdate(prop, PropTypeValue, Index(), minValue));
            }
        }

        protected static void DoApply(SaintsMaterialEditor editor, MaterialProperty prop, Action apply)
        {
            if (apply == null)
            {
                return;
            }
            editor.RegisterPropertyChangeUndo(prop.displayName);
            apply.Invoke();
            editor.PropertiesChanged();
        }

        public VisualElement CreateElement()
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                return new HelpBox(ErrorMessage, HelpBoxMessageType.Error);
            }

            if (!MinValue.IsProp)
            {
                return null;
            }

            _helpBox = new HelpBox("", HelpBoxMessageType.Error)
            {
                style =
                {
                    display = DisplayStyle.None,
                },
            };
            return _helpBox;
        }

        protected static (PropType propType, ShaderNumberSpec minValue, string errorMessage) InitProp(SaintsMaterialEditor editor, MaterialProperty prop, int index, string propArgs)
        {
            ShaderNumberSpec spec = ShaderNumberSpec.Parse(propArgs);

            switch (prop.propertyType)
            {
                case ShaderPropertyType.Int:
                {
                    if (index > 0)
                    {
                        return (default, default, "Can not be used on int type");
                    }
                    if (!spec.IsProp)
                    {
                        DoApply(editor, prop, NeedUpdate(prop, PropType.Int, index, spec.ConstantValue));
                    }
                    return (PropType.Int, spec, "");
                }
                case ShaderPropertyType.Float:
                case ShaderPropertyType.Range:
                {
                    if (index > 0)
                    {
                        return (default, default, "Can not be used on float type");
                    }
                    if (!spec.IsProp)
                    {
                        DoApply(editor, prop, NeedUpdate(prop, PropType.Float, index, spec.ConstantValue));
                    }
                    return (PropType.Float, spec, "");
                }
                case ShaderPropertyType.Vector:
                {
                    if (!spec.IsProp)
                    {
                        DoApply(editor, prop, NeedUpdate(prop, PropType.Vector, index, spec.ConstantValue));
                    }
                    return (PropType.Vector, spec, "");
                }
                case ShaderPropertyType.Color:
                {
                    if (!spec.IsProp)
                    {
                        DoApply(editor, prop, NeedUpdate(prop, PropType.Color, index, spec.ConstantValue));
                    }
                    return (PropType.Color, spec, "");
                }
                default:
                    return (default, default, $"Unsupported type {prop.propertyType}");
            }
        }

        protected static Action NeedUpdate(MaterialProperty prop, PropType propType, int index, float minValue)
        {
            switch (propType)
            {
                case PropType.Int:
                {
                    return prop.intValue < minValue
                        ? () => prop.intValue = (int)minValue
                        : null;
                }
                case PropType.Float:
                {
                    return prop.floatValue < minValue
                        ? () => prop.floatValue = minValue
                        : null;
                }
                case PropType.Vector:
                {
                    Vector4 original = prop.vectorValue;
                    switch (index)
                    {
                        case 0:
                            return original.x < minValue
                                ? () => prop.vectorValue = new Vector4(minValue, original.y, original.z, original.w)
                                : null;
                        case 1:
                            return original.y < minValue
                                ? () => prop.vectorValue = new Vector4(original.x, minValue, original.z, original.w)
                                : null;
                        case 2:
                            return original.z < minValue
                                ? () => prop.vectorValue = new Vector4(original.x, original.y, minValue, original.w)
                                : null;
                        case 3:
                            return original.w < minValue
                                ? () => prop.vectorValue = new Vector4(original.x, original.y, original.z, minValue)
                                : null;
                        default:
                            return null;
                    }
                }
                case PropType.Color:
                {
                    Color original = prop.colorValue;
                    switch (index)
                    {
                        case 0:
                            return original.r < minValue
                                ? () => prop.colorValue = new Color(minValue, original.g, original.b, original.a)
                                : null;
                        case 1:
                            return original.g < minValue
                                ? () => prop.colorValue = new Color(original.r, minValue, original.b, original.a)
                                : null;
                        case 2:
                            return original.b < minValue
                                ? () => prop.colorValue = new Color(original.r, original.g, minValue, original.a)
                                : null;
                        case 3:
                            return original.a < minValue
                                ? () => prop.colorValue = new Color(original.r, original.g, original.b, minValue)
                                : null;
                        default:
                            return null;
                    }
                }
                default:
                    throw new ArgumentOutOfRangeException(nameof(propType), propType, null);
            }
        }
    }
}
#endif
