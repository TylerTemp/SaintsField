using System;
using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting.Issue
{
    public class Issue449ListAddDefault : SaintsMonoBehaviour
    {
        [DefaultExpand, FieldDefaultExpand]
        [SerializeField] private Test[] _tests;

        [Serializable]
        private class Test
        {
            [SerializeField] private int _num1 = 5;

            public override string ToString()
            {
                return _num1.ToString();
            }
        }
    }
}
