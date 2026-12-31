using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Issue
{
    public class Issue72 : MonoBehaviour
    {
        [GetComponent(EXP.NoAutoResign)] public Dummy issue72Dummy;
        [GetComponent(EXP.NoAutoResign | EXP.NoResignButton)] public Dummy issue72DummySimple;
    }
}
