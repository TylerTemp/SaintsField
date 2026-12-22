using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.AutoValidator
{
    public class AutoValidatorFixerGroupElement : Foldout
    {
        private readonly HelpBox _errors = new HelpBox("", HelpBoxMessageType.Error);
        private readonly List<(ValidationTarget Target, ValidationCheck Check)> _results =
            new List<(ValidationTarget Target, ValidationCheck Check)>();
        private readonly MultiColumnListView _list;

        public event Action Fixed;
        public bool HasResults => _results.Count > 0;
        public bool CanFix => _results.Any(result => result.Check.CanFix);

        public AutoValidatorFixerGroupElement(MainTarget mainTarget)
        {
            switch (mainTarget.Type)
            {
                case MainTargetType.Folder:
                    text = mainTarget.FolderSearch.ToString();
                    break;
                case MainTargetType.ScenePath:
                    AddHeaderField(Path.GetFileNameWithoutExtension(mainTarget.ScenePath),
                        AssetDatabase.LoadAssetAtPath<SceneAsset>(mainTarget.ScenePath), typeof(SceneAsset));
                    break;
                case MainTargetType.UnityObject:
                    Object target = mainTarget.UnityObject;
                    AddHeaderField(target ? target.name : "Missing", target, typeof(Object));
                    break;
            }

            _errors.style.display = DisplayStyle.None;
            Add(_errors);

            _list = new MultiColumnListView
            {
                showBoundCollectionSize = false,
                showBorder = true,
                selectionType = SelectionType.None,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                style = { display = DisplayStyle.None },
                columns =
                {
                    new Column
                    {
                        title = "Target",
                        width = 140,
                        makeCell = () => MakeObjectField(null, typeof(Object)),
                        bindCell = (cell, index) => ((ObjectField)cell).SetValueWithoutNotify(_results[index].Target.RootObject),
                    },
                    new Column
                    {
                        title = "Field/Property",
                        width = 130,
                        makeCell = MakeLabel,
                        bindCell = (cell, index) => ((Label)cell).text = _results[index].Target.PropertyPath,
                    },
                    new Column
                    {
                        title = "Message",
                        stretchable = true,
                        minWidth = 90,
                        makeCell = MakeLabel,
                        bindCell = BindMessage,
                    },
                    new Column
                    {
                        title = "",
                        width = 48,
                        makeCell = MakeFixButton,
                        bindCell = (cell, index) =>
                        {
                            cell.userData = index;
                            cell.style.display = _results[index].Check.CanFix ? DisplayStyle.Flex : DisplayStyle.None;
                        },
                    },
                },
                itemsSource = _results,
            };
            Add(_list);
        }

        private void AddHeaderField(string label, Object target, Type type)
        {
            VisualElement input = this.Q<Toggle>().Children().First();
            input.style.width = Length.Percent(100);
            ObjectField field = MakeObjectField(label, type);
            field.SetValueWithoutNotify(target);
            field.AddToClassList(ObjectField.alignedFieldUssClassName);
            field.style.marginLeft = field.style.marginRight = 0;
            field.labelElement.style.marginLeft = 0;
            field.style.flexGrow = field.style.flexShrink = 1;
            input.Add(field);
        }

        private static ObjectField MakeObjectField(string label, Type type)
        {
            ObjectField field = new ObjectField(label) { objectType = type };
            field.SetEnabled(false);
            return field;
        }

        private static VisualElement MakeLabel() => new Label { style = { whiteSpace = WhiteSpace.Normal } };

        private void BindMessage(VisualElement cell, int index)
        {
            ValidationCheck check = _results[index].Check;
            ((Label)cell).text = string.IsNullOrEmpty(check.executeErrorMessage) ? check.validateMessage
                : string.IsNullOrEmpty(check.validateMessage) ? check.executeErrorMessage : $"{check.executeErrorMessage}\n{check.validateMessage}";
        }

        public void AddError(string message)
        {
            _errors.text = string.IsNullOrEmpty(_errors.text) ? message : $"{_errors.text}\n{message}";
            _errors.style.display = DisplayStyle.Flex;
        }

        public void AddResult(ValidationTarget target, ValidationCheck check)
        {
            _results.Add((target, check));
            _list.style.display = DisplayStyle.Flex;
            _list.RefreshItems();
        }

        private VisualElement MakeFixButton()
        {
            Button button = new Button { text = "Fix" };
            button.clicked += () =>
            {
                int index = (int)button.userData;
                if (TryFix(_results[index]))
                {
                    _results.RemoveAt(index);
                    RefreshAfterFix();
                }
            };
            return button;
        }

        private bool TryFix((ValidationTarget Target, ValidationCheck Check) result)
        {
            if (!result.Check.CanFix)
            {
                return false;
            }

            try
            {
                result.Check.Callback();
                // Unity can defer the dirty flag until after the last row releases its scene.
                if (result.Target.RootObject is UnityEngine.Component component && component &&
                    component.gameObject.scene.isLoaded)
                {
                    EditorSceneManager.MarkSceneDirty(component.gameObject.scene);
                }
                return true;
            }
            catch (Exception e)
            {
                AddError($"{result.Target.PropertyPath}: {e.Message}");
                return false;
            }
        }

        public void FixAll()
        {
            if (_results.RemoveAll(TryFix) > 0)
            {
                RefreshAfterFix();
            }
        }

        private void RefreshAfterFix()
        {
            _list.RefreshItems();
            if (_results.Count == 0)
            {
                _list.style.display = DisplayStyle.None;
            }
            Fixed?.Invoke();
        }
    }
}
