using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.AutoValidator;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.Drawers.FolderDrawers.AssetsFolderDrawer
{
#if ODIN_INSPECTOR
    [Sirenix.OdinInspector.Editor.DrawerPriority(Sirenix.OdinInspector.Editor.DrawerPriorityLevel.WrapperPriority)]
#endif
    [CustomPropertyDrawer(typeof(AssetsFolderAttribute), true)]
    public partial class AssetsFolderAttributeDrawer: FolderDrawerBase
    {
        protected override (string error, string actualFolder) ValidateFullFolder(string folderValue)
        {
            return GetAssetsPath(folderValue);
        }

        protected override string WrapFolderToOpen(string folder)
        {
            return folder;
        }

        private static IEnumerable<string> CanDrop(IEnumerable<Object> objRefs)
        {
            return objRefs
                .Select(AssetDatabase.GetAssetPath)
                .Where(Directory.Exists);
        }

        [AutoValidator(typeof(AssetsFolderAttribute))]
        public static AutoValidatorFixerResult AutoRunFix(PropertyAttribute propertyAttribute, IReadOnlyList<PropertyAttribute> allAttributes,
            SerializedProperty property, MemberInfo memberInfo, object parent)
        {
            if (property.propertyType != SerializedPropertyType.String)
            {
                return new AutoValidatorFixerResult
                {
                    Error = $"{property.propertyPath}({property.propertyType}) is not string type",
                    ExecError = "",
                    CanFix = false,
                    Callback = null,
                };
            }
            string value = property.stringValue;

            string error = "";
            if (!string.IsNullOrEmpty(value) && !Directory.Exists(value))
            {
                error = $"Folder \"{value}\" does not exists";
            }

            return new AutoValidatorFixerResult
            {
                Error = error,
                ExecError = "",
                CanFix = false,
                Callback = null,
            };
        }
    }
}
