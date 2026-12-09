#if UNITY_6000_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers.FormerlySerializedAs
{
    public class FormerlySerializedAsElement: VisualElement
    {

        private MaterialProperty _prop;
        private readonly IReadOnlyList<string> _bucketNames;
        private readonly string _originalField;
        private readonly string _propName;
        private readonly Object _target;
        private readonly SaintsMaterialEditor _editor;

        public FormerlySerializedAsElement(SaintsMaterialEditor editor, MaterialProperty prop, string originalField, Object target, IReadOnlyList<string> bucketNames)
        {
            _editor = editor;
            _prop = prop;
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

            UpdateStatus(false).close?.Invoke();
        }

        private void FixThisShader()
        {
            Shader shader = ((Material)_target).shader;

            if (shader == null)
            {
                return;
            }

            HashSet<Material> seen = new HashSet<Material>();

            foreach (string guid in AssetDatabase.FindAssets("t:Material"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (asset is Material material
                        && material.shader == shader)
                    {
                        seen.Add(material);
                    }
                }
            }

            FormerlyUtils.FixThisMaterial(shader, seen.ToArray());
            _editor.PropertiesChanged();
        }

        public void TickProp(MaterialProperty prop)
        {
            _prop = prop;
            UpdateStatus(false).close?.Invoke();
        }

        private (Action fix, Action close) UpdateStatus(bool apply)
        {
            MaterialProperty thisProp = MaterialEditor.GetMaterialProperty(new[] { _target }, _propName);
            if (thisProp == null)
            {
                UIToolkitUtils.SetDisplayStyle(this, DisplayStyle.None);
                return (null, null);
            }

            foreach ((SerializedObject so, SerializedProperty valProp, string bucketName) in FormerlyUtils.FindOriginalProp(_target, _bucketNames, _originalField))
            {
                (bool needUpdate, Action updateCallback) = FormerlyUtils.AssignValue(thisProp, valProp, bucketName);

                if (needUpdate && apply)
                {
                    FormerlyUtils.DeleteOriginalProp(so, _bucketNames, _originalField);
                    so.ApplyModifiedProperties();
                    so.Dispose();
                    updateCallback.Invoke();
                    UIToolkitUtils.SetDisplayStyle(this, DisplayStyle.None);
                    return (null, null);
                }
                // _editor.PropertiesChanged();
                UIToolkitUtils.SetDisplayStyle(this, needUpdate? DisplayStyle.Flex: DisplayStyle.None);
                return (() =>
                {
                    FormerlyUtils.DeleteOriginalProp(so, _bucketNames, _originalField);
                    so.ApplyModifiedProperties();
                    updateCallback.Invoke();
                    _editor.PropertiesChanged();
                }, so.Dispose);
            }

            UIToolkitUtils.SetDisplayStyle(this, DisplayStyle.None);

            return (null, null);
        }

        private void FixThisField()
        {
            (Action fix, Action close) = UpdateStatus(true);
            fix?.Invoke();
            close?.Invoke();
        }

        private void FixThisMaterial()
        {
            Shader shader = ((Material)_target).shader;
            FormerlyUtils.FixThisMaterial(shader, _editor.targets);
        }
    }
}
#endif
