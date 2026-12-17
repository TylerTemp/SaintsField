using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SaintsField.Editor.Drawers.AnimatorStateDrawer;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.AutoValidator
{
    public static class Utils
    {
        internal static IEnumerable<(FileAssetType, IReadOnlyList<Object>)> GetSerializedObjectFromFolderSearch(FolderSearch folderSearch)
        {
            // var fullPath = Path.Join(Directory.GetCurrentDirectory(), folderSearch.path).Replace("/", "\\");
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_AUTO_RUNNER
            Debug.Log($"#AutoRunner# Processing path {folderSearch.path}: {folderSearch.searchPattern}, {folderSearch.searchOption}");
#endif
            string[] listed = string.IsNullOrEmpty(folderSearch.searchPattern)
                ? Directory.GetFiles(folderSearch.path)
                : Directory.GetFiles(folderSearch.path, folderSearch.searchPattern, folderSearch.searchOption);
            foreach (string file in listed
                         // .Where(each => !each.EndsWith(".meta"))
                         .Where(each => each.EndsWith(".prefab") || each.EndsWith(".asset") || each.EndsWith(".controller") || each.EndsWith(".material") || each.EndsWith(".shader"))
                         .Select(each => each.Replace("\\", "/")))
            {
                // Debug.Log($"#AutoRunner# Processing {file}");
                Object obj = AssetDatabase.LoadAssetAtPath<Object>(file);
                if (!obj)
                {
#if SAINTSFIELD_DEBUG && SAINTSFIELD_DEBUG_AUTO_RUNNER
                    Debug.Log($"#AutoRunner# Skip null object {file} under folder {folderSearch.path}");
#endif
                    continue;
                }

                // ReSharper disable once MergeIntoLogicalPattern
                if(obj is GameObject go)
                {
                    List<Component> targets = new List<Component>();
                    foreach (Component comp in go.transform.GetComponentsInChildren<Component>(true))
                    {
                        if (comp == null)
                        {
                            continue;
                        }

                        string typeNamespace = comp.GetType().Namespace;
                        if (typeNamespace.StartsWith("UnityEngine") || typeNamespace.StartsWith("UnityEditor"))
                        {
                            continue;
                        }

                        targets.Add(comp);

                    }
                    if(targets.Count > 0)
                    {
                        yield return (FileAssetType.ComponentOrScriptableObject, targets);
                    }
                }
                else if (obj is ScriptableObject scriptableObject)
                {
                    yield return (FileAssetType.ComponentOrScriptableObject, new []{scriptableObject});
                }
                else if (obj is Animator animator)
                {
                    AnimatorController controller = animator.runtimeAnimatorController as AnimatorController;
                    // ReSharper disable once InvertIf
                    if(controller)
                    {
                        List<StateMachineBehaviour> smb = new List<StateMachineBehaviour>();
                        foreach (AnimatorControllerLayer animatorControllerLayer in controller.layers)
                        {
                            foreach ((UnityEditor.Animations.AnimatorState state,
                                         IReadOnlyList<string> _) in AnimatorStateAttributeDrawer
                                         .GetAnimatorStateRecursively(
                                             animatorControllerLayer.stateMachine,
                                             animatorControllerLayer.stateMachine.stateMachines.Select(each =>
                                                 each.stateMachine), Array.Empty<string>()))
                            {
                                // Debug.Log(state.behaviours);
                                foreach (StateMachineBehaviour stateMachineBehaviour in state.behaviours)
                                {
                                    if (stateMachineBehaviour != null)
                                    {
                                        smb.Add(stateMachineBehaviour);
                                        // yield return (FileAssetType.ComponentOrScriptableObject, stateMachineBehaviour);
                                    }
                                }
                            }
                        }

                        if (smb.Count > 0)
                        {
                            yield return (FileAssetType.ComponentOrScriptableObject, smb);
                        }
                    }
                }
                else if (obj is Material mat)
                {
                    yield return (FileAssetType.Material, new[]{mat});
                }
                else if (obj is Shader shader)
                {
                    yield return (FileAssetType.Shader, new[]{shader});
                }
            }
        }
    }
}
