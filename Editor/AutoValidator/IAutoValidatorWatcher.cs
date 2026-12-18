using SaintsField.Editor.AutoRunner;

namespace SaintsField.Editor.AutoValidator
{
    public interface IAutoValidatorWatcher
    {
        void OnTotalEvent(int addTotal);
        void OnCurPumpEvent(int curPump);
        void OnErrorEvent(MainTarget mainTarget, string errorMessage);
        void OnResultEvent(MainTarget mainTarget, AutoRunnerFixerResult fixer);
    }
}
