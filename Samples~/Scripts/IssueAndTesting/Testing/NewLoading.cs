using System.Collections;
using SaintsField.Playa;
using UnityEngine;
#if UNITY_EDITOR && UNITY_2021_3_OR_NEWER && !SAINTSFIELD_UI_TOOLKIT_DISABLE
using SaintsField.Editor;
using SaintsField.Editor.UIToolkitElements.ToasterDrawer;
#endif

namespace SaintsField.Samples.Scripts.IssueAndTesting.Testing
{
    public class NewLoading : SaintsMonoBehaviour
    {
#if UNITY_EDITOR && UNITY_2021_3_OR_NEWER && !SAINTSFIELD_UI_TOOLKIT_DISABLE
        private ToasterElement _loadingToast;

        [Button]
        private void CountdownToast()
        {
            Toast.Info("Countdown: hover to pause", new Toast.Options
            {
                Description = "The bar counts down from full to empty over 5 seconds. Hover pauses both the bar and dismissal.",
                Duration = 5000,
                CloseButton = true,
            });
        }

        [Button]
        private void DefaultDurationToast()
        {
            Toast.Success("Default timeout countdown", new Toast.Options
            {
                Description = "Uses the container's default timeout. Hover to pause.",
            });
        }

        [Button]
        private void PersistentToast()
        {
            Toast.Show("Persistent toast without a countdown", new Toast.Options
            {
                Duration = double.PositiveInfinity,
                CloseButton = true,
            });
        }

        [Button]
        private void ToastColors()
        {
            Toast.Options options = new Toast.Options { Duration = 8000, CloseButton = true };
            Toast.Show("Default countdown color", options);
            Toast.Success("Success countdown color", options);
            Toast.Info("Info countdown color", options);
            Toast.Warning("Warning countdown color", options);
            Toast.Error("Error countdown color", options);
        }

        [Button]
        private void LoadingToast()
        {
            _loadingToast?.Dismiss();
            _loadingToast = Toast.Loading("Loading with an indeterminate bar", new Toast.Options
            {
                Description = "Use Complete Loading Toast to switch to a success countdown.",
                CloseButton = true,
            });
        }

        [Button]
        private void CompleteLoadingToast()
        {
            _loadingToast?.Success("Loading complete", durationMilliseconds: 5000);
        }
#endif

        [Button]
        private IEnumerator Forever()
        {
            while (true)
            {
                for (int i = 0; i < 200; i++)
                {
                    yield return null;
                }

                yield return new WaitForSeconds(3);
            }
        }

        [Dropdown(nameof(Forever))] public int intDrop;

        [GetInScene] public GameObject go;
        [GetInScene(compType: typeof(Collider))] public GameObject goCollider;

        public SaintsDictionary<int, string> dict;
    }
}
