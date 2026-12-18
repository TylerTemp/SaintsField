using System;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.AutoValidator
{
    public enum MainTargetType
    {
        Folder,
        ScenePath,
        UnityObject,
    }

    public readonly struct MainTarget: IEquatable<MainTarget>
    {
        public readonly MainTargetType Type;
        public readonly FolderSearch FolderSearch;
        public readonly string ScenePath;
        public readonly Object UnityObject;

        private MainTarget(MainTargetType type, FolderSearch folderSearch, string scenePath, Object unityObject)
        {
            Type = type;
            FolderSearch = folderSearch;
            ScenePath = scenePath;
            UnityObject = unityObject;
        }

        public MainTarget(FolderSearch folderSearch): this(MainTargetType.Folder, folderSearch, null, null)
        {
        }

        public MainTarget(string scenePath): this(MainTargetType.ScenePath, null, scenePath, null)
        {
        }

        public MainTarget(Object unityObject): this(MainTargetType.UnityObject, null, null, unityObject)
        {
        }

        public override string ToString()
        {
            return Type switch
            {
                MainTargetType.Folder => FolderSearch.ToString(),
                MainTargetType.ScenePath => ScenePath,
                MainTargetType.UnityObject => UnityObject.ToString(),
                _ => base.ToString(),
            };
        }


        public bool Equals(MainTarget other)
        {
            return Type == other.Type && Equals(FolderSearch, other.FolderSearch) && ScenePath == other.ScenePath && Equals(UnityObject, other.UnityObject);
        }

        public override bool Equals(object obj)
        {
            return obj is MainTarget other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine((int)Type, FolderSearch, ScenePath, UnityObject);
        }
    }
}
