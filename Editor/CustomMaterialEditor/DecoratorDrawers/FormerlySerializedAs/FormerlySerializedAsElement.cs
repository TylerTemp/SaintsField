#if UNITY_6000_1_OR_NEWER
using System.Collections.Generic;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.FormerlySerializedAs
{
    public class FormerlySerializedAsElement: VisualElement
    {
        private readonly IReadOnlyList<string> _bucketNames;
        private readonly string _originalField;
        private readonly string _propName;
        private readonly Object _target;
        private readonly SaintsMaterialEditor _editor;

        public FormerlySerializedAsElement(SaintsMaterialEditor editor, MaterialProperty prop, string originalField, Object target, IReadOnlyList<string> bucketNames)
        {
            _editor = editor;
            _originalField = originalField;
            _bucketNames = bucketNames;
            _propName = prop.name;
            _target = target;

            style.flexDirection = FlexDirection.Row;
            Add(new Button(FixThisField)
            {
                text = $"Fix {prop.displayName}",
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    flexBasis = 0,
                    minWidth = 0,
                    overflow = Overflow.Hidden,
                    whiteSpace = WhiteSpace.NoWrap,
                    textOverflow = TextOverflow.Ellipsis,
                },
            });
            Add(new Button(FixThisMaterial)
            {
                text = $"Fix {target.name}",
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    flexBasis = 0,
                    minWidth = 0,
                    overflow = Overflow.Hidden,
                    whiteSpace = WhiteSpace.NoWrap,
                    textOverflow = TextOverflow.Ellipsis,
                },
            });
            Add(new Button(FixThisShader)
            {
                text = $"Fix All Materials",
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    flexBasis = 0,
                    minWidth = 0,
                    overflow = Overflow.Hidden,
                    whiteSpace = WhiteSpace.NoWrap,
                    textOverflow = TextOverflow.Ellipsis,
                },
            });

            UpdateStatus();
        }

        private void FixThisShader()
        {
            Shader shader = ((Material)_target).shader;
            if (shader)
            {
                FormerlyUtils.FixMaterialsOfShader(shader, Util.GetMaterialOfShader(shader));
                _editor.SaintsPropertiesChanged();
            }
        }

        public void TickProp(MaterialProperty prop)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            bool changed = FormerlyUtils.CheckRename((Material)_target, _propName, _originalField, bucketNames: _bucketNames);
            UIToolkitUtils.SetDisplayStyle(this, changed ? DisplayStyle.Flex : DisplayStyle.None);
        }

        private void FixThisField()
        {
            _editor.RegisterPropertyChangeUndo(_propName);
            if (FormerlyUtils.CheckRename((Material)_target, _propName, _originalField, true, _bucketNames))
            {
                UIToolkitUtils.SetDisplayStyle(this, DisplayStyle.None);
                _editor.SaintsPropertiesChanged();
            }
        }

        private void FixThisMaterial()
        {
            Shader shader = ((Material)_target).shader;
            FormerlyUtils.FixMaterialsOfShader(shader, _editor.targets);
            _editor.SaintsPropertiesChanged();
        }
    }
}
#endif
