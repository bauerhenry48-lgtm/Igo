// C# Example
// Builds an asset bundle from the selected objects in the project view.
// Once compiled go to "Menu" -> "Assets" and select one of the choices
// to build the Asset Bundle

using UnityEngine;
using UnityEngine.Networking;
using UnityEditor;	
using System.IO;
namespace OYC
{
    public class ExportAssetBundles
    {
        static BuildTarget _buildTager = BuildTarget.StandaloneWindows;
        static BuildTarget buildTager
        {
            get { return _buildTager; }
            set { _buildTager = value; }
        }
        static string dirPathMake()
        {
            //		return string.Format("C:/Program Files (x86)/SmartFoxServer_2X/SFS2X/www/root/AssetsBundle/{1}",Application.dataPath,buildTager.ToString());
            //		return string.Format("{0}/../AssetsBundle/{1}",Application.dataPath,buildTager.ToString());
            string path = string.Format("{0}/../AssetsBundle/HuaTu", Application.dataPath);
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            return path;
        }
        static string fullPathMake(string name)
        {
            return string.Format("{0}/{1}.u3d", dirPathMake(), name);
        }
        [MenuItem("Assets/AssetBundle/WebPlayer/Build(dependency)")]
        static void ExportResourceWebPlayerd()
        {
            buildTager = BuildTarget.StandaloneWindows;
            ExportResource();
        }
        [MenuItem("Assets/AssetBundle/WebPlayer/Build(only selection)")]
        static void ExportResourceWebPlayers()
        {
            buildTager = BuildTarget.StandaloneWindows;
            ExportResourceNoTrack();
        }
        [MenuItem("Assets/AssetBundle/WebPlayer/Check")]
        static void CheckResourceWebPlayer()
        {
            buildTager = BuildTarget.StandaloneWindows;
            CheckResource();
        }
        [MenuItem("Assets/AssetBundle/WebPlayer/Show")]
        static void ShowResourceWebPlayer()
        {
            buildTager = BuildTarget.StandaloneWindows;
            EditorUtility.RevealInFinder(fullPathMake(Selection.activeObject.name));
        }
#if UNITY_4
    public static BuildTarget iostype = BuildTarget.iPhone;
#else
        public static BuildTarget iostype = BuildTarget.iOS;
#endif

        [MenuItem("Assets/AssetBundle/iPhone/Build(dependency)")]
        static void ExportResourceiPhoned()
        {
            buildTager = iostype;
            ExportResource();
        }
        [MenuItem("Assets/AssetBundle/iPhone/Build(only selection)")]
        static void ExportResourceiPhones()
        {
            buildTager = iostype;
            ExportResourceNoTrack();
        }
        [MenuItem("Assets/AssetBundle/iPhone/Check")]
        static void CheckResourceiPhone()
        {
            buildTager = iostype;
            CheckResource();
        }
        [MenuItem("Assets/AssetBundle/iPhone/Show")]
        static void ShowResourceiPhone()
        {
            buildTager = iostype;
            EditorUtility.RevealInFinder(fullPathMake(Selection.activeObject.name));
        }
        [MenuItem("Assets/AssetBundle/Android/Build(dependency)")]
        static void ExportResourceAndroidd()
        {
            buildTager = BuildTarget.Android;
            ExportResource();
        }
        [MenuItem("Assets/AssetBundle/Android/Build(only selection)")]
        static void ExportResourceAndroids()
        {
            buildTager = BuildTarget.Android;
            ExportResourceNoTrack();
        }
        [MenuItem("Assets/AssetBundle/Android/Check")]
        static void CheckResourceAndroid()
        {
            buildTager = BuildTarget.Android;
            CheckResource();
        }
        [MenuItem("Assets/AssetBundle/Android/Show")]
        static void ShowResourceAndroid()
        {
            buildTager = BuildTarget.Android;
            EditorUtility.RevealInFinder(fullPathMake(Selection.activeObject.name));
        }
        [MenuItem("Assets/AssetBundle/StandaloneWindows/Build(dependency)")]
        static void ExportResourceStandaloneWindowsd()
        {
            buildTager = BuildTarget.StandaloneWindows;
            ExportResource();
        }
        [MenuItem("Assets/AssetBundle/StandaloneWindows/Build(only selection)")]
        static void ExportResourceStandaloneWindowss()
        {
            buildTager = BuildTarget.StandaloneWindows;
            ExportResourceNoTrack();
        }
        [MenuItem("Assets/AssetBundle/StandaloneWindows/Check")]
        static void CheckResourceStandaloneWindows()
        {
            buildTager = BuildTarget.StandaloneWindows;
            CheckResource();
        }
        [MenuItem("Assets/AssetBundle/StandaloneWindows/Show")]
        static void ShowResourceStandaloneWindows()
        {
            buildTager = BuildTarget.StandaloneWindows;
            EditorUtility.RevealInFinder(fullPathMake(Selection.activeObject.name));
        }
        [MenuItem("Assets/AssetBundle/StandaloneLinux/Build(dependency)")]
        static void ExportResourceStandaloneLinuxd()
        {
            buildTager = BuildTarget.StandaloneLinux64;
            ExportResource();
        }
        [MenuItem("Assets/AssetBundle/StandaloneLinux/Build(only selection)")]
        static void ExportResourceStandaloneLinuxs()
        {
            buildTager = BuildTarget.StandaloneLinux64;
            ExportResourceNoTrack();
        }
        [MenuItem("Assets/AssetBundle/StandaloneLinux/Check")]
        static void CheckResourceStandaloneLinux()
        {
            buildTager = BuildTarget.StandaloneLinux64;
            CheckResource();
        }
        [MenuItem("Assets/AssetBundle/StandaloneLinux/Show")]
        static void ShowResourceStandaloneLinux()
        {
            buildTager = BuildTarget.StandaloneLinux64;
            EditorUtility.RevealInFinder(fullPathMake(Selection.activeObject.name));
        }

