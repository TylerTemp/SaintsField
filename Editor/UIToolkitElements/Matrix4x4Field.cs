#if UNITY_2021_3_OR_NEWER
using System;
using System.Collections.Generic;
using SaintsField.Editor.Playa.Renderer.BaseRenderer;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.UIToolkitElements
{
    // ReSharper disable once InconsistentNaming
    internal sealed class Matrix4x4Field : Foldout
    {
        private readonly Vector4Field[] _rows = new Vector4Field[4];
        private Matrix4x4 _matrix;
        private Action<object> _beforeSet;
        private Action<object> _setter;
        private SerializedProperty _property;
        public readonly Toggle Toggle;

        public Matrix4x4Field(string label, bool labelGrayColor, bool inHorizontalLayout)
        {
            text = label;
            Toggle = this.Q<Toggle>();
            value = false;
            if (labelGrayColor && this.Q<Label>() is { } header)
            {
                header.style.color = AbsRenderer.ReColor;
            }

            for (int i = 0; i < _rows.Length; i++)
            {
                int rowIndex = i;
                Vector4Field row = new Vector4Field($"Row {rowIndex}");
                if (inHorizontalLayout)
                {
                    row.style.flexDirection = FlexDirection.Column;
                }
                else
                {
                    row.AddToClassList(Vector4Field.alignedFieldUssClassName);
                }
                row.RegisterValueChangedCallback(evt =>
                {
                    evt.StopPropagation();
                    if (_setter == null)
                    {
                        return;
                    }
                    _beforeSet?.Invoke(_matrix);
                    _matrix.SetRow(rowIndex, evt.newValue);
                    _setter(_matrix);
                });
                _rows[i] = row;
                Add(row);
            }
        }

        public bool Matches(SerializedProperty property)
        {
            return SerializedUtils.IsOk(_property) && _property.serializedObject == property.serializedObject &&
                   _property.propertyPath == property.propertyPath;
        }

        public void BindMatrixProperty(SerializedProperty property)
        {
            _property = property.Copy();
            tooltip = property.tooltip;
            for (int row = 0; row < _rows.Length; row++)
            {
                List<FloatField> components = _rows[row].Query<FloatField>().ToList();
                for (int column = 0; column < components.Count; column++)
                {
                    components[column].bindingPath = $"e{row}{column}";
                }
            }
            this.BindProperty(property);
        }

        public void Bind(Matrix4x4 matrix, Action<object> beforeSet, Action<object> setter)
        {
            _matrix = matrix;
            _beforeSet = beforeSet;
            _setter = setter;
            contentContainer.SetEnabled(setter != null);
            contentContainer.EnableInClassList(AbsRenderer.ClassSaintsFieldEditingDisabled, setter == null);
            for (int i = 0; i < _rows.Length; i++)
            {
                _rows[i].SetValueWithoutNotify(matrix.GetRow(i));
            }
        }
    }
}
#endif
