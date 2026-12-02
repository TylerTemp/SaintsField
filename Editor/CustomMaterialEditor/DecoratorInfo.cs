namespace SaintsField.Editor.CustomMaterialEditor
{
    public readonly struct DecoratorInfo
    {
        public readonly string AttrName;
        public readonly string AttrArgs;
        // public readonly Type MaterialPropertyDrawerType;

        public DecoratorInfo(string attrName, string attrArgs)
        {
            AttrName = attrName;
            AttrArgs = attrArgs;
            // MaterialPropertyDrawerType = drawer;
        }
    }
}
