using System;
using UnityEngine;

namespace SaintsField.Samples.Scripts.IssueAndTesting
{
    public class TestNaughtyDropdownBug : MonoBehaviour
    {
        [SerializeField] private TestClass testClass;
        [SerializeField] private TestStruct testStruct;
    }

#if UNITY_6000_5_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class TestStatic
    {
        public static DropdownList<string> TestDropdown = new DropdownList<string>{
            { "Default", "Default" },
            { "Value A", "Value A" },
            { "Value B", "Value B" },
        };
    }

    [Serializable]
    public class TestClass
    {
        [SerializeField, MenuDropdown(nameof(drop))] private string test;
        public DropdownList<string> drop => TestStatic.TestDropdown;
    }

    [Serializable]
    public struct TestStruct
    {
        [SerializeField, MenuDropdown(nameof(drop))] private string test;
        public DropdownList<string> drop => TestStatic.TestDropdown;
    }
}
