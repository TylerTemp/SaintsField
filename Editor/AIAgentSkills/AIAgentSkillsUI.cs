using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SaintsField.Editor.AIAgentSkills
{
    internal class AIAgentSkillsUI : VisualElement
    {
        private readonly Foldout _foldout;
        private readonly Label _pathLabel;
        private readonly HelpBox _homeWarning;
        private readonly HelpBox _missingDocs;
        private readonly Button _installAllButton;
        private readonly Button _removeAllButton;
        private readonly VisualElement _skillList;
        private readonly List<SkillRow> _skillRows = new List<SkillRow>();

        private string _packageRoot;
        private string _sourceSkillsDir;
        private AIAgentSkillsInstaller.SkillDefinition[] _definitions;

        public AIAgentSkillsUI(bool expanded = false)
        {
            style.marginTop = 6;
            style.marginBottom = 6;

            _foldout = new Foldout { text = "AI Agent Skills", value = expanded };
            Add(_foldout);

            _pathLabel = new Label
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Italic,
                    whiteSpace = WhiteSpace.Normal,
                    marginBottom = 4,
                },
            };
            _foldout.Add(_pathLabel);

            _homeWarning = new HelpBox(
                "This project is located directly in your home directory, so the .agents and .claude folders are shared with other tools. Consider moving the project into its own folder to keep skills project-scoped.",
                HelpBoxMessageType.Warning)
            {
                style =
                {
                    marginBottom = 4,
                },
            };
            _foldout.Add(_homeWarning);

            _missingDocs = new HelpBox(
                "Docs~/README.md is missing. Import it from SaintsField to install AI Agent Skills.",
                HelpBoxMessageType.Warning);
            _missingDocs.style.marginBottom = 4;
            _foldout.Add(_missingDocs);

            VisualElement bulkRow = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginBottom = 6,
                },
            };

            _installAllButton = new Button(OnInstallAllClicked)
            {
                text = "Install All",
                style =
                {
                    flexGrow = 1,
                },
            };
            bulkRow.Add(_installAllButton);

            _removeAllButton = new Button(OnRemoveAllClicked)
            {
                text = "Remove All",
                style =
                {
                    marginLeft = 4,
                },
            };
            bulkRow.Add(_removeAllButton);

            _foldout.Add(bulkRow);

            _skillList = new VisualElement();
            _foldout.Add(_skillList);
        }

        public void Bind(string packageRoot, bool hideWhenEmpty)
        {
            _packageRoot = packageRoot;
            _sourceSkillsDir = null;
            _definitions = null;
            _skillRows.Clear();
            _skillList.Clear();

            bool hasSkills = AIAgentSkillsInstaller.TryLoadSkills(packageRoot, out _sourceSkillsDir, out _definitions);
            if (!hasSkills && hideWhenEmpty && HasDocumentation())
            {
                style.display = DisplayStyle.None;
                return;
            }

            style.display = DisplayStyle.Flex;
            if (!hasSkills)
            {
                UpdateHeader();
                _installAllButton.style.display = DisplayStyle.None;
                _removeAllButton.style.display = DisplayStyle.None;
                return;
            }

            _installAllButton.style.display = DisplayStyle.Flex;

            string targetDir = AIAgentSkillsInstaller.GetTargetSkillsDirectory();
            foreach (AIAgentSkillsInstaller.SkillDefinition def in _definitions)
            {
                string skillId = def.id;
                SkillRow row = new SkillRow(
                    def,
                    () =>
                    {
                        if (HasDocumentation())
                            AIAgentSkillsInstaller.InstallSkill(_sourceSkillsDir, skillId);
                        RefreshStatuses();
                    },
                    () =>
                    {
                        AIAgentSkillsInstaller.RemoveSkill(skillId);
                        RefreshStatuses();
                    });
                row.SetStatus(AIAgentSkillsInstaller.GetSkillStatus(_sourceSkillsDir, targetDir, skillId));
                _skillRows.Add(row);
                _skillList.Add(row);
            }

            UpdateHeader();
            UpdateBulkButtons();
        }

        private bool HasDocumentation()
        {
            return !string.IsNullOrEmpty(_packageRoot) && File.Exists(Path.Combine(_packageRoot, "Docs~/README.md"));
        }

        private void RefreshStatuses()
        {
            string targetDir = AIAgentSkillsInstaller.GetTargetSkillsDirectory();
            foreach (SkillRow row in _skillRows)
                row.SetStatus(AIAgentSkillsInstaller.GetSkillStatus(_sourceSkillsDir, targetDir, row.SkillId));

            UpdateHeader();
            UpdateBulkButtons();
        }

        private void UpdateHeader()
        {
            bool hasDocs = HasDocumentation();
            _missingDocs.style.display = hasDocs ? DisplayStyle.None : DisplayStyle.Flex;
            if (!hasDocs)
                _foldout.value = true;
            _installAllButton.SetEnabled(hasDocs);
            foreach (SkillRow row in _skillRows)
                row.SetInstallEnabled(hasDocs);

            string targetDir = AIAgentSkillsInstaller.GetTargetSkillsDirectory();
            string agentsDir = Path.GetDirectoryName(targetDir);
            bool isHome = AIAgentSkillsInstaller.IsHomeDirectory(Path.GetDirectoryName(agentsDir));

            _pathLabel.text = $"Shared skills: {targetDir}";
            _homeWarning.style.display = isHome ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void UpdateBulkButtons()
        {
            if (_skillRows.Count == 0)
            {
                _installAllButton.style.display = DisplayStyle.None;
                _removeAllButton.style.display = DisplayStyle.None;
                return;
            }

            bool anyInstalled = _skillRows.Any(r => r.Status != AIAgentSkillsInstaller.SkillStatus.NotInstalled);
            if (_skillRows.All(r => r.Status == AIAgentSkillsInstaller.SkillStatus.Installed))
                _installAllButton.text = "Reinstall All";
            else if (_skillRows.Any(r => r.Status == AIAgentSkillsInstaller.SkillStatus.Outdated))
                _installAllButton.text = "Update All";
            else
                _installAllButton.text = "Install All";

            _removeAllButton.style.display = anyInstalled ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void OnInstallAllClicked()
        {
            if (HasDocumentation())
                AIAgentSkillsInstaller.InstallAll(_sourceSkillsDir, _definitions);
            RefreshStatuses();
        }

        private void OnRemoveAllClicked()
        {
            AIAgentSkillsInstaller.RemoveAll(_definitions);
            RefreshStatuses();
        }

        private class SkillRow : VisualElement
        {
            private readonly Label _statusLabel;
            private readonly Button _actionButton;
            private readonly Button _removeButton;

            public string SkillId { get; }
            public AIAgentSkillsInstaller.SkillStatus Status { get; private set; }

            public SkillRow(AIAgentSkillsInstaller.SkillDefinition definition, Action onInstall, Action onRemove)
            {
                SkillId = definition.id;

                style.flexDirection = FlexDirection.Row;
                style.alignItems = Align.FlexStart;
                style.marginBottom = 8;

                VisualElement info = new VisualElement
                {
                    style =
                    {
                        flexGrow = 1,
                        marginRight = 8,
                    },
                };

                VisualElement header = new VisualElement
                {
                    style =
                    {
                        flexDirection = FlexDirection.Row,
                        alignItems = Align.Center,
                    },
                };

                Label nameLabel = new Label(string.IsNullOrEmpty(definition.displayName) ? definition.id : definition.displayName)
                    {
                        style =
                        {
                            unityFontStyleAndWeight = FontStyle.Bold,
                        },
                    };
                header.Add(nameLabel);

                _statusLabel = new Label
                {
                    style =
                    {
                        marginLeft = 6,
                        fontSize = 11,
                    },
                };
                header.Add(_statusLabel);

                info.Add(header);

                if (!string.IsNullOrEmpty(definition.description))
                {
                    Label descLabel = new Label(definition.description)
                    {
                        style =
                        {
                            whiteSpace = WhiteSpace.Normal,
                            marginTop = 2,
                        },
                    };
                    info.Add(descLabel);
                }

                Add(info);

                _actionButton = new Button(() => onInstall?.Invoke())
                {
                    style =
                    {
                        minWidth = 72,
                    },
                };
                Add(_actionButton);

                _removeButton = new Button(() => onRemove?.Invoke())
                {
                    text = "Remove",
                    style =
                    {
                        marginLeft = 4,
                        minWidth = 64,
                    },
                };
                Add(_removeButton);
            }

            public void SetInstallEnabled(bool enabled)
            {
                _actionButton.SetEnabled(enabled);
            }

            public void SetStatus(AIAgentSkillsInstaller.SkillStatus status)
            {
                Status = status;
                bool installed = status != AIAgentSkillsInstaller.SkillStatus.NotInstalled;
                _removeButton.style.display = installed ? DisplayStyle.Flex : DisplayStyle.None;

                switch (status)
                {
                    case AIAgentSkillsInstaller.SkillStatus.NotInstalled:
                        _statusLabel.text = string.Empty;
                        _actionButton.text = "Install";
                        break;
                    case AIAgentSkillsInstaller.SkillStatus.Installed:
                        _statusLabel.text = "Installed";
                        _actionButton.text = "Reinstall";
                        break;
                    case AIAgentSkillsInstaller.SkillStatus.Outdated:
                        _statusLabel.text = "Outdated";
                        _actionButton.text = "Update";
                        break;
                }
            }
        }
    }
}
