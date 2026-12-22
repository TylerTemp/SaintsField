using System;
using System.Linq;
using SaintsField.Editor.UIToolkitElements;
using SaintsField.Editor.Utils;
using UnityEditor;
using UnityEngine.UIElements;

namespace SaintsField.Editor.Drawers.SaintsRowDrawer
{
    public class SaintsRowRootElement: VisualElement
    {
        public override VisualElement contentContainer { get; }

        // private readonly VisualElement _tooltipTarget;

        public SaintsRowRootElement(bool inline, Type originType, string label, SerializedProperty property)
        {
            HelpBox obsoleteHelpBox = ObsoleteElement(originType);

            if (inline)
            {
                VisualElement root = new VisualElement
                {
                    style =
                    {
                        flexGrow = 1,
                        flexShrink = 1,
                    },
                };
                hierarchy.Add(root);

                root.Add(new Label(label)  // So LabelText etc label changer can find the correct label (but actually hidden)
                {
                    style =
                    {
                        display = DisplayStyle.None,
                    },
                });

                if (obsoleteHelpBox != null)
                {
                    root.Add(obsoleteHelpBox);
                }

                VisualElement body = new VisualElement
                {
                    style =
                    {
                        flexGrow = 1,
                        flexShrink = 1,
                    },
                };
                root.Add(body);

                root.tooltip = property.tooltip;
                contentContainer = body;
            }
            else
            {
                if (obsoleteHelpBox != null)
                {
                    hierarchy.Add(obsoleteHelpBox);
                }

                Foldout foldout = new FoldoutPrefabOverrideElement(property)
                {
                    text = label,
                    value = property.isExpanded,
                    style =
                    {
                        flexGrow = 1,
                        flexShrink = 1,
                    },
                    // name = NameActualContainer(property),
                    viewDataKey = property.propertyPath,
                };
                UIToolkitUtils.AddContextualMenuManipulator(foldout, property, () => { });
                foldout.RegisterValueChangedCallback(evt =>
                {
                    property.isExpanded = evt.newValue;
                });
                hierarchy.Add(foldout);
                Label tooltipTarget = foldout.Q<Label>();
                if (tooltipTarget != null)
                {
                    tooltipTarget.tooltip = property.tooltip;
                }

                contentContainer = foldout.contentContainer;
            }
        }

        private static HelpBox ObsoleteElement(Type originType)
        {
            // Mimic Unity default behavior, we only care direct Obsolete; inherent (parent) is ignored
            ObsoleteAttribute obsoleteAttribute =
                ReflectCache.GetTypeCustomAttributes<ObsoleteAttribute>(originType, false).FirstOrDefault();
            return obsoleteAttribute == null
                ? null
                : new HelpBox(
                    string.IsNullOrEmpty(obsoleteAttribute.Message)
                        ? $"Obsolete: {originType.Name}"
                        : obsoleteAttribute.Message, HelpBoxMessageType.Warning);
        }

        // ReSharper disable once InconsistentNaming
        // public new string tooltip
        // {
        //     get => _tooltipTarget?.tooltip;
        //     set
        //     {
        //         if(_tooltipTarget != null)
        //         {
        //             _tooltipTarget.tooltip = value;
        //         }
        //     }
        // }
    }
}
