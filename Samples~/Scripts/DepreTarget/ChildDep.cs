using System;

namespace SaintsField.Samples.Scripts.DepreTarget
{
    public class ChildDep : ParentDepreactedMono
    {
        public string normal;
        [Obsolete("This is deprecated now")]
        public string depString;
        [Obsolete("This list is deprecated")]
        public string[] depList;

#pragma warning disable CS0618 // Type or member is obsolete
        public DepSerStruct depSerStruct;
        public DepSerStruct[] depSerStructs;  // list will not get display on each element, but on list itself
#pragma warning restore CS0618 // Type or member is obsolete
    }
}
