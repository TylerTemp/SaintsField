#if UNITY_2021_3_OR_NEWER

using System;
using System.Collections.Generic;
using System.Linq;
using SaintsField.DropdownBase;
using SaintsField.Editor.Core;
using SaintsField.Editor.Drawers.AdvancedDropdownDrawer;
using SaintsField.Editor.UIToolkitElements;
using SaintsField.Editor.Utils;
using SaintsField.Playa;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace SaintsField.Editor.Drawers.DropdownDrawer
{
    public class SaintsTreeDropdownElement: VisualElement
    {
        // value
        // new status on or off;
        // is row click or not (row click need to close the dropdown)
        public readonly UnityEvent<object, bool, bool> OnClickedEvent = new UnityEvent<object, bool, bool>();

        // public readonly UnityEvent<TreeRowAbsElement> ScrollToElementEvent = new UnityEvent<TreeRowAbsElement>();

        private TreeRowAbsElement CurrentFocus { get; set; }
        private readonly bool _allowToggle;

        private readonly IReadOnlyList<TreeRowAbsElement> _flatList;
        private readonly IReadOnlyList<TreeRowAbsElement> _heightList;
        public readonly ToolbarSearchField ToolbarSearchField;
        private readonly ScrollView _scrollView;

        public SaintsTreeDropdownElement(AdvancedDropdownMetaInfo metaInfo, bool toggle, bool autoFocus=true)
        {
            _allowToggle = toggle;

            // VisualElement root = new VisualElement();

            // CleanableTextInputFullWidth cleanableTextInput = new CleanableTextInputFullWidth(null);
            // Add(cleanableTextInput);
            ToolbarSearchField = new ToolbarSearchField
            {
                style =
                {
                    flexGrow = 1,
                    width = StyleKeyword.None,
                },
            };
            Add(ToolbarSearchField);

            HashSet<object> curValues = metaInfo.CurValues.ToHashSet();

            OnClickedEvent.AddListener((v, isOn, _) =>
            {
                if (isOn)
                {
                    curValues.Add(v);
                }
                else
                {
                    curValues.Remove(v);
                }
            });

            TreeRowAbsElement[] treeRowElements = MakeNestedTreeRow(0,
                metaInfo.DropdownListValue,
                curValues)
                .ToArray();

            ScrollView treeContainer = new ScrollView
            {
                focusable = true,
            };

            List<TreeRowAbsElement> flatList = new List<TreeRowAbsElement>();
            List<TreeRowAbsElement> heightList = new List<TreeRowAbsElement>();
            foreach (TreeRowAbsElement treeRow in treeRowElements)
            {
                treeContainer.Add(treeRow);
                foreach (TreeRowAbsElement rowAbsElement in AllTreeRow(treeRow))
                {
                    heightList.Add(rowAbsElement);
                }

                foreach (TreeRowAbsElement rowAbsElement in FlatTreeRow(treeRow))
                {
                    flatList.Add(rowAbsElement);
                    switch (rowAbsElement)
                    {
                        case TreeRowValueElement tr:
                            tr.OnClickedEvent.AddListener((_, _) => CurrentFocus = tr);
                            break;
                        case TreeRowFoldoutElement tf:
                            tf.RegisterValueChangedCallback(_ => CurrentFocus = tf);
                            break;
                    }
                }
            }

            _flatList = flatList;
            _heightList = heightList;

            Add(treeContainer);
            _scrollView = treeContainer;
            // treeContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChangedReCalcScroll);
            _scrollView.contentContainer.RegisterCallback<GeometryChangedEvent>(OnGeometryChangedReCalcScroll);
            RegisterCallback<AttachToPanelEvent>(AttachToPanelEventReCalcScroll);

            // treeContainer.RegisterCallback<AttachToPanelEvent>(_ =>
            // {
            //
            // });

#if UNITY_6000_0_OR_NEWER
            ToolbarSearchField.placeholderText = "Search";
#endif
            ToolbarSearchField.RegisterCallback<NavigationMoveEvent>(evt =>
            {
                if (evt.direction == NavigationMoveEvent.Direction.Down)
                {
                    treeContainer.Focus();
                }
            });

            if (autoFocus)
            {
                UIToolkitUtils.OnAttachToPanelOnceWithEnsure(this, () =>
                {
                    ToolbarSearchField.Q<TextField>().Q("unity-text-input").Focus();
                });
            }
            UIToolkitUtils.OnAttachToPanelOnceWithEnsure(this, () =>
            {
                if(CurrentFocus != null)
                {
                    treeContainer.schedule
                        .Execute(() => treeContainer.ScrollTo(CurrentFocus))
                        // This delay is required for no good reason...
                        .StartingIn(100);
                }
            });

            ToolbarSearchField.RegisterValueChangedCallback(evt =>
            {
                string searchText = evt.newValue;

                ListSearchToken[] searchTokens = string.IsNullOrWhiteSpace(searchText)
                    ? Array.Empty<ListSearchToken>()
                    : SerializedUtils.ParseSearch(searchText).ToArray();

                foreach (TreeRowAbsElement treeRowAbsElement in treeRowElements)
                {
                    treeRowAbsElement.OnSearch(searchTokens);
                }
            });

            // navigation
            RegisterCallback<NavigationMoveEvent>(OnNavigationMove, TrickleDown.TrickleDown);
            RegisterCallback<KeyUpEvent>(e =>
            {

                if (CurrentFocus is null)
                {
                    return;
                }


                // KeyCode.Space
                // ReSharper disable once InvertIf
                if (e.keyCode is
                    KeyCode.Return
                    or KeyCode.KeypadEnter
                )
                {
                    OnEnterKey();
                }

            });
        }

        public void OnNavigationMove(NavigationMoveEvent e)
        {
            // Debug.Log(e.direction);
            bool isUp;
            // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
            switch (e.direction)
            {
                case NavigationMoveEvent.Direction.Up:
                    isUp = true;
                    break;
                case NavigationMoveEvent.Direction.Down:
                    isUp = false;
                    break;
                case NavigationMoveEvent.Direction.Left:
                {
                    switch (CurrentFocus)
                    {
                        case TreeRowFoldoutElement { value: true } foldoutElement:
                            foldoutElement.value = false;
                            break;
                        case { Parent: not null }:
                        {
                            CurrentFocus = CurrentFocus.Parent;
                            // Debug.Log($"currentFocus={_currentFocus}");
                            foreach (TreeRowAbsElement treeRowAbsElement in _flatList)
                            {
                                treeRowAbsElement.SetNavigateHighlight(CurrentFocus == treeRowAbsElement);
                            }

                            break;
                        }
                    }

                    return;
                }
                case NavigationMoveEvent.Direction.Right:
                {
                    if (CurrentFocus is TreeRowFoldoutElement { value: false } foldoutElement)
                    {
                        foldoutElement.value = true;
                    }
                    return;
                }
                default:
                    return;
            }

            TreeRowAbsElement toFocus = null;
            if (CurrentFocus != null)
            {
                List<TreeRowAbsElement> prevList = new List<TreeRowAbsElement>(_flatList.Count);
                for (int index = 0; index < _flatList.Count; index++)
                {
                    TreeRowAbsElement current = _flatList[index];
                    if (current == CurrentFocus)
                    {
                        if (isUp)
                        {
                            // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                            if (prevList.Count > 0)
                            {
                                // Debug.Log(prevList.Count);
                                // Debug.Log($"pres: {string.Join(", ", prevList)}");
                                toFocus = prevList.LastOrDefault(each => each.Navigateable);
                            }
                            else
                            {
                                toFocus = _flatList.LastOrDefault(each => each.Navigateable);
                            }

                            // Debug.Log($"up to {toFocus}");
                        }
                        else
                        {
                            toFocus = _flatList.Skip(index + 1).FirstOrDefault(each => each.Navigateable)
                                      ?? _flatList.FirstOrDefault(each => each.Navigateable);
                        }

                        break;
                    }

                    // Debug.Log($"{current} -> {currentFocus}");
                    prevList.Add(current);
                }
            }

            if (CurrentFocus == null)
            {
                toFocus = isUp
                    ? _flatList.LastOrDefault(each => each.Navigateable)
                    : _flatList.FirstOrDefault(each => each.Navigateable);
            }

            if (toFocus != null)
            {
                CurrentFocus = toFocus;

                // Debug.Log($"currentFocus={_currentFocus}");

                foreach (TreeRowAbsElement treeRowAbsElement in _flatList)
                {
                    treeRowAbsElement.SetNavigateHighlight(toFocus == treeRowAbsElement);
                }

                // ScrollToElementEvent.Invoke(CurrentFocus);
                _scrollView.ScrollTo(CurrentFocus);
            }
        }

        public void OnEnterKey()
        {
            switch (CurrentFocus)
            {
                case TreeRowFoldoutElement foldoutElement:
                    foldoutElement.value = !foldoutElement.value;
                    break;
                case TreeRowValueElement valueElement:
                    valueElement.SetValueOn(!valueElement.IsOn);
                    valueElement.OnClickedEvent.Invoke(valueElement.IsOn, false);
                    break;
            }
        }

        private void AttachToPanelEventReCalcScroll(AttachToPanelEvent evt) => ReCalcScroll();

        private bool _hasHorizontalScrollerOnce;

        private void OnGeometryChangedReCalcScroll(GeometryChangedEvent evt) => ReCalcScroll();

        private void ReCalcScroll()
        {
            // Debug.Log(_scrollView.horizontalScroller);
            float width = _scrollView.horizontalScroller.resolvedStyle.width;
            if (double.IsNaN(width) || width <= 0)
            {
                _hasHorizontalScrollerOnce = false;
            }
            else
            {
                // Debug.Log(width);
                _hasHorizontalScrollerOnce = true;
            }
        }

        public int GetMaxHeight()
        {
            // int result = SaintsPropertyDrawer.SingleLineHeight + 2 + 18;  // search bar height + border + scroller
            int result = SaintsPropertyDrawer.SingleLineHeight + 2;  // search bar height + border
            if (_hasHorizontalScrollerOnce)
            {
                result += 18;
            }

            foreach (TreeRowAbsElement treeRowAbsElement in _heightList)
            {
                if (treeRowAbsElement is TreeRowSepElement)
                {
                    result += 3;
                }
                else
                {
                    result += 20;
                }
            }

            return result;
        }

        public void RefreshValues(IReadOnlyList<object> curValues)
        {
            foreach (TreeRowAbsElement treeRowAbsElement in _flatList)
            {
                // ReSharper disable once InvertIf
                if (treeRowAbsElement is TreeRowValueElement valueElement)
                {
                    bool shouldOn = curValues.Contains(valueElement.Value);
                    if (valueElement.IsOn != shouldOn)
                    {
                        valueElement.SetValueOn(shouldOn);
                    }
                }
            }
        }

        private static IEnumerable<TreeRowAbsElement> AllTreeRow(TreeRowAbsElement treeRow)
        {
            yield return treeRow;

            // ReSharper disable once InvertIf
            if (treeRow is TreeRowFoldoutElement treeRowFoldoutElement)
            {
                foreach (TreeRowAbsElement subRow in treeRowFoldoutElement.ContentChildren)
                {
                    foreach (TreeRowAbsElement flatSub in AllTreeRow(subRow))
                    {
                        yield return flatSub;
                    }
                }
            }
        }

        private static IEnumerable<TreeRowAbsElement> FlatTreeRow(TreeRowAbsElement treeRow)
        {
            if (treeRow is TreeRowSepElement)
            {
                yield break;
            }

            yield return treeRow;

            // ReSharper disable once InvertIf
            if (treeRow is TreeRowFoldoutElement treeRowFoldoutElement)
            {
                foreach (TreeRowAbsElement subRow in treeRowFoldoutElement.ContentChildren)
                {
                    foreach (TreeRowAbsElement flatSub in FlatTreeRow(subRow))
                    {
                        yield return flatSub;
                    }
                }
            }
        }

        private IReadOnlyList<TreeRowAbsElement> MakeNestedTreeRow(int indent, IDropdown dropdownLis, ICollection<object> curValues)
        {
            List<TreeRowAbsElement> result = new List<TreeRowAbsElement>(dropdownLis.Count);

            bool hasMeaningfulChild = false;
            // bool hasSelect = false;
            // int incrId = accId;
            // bool isEmptyNode = true;
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (IDropdown dropdownItem in dropdownLis)
            {
                if (dropdownItem.isSeparator)
                {
                    result.Add(new TreeRowSepElement(indent));
                    continue;
                }

                if (dropdownItem.ChildCount() == 0)  // value node
                {
                    hasMeaningfulChild = true;
                    TreeRowValueElement valueElement = new TreeRowValueElement(dropdownItem.value, string.IsNullOrEmpty(dropdownItem.icon)? dropdownItem.displayName: $"<icon={dropdownItem.icon}/>{dropdownItem.displayName}", indent, _allowToggle);
                    if (dropdownItem.ExtraSearches.Count > 0)
                    {
                        valueElement.AddSearches(dropdownItem.ExtraSearches);
                    }
                    if (curValues.Contains(dropdownItem.value))
                    {
                        valueElement.SetValueOn(true);
                        CurrentFocus ??= valueElement;
                    }

                    if (dropdownItem.disabled)
                    {
                        valueElement.SetEnabled(false);
                    }

                    object value = dropdownItem.value;
                    valueElement.OnClickedEvent.AddListener((on, isPrimary) => OnClickedEvent.Invoke(value, on, isPrimary));
                    result.Add(valueElement);

                    continue;
                }

                // (List<TreeViewItemData<IDropdown>> children, int resultId, bool childSelect) = MakeNestedItems(dropdownItem, curValues, incrId, selectedNestedIds, selectedValueIds);
                IReadOnlyList<TreeRowAbsElement> tailResult = MakeNestedTreeRow(indent + 1, dropdownItem, curValues);

                if (dropdownItem.ChildCount() > 0 && tailResult.Count == 0)
                {
                    continue;
                }

                hasMeaningfulChild = true;

                TreeRowFoldoutElement thisNode = new TreeRowFoldoutElement(dropdownItem.displayName, indent, true);
                foreach (TreeRowAbsElement childElement in tailResult)
                {
                    thisNode.AddContent(childElement);
                }

                result.Add(thisNode);
            }

            return hasMeaningfulChild ? result : Array.Empty<TreeRowAbsElement>();
        }

        public void SetSearch(string search)
        {
            ToolbarSearchField.value = search;
        }
    }
}
#endif
