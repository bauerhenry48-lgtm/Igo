using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassroomExitManager : MonoBehaviour, IgoGame.MessageControlEvent
{
    public GameObject mainCamera;
    public GameObject mainCanvas;
    public GameObject guideObj;//csc add
    bool isAvailableQuit = false;
    
    void Awake()
    {
        Application.wantsToQuit += OnWantsToQuit;
    }
    
    void OnDestroy()
    {
        Application.wantsToQuit -= OnWantsToQuit;
    }
    
    bool OnWantsToQuit()
    {
        if (isAvailableQuit == false)
        {
            mainCamera.SetActive(false);
            mainCanvas.SetActive(false);
            IgoGame.MessageControl.OnShowWindow("終了しますか？", IgoGame.MESSAGE_TYPE.MSG_TYPE_YN, 1001, this);
            return false; // Prevent quit
        }
        return true; // Allow quit
    }
    public void OnClick_MessageControl(int callbackID, int btnIndex)
    {
        //OnCommand(OPPTION_KEY_BTN_LIST.IDC_BTN_KEY_START);
        switch (callbackID)
        {
            case 1001:
                switch (btnIndex)
                {
                    case 0://yes
                        mainCamera.SetActive(true);
                        mainCanvas.SetActive(true);
                        isAvailableQuit = true;
                        StartCoroutine("FormatAutoSaving");
                        

                        break;
                    case 1://no
                        mainCamera.SetActive(true);
                        mainCanvas.SetActive(true);
                        //SetFocus();
                        //isEnableKey = true;
                        break;
                    case 2:
                        break;
                }
                break;

        }
    }
    public IEnumerator FormatAutoSaving()
    {
        //save
        csGlobal.ListSaveGameData();
        csGlobal.SetStatus(csGlobal.Being_Save);
        csGuide guide = guideObj.GetComponent<csGuide>();
        guide.SetTimer_Save();
        bool oldVisible = guide.IsVisible();
        guide.MakeVisible(true);
        do
        {
            yield return new WaitForSeconds(0.5f);
        }
        while (csSaveData.instance.getIsAutoSaving());

        guide.PressSelectButton();
        yield return new WaitForSeconds(0.5f);

        guide.MakeVisible(oldVisible);
        csGlobal.SetStatus(csGlobal.B1_TitleScene);

        gameObject.SetActive(false);
        Application.Quit();
    }
}
