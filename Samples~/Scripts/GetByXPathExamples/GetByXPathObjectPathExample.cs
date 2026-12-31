using SaintsField.Playa;
using SaintsField.Samples.Scripts.SaintsEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace SaintsField.Samples.Scripts.GetByXPathExamples
{
    public class GetByXPathObjectPathExample : SaintsMonoBehaviour
    {
        [GetByXPath(".//Must*/Child")] public GameObject child;
        [FormerlySerializedAs("noPicker")]
        [GetByXPath(EXP.JustPicker, ".//Must*/Child")] public GameObject justPicker;
        [GetByXPath(EXP.NoAutoResign, ".//Must*/Child")] public GameObject refreshButton;
        [GetByXPath(EXP.NoAutoResign, ".//No/Such/Child")] public GameObject removeButton;

        [FormerlySerializedAs("messageMismatch")]
        [GetByXPath(EXP.NoAutoResign | EXP.NoResignButton, ".//Must*/Child")] public GameObject hiddenMismatch;
        [FormerlySerializedAs("messageNotFound")]
        [GetByXPath(EXP.NoAutoResign | EXP.NoResignButton, ".//No/Such/Child")] public GameObject hiddenMissingTarget;

        // Show if sign the auto target, hide otherwise
        // Note: this only works for UI Toolkit. For IMGUI, the ShowIf/HideIf will work first, and completely disable the other attributes
        [GetByXPath("./NoSuchTarget!"), ShowIf(nameof(noSuchTarget)), FieldReadOnly] public GameObject noSuchTarget;
        [GetByXPath(".//Must*/Child"), ShowIf(nameof(hasSuchTargetSoShow)), FieldReadOnly] public GameObject hasSuchTargetSoShow;

        [GetByXPath(".//Child[@{activeSelf}]")] public GameObject[] childActive;

        [GetByXPath("scene:://@{GetComponent(Camera)}[@{tag} = 'MainCamera']")] public Camera mainCamera;
        // Get Main Camera
        [GetMainCamera] public Camera mainCameraComp;
        // Get the transform that has the main camera
        [GetMainCamera] public Transform mainCameraTrans;
        [GetByXPath("//*[@layer = 'Ignore Raycast']")] public GameObject ignoreRaycast;
    }
}
