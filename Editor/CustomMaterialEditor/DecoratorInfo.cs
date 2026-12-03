namespace SaintsField.Editor.CustomMaterialEditor
{
    public readonly struct DecoratorInfo
    {
        public readonly string AttrName;
        public readonly string AttrArgs;

        public DecoratorInfo(string attrName, string attrArgs)
        {
            AttrName = attrName;
            AttrArgs = attrArgs;
        }

        public override string ToString()
        {
            return $"[{AttrName}({AttrArgs})]";
        }
    }
}
