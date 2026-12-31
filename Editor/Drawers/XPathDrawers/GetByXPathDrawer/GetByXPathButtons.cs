#if UNITY_2021_3_OR_NEWER
using SaintsField.Editor.Utils;
using UnityEngine.UIElements;

namespace SaintsField.Editor.Drawers.XPathDrawers.GetByXPathDrawer
{

    public sealed class GetByXPathButtons : VisualElement
    {
        private const string HiddenClass = "xpath-button-hidden";

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static VisualTreeAsset _containerTree;

        public readonly Button RefreshButton;
        public readonly Button RemoveButton;
        public readonly Button SelectorButton;

        public GetByXPathButtons()
        {
            _containerTree ??= Util.LoadResource<VisualTreeAsset>("UIToolkit/GetByXPathButtons.uxml");
            _containerTree.CloneTree(this);

            RefreshButton = this.Q<Button>("RefreshButton");
            RemoveButton = this.Q<Button>("RemoveButton");
            SelectorButton = this.Q<Button>("SelectorButton");
        }

        public static void ShowButton(Button btn, bool show) => btn.EnableInClassList(HiddenClass, !show);
    }
}
#endif
