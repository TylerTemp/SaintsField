using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Testing
{
    public class SceneSelectTest : SaintsMonoBehaviour
    {
        [GetByXPath("scene::[@{name} = Example]//ExampleSpecialNode")]
        [GetByXPath("scene::[@{name} = SaintsEditorExample]//ExampleOfEditorNode")]
        public GameObject go;

        [GetByXPath("./OneName[@{scene.name} = Example]")]
        [GetByXPath("./OtherName[@{scene.name} = SaintsEditorExample]")]
        public Transform goScene;

        [RequiredIf("scene::[@{name} = Example]")]
        [DisableIf("scene::[@{name} = SaintsEditorExample]")]
        public GameObject callbackCheck;
    }
}
