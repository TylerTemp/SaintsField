using SaintsField.Editor.Utils;
using UnityEngine.UIElements;

namespace SaintsField.Editor.CustomMaterialEditor.BuiltinTypeDrawers
{
    public abstract class FieldRowLockableElement: BuiltinTypeDrawer
    {
        public readonly Button LockButton;
        private bool _isLocked;

        public FieldRowLockableElement()
        {
            VisualTreeAsset chipInputTree = Util.LoadResource<VisualTreeAsset>("UIToolkit/MaterialEditor/FieldRowLockable/FieldRowLockable.uxml");
            chipInputTree.CloneTree(this);

            contentContainer = this.Q<VisualElement>("content");
            LockButton = this.Q<Button>("lock-button");
        }

        public override VisualElement contentContainer { get; }

        protected void SetLockButton(bool on)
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
