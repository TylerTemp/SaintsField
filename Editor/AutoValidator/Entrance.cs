using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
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

        internal static IEnumerable<Scene> OpenScenes(IEnumerable<string> scenePaths, IAutoValidatorWatcher watcher)
        {
            string[] paths = scenePaths.Distinct().ToArray();
            watcher.OnTotalEvent(paths.Length);
            foreach (string path in paths)
            {
                MainTarget target = new MainTarget(path);
                Scene scene = SceneManager.GetSceneByPath(path);
                bool alreadyLoaded = scene.isLoaded;
                bool remove = !scene.IsValid();
                if (!alreadyLoaded)
                {
                    try
                    {
                        scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    }
                    catch (Exception e)
                    {
                        watcher.OnErrorEvent(target, e.Message);
                        watcher.OnCurPumpEvent(1);
                        continue;
                    }
                }

                try
                {
                    if (scene.isLoaded)
                    {
                        yield return scene;
                    }
                    else
                    {
                        watcher.OnErrorEvent(target, $"Could not load scene '{path}'.");
                    }
                }
                finally
                {
                    if (!alreadyLoaded && scene.isLoaded)
                    {
                        watcher.OnReleaseScene(target, scene, remove);
                    }
                }
                watcher.OnCurPumpEvent(1);
            }
        }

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

                foreach ((FileAssetType _, IReadOnlyList<Object> targets) in Utils.GetSerializedObjectFromFolderSearch(folderSearch))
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

                    bool retainObject = false;
                    validator.OnTotalEvent.AddListener(watcher.OnTotalEvent);
                    validator.OnCurPumpEvent.AddListener(watcher.OnCurPumpEvent);
                    validator.OnResultEvent.AddListener((validationTarget, check) =>
                    {
                        retainObject |= watcher.RetainFixes && check.CanFix;
                        watcher.OnResultEvent(mainTarget, validationTarget, check);
                    });
                    try
                    {
                        IEnumerator run = validator.Run();
                        while (run.MoveNext())
                        {
                            yield return run.Current;
                        }
                        if (watcher.ApplyModifiedProperties)
                        {
                            serializedObject?.ApplyModifiedProperties();
                        }
                        watcher.OnTargetCompleted();
                    }
                    finally
                    {
                        // Deferred fixes can capture a SerializedProperty that owns this object.
                        if (serializedObject != null && !retainObject)
                        {
                            serializedObject.Dispose();
                        }
                    }
                }
                watcher.OnCurPumpEvent(1);
            }
        }
    }
}
