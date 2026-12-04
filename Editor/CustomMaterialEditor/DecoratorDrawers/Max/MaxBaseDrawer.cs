using System;
using System.Collections.Generic;
using SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.Max
{
    public abstract class MaxBaseDrawer: ISaintsMaterialDecorator
    {
        protected abstract int Index();

        protected string ErrorMessage = "";
        protected float MaxValue;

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

        protected MaxBaseDrawer(Init init)
        {
            if (string.IsNullOrEmpty(init.AttrArgs))
            {
                ErrorMessage = "Requires number, get empty";
            }

            if (!float.TryParse(init.AttrArgs, out MaxValue))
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
                DoApply(_editor, prop, NeedUpdate(prop, PropTypeValue, Index(), MaxValue));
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

        protected static (PropType propType, float maxValue, string errorMessage) InitProp(SaintsMaterialEditor editor, MaterialProperty prop, int index, string propArgs)
        {
            if (!float.TryParse(propArgs, out float maxValue))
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
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Int, index, maxValue));
                    return (PropType.Int, maxValue, "");
                }
                case ShaderPropertyType.Float:
                case ShaderPropertyType.Range:
                {
                    if (index > 0)
                    {
                        return (default, 0, "Can not be used on float type");
                    }
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Float, index, maxValue));
                    return (PropType.Float, maxValue, "");
                }
                case ShaderPropertyType.Vector:
                {
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Vector, index, maxValue));
                    return (PropType.Vector, maxValue, "");
                }
                case ShaderPropertyType.Color:
                {
                    DoApply(editor, prop, NeedUpdate(prop, PropType.Color, index, maxValue));
                    return (PropType.Color, maxValue, "");
                }
                default:
                    return (default, 0, $"Unsupported type {prop.propertyType}");
            }
        }

        protected static Action NeedUpdate(MaterialProperty prop, PropType propType, int index, float maxValue)
        {
            switch (propType)
            {
                case PropType.Int:
                {
                    return prop.intValue > maxValue
                        ? () => prop.intValue = (int)maxValue
                        : null;
                }
                case PropType.Float:
                {
                    return prop.floatValue > maxValue
                        ? () => prop.floatValue = maxValue
                        : null;
                }
                case PropType.Vector:
                {
                    Vector4 original = prop.vectorValue;
                    switch (index)
                    {
                        case 0:
                            return original.x > maxValue
                                ? () => prop.vectorValue = new Vector4(maxValue, original.y, original.z, original.w)
                                : null;
                        case 1:
                            return original.y > maxValue
                                ? () => prop.vectorValue = new Vector4(original.x, maxValue, original.z, original.w)
                                : null;
                        case 2:
                            return original.z > maxValue
                                ? () => prop.vectorValue = new Vector4(original.x, original.y, maxValue, original.w)
                                : null;
                        case 3:
                            return original.w > maxValue
                                ? () => prop.vectorValue = new Vector4(original.x, original.y, original.z, maxValue)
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
                            return original.r > maxValue
                                ? () => prop.colorValue = new Color(maxValue, original.g, original.b, original.a)
                                : null;
                        case 1:
                            return original.g > maxValue
                                ? () => prop.colorValue = new Color(original.r, maxValue, original.b, original.a)
                                : null;
                        case 2:
                            return original.b > maxValue
                                ? () => prop.colorValue = new Color(original.r, original.g, maxValue, original.a)
                                : null;
                        case 3:
                            return original.a > maxValue
                                ? () => prop.colorValue = new Color(original.r, original.g, original.b, maxValue)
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
