using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace SaintsField.Editor.AutoValidator
{
    public static class Entrance
    {
        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            // AssetDatabase can return different managed wrappers for the same Unity asset.
            bool IEqualityComparer<object>.Equals(object x, object y) =>
                ReferenceEquals(x, y) || (x is Material or Shader && y is Object && x.Equals(y));

            public int GetHashCode(object obj) =>
                obj is Material or Shader ? obj.GetHashCode() : RuntimeHelpers.GetHashCode(obj);
        }

        public static HashSet<object> ValidatedHashSet() => new HashSet<object>(new ReferenceComparer());

        public static IEnumerator RunWithWatcher(IAutoValidatorWatcher watcher, IReadOnlyList<FolderSearch> folderSearches,
            IEnumerable<Scene> scenes, IEnumerable<Object> extraResources = null)
        {
            HashSet<object> validated = ValidatedHashSet();

            watcher.OnTotalEvent(folderSearches.Count);
            foreach (FolderSearch folderSearch in folderSearches)
            {
                MainTarget mainTarget = new MainTarget(folderSearch ?? new FolderSearch());
                if (string.IsNullOrWhiteSpace(folderSearch?.path) || !Directory.Exists(folderSearch.path))
                {
                    watcher.OnErrorEvent(mainTarget, $"Invalid or missing folder: '{folderSearch?.path}'.");
                    watcher.OnCurPumpEvent(1);
                    continue;
                }

                foreach (var (_, targets) in Utils.GetSerializedObjectFromFolderSearch(folderSearch))
                {
                    foreach (object step in ValidateTargets(watcher, mainTarget, targets, validated))
                    {
                        yield return step;
                    }
                }
                watcher.OnCurPumpEvent(1);
            }

            foreach (Object resource in extraResources ?? Enumerable.Empty<Object>())
            {
                if (!resource)
                {
                    continue;
                }

                IReadOnlyList<Object> targets;
                if (resource is GameObject gameObject)
                {
                    targets = Utils.GetComponentsToValidate(gameObject).ToArray();
                }
                else if (resource is Component or ScriptableObject
#if UNITY_6000_1_OR_NEWER && SAINTSFIELD_MATERIAL_EDITOR_APPLY
                         or Material or Shader
#endif
                        )
                {
                    targets = new[] { resource };
                }
                else
                {
                    continue;
                }

                foreach (object step in ValidateTargets(watcher, new MainTarget(resource), targets, validated))
                {
                    yield return step;
                }
            }

            foreach (Scene scene in scenes)
            {
                MainTarget mainTarget = new MainTarget(scene.path);
                GameObject[] roots = scene.GetRootGameObjects();
                watcher.OnTotalEvent(roots.Length);
                foreach (GameObject root in roots)
                {
                    if (root)
                    {
                        Component[] components = Utils.GetComponentsToValidate(root).ToArray();
                        foreach (object step in ValidateTargets(watcher, mainTarget, components, validated))
                        {
                            yield return step;
                        }
                    }
                    watcher.OnCurPumpEvent(1);
                    yield return null;
                }
            }
        }

        private static IEnumerable ValidateTargets(IAutoValidatorWatcher watcher, MainTarget mainTarget,
            IReadOnlyList<Object> targets, HashSet<object> validated)
        {
            watcher.OnTotalEvent(targets.Count);
            foreach (Object target in targets)
            {
                if (target && validated.Add(target))
                {
                    SerializedObject serializedObject = null;
                    Validator validator;
#if UNITY_6000_1_OR_NEWER && SAINTSFIELD_MATERIAL_EDITOR_APPLY
                    if (target is Material material)
                    {
                        validator = new Validator(material);
                    }
                    else if (target is Shader shader)
                    {
                        validator = new Validator(shader, validated);
                    }
                    else
#endif
                    {
                        serializedObject = new SerializedObject(target);
                        validator = new Validator(serializedObject, validated, targetAlreadyAdded: true);
                    }

                    validator.OnTotalEvent.AddListener(watcher.OnTotalEvent);
                    validator.OnCurPumpEvent.AddListener(watcher.OnCurPumpEvent);
                    validator.OnErrorEvent.AddListener(msg => watcher.OnErrorEvent(mainTarget, msg));
                    validator.OnResultEvent.AddListener(result => watcher.OnResultEvent(mainTarget, result));
                    try
                    {
                        IEnumerator run = validator.Run();
                        while (run.MoveNext())
                        {
                            yield return run.Current;
                        }
                        serializedObject?.ApplyModifiedProperties();
                    }
                    finally
                    {
                        // Deferred fixes can capture a SerializedProperty that owns this object.
                        if (serializedObject != null && !validator.Results.Any(result => result.CanFix))
                        {
                            serializedObject.Dispose();
                        }
                    }
                }
                watcher.OnCurPumpEvent(1);
            }
        }

        // private class LogWatcher : IAutoValidatorWatcher
        // {
        //     private int _total;
        //     public void OnTotalEvent(int addTotal)
        //     {
        //         _total += addTotal;
        //     }
        //
        //     private int _curPump;
        //
        //     public void OnCurPumpEvent(int curPump)
        //     {
        //         _curPump += curPump;
        //     }
        //
        //     public void OnErrorEvent(MainTarget mainTarget, string errorMessage)
        //     {
        //         Debug.LogError($"[{_curPump}/{_total}] {mainTarget}: {errorMessage}");
        //     }
        //
        //     public void OnResultEvent(MainTarget mainTarget, AutoValidatorResult result)
        //     {
        //         if (result.FixerResult.CanFix)
        //         {
        //             result.FixerResult.Callback();
        //         }
        //     }
        // }
    }
}
