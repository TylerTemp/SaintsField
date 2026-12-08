#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("KeywordOff")]
    public class KeywordOffDrawer: KeywordOnDrawer
    {
        public override bool Reverse => true;

        public KeywordOffDrawer(Init init) : base(init)
        {
        }
    }
}
#endif
