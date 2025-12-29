using UnityEngine;
using IgoGame;

/// <summary>
/// Adapter class to bridge ShogiWndMgr references in Club scripts to CGSShogiWndMgr
/// </summary>
public class ShogiWndMgr
{
    public static ShogiWndMgr Instance { get; private set; }
    
    private CGSShogiWndMgr windowManager;
    
    public ShogiWndMgr()
    {
        if (Instance == null)
        {
            Instance = this;
            windowManager = GameObject.FindObjectOfType<CGSShogiWndMgr>();
            if (windowManager == null)
            {
                Debug.LogError("ShogiWndMgrAdapter: CGSShogiWndMgr not found in scene!");
            }
        }
    }
    
    public void SwitchWindow(int nTaskID, int nWnd)
    {
        if (windowManager == null)
        {
            windowManager = GameObject.FindObjectOfType<CGSShogiWndMgr>();
            if (windowManager == null)
            {
                Debug.LogError("ShogiWndMgrAdapter: CGSShogiWndMgr not found! Cannot switch window.");
                return;
            }
        }
        
        WND_LIST nextWnd = (WND_LIST)nWnd;
        WND_LIST prevWnd = WND_LIST.WND_NONE; // Default, you may need to track previous window
        
        windowManager.SwitchWindow(prevWnd, nextWnd, false);
    }
}

/// <summary>
/// Enum to map old APP_WND_ID values to new WND_LIST values
/// </summary>
public enum APP_WND_ID
{
    APP_WND_MAINMENU = (int)WND_LIST.WND_TITLE,
    APP_WND_GAME = (int)WND_LIST.WND_GAME,
    APP_WND_CLUB = (int)WND_LIST.WND_CLUB
}

