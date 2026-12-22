using UnityEngine.SceneManagement;

namespace SaintsField.Editor.AutoValidator
{
    public interface IAutoValidatorWatcher
    {
        bool RetainFixes { get; }
        bool ApplyModifiedProperties { get; }
        void OnTargetCompleted();
        void OnTotalEvent(int addTotal);
        void OnCurPumpEvent(int curPump);
        void OnErrorEvent(MainTarget mainTarget, string errorMessage);
        void OnResultEvent(MainTarget mainTarget, ValidationTarget target, ValidationCheck check);
        void OnReleaseScene(MainTarget target, Scene scene, bool remove);
    }
}