        static void ExportResource()
        {
            string path = fullPathMake(Selection.activeObject.name);
            //UnityEngine.Debug.Log(path);
            if (path.Length != 0)
            {
                Object[] selection = Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets);
#if UNITY_4
    BuildPipeline.BuildAssetBundle(Selection.activeObject, selection, path, 
    BuildAssetBundleOptions.CollectDependencies | BuildAssetBundleOptions.CompleteAssets,buildTager);
#else
                BuildPipeline.BuildAssetBundles(dirPathMake(), BuildAssetBundleOptions.None, buildTager);
#endif
                Selection.objects = selection;
            }
        }
        static void ExportResourceNoTrack()
        {
            string path = fullPathMake(Selection.activeObject.name);
            System.IO.Directory.CreateDirectory(dirPathMake());
            //UnityEngine.Debug.Log(path);
            if (path.Length != 0)
            {
#if UNITY_4
			BuildPipeline.BuildAssetBundle(Selection.activeObject, Selection.objects, path,(BuildAssetBundleOptions)0, buildTager);
#else
                BuildPipeline.BuildAssetBundles(dirPathMake(), BuildAssetBundleOptions.None, buildTager);
#endif

            }
        }
        static UnityWebRequest download;
        static void printBundle()
        {
            AssetBundle assetBundle = DownloadHandlerAssetBundle.GetContent(download);
            download.Dispose();
            download = null;
            //Debug.Log("mainAsset----"+assetBundle.mainAsset+","+assetBundle.mainAsset.GetType());
#if UNITY_4
        Object[] objList = assetBundle.LoadAll ();
#else
            Object[] objList = assetBundle.LoadAllAssets();
#endif

            string pstr = "Finish Check bundleLoad... Ok ";
            int maxLength = 0;
            foreach (Object obj in objList)
            {
                if (obj.name.Length > maxLength) maxLength = obj.name.Length;
            }
            foreach (Object obj in objList)
            {
                pstr += "\n" + obj.name + ",";
                for (int i = obj.name.Length; i < maxLength; i += 10)
                    pstr += "\t";
                pstr += obj.GetType();
            }
            //UnityEngine.Debug.Log(pstr);
            assetBundle.Unload(true);
        }
        static void Unload()
        {
            try
            {
                if (download != null && download.isDone)
                {
                    AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(download);
                    if (bundle != null)
                    {
                        bundle.Unload(true);
                    }
                }
            }
            catch (System.Exception)
            {
               // UnityEngine.Debug.Log(ex.Message + "_______________" + ex.StackTrace);
            }
        }
        static void bundleLoad()
        {
            try
            {
                if (download == null || download.isDone == false)
                    return;

                if (download.result != UnityWebRequest.Result.Success)
                {
                    EditorApplication.update -= bundleLoad;
                    UnityEngine.Debug.LogError("End Check bundleLoad... error => " + download.error);
                    return;
                }
                else
                {
                    printBundle();
                    EditorApplication.update -= bundleLoad;
                }
            }
            catch (System.Exception ex)
            {
                EditorApplication.update -= bundleLoad;
                UnityEngine.Debug.LogError("End Check bundleLoad... error =>" + ex.Message);
            }
        }
        [MenuItem("Assets/AssetBundle/Show Current Assets")]
        static void CheckResourceCurrentSelectedObject()
        {
            Unload();
            download = UnityWebRequestAssetBundle.GetAssetBundle("file://" + Application.dataPath + "/../" + AssetDatabase.GetAssetPath(Selection.activeObject));
            download.SendWebRequest();
            //UnityEngine.Debug.Log("Please Waiting...   On Loading " + download.url);
            EditorApplication.update += bundleLoad;
        }
        static void CheckResource()
        {
            Unload();
            download = UnityWebRequestAssetBundle.GetAssetBundle("file://" + fullPathMake(Selection.activeObject.name));
            download.SendWebRequest();
           // UnityEngine.Debug.Log("Please Waiting...   On Loading " + download.url);
            EditorApplication.update += bundleLoad;
        }
    }


}