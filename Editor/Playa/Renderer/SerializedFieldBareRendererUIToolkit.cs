#if UNITY_2021_3_OR_NEWER
using SaintsField.Editor.Utils;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace SaintsField.Editor.Playa.Renderer
{
    public partial class SerializedFieldBareRenderer
    {
        public override void OnDestroyUIToolkit()
        {
        }

        protected override (VisualElement target, bool needUpdate) CreateTargetUIToolkit(VisualElement inspectorRoot,
            VisualElement container)
        {
            PropertyField result = new PropertyField(FieldWithInfo.SerializedProperty)
            {
                style =
                {
                    flexGrow = 1,
                    width = new StyleLength(Length.Percent(100)),
                },
                name = FieldWithInfo.SerializedProperty.propertyPath,
            };
            if (InAnyHorizontalLayout)
            {
                result.AddToClassList("saints-field--horizontal-property-field");
                result.styleSheets.Add(Util.LoadResource<StyleSheet>("UIToolkit/HorizontalPropertyField.uss"));
            }
            result.Bind(FieldWithInfo.SerializedProperty.serializedObject);

            string labelName = FieldWithInfo.SerializedProperty.displayName;

            _searchFunc = search =>
            {
                DisplayStyle display = Util.UnityDefaultSimpleSearch(labelName, search)
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;

                if (result.style.display != display)
                {
                    result.style.display = display;
                }
                return display == DisplayStyle.Flex;
            };

            return (result, false);


        }
    }
}
#endif
