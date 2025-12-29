using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DojoSettingButtons : MonoBehaviour
{
    DojoSettingWnd dojoSettingWnd;
    // Use this for initialization
    void Start()
    {
        dojoSettingWnd = transform.GetComponent<DojoSettingWnd>();
    }

    public void PressedButtons(GameObject obj)
    {
        if (!dojoSettingWnd.IsEnableKey())
            return;

        switch (obj.name)
        {
            case "btnB":
                obj.GetComponent<AnimationSolver>().ClickCmdButton();
                dojoSettingWnd.OnCommand("btnB");
                break;
            case "btnStart":
                obj.GetComponent<AnimationSolver>().ClickCmdButton();
                dojoSettingWnd.OnCommand("btnStart");
                break;
            case "btnFormat":
                obj.GetComponent<AnimationSolver>().ClickCmdButton();
                dojoSettingWnd.OnCommand("btnFormat");
                break;
            case "btnSelect":
                obj.GetComponent<AnimationSolver>().ClickCmdButton();
                dojoSettingWnd.OnCommand("btnSelect");
                break;
        }
    }
}
