using UnityEngine;
using UnityEngine.EventSystems;
using IgoGame;

/// <summary>
/// This script initializes and manages input for the COMN (classroom) scene.
/// Attach this to a GameObject in the COMN scene (e.g., Main Camera or Canvas).
/// </summary>
public class InputManagerUpdater : MonoBehaviour
{
    private bool isInitialized = false;

    void Awake()
    {
        Debug.Log("InputManagerUpdater: Awake() called");
    }

    void Start()
    {
        Debug.Log("InputManagerUpdater: Start() called");
        if (!isInitialized)
        {
            InitializeInputSystem();
            EnsureSingleEventSystem();
            FixUICameraSettings(); // Configure UICamera for mouse/keyboard input
            isInitialized = true;
            Debug.Log("InputManagerUpdater: Initialization complete");
        }
    }

    void InitializeInputSystem()
    {
        Debug.Log("InputManagerUpdater: Initializing input system for COMN scene");
        
        // Create the InputManager instance (this also creates SwitchButtonClickManager)
        InputManager.Instance.Create();
        
        // Verify SwitchButtonClickManager was created
        SwitchButtonClickManager manager = FindFirstObjectByType<SwitchButtonClickManager>();
        if (manager != null)
        {
            Debug.Log($"InputManagerUpdater: SwitchButtonClickManager found on '{manager.gameObject.name}', enabled: {manager.enabled}, activeInHierarchy: {manager.gameObject.activeInHierarchy}");
        }
        else
        {
            Debug.LogError("InputManagerUpdater: SwitchButtonClickManager NOT FOUND! Input will not work!");
        }
        
        // Verify Globals.applet_Mode is set (critical for input to work)
        if (Globals.applet_Mode == Applet_MODE.One_Mode || Globals.applet_Mode == Applet_MODE.Two_Mode)
        {
            Debug.Log($"InputManagerUpdater: Globals.applet_Mode = {Globals.applet_Mode} (OK)");
        }
        else
        {
            Debug.LogWarning($"InputManagerUpdater: Globals.applet_Mode = {Globals.applet_Mode} (may need initialization)");
        }
        
        Debug.Log("InputManagerUpdater: Input system initialized successfully");
    }

