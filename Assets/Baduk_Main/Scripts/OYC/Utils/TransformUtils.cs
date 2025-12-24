using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace OYC.TransformUtil
{
    public static class TransformUtils
    {
        public static string GetFullPath(this Transform trans)
        {
            string path = trans.name;
            Transform t = trans;
            while (t.parent != null)
            {
                path = t.parent.name + "/" + path;
                t = t.parent;
            }
            return path;
        }
        private static Dictionary<Transform, Dictionary<string, Dictionary<string, Component>>> objMap = null;
        public static T GetChild<T>(this Component _root, string name) where T : Component
        {
            Transform root = _root.transform;
            if (objMap == null) objMap = new Dictionary<Transform, Dictionary<string, Dictionary<string, Component>>>();
            if (objMap.ContainsKey(root) && objMap[root].ContainsKey(name) && objMap[root][name].ContainsKey(typeof(T).FullName))
            {
                return (T)objMap[root][name][typeof(T).FullName];
            }
            else
            {
                T t = root.Find(name).GetComponent<T>();
                if (t == null) return null;
                if (objMap.ContainsKey(root) == false) objMap.Add(root, new Dictionary<string, Dictionary<string, Component>>());
                if (objMap[root].ContainsKey(name) == false) objMap[root].Add(name, new Dictionary<string, Component>());
                if (objMap[root][name].ContainsKey(typeof(T).FullName) == false) objMap[root][name].Add(typeof(T).FullName, t);
                return (T)objMap[root][name][typeof(T).FullName];
            }
        }

        public static Dictionary<Transform, Dictionary<string, Component>> localMap;
        public static T GetChild<T>(this Component _root) where T : Component
        {
            Transform root = _root.transform;
            if (localMap == null) localMap = new Dictionary<Transform, Dictionary<string, Component>>();
            if (localMap.ContainsKey(root) && localMap[root].ContainsKey(typeof(T).FullName))
            {
                return (T)localMap[root][typeof(T).FullName];
            }
            else
            {
                T t = root.GetComponent<T>();
                if (t == null) return null;
                if (localMap.ContainsKey(root) == false) localMap.Add(root, new Dictionary<string, Component>());
                localMap[root].Add(typeof(T).FullName, t);
                return (T)localMap[root][typeof(T).FullName];
            }
        }
    }
}