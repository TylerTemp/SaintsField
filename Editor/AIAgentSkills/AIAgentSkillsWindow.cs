using SaintsField.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.AIAgentSkills
{
    public class AIAgentSkillsWindow : EditorWindow
    {
        [MenuItem(RuntimeUtil.MenuRoot + "AI Agent Skills...")]
        public static void Open()
        {
            AIAgentSkillsWindow window = GetWindow<AIAgentSkillsWindow>(false, "SaintsField AI Agent Skills");
            window.minSize = new Vector2(420, 240);
            window.Show();
        }

        private void CreateGUI()
        {
            ScrollView scrollView = new ScrollView
            {
                style =
                {
                    paddingLeft = 8,
                    paddingRight = 8,
                    paddingTop = 4,
                    paddingBottom = 8,
                },
            };

            scrollView.Add(CreateSkillsUI());
            rootVisualElement.Add(scrollView);
        }

        public static VisualElement CreateSkillsUI()
        {
            AIAgentSkillsUI ui = new AIAgentSkillsUI(expanded: true);
            ui.Bind(AIAgentSkillsInstaller.ResolvePackageRoot(), hideWhenEmpty: false);
            return ui;
        }
    }
}