    void EnsureSingleEventSystem()
    {
        // Find all EventSystem instances in the scene
        EventSystem[] eventSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
        
        if (eventSystems.Length > 1)
        {
            Debug.LogWarning($"InputManagerUpdater: Found {eventSystems.Length} EventSystems, keeping only one");
            
            // Keep the first one, disable the rest to avoid conflicts
            // We disable instead of destroying to avoid issues with dependent components
            for (int i = 1; i < eventSystems.Length; i++)
            {
                Debug.Log($"InputManagerUpdater: Disabling extra EventSystem on GameObject '{eventSystems[i].gameObject.name}'");
                eventSystems[i].enabled = false;
                
                // Also disable any StandaloneInputModule components on the same GameObject
                var inputModules = eventSystems[i].GetComponents<UnityEngine.EventSystems.StandaloneInputModule>();
                foreach (var module in inputModules)
                {
                    module.enabled = false;
                }
            }
        }
        else if (eventSystems.Length == 0)
        {
            Debug.LogWarning("InputManagerUpdater: No EventSystem found in scene! Creating one...");
            // Create a new EventSystem if none exists
            GameObject eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        else
        {
            Debug.Log($"InputManagerUpdater: Single EventSystem confirmed on '{eventSystems[0].gameObject.name}'");
            
            // Remove deprecated TouchInputModule if present
            // Touch input is already handled by StandaloneInputModule in modern Unity,
            // so remove TouchInputModule if it exists without directly referencing the obsolete type.
            var touchInputModule = eventSystems[0].GetComponent("TouchInputModule");
            if (touchInputModule != null)
            {
                Debug.LogWarning("InputManagerUpdater: Removing deprecated TouchInputModule");
                if (Application.isPlaying)
                {
                    Destroy(touchInputModule);
                }
                else
                {
                    DestroyImmediate(touchInputModule);
                }
            }
            
            // Ensure it has a StandaloneInputModule
            var standaloneModule = eventSystems[0].GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            if (standaloneModule == null)
            {
                Debug.Log("InputManagerUpdater: Adding StandaloneInputModule to EventSystem");
                standaloneModule = eventSystems[0].gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
            else
            {
                Debug.Log("InputManagerUpdater: StandaloneInputModule already present");
            }
            
            // Ensure the module is enabled
            if (standaloneModule != null)
            {
                standaloneModule.enabled = true;
            }
        }
    }

    void Update()
    {
        // CRITICAL: InputManager needs to poll input every frame
        // The Create() method in InputManager clears flags and reads input once,
        // but we need to call it every frame to continuously poll for new input
        // IMPORTANT: This must run early in the frame, before other scripts check input
        // The synchronous PollInput() call in InputManager.Create() ensures we capture
        // Input.GetKeyDown() which is only true for one frame
        if (isInitialized)
        {
            // Ensure SwitchButtonClickManager exists and is ready
            SwitchButtonClickManager manager = FindFirstObjectByType<SwitchButtonClickManager>();
            if (manager == null || !manager.enabled || !manager.gameObject.activeInHierarchy)
            {
                if (Time.frameCount % 60 == 0)
                {
                    Debug.LogWarning("InputManagerUpdater: SwitchButtonClickManager not ready! Re-initializing...");
                }
                InitializeInputSystem();
                return;
            }
            
            InputManager.Instance.Create();
            
            // Debug input every 60 frames (once per second at 60fps)
            if (Time.frameCount % 60 == 0)
            {
                // Test if keyboard input is being detected
                bool hasInput = InputManager.Instance.IsTrigger(BTN.A) || 
                               InputManager.Instance.IsTrigger(BTN.B) ||
                               InputManager.Instance.IsTrigger(BTN.UP) ||
                               InputManager.Instance.IsTrigger(BTN.DOWN) ||
                               InputManager.Instance.IsTrigger(BTN.LEFT) ||
                               InputManager.Instance.IsTrigger(BTN.RIGHT);
                
                // Also check raw Unity input for debugging
                bool rawInput = Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.S) || 
                               Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow);
                
                // Check what SwitchButtonClickManager sees
                bool switchManagerSeesA = SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.A) == SwitchButtonClickManager.KeyStats.Down;
                bool switchManagerSeesUp = SwitchButtonClickManager.GetKey(SwitchButtonClickManager.InputKeyType.Up) == SwitchButtonClickManager.KeyStats.Down;
                
                if (hasInput)
                {
                    Debug.Log("InputManagerUpdater: Input detected! Keyboard input is working.");
                }
                else if (rawInput)
                {
                    Debug.LogWarning($"InputManagerUpdater: Raw Unity Input detected but InputManager not receiving it! SwitchButtonClickManager sees A: {switchManagerSeesA}, Up: {switchManagerSeesUp}");
                }
                else if (switchManagerSeesA || switchManagerSeesUp)
                {
                    Debug.LogWarning($"InputManagerUpdater: SwitchButtonClickManager detected input but InputManager didn't! This suggests InputManager.Create() timing issue.");
                }
            }
        }
        else if (Time.frameCount == 1)
        {
            Debug.LogWarning("InputManagerUpdater: Update() called but not initialized! Check if Start() was called.");
        }
    }

    void OnEnable()
    {
        // Ensure UICamera is properly configured for mouse input
        FixUICameraSettings();
    }

    /// <summary>
    /// Fix UICamera settings to ensure mouse and keyboard events work correctly
    /// </summary>
    void FixUICameraSettings()
    {
        // Find all UICamera instances and ensure they're configured for mouse/keyboard input
        UICamera[] uiCameras = FindObjectsByType<UICamera>(FindObjectsSortMode.None);
        
        if (uiCameras.Length == 0)
        {
            Debug.LogWarning("InputManagerUpdater: No UICamera found in scene! Mouse/keyboard input may not work.");
            return;
        }
        
        foreach (UICamera uiCam in uiCameras)
        {
            if (uiCam != null)
            {
                // Ensure the GameObject and component are enabled
                uiCam.gameObject.SetActive(true);
                uiCam.enabled = true;
                
                // Enable mouse and keyboard input
                uiCam.useMouse = true;
                uiCam.useKeyboard = true;
                uiCam.useController = true;
                
                // Ensure the camera component exists and is enabled
                Camera cam = uiCam.GetComponent<Camera>();
                if (cam != null)
                {
                    cam.enabled = true;
                }
                
                // Verify settings were applied
                Debug.Log($"InputManagerUpdater: Configured UICamera '{uiCam.gameObject.name}' - useMouse: {uiCam.useMouse}, useKeyboard: {uiCam.useKeyboard}, useController: {uiCam.useController}, enabled: {uiCam.enabled}, GameObject.activeSelf: {uiCam.gameObject.activeSelf}");
            }
        }
        
        Debug.Log($"InputManagerUpdater: Found and configured {uiCameras.Length} UICamera(s)");
    }
}
