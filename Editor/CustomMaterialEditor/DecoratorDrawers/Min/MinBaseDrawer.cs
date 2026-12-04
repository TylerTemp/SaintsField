using System;
using System.Collections.Generic;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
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
        protected float MinValue;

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

        protected MinBaseDrawer(Init init)
        {
            if (string.IsNullOrEmpty(init.AttrArgs))
            {
                ErrorMessage = "Requires number, get empty";
            }

            if (!float.TryParse(init.AttrArgs, out MinValue))
            {
                ErrorMessage = $"Requires number, get {init.AttrArgs}";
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

            if (propsLookup.TryGetValue(_propName, out MaterialProperty prop))
            {
                DoApply(_editor, prop, NeedUpdate(prop, PropTypeValue, Index(), MinValue));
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
            return string.IsNullOrEmpty(ErrorMessage)
                ? null
                : new HelpBox(ErrorMessage,
                    HelpBoxMessageType.Error);
        }

        protected static (PropType propType, float minValue, string errorMessage) InitProp(SaintsMaterialEditor editor, MaterialProperty prop, int index, string propArgs)
        {
            if (!float.TryParse(propArgs, out float minValue))
            {
                return (default, 0, $"parameter is not a number: {propArgs}");
            }

            switch (prop.propertyType)
            {
                case ShaderPropertyType.Int:
                {
                    if (index > 0)
                    {
                        return (default, 0, "Can not be used on int type");
                    }
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Int, index, minValue));
                    return (PropType.Int, minValue, "");
                }
                case ShaderPropertyType.Float:
                case ShaderPropertyType.Range:
                {
                    if (index > 0)
                    {
                        return (default, 0, "Can not be used on float type");
                    }
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Float, index, minValue));
                    return (PropType.Float, minValue, "");
                }
                case ShaderPropertyType.Vector:
                {
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Vector, index, minValue));
                    return (PropType.Vector, minValue, "");
                }
                case ShaderPropertyType.Color:
                {
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Color, index, minValue));
                    return (PropType.Color, minValue, "");
                }
                default:
                    return (default, 0, $"Unsupported type {prop.propertyType}");
            }
        }

        protected static Action NeedUpdate(MaterialProperty prop, PropType propType, int index, float minValue)
        {
            switch (propType)
            {
                case PropType.Int:
                {
                    return prop.intValue > minValue
                        ? () => prop.intValue = (int)minValue
                        : null;
                }
                case PropType.Float:
                {
                    return prop.floatValue > minValue
                        ? () => prop.floatValue = minValue
                        : null;
                }
                case PropType.Vector:
                {
                    Vector4 original = prop.vectorValue;
                    switch (index)
                    {
                        case 0:
                            return original.x > minValue
                                ? () => prop.vectorValue = new Vector4(minValue, original.y, original.z, original.w)
                                : null;
                        case 1:
                            return original.y > minValue
                                ? () => prop.vectorValue = new Vector4(original.x, minValue, original.z, original.w)
                                : null;
                        case 2:
                            return original.z > minValue
                                ? () => prop.vectorValue = new Vector4(original.x, original.y, minValue, original.w)
                                : null;
                        case 3:
                            return original.w > minValue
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
                            return original.r > minValue
                                ? () => prop.colorValue = new Color(minValue, original.g, original.b, original.a)
                                : null;
                        case 1:
                            return original.g > minValue
                                ? () => prop.colorValue = new Color(original.r, minValue, original.b, original.a)
                                : null;
                        case 2:
                            return original.b > minValue
                                ? () => prop.colorValue = new Color(original.r, original.g, minValue, original.a)
                                : null;
                        case 3:
                            return original.a > minValue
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
