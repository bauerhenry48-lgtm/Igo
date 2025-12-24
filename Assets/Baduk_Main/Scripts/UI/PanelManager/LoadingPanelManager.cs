using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace IgoGame
{
    public class LoadingPanelManager : MonoBehaviour
    {

        public GameObject UIManager;
      
        public void ShowLoadingWindow(WND_LIST nPrevWndID, WND_LIST nNextWndId , bool isBackReq = false)
        {
            gameObject.SetActive(true);
            StartCoroutine(ShowLoadingAnimation(nPrevWndID, nNextWndId, isBackReq));
        }
        IEnumerator ShowLoadingAnimation(WND_LIST nPrevWndID, WND_LIST nNextWndId, bool isBackReq = false)
        {
            yield return new WaitForSeconds(0.3f);
            UIManager.GetComponent<CGSShogiWndMgr>().ShowNextWindow(nPrevWndID, nNextWndId, isBackReq);
            gameObject.SetActive(false);
        }
    }
}