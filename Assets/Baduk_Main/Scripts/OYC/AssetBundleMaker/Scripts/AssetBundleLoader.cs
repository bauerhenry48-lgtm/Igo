using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
namespace OYC
{
    public class AssetBundleLoader
    {
        public AssetBundle assetBundle = null;
        public IEnumerator LoadBundle(string url)
        {
            Unload();
            UnityWebRequest download = UnityWebRequestAssetBundle.GetAssetBundle(url);
            yield return download.SendWebRequest();
            if (download.result != UnityWebRequest.Result.Success)
            {
                UnityEngine.Debug.LogError(url + "====>" + download.error);
                download.Dispose();
                yield break;
            }

            assetBundle = DownloadHandlerAssetBundle.GetContent(download);
            download.Dispose();
            download = null;
        }
        public T GetAsset<T>(string assetName) where T : Object
        {
            if (assetBundle == null)
                return null;
            if (string.IsNullOrEmpty(assetName))
            {
                // mainAsset is obsolete, load the first asset with the same name as the bundle
                string[] assetNames = assetBundle.GetAllAssetNames();
                if (assetNames.Length > 0)
                    return (T)assetBundle.LoadAsset(assetNames[0], typeof(T));
                return null;
            }
            else
#if UNITY_4
        return (T)assetBundle.Load(assetName, typeof(T));
#else
                return (T)assetBundle.LoadAsset(assetName, typeof(T));
#endif
        }
        public void Unload()
        {
            if (assetBundle == null)
                return;
            assetBundle.Unload(false);
            assetBundle = null;
        }
    }
}