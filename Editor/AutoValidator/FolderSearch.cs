using System;
using System.IO;

namespace SaintsField.Editor.AutoValidator
{
    [Serializable]
    public class FolderSearch
    {
        [AssetsFolder]
        public string path;
        public string searchPattern;
        [FieldShowIf(nameof(searchPattern))]
        public SearchOption searchOption;

        public override string ToString()
        {
            return string.IsNullOrEmpty(searchPattern)
                ? path
                : $"{path}:{searchPattern}({searchOption})";
        }
    }
}
