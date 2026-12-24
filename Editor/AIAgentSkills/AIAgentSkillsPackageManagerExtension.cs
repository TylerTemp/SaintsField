using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine.UIElements;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace SaintsField.Editor.AIAgentSkills
{
    [InitializeOnLoad]
    internal class AIAgentSkillsPackageManagerExtension : IPackageManagerExtension
    {
        static AIAgentSkillsPackageManagerExtension()
        {
            PackageManagerExtensions.RegisterExtension(new AIAgentSkillsPackageManagerExtension());
        }

        private AIAgentSkillsUI _ui;

        public VisualElement CreateExtensionUI()
        {
            _ui = new AIAgentSkillsUI(expanded: false);
            return _ui;
        }

        public void OnPackageSelectionChange(PackageInfo packageInfo)
        {
            if (_ui == null)
                return;

            if (packageInfo == null || packageInfo.name != AIAgentSkillsInstaller.PackageName)
            {
                _ui.style.display = DisplayStyle.None;
                return;
            }

            _ui.Bind(packageInfo.resolvedPath, hideWhenEmpty: true);
        }

        public void OnPackageAddedOrUpdated(PackageInfo packageInfo) { }

        public void OnPackageRemoved(PackageInfo packageInfo) { }
    }
}
