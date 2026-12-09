#if UNITY_6000_1_OR_NEWER
namespace SaintsField.Editor.CustomMaterialEditor.DecoratorDrawers
{
    [SaintsMaterialDecorator("KeywordOff")]
    // ReSharper disable once UnusedType.Global
    public class KeywordOffDrawer: KeywordOnDrawer
    {
        protected override bool Reverse => true;

        public KeywordOffDrawer(Init init) : base(init)
        {
        }
    }
}
#endif
