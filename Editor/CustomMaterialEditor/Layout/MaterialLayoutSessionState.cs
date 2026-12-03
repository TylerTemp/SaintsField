#if UNITY_6000_1_OR_NEWER
using UnityEditor;

namespace SaintsField.Editor.CustomMaterialEditor.Layout
{
    public static class MaterialLayoutSessionState
    {
        private const string Prefix = "SaintsField.CustomMaterialEditor.Layout";

        public static bool GetFoldout(string shaderName, string absPath, bool defaultValue) =>
            SessionState.GetBool($"{Prefix}.Foldout:{shaderName}:{absPath}", defaultValue);

        public static void SetFoldout(string shaderName, string absPath, bool value) =>
            SessionState.SetBool($"{Prefix}.Foldout:{shaderName}:{absPath}", value);

        public static string GetTab(string shaderName, string absPath, string defaultValue) =>
            SessionState.GetString($"{Prefix}.Tab:{shaderName}:{absPath}", defaultValue);

        public static void SetTab(string shaderName, string absPath, string value) =>
            SessionState.SetString($"{Prefix}.Tab:{shaderName}:{absPath}", value);
    }
}
#endif
