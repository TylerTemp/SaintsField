#if UNITY_6000_1_OR_NEWER
using SaintsField.Editor.Utils;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class FieldRowLockableElement: VisualElement
    {
#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<FieldRowLockableElement, UxmlTraits> { }
#endif

        public readonly Button LockButton;
        private bool _isLocked;

        public FieldRowLockableElement()
        {
            VisualTreeAsset tree = Util.LoadResource<VisualTreeAsset>("UIToolkit/MaterialEditor/FieldRowLockable/FieldRowLockable.uxml");
            tree.CloneTree(this);

            LockButton = this.Q<Button>("lock-button");
        }

        public void SetLockButton(bool on)
        {
            if (_isLocked == on)
            {
                return;
            }

            _isLocked = on;

            if (on)
            {
                LockButton.RemoveFromClassList("lock-button-off");
            }
            else
            {
                LockButton.AddToClassList("lock-button-off");
            }
        }
    }
}
#endif
