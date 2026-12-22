using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
#if SAINTSFIELD_ADDRESSABLE
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif
using Object = UnityEngine.Object;

namespace SaintsField.Editor.AutoValidator
{
    internal sealed class ReportWatcher : IAutoValidatorWatcher
    {
        internal readonly List<ValidationResult> Pending = new List<ValidationResult>();

        public bool RetainFixes => false;
        public bool ApplyModifiedProperties => false;
        public void OnTotalEvent(int addTotal) { }
        public void OnCurPumpEvent(int curPump) { }

        private readonly List<ValidationResult> _roots = new List<ValidationResult>();
        private readonly Dictionary<ValidationTarget, ValidationResult> _nodes =
            new Dictionary<ValidationTarget, ValidationResult>();

        public void OnResultEvent(MainTarget mainTarget, ValidationTarget target, ValidationCheck check)
        {
            check.Callback = null;
            GetResult(target).validate.Add(check);
        }

        // Only materialize a branch when it or a descendant fails.
        private ValidationResult GetResult(ValidationTarget target)
        {
            if (_nodes.TryGetValue(target, out ValidationResult result))
            {
                return result;
            }

            Object unityObject = target.Owner as Object;
            result = new ValidationResult
            {
                globalId = unityObject ? GlobalObjectId.GetGlobalObjectIdSlow(unityObject).ToString() : "",
                name = unityObject ? unityObject.name : target.Owner?.ToString() ?? "",
                target = target.Target,
                targetType = target.TargetType,
            };
            _nodes.Add(target, result);
            (target.Parent == null ? _roots : GetResult(target.Parent).subResults).Add(result);
            return result;
        }

        public void OnTargetCompleted()
        {
            Pending.AddRange(_roots);
            _roots.Clear();
            _nodes.Clear();
        }

        public void OnErrorEvent(MainTarget mainTarget, string errorMessage)
        {
            string path = mainTarget.ToString();
            Pending.Add(ValidationResult.GroupError(path, mainTarget.Type.ToString(), errorMessage));
        }

        public void OnReleaseScene(MainTarget target, Scene scene, bool remove)
        {
            if (scene.IsValid() && scene is { isLoaded: true, isDirty: false })
            {
                EditorSceneManager.CloseScene(scene, remove);
            }
        }
    }

    public static class SaintsValidator
    {
        public static IEnumerable<ValidationResult> ValidateOpenedScenes()
        {
            Scene[] scenes = Enumerable.Range(0, SceneManager.sceneCount)
                .Select(SceneManager.GetSceneAt).Where(scene => scene.isLoaded).ToArray();
            return Run(scenes: scenes);
        }

        public static IEnumerable<ValidationResult> ValidateBuildScenes()
        {
            return Run(paths: AutoValidatorTargets.BuildScenesPath());
        }

#if SAINTSFIELD_ADDRESSABLE
        private static IEnumerable<AddressableAssetEntry> Addressables(bool scenes)
        {
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(false);
            if (!settings)
            {
                return Enumerable.Empty<AddressableAssetEntry>();
            }

            List<AddressableAssetEntry> entries = new List<AddressableAssetEntry>();
            settings.GetAllAssets(entries, false);
            return entries.Where(entry => entry.AssetPath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase) == scenes);
        }

        public static IEnumerable<ValidationResult> ValidateAddressableAssets()
        {
            return Run(resources: Addressables(false).Select(entry => entry.MainAsset));
        }

        public static IEnumerable<ValidationResult> ValidateAddressableScenes()
        {
            return Run(paths: Addressables(true).Select(entry => entry.AssetPath));
        }
#endif

        public static IEnumerable<ValidationResult> ValidateByGlobalId(string globalId)
        {
            Object target = GlobalObjectId.TryParse(globalId, out GlobalObjectId id)
                ? GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id)
                : null;
            if (!target)
            {
                Debug.LogWarning($"Could not resolve GlobalObjectId '{globalId}'. Skipping validation.");
                return Enumerable.Empty<ValidationResult>();
            }

            return target is SceneAsset
                ? Run(paths: new[] { AssetDatabase.GetAssetPath(target) })
                : Run(resources: new[] { target });
        }

        public static IEnumerable<ValidationResult> ValidateByConfig(string path = null)
        {
            IEnumerable<string> paths = string.IsNullOrEmpty(path)
                ? AssetDatabase.FindAssets("t:AutoValidatorTargets").Select(AssetDatabase.GUIDToAssetPath)
                : new[] { path };
            List<AutoValidatorTargets> configs = new List<AutoValidatorTargets>();
            foreach (string configPath in paths)
            {
                AutoValidatorTargets config = AssetDatabase.LoadAssetAtPath<AutoValidatorTargets>(configPath);
                if (!config)
                {
                    yield return ValidationResult.GroupError(configPath, "Configuration",
                        $"Could not load validator config '{configPath}'.");
                    continue;
                }
                configs.Add(config);
            }

            FolderSearch[] folders = configs.SelectMany(config => config.folderSearches)
                .GroupBy(folder => (folder?.path, folder?.searchPattern, folder?.searchOption))
                .Select(group => group.First()).ToArray();
            IEnumerable<Object> resources = configs.SelectMany(config => config.extraResources).Distinct();
            IEnumerable<string> scenePaths = configs.SelectMany(config => config.GetAllScene());
            foreach (ValidationResult result in Run(folders, resources, scenePaths))
            {
                yield return result;
            }
        }

        private static IEnumerable<ValidationResult> Run(IReadOnlyList<FolderSearch> folders = null,
            IEnumerable<Object> resources = null, IEnumerable<string> paths = null, IEnumerable<Scene> scenes = null)
        {
            ReportWatcher watcher = new ReportWatcher();
            scenes ??= Entrance.OpenScenes(paths ?? Array.Empty<string>(), watcher);
            IEnumerator iterator = Entrance.RunWithWatcher(watcher, folders ?? Array.Empty<FolderSearch>(), scenes, resources);
            using (iterator as IDisposable)
            {
                bool more;
                do
                {
                    more = iterator.MoveNext();
                    foreach (ValidationResult result in watcher.Pending)
                    {
                        yield return result;
                    }
                    watcher.Pending.Clear();
                } while (more);
            }
        }
    }
}
