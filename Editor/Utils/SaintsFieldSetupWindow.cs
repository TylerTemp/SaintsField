#if SAINTSFIELD_SERIALIZATION_MEMORY_PACK && SAINTSFIELD_MEMORY_PACK   // custom define
    #define USE_MEMORY_PACK_SERIALIZATION
#elif SAINTSFIELD_SERIALIZATION_UNITY && SAINTSFIELD_UNITY_SERIALIZATION
    #define USE_UNITY_SERIALIZATION
#elif SAINTSFIELD_SERIALIZATION_ODIN_SERIALIZER
    #define USE_ODIN_SERIALIZER_SERIALIZATION
#elif SAINTSFIELD_MEMORY_PACK  // package define
    #define USE_MEMORY_PACK_SERIALIZATION
#elif SAINTSFIELD_UNITY_SERIALIZATION
    #define USE_UNITY_SERIALIZATION
#endif


using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SaintsField.Editor.AIAgentSkills;
using SaintsField.Playa;
using SaintsField.Utils;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.UIElements;
#if SAINTSFIELD_NEWTONSOFT_JSON
using Newtonsoft.Json;
#endif

namespace SaintsField.Editor.Utils
{
#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class SaintsFieldSetupWindow: SaintsEditorWindow
    {
// #if SAINTSFIELD_DEBUG
//         [MenuItem(RuntimeUtil.MenuRoot + "/SaintsField Setup")]
// #endif
        public static void Open()
        {
            GetWindow<SaintsFieldSetupWindow>("SaintsField Setup").Show();
        }

        [InitializeOnLoadMethod]
        private static void WatchConfigLoad()
        {

            if (SaintsFieldConfigUtil.Config != null)
            {
                CheckConfigOpen(SaintsFieldConfigUtil.Config);
            }
            else
            {
                SaintsFieldConfigUtil.OnConfigLoaded.AddListener(CheckConfigOpen);
            }
        }

        // Note: if user installed the package with unity closed, then open the UnityEditor
        // the window will not pop up no matter what
        // This is acceptable, because without this static, the window will pop up many times with blank window
        // as the UnityEditor processing
        private static bool _pop;

        private static void CheckConfigOpen(SaintsFieldConfig config)
        {
            if (_pop)
            {
                return;
            }

            _pop = true;
            if (!config.GetSetupWindowPopOnce())
            {
                Debug.Log("setupWindowPopOnce false, pop setup window for SaintsField");
                EditorApplication.delayCall += () =>
                {
                    GetWindow<SaintsFieldSetupWindow>("SaintsField Setup").Show();
                };
            }
        }


#pragma warning disable CS0414 // Type or member is only assigned
        private bool _loadingSaintsEditor;
        private bool _loadingAnimator;
#pragma warning restore CS0414 // Type or member is only assigned
        // private bool _loadingUnitySerialization;

        // private static readonly ICollection<string> scopeScopes = new List<string>
        // {
        //     "org.nuget.microsoft.codeanalysis.analyzers",
        //     "org.nuget.microsoft.codeanalysis.common",
        //     "org.nuget.microsoft.codeanalysis.csharp",
        //     "org.nuget.system.buffers",
        //     "org.nuget.system.collections.immutable",
        //     "org.nuget.system.memory",
        //     "org.nuget.system.numerics.vectors",
        //     "org.nuget.system.reflection.metadata",
        //     "org.nuget.system.runtime.compilerservices.unsafe",
        //     "org.nuget.system.text.encoding.codepages",
        //     "org.nuget.system.threading.tasks.extensions",
        // };

        public override void OnEditorEnable()
        {
            _loadingSaintsEditor = false;
            _loadingAnimator = false;

            // ReSharper disable once RedundantCheckBeforeAssignment
            if (ChooseBackend != CurBackend)
            {
                ChooseBackend = CurBackend;
            }

            // backEnd = CurBackend;
            // _loadingUnitySerialization = false;
        }

        public override void OnEditorDestroy()
        {
            SaintsFieldConfig config = SaintsFieldConfigUtil.Config;
            if(config != null && !config.setupWindowPopOnce)
            {
                EditorUtility.SetDirty(config);
                config.setupWindowPopOnce = true;
            }
        }

        #region Saints Editor

        [LayoutStart("SaintsEditor", ELayout.TitleBox)]

        [AboveText(
            "<u>SaintsEditor</u> enables many functions for this plugin. <color=yellow>Note</color>: if you have other inspector like OdinInspector, Tri-Inspector, EditorAttributes enabled, only one will actually work",
            5, 5)]
        [Separator(5)]
        [AboveText(
            "<u>SaintsEditor</u> is " +
#if SAINTSFIELD_SAINTS_EDITOR_APPLY
            "<color=green>enabled</color>"
#else
            "<color=brown>not enabled</color>"
#endif
        + " in this project", 5, 5)]

#if UNITY_6000_0_OR_NEWER && !SAINTSFIELD_SAINTS_EDITOR_APPLY
        [Separator(5)]
        [InfoBox("<size=+1>If you're using <b>custom \"Build Profile\"</b> with custom \"Player Settings\", please add `SAINTSFIELD_SAINTS_EDITOR_APPLY` in \"Scripting Define Symbols\" manually", EMessageType.Warning)]
#endif

        [InfoBox("Loading, please wait...", show: nameof(_loadingSaintsEditor))]

        [LayoutStart("./SaintsEditor Buttons", ELayout.Horizontal)]
#if SAINTSFIELD_SAINTS_EDITOR_APPLY
        [DisableIf(true)]
#endif
        [Button("Enable")]
        // ReSharper disable once UnusedMember.Local
        private void EnableSaintsEditor()
        {
            _loadingSaintsEditor = true;
            SaintsMenu.AddCompileDefine(SaintsMenu.SAINTSFIELD_SAINTS_EDITOR_APPLY);
        }


#if !SAINTSFIELD_SAINTS_EDITOR_APPLY
        [DisableIf(true)]
#endif
        [Button("Disable")]
        // ReSharper disable once UnusedMember.Local
        private void DisableSaintsEditor()
        {
            _loadingSaintsEditor = true;
            SaintsMenu.RemoveCompileDefine(SaintsMenu.SAINTSFIELD_SAINTS_EDITOR_APPLY);
        }

        [LayoutEnd]

        #endregion

        #region Saints Event

        [Separator(10)]
        [LayoutStart("SaintsEvent", ELayout.TitleBox)]
        [AboveText(
            "SaintsEvent requires <u>Memory Pack</u> / <u>Odin Serializer</u> / <u>Unity Serialization</u> to be installed in this project.",
            5, 5)]
        [Separator(5)]
        [AboveText(
            "<u>SaintsEvent</u> is " +
#if SAINTSFIELD_EVENT_DISABLE
            "<color=brown>not enabled</color>"
#elif USE_MEMORY_PACK_SERIALIZATION
            "<color=green>enabled (Memory Pack)</color>"
#elif USE_ODIN_SERIALIZER_SERIALIZATION
            "<color=green>enabled (Odin Serializer)</color>"
#elif USE_UNITY_SERIALIZATION
            "<color=green>enabled</color>"
#else
            "<color=brown>not enabled</color>"
#endif
            + " in this project", 5, 5)]
        [Separator(5)]

        [LayoutStart("./SaintsEvent Buttons", ELayout.Horizontal)]

#if SAINTSFIELD_MEMORY_PACK
        [Button("Remove Memory Pack")]
        private RemoveRequest RemoveMemoryPack() => Client.Remove("com.cysharp.memorypack");
#else
        [Button("Install Memory Pack")]
        private void InstallMemoryPack()
        {
            Application.OpenURL("https://github.com/Cysharp/MemoryPack/");
        }
#endif

        private static bool IsOdinSerializerInstalled() =>
            Type.GetType("OdinSerializer.SerializationUtility, OdinSerializer") != null;

        [DisableIf(nameof(IsOdinSerializerInstalled))]
        [Button("Install Odin Serializer")]
        private void InstallOdinSerializer()
        {
            Application.OpenURL("https://odininspector.com/odin-serializer");
        }

#if SAINTSFIELD_UNITY_SERIALIZATION
        [Button("Remove Unity Serialization")]
        private RemoveRequest RemoveUnitySerialization() => Client.Remove("com.unity.serialization");
#else
        [Button("<color=red>(Deprecated)</color> Install Unity Serialization")]
        private AddRequest InstallUnitySerialization() => Client.Add("com.unity.serialization");
#endif

        [Serializable]
        public enum SaintsFieldBackend
        {
            [InspectorName("I don't use this feature")]
            None,
            // ReSharper disable InconsistentNaming
#if SAINTSFIELD_MEMORY_PACK
            [InspectorName("Memory Pack")]
            SAINTSFIELD_SERIALIZATION_MEMORY_PACK,
#endif
            [InspectorName("Odin Serializer")]
            SAINTSFIELD_SERIALIZATION_ODIN_SERIALIZER,
#if SAINTSFIELD_UNITY_SERIALIZATION
            [InspectorName("Unity Serialization"), Obsolete]
            SAINTSFIELD_SERIALIZATION_UNITY,
#endif
            // ReSharper restore InconsistentNaming
        }

        [LayoutEnd(".")]

        [Separator(10)]
        [AboveText("Please pick a backend for SaintsField")]

#pragma warning disable CS0612
        private static readonly SaintsFieldBackend CurBackend =
#if SAINTSFIELD_EVENT_DISABLE
                SaintsFieldBackend.None
#elif USE_MEMORY_PACK_SERIALIZATION
                SaintsFieldBackend.SAINTSFIELD_SERIALIZATION_MEMORY_PACK
#elif USE_ODIN_SERIALIZER_SERIALIZATION
                SaintsFieldBackend.SAINTSFIELD_SERIALIZATION_ODIN_SERIALIZER
#elif USE_UNITY_SERIALIZATION
                SaintsFieldBackend.SAINTSFIELD_SERIALIZATION_UNITY
#else
                SaintsFieldBackend.None
#endif
            ;
#pragma warning restore CS0612

        [ShowInInspector, LabelText(null), EnumToggleButtons(true, EObsolete.Include), OnValueChanged(nameof(OnBackendChanged))]
        private SaintsFieldBackend ChooseBackend = CurBackend;

        private void OnBackendChanged(SaintsFieldBackend backend)
        {
            if (backend == SaintsFieldBackend.SAINTSFIELD_SERIALIZATION_ODIN_SERIALIZER && !IsOdinSerializerInstalled())
            {
                EditorToastError("Odin Serializer is not installed");
                return;
            }

            foreach (SaintsFieldBackend option in Enum.GetValues(typeof(SaintsFieldBackend)))
            {
                string define = option == SaintsFieldBackend.None ? "SAINTSFIELD_EVENT_DISABLE" : option.ToString();
                if (option == backend)
                {
                    SaintsMenu.AddCompileDefine(define);
                }
                else
                {
                    SaintsMenu.RemoveCompileDefine(define);
                }
            }
        }


        // public SaintsFieldBackend backEnd = CurBackend;



        #endregion

#if !SAINTSFIELD_UI_TOOLKIT_DISABLE
        protected override void EditorRelinkRootUIToolkit()
        {
            rootVisualElement.Clear();
            ScrollView scrollView = EditorCreatInspectingTarget();
            scrollView.Add(AIAgentSkillsWindow.CreateSkillsUI());
            rootVisualElement.Add(scrollView);
        }
#endif

        #region Debug

#if SAINTSFIELD_DEBUG

        [LayoutStart("Debug", ELayout.FoldoutBox)]

#if !SAINTSFIELD_UNITY_MATHEMATICS
        [Button("Install com.unity.mathematics")]
        private IEnumerator InstallComUnityMathematics() => DebugInstall("com.unity.mathematics");
#else
        [Button("Remove com.unity.mathematics")]
        private IEnumerator RemoveComUnityMathematics() => DebugRemove("com.unity.mathematics");
#endif

#if !SAINTSFIELD_ADDRESSABLE
        [Button("Install com.unity.addressables")]
        private IEnumerator InstallComAddressables() => DebugInstall("com.unity.addressables");
#else
        [Button("Remove com.unity.addressables")]
        private IEnumerator RemoveComAddressables() => DebugRemove("com.unity.addressables");
#endif

        private const string AINavigationPackage = "com.unity.ai.navigation";
#if !SAINTSFIELD_AI_NAVIGATION
        [Button("Install " + AINavigationPackage)]
        private IEnumerator InstalAINavigation() => DebugInstall(AINavigationPackage);
#else
        [Button("Remove " + AINavigationPackage)]
        private IEnumerator RemoveAINavigation() => DebugRemove(AINavigationPackage);
#endif

        // com.unity.transport
#if !SAINTSFIELD_NETCODE_GAMEOBJECTS
        [Button("Install com.unity.transport")]
        private IEnumerator InstallTransport() => DebugInstall("com.unity.transport");
        [Button("Install com.unity.netcode.gameobjects")]
        private IEnumerator InstallComNetCode() => DebugInstall("com.unity.netcode.gameobjects");
#else
        [Button("Remove com.unity.transport")]
        private IEnumerator RemoveTransport() => DebugRemove("com.unity.transport");
        [Button("Remove com.unity.netcode.gameobjects")]
        private IEnumerator RemoveComNetcode() => DebugRemove("com.unity.netcode.gameobjects");
#endif

        private static IEnumerator DebugInstall(string packageName)
        {
            return DebugRequest(Client.Add(packageName));
        }
        private static IEnumerator DebugRemove(string packageName)
        {
            return DebugRequest(Client.Remove(packageName));
        }

        private static IEnumerator DebugRequest(Request request)
        {
            while (true)
            {
                switch (request.Status)
                {
                    case StatusCode.InProgress:
                        yield return null;
                        break;
                    case StatusCode.Success:
                        yield break;
                    case StatusCode.Failure:
                        throw new Exception(request.Error.message);
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        [Separator(5)]

        private const string JsonPackage = "com.unity.nuget.newtonsoft-json";
#if !SAINTSFIELD_NEWTONSOFT_JSON
        [Button("Install " + JsonPackage)]
        private IEnumerator InstallJson() => DebugInstall(JsonPackage);
#else
        [Button("Remove " + JsonPackage)]
        private IEnumerator RemoveJson() => DebugRemove(JsonPackage);
#endif


#if SAINTSFIELD_NEWTONSOFT_JSON
        // ReSharper disable InconsistentNaming
        private struct ScopedRegistries
        {
            public string name;
            public string url;
            public List<string> scopes;
        }

        private class ManifestBase
        {
            // ReSharper disable once CollectionNeverQueried.Local
            public Dictionary<string, string> dependencies;
        }

        private class Manifest: ManifestBase
        {
            public List<ScopedRegistries> scopedRegistries;
        }

        private const string ManifestFile = "Packages/manifest.json";
        private const string scopeName = "package.openupm.com";
        private const string scopeUrl = "https://package.openupm.com";
        // ReSharper restore InconsistentNaming

        private static void InstallUpmPackage(string upmName, string version)
        {
            Manifest manifest = JsonConvert.DeserializeObject<Manifest>(System.IO.File.ReadAllText(ManifestFile)) ?? new Manifest();
            manifest.dependencies ??= new Dictionary<string, string>();
            manifest.scopedRegistries ??= new List<ScopedRegistries>();

            int registryIndex = manifest.scopedRegistries.FindIndex(each => each.url == scopeUrl);
            ScopedRegistries openUpmRegistry = registryIndex == -1
                ? new ScopedRegistries
                {
                    name = scopeName,
                    url = scopeUrl,
                    scopes = new List<string>(),
                }
                : manifest.scopedRegistries[registryIndex];

            openUpmRegistry.scopes ??= new List<string>();
            if (!openUpmRegistry.scopes.Contains(upmName))
            {
                openUpmRegistry.scopes.Add(upmName);
            }

            if (registryIndex == -1)
            {
                manifest.scopedRegistries.Add(openUpmRegistry);
            }
            else
            {
                manifest.scopedRegistries[registryIndex] = openUpmRegistry;
            }

            manifest.dependencies[upmName] = version;
            System.IO.File.WriteAllText(ManifestFile, JsonConvert.SerializeObject(manifest, Formatting.Indented, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
            }));
        }

        private static void UninstallUpmPackage(string upmName)
        {
            Manifest manifest = JsonConvert.DeserializeObject<Manifest>(System.IO.File.ReadAllText(ManifestFile)) ?? new Manifest();
            manifest.dependencies?.Remove(upmName);

            if (manifest.scopedRegistries != null)
            {
                for (int index = manifest.scopedRegistries.Count - 1; index >= 0; index--)
                {
                    ScopedRegistries scopedRegistry = manifest.scopedRegistries[index];
                    if (scopedRegistry.url != scopeUrl || scopedRegistry.scopes == null)
                    {
                        continue;
                    }

                    scopedRegistry.scopes.Remove(upmName);
                    if (scopedRegistry.scopes.Count == 0)
                    {
                        manifest.scopedRegistries.RemoveAt(index);
                    }
                }
            }

            System.IO.File.WriteAllText(ManifestFile, JsonConvert.SerializeObject(manifest, Formatting.Indented, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
            }));
        }

        private const string UniTaskPackage = "com.cysharp.unitask";
#if !SAINTSFIELD_UNITASK
        [Button("Install " + UniTaskPackage)]
        private void InstallUniTask() => InstallUpmPackage(UniTaskPackage, "2.5.11");
#else
        [Button("Remove " + UniTaskPackage)]
        private void InstallUniTask() => UninstallUpmPackage(UniTaskPackage);
#endif
#endif

#endif

        #endregion
    }
}
