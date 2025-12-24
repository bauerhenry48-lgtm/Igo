using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace OYC
{
    public class AseetBundleMng : MonoBehaviour
    {
        public static UnityEngine.Events.UnityAction event_ResourceLoaded;
        private string ResourcesPath
        {
            get
            {
#if UNITY_EDITOR
                //return "http://localhost:8080/AssetsBundle/WebPlayer/";
                return "file://" + Application.dataPath + "/../AssetsBundle/WebPlayer/";
#elif UNITY_WEBPLAYER
			return "http:{0}//" + Application.dataPath + "/../AssetsBundle/WebPlayer/";
#elif UNITY_IPHONE
			return "http:{0}//" + Application.dataPath + "/../AssetsBundle/iPhone/";
#elif UNITY_ANDROID
			return "http:{0}//" + Application.dataPath + "/../AssetsBundle/Android/";
#elif UNITY_STANDALONE_OSX
			return "http:{0}//" + Application.dataPath + "/../AssetsBundle/StandaloneWindows/";
#else
			return "file://" + Application.dataPath + "/../AssetsBundle/WebPlayer/";
#endif
            }
        }
        static private bool isLoaded = false;
        static public AssetBundleLoader gui;
        //	public UnityEngine.Events.UnityEvent OnResourceLoaded;
        // Use this for initialization
        IEnumerator Start()
        {
            Dictionary<string, string> assets = new Dictionary<string, string>();
            assets.Add("Poker_Login", "Canvas_Login");
            assets.Add("Poker_Lobby", "Canvas_Lobby");
            assets.Add("Poker_Game", "GameMainCamera");
            if (isLoaded)
            {
                yield return null;
#if UNITY_4
            string currentScenename = Application.loadedLevelName;
#else
                string currentScenename = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
#endif
                foreach (string scenename in assets.Keys)
                {
                    if (scenename == currentScenename)
                    {
#if UNITY_4
                    GameObject.Instantiate(gui.assetBundle.Load(assets[scenename], typeof(GameObject)));
#else
                        GameObject.Instantiate(gui.assetBundle.LoadAsset(assets[scenename], typeof(GameObject)));
#endif
                    }
                }
            }
            else
            {
                gui = new AssetBundleLoader();
                yield return StartCoroutine(gui.LoadBundle(ResourcesPath + "GUI.u3d"));
                //yield return StartCoroutine (gui.LoadBundle (ResourcesPath + "gui.u3d"));
                isLoaded = true;
#if UNITY_4
            Application.LoadLevel("Poker_Login");
#else
                UnityEngine.SceneManagement.SceneManager.LoadScene(1);
#endif
            }
            if (event_ResourceLoaded != null)
                event_ResourceLoaded();
            //		OnResourceLoaded.Invoke ();
            //		GameObject[] goList = GameObject.FindObjectsOfType<GameObject> ();
            //		foreach (GameObject child in goList) {
            //			child.SendMessage("OnResourceLoaded", SendMessageOptions.DontRequireReceiver);
            //		}
        }
        void Awake()
        {
#if UNITY_4
        if (Application.isWebPlayer || Application.isEditor) {
			if (!Security.PrefetchSocketPolicy("127.0.0.1", 9933, 100)) {
				Debug.LogError("Security Exception. Policy file load failed!");
			}
		}
#endif
        }
    }
}