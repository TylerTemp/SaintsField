using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SaintsField.Editor.Linq;
using SaintsField.Editor.Utils;
using SaintsField.SaintsXPathParser;
using SaintsField.SaintsXPathParser.Optimization;
using SaintsField.SaintsXPathParser.XPathAttribute;
using SaintsField.SaintsXPathParser.XPathFilter;
using SaintsField.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;


namespace SaintsField.Editor.Drawers.XPathDrawers.GetByXPathDrawer
{
    public partial class GetByXPathAttributeDrawer
    {
        // private class GetXPathValueException : Exception
        // {
        //     public GetXPathValueException()
        //     {
        //     }
        //
        //     public GetXPathValueException(string message) : base(message)
        //     {
        //     }
        //
        //     public GetXPathValueException(string message, Exception innerException) : base(message, innerException)
        //     {
        //     }
        // }



        public struct XPathResourceInfo
        {
            // ReSharper disable once NotAccessedField.Local
            public OptimizationPayload OptimizationPayload;
            public IReadOnlyList<GetByXPathAttribute.XPathInfo> OrXPathInfoList;
        }

        protected virtual GetByXPathUtils.GetXPathValuesResult GetXPathValues(IReadOnlyList<XPathResourceInfo> andXPathInfoList,
            Type expectedType, Type expectedInterface, SerializedProperty property, MemberInfo info, object parent)
        {
            return GetByXPathUtils.CalcXPathValues(andXPathInfoList, expectedType, expectedInterface, property, info, parent);
        }



        public static IReadOnlyList<PathResolver.Node> ResolvePath(string path, SerializedProperty property,
            MemberInfo member, object target, bool hierarchyNames = false)
        {
            return PathResolver.Resolve(PathParser.Parse(path, !hierarchyNames),
                PathResolver.CreateContext(property, member, target), hierarchyNames);
        }

        public static IReadOnlyList<Type> FindAllPossibleTypes(string shortOrQualifiedName)
        {
            return PathResolver.FindTypes(shortOrQualifiedName);
        }
    }
}
