using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Linq;
using SaintsField.Editor.Playa;
using SaintsField.Editor.Playa.Utils;
using UnityEditor;
using UnityEngine;

namespace SaintsField.Editor.AutoValidator
{
    public static class Entrance
    {
        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            bool IEqualityComparer<object>.Equals(object x, object y) => ReferenceEquals(x, y);
            public int GetHashCode(object obj) => RuntimeHelpers.GetHashCode(obj);
        }

        public static HashSet<object> ValidatedHashSet() => new HashSet<object>(new ReferenceComparer());

        public static IEnumerator Run(IAutoValidatorWatcher watcher, IReadOnlyList<FolderSearch> folderSearches)
        {
            HashSet<object> validated = ValidatedHashSet();

            watcher.OnTotalEvent(folderSearches.Count);
            foreach (FolderSearch folderSearch in folderSearches)
            {
                MainTarget mainTarget = new MainTarget(folderSearch);
                foreach ((FileAssetType assetType, IReadOnlyList<Object> targetObjs) in Utils.GetSerializedObjectFromFolderSearch(folderSearch))
                {
                    watcher.OnTotalEvent(targetObjs.Count);
                    foreach (Object targetObj in targetObjs)
                    {
                        switch (assetType)
                        {
                            case FileAssetType.ComponentOrScriptableObject:
                            {
                                using SerializedObject serializedObject = new SerializedObject(targetObj);

                                Validator validator = new Validator(serializedObject, validated);
                                validator.OnTotalEvent.AddListener(watcher.OnTotalEvent);
                                validator.OnCurPumpEvent.AddListener(watcher.OnCurPumpEvent);
                                validator.OnErrorEvent.AddListener(msg => watcher.OnErrorEvent(mainTarget, msg));
                                validator.OnResultEvent.AddListener(fixer => watcher.OnResultEvent(mainTarget, fixer));
                                IEnumerator run = validator.Run();
                                while (run.MoveNext())
                                {
                                    yield return run.Current;
                                }

                                serializedObject.ApplyModifiedProperties();
                            }
                                break;
                            case FileAssetType.Shader:
                            case FileAssetType.Material:
                                // TODO
                                break;
                        }

                        watcher.OnCurPumpEvent(1);
                    }

                }

                watcher.OnCurPumpEvent(1);
            }
        }
    }
}
