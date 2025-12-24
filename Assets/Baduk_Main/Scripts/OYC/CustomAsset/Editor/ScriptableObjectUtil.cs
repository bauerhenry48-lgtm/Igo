using UnityEngine;
using UnityEditor;
using System.IO;

namespace OYC.CustomAsset
{
    public class ScriptableObjectUtil : ScriptableObject
    {

        public static T CreateAsset<T>() where T : ScriptableObject
        {
            return CreateAsset<T>("New " + typeof(T).ToString() + ".asset");
        }

        public static T CreateAsset<T>(string name) where T : ScriptableObject
        {
            //		T asset = ScriptableObject.CreateInstance<T>();
            //		asset.name = name;
            //		AssetDatabase.CreateAsset(asset, curPath()+"/"+name);
            //		AssetDatabase.SaveAssets();
            //		EditorUtility.FocusProjectWindow();
            //		Selection.activeObject = asset;

            T asset = ScriptableObject.CreateInstance<T>();

            string path = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (path == "")
            {
                path = "Assets";
            }
            else if (Path.GetExtension(path) != "")
            {
                path = path.Replace(Path.GetFileName(AssetDatabase.GetAssetPath(Selection.activeObject)), "");
            }

            string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/" + name);

            AssetDatabase.CreateAsset(asset, assetPathAndName);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;

            return asset;
        }
        public static string curPath()
        {
            var path = "";
            var obj = Selection.activeObject;
            if (obj == null) path = "Assets";
            else path = AssetDatabase.GetAssetPath(obj.GetInstanceID());
            if (path.Length > 0)
            {
                if (File.Exists(path))
                {
                    path = Directory.GetParent(path).ToString();
                }
                else if (Directory.Exists(path))
                {
                }
            }
            else
            {
               // UnityEngine.Debug.Log("Not in assets folder");
            }
            return path;
        }
        
    }
}