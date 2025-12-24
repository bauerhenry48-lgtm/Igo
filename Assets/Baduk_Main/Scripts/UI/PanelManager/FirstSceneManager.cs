using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public class FirstSceneManager : MonoBehaviour
    {

        public GameObject SMObj;
        // Use this for initialization
        IEnumerator Start()
        {
            yield return new WaitForSeconds(0.1f);
            SMObj.GetComponent<ScreenManager>().initialGames();
            yield return new WaitForSeconds(3.0f);
            AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("LogoScene");
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}