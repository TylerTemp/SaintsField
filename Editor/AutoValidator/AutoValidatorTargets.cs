using System;
using System.Collections.Generic;
using System.Linq;
using SaintsField.Playa;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
#if SAINTSFIELD_ADDRESSABLE
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets;
#endif

namespace SaintsField.Editor.AutoValidator
{
    public class AutoValidatorTargets: ScriptableObject
    {
        [DefaultExpand] public SceneAsset[] sceneList = {};

        [DefaultExpand, FieldDefaultExpand] public FolderSearch[] folderSearches = {};

        [LabelText("Extra Resources"), DefaultExpand, Expandable]
        public Object[] extraResources = Array.Empty<Object>();

        [LeftToggle] public bool includeBuildScenes = true;

        [ShowInInspector, ShowIf(nameof(includeBuildScenes)), ReadOnly]
        internal static IEnumerable<string> BuildScenesPath() => EditorBuildSettings.scenes
            .Where(each => each.enabled)
            .Select(each => each.path);

        [LeftToggle]
#if !SAINTSFIELD_ADDRESSABLE
        [ShowInInspector]
        [ReadOnly]
#endif
        public bool includeAddressableScenes
#if !SAINTSFIELD_ADDRESSABLE
            => false
#else
            = true
#endif
        ;

#if SAINTSFIELD_ADDRESSABLE
        [ShowInInspector, ShowIf(nameof(includeAddressableScenes)), ReadOnly]
        private static IEnumerable<SceneAsset> AddressableScenesAssets()
        {
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(false);
            if (settings == null)
            {
                return Enumerable.Empty<SceneAsset>();
            }

            return settings.groups
                .SelectMany(each => each.entries)
#if SAINTSFIELD_ADDRESSABLE_1_19_19_OR_NEWER
                .Where(each => typeof(SceneAsset).IsAssignableFrom(each.MainAssetType))
#endif
                .Select(each => each.MainAsset)
                .OfType<SceneAsset>()
                .Where(each => each != null);
        }
#endif

        // scenePath
        public IEnumerable<string> GetAllScene()
        {
            HashSet<string> scenePaths = new HashSet<string>();
            foreach (SceneAsset sceneAsset in sceneList)
            {
                if (sceneAsset != null)
                {
                    string path = AssetDatabase.GetAssetPath(sceneAsset);
                    if(scenePaths.Add(path))
                    {
                        yield return path;
                    }
                }
            }

            if (includeBuildScenes)
            {
                foreach (string path in BuildScenesPath())
                {
                    if (scenePaths.Add(path))
                    {
                        yield return path;
                    }
                }
            }

#if SAINTSFIELD_ADDRESSABLE
            if (includeAddressableScenes)
            {
                AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(false);
                if (settings != null)
                {
                    foreach (string path in AddressableScenesAssets()
                                 .Select(AssetDatabase.GetAssetPath)
                                 .Where(scenePaths.Add)
                             )
                    {

                        yield return path;
                    }
                }

            }
#endif

        }
    }
}
