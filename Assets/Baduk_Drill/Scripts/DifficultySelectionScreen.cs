using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Button state for visual feedback
    /// </summary>
    public enum ButtonState
    {
        Normal,     // _n.png
        Selected,   // _f.png (focused/hover)
        Confirmed   // _s.png (pressed)
    }

    /// <summary>
    /// Manages the difficulty selection screen
    /// Shows 6 difficulty levels in a 2x3 grid
    /// </summary>
    public class DifficultySelectionScreen : KeyEventHandler
    {
        [Header("Difficulty Buttons (NGUI UIButton)")]
        public UIButton[] difficultyButtons; // 6 NGUI buttons for each difficulty

        [Header("Other Buttons")]
        public UIButton settingsButton;     // Settings button
        public UIButton backButton;         // Back to main menu button

        [Header("Settings Component")]
        public Settings settingsComponent;  // Reusable settings component

        [Header("Settings Button Images")]
        public string settingsNormalSprite = "Btn_a1_setting_n";
        public string settingsSelectedSprite = "Btn_a1_setting_f";
        public string settingsConfirmedSprite = "Btn_a1_setting_s";

        [Header("UI Elements (NGUI UILabel)")]
        public UILabel titleText;
        public UILabel instructionText;

        [Header("Button Image Resources")]
        public string[] buttonNormalImages = new string[6] {
            "Btn_a1_lv1_n", "Btn_a1_lv2_n", "Btn_a1_lv3_n",
            "Btn_a1_lv4_n", "Btn_a1_lv5_n", "Btn_a1_lv6_n"
        };
        public string[] buttonSelectedImages = new string[6] {
            "Btn_a1_lv1_f", "Btn_a1_lv2_f", "Btn_a1_lv3_f",
            "Btn_a1_lv4_f", "Btn_a1_lv5_f", "Btn_a1_lv6_f"
        };
        public string[] buttonConfirmedImages = new string[6] {
            "Btn_a1_lv1_s", "Btn_a1_lv2_s", "Btn_a1_lv3_s",
            "Btn_a1_lv4_s", "Btn_a1_lv5_s", "Btn_a1_lv6_s"
        };

        private int selectedIndex = 0;
        private ButtonState[] buttonStates = new ButtonState[7]; // 6 difficulty + 1 settings
        private bool isConfirming = false;
        private const string SAVE_KEY_LAST_DIFFICULTY = "Drill_LastDifficulty";

        // Track last bottom-row column to return from settings
        private int lastBottomColumn = 0; // 0,1,2 corresponding to indices 3,4,5

        void OnEnable()
        {
            Debug.Log("DifficultySelectionScreen: OnEnable called");
            LoadLastDifficulty();
            SetupButtons();
            UpdateSelection();
            UpdateButtonImages();

            // Subscribe to settings events
            if (settingsComponent != null)
            {
                settingsComponent.OnSettingsClosed += OnSettingsClosed;
            }
        }

        void OnDisable()
        {
            // Unsubscribe from settings events
            if (settingsComponent != null)
            {
                settingsComponent.OnSettingsClosed -= OnSettingsClosed;
            }
        }

        void OnSettingsClosed()
        {
            // Refresh selection visuals when settings window closes
            UpdateSelection();
            UpdateButtonImages();
        }

        void Start()
        {
            Debug.Log("DifficultySelectionScreen: Start() called");
            
            // Check UICamera setup and button layers
            UICamera[] uiCameras = FindObjectsByType<UICamera>(FindObjectsSortMode.None);
            Debug.Log($"DifficultySelectionScreen: Found {uiCameras.Length} UICamera(s) in scene");
            
            if (uiCameras.Length == 0)
            {
                Debug.LogError("DifficultySelectionScreen: NO UICAMERA FOUND! Mouse events will NOT work. Please add UICamera component to a Camera in your scene.");
            }
            else
            {
                foreach (UICamera uiCam in uiCameras)
                {
                    Camera cam = uiCam.cachedCamera;
                    // if (cam != null)
                    // {
                    //     Debug.Log($"DifficultySelectionScreen: UICamera on '{cam.gameObject.name}' - useMouse: {uiCam.useMouse}, eventType: {uiCam.eventType}, cullingMask: {cam.cullingMask}, eventReceiverMask: {uiCam.eventReceiverMask}");
                    // }
                }
            }
            
            // Check button layers
            if (difficultyButtons != null && difficultyButtons.Length > 0 && difficultyButtons[0] != null)
            {
                int buttonLayer = difficultyButtons[0].gameObject.layer;
                string layerName = LayerMask.LayerToName(buttonLayer);
                // Debug.Log($"DifficultySelectionScreen: Buttons are on layer {buttonLayer} ('{layerName}')");
                
                // Check if any UICamera can see this layer
                bool layerVisible = false;
                foreach (UICamera uiCam in uiCameras)
                {
                    Camera cam = uiCam.cachedCamera;
                    if (cam != null)
                    {
                        int layerMask = 1 << buttonLayer;
                        bool inCullingMask = (cam.cullingMask & layerMask) != 0;
                        bool inEventMask = (uiCam.eventReceiverMask.value & layerMask) != 0;
                        
                        if (inCullingMask && inEventMask)
                        {
                            layerVisible = true;
                            Debug.Log($"DifficultySelectionScreen: ✓ UICamera '{cam.gameObject.name}' can see and receive events from layer {buttonLayer}");
                        }
                        else
                        {
                            Debug.LogWarning($"DifficultySelectionScreen: ✗ UICamera '{cam.gameObject.name}' CANNOT properly handle layer {buttonLayer} (cullingMask: {inCullingMask}, eventReceiverMask: {inEventMask})");
                        }
                    }
                }
                
                if (!layerVisible && uiCameras.Length > 0)
                {
                    Debug.LogError($"DifficultySelectionScreen: CRITICAL: No UICamera can see layer {buttonLayer} ('{layerName}'). Mouse clicks will NOT work! " +
                        $"Please ensure at least one UICamera's Camera cullingMask AND UICamera eventReceiverMask include layer {buttonLayer}.");
                }
            }
            
            // Initialize controller input
            CheckKeyEvent();
        }

        void Update()
        {
            // Test: Log every 60 frames to verify code is running
            if (Time.frameCount % 60 == 0)
            {
                // Debug.Log($"DifficultySelectionScreen: Update() running (frame {Time.frameCount})");
            }
            
            CheckKeyEvent();
        }

        void LoadLastDifficulty()
        {
            // Load last selected difficulty from save data
            // Default to Beginner (0) if first time
            if (PlayerPrefs.HasKey(SAVE_KEY_LAST_DIFFICULTY))
            {
                selectedIndex = PlayerPrefs.GetInt(SAVE_KEY_LAST_DIFFICULTY, 0);
                // Clamp to valid range
                if (selectedIndex < 0 || selectedIndex >= 6)
                    selectedIndex = 0;
            }
            else
            {
                // First time: select Beginner
                selectedIndex = 0;
            }
        }

        void SaveLastDifficulty()
        {
            // Save selected difficulty
            PlayerPrefs.SetInt(SAVE_KEY_LAST_DIFFICULTY, selectedIndex);
            PlayerPrefs.Save();
        }


        void SetupButtons()
        {
            // Debug.Log("DifficultySelectionScreen: SetupButtons called");
            
            if (difficultyButtons == null || difficultyButtons.Length < 6)
            {
                Debug.LogError("DifficultySelectionScreen: Need 6 difficulty buttons!");
                return;
            }
            
            // Debug.Log($"DifficultySelectionScreen: Setting up {difficultyButtons.Length} difficulty buttons");

            // Initialize button states (6 difficulty + 1 settings)
            for (int i = 0; i < 7; i++)
            {
                buttonStates[i] = ButtonState.Normal;
            }

            for (int i = 0; i < difficultyButtons.Length && i < 6; i++)
            {
                DrillDifficulty difficulty = (DrillDifficulty)i;
                int index = i; // Capture for closure

                // Ensure button has a collider for mouse clicks
                EnsureButtonHasCollider(difficultyButtons[i]);

                // Set button text
                UILabel buttonText = difficultyButtons[i].GetComponentInChildren<UILabel>();
                if (buttonText != null)
                {
                    buttonText.text = $"{DrillManager.GetDifficultyName(difficulty)}\n問題レベル\n{DrillManager.GetDifficultyRange(difficulty)}";
                }

                // Add click and hover handlers using BOTH UIEventListener and UIButton's onClick
                // UIEventListener for hover and direct clicks
                UIEventListener listener = UIEventListener.Get(difficultyButtons[i].gameObject);
                if (listener == null)
                {
                    Debug.LogError($"DifficultySelectionScreen: Failed to get UIEventListener for button {i}!");
                    continue;
                }
                
                listener.onClick = (go) => {
                    // Debug.Log($"DifficultySelectionScreen: ✓✓✓ MOUSE CLICKED (UIEventListener) on difficulty button {index} ({go.name})!");
                    OnDifficultyButtonClicked(index);
                };
                // listener.onHover = (go, isOver) => {
                //     if (isOver)
                //     {
                //         Debug.Log($"DifficultySelectionScreen: Mouse hovered over difficulty button {index} ({go.name})");
                //     }
                //     OnDifficultyButtonHover(index, isOver);
                // };
                
                // Also use UIButton's built-in onClick as backup
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log($"DifficultySelectionScreen: ✓✓✓ MOUSE CLICKED (UIButton.onClick EventDelegate) on difficulty button {index}!");
                    OnDifficultyButtonClicked(index);
                });
                difficultyButtons[i].onClick.Add(onClickDelegate);
                
                // Add a simple test component to verify OnClick messages are received
                ButtonClickTest testComponent = difficultyButtons[i].gameObject.GetComponent<ButtonClickTest>();
                if (testComponent == null)
                {
                    testComponent = difficultyButtons[i].gameObject.AddComponent<ButtonClickTest>();
                }
                testComponent.buttonIndex = index;
                testComponent.buttonName = $"DifficultyButton_{index}";
                
                Debug.Log($"DifficultySelectionScreen: Added ButtonClickTest to button {i} ({difficultyButtons[i].name}) - Component enabled: {testComponent.enabled}, GameObject active: {testComponent.gameObject.activeInHierarchy}");
                
                // Verify button state
                bool buttonActive = difficultyButtons[i].gameObject.activeInHierarchy;
                bool buttonEnabled = difficultyButtons[i].enabled;
                bool buttonIsEnabled = difficultyButtons[i].isEnabled;
                
                Debug.Log($"DifficultySelectionScreen: Button {i} ({difficultyButtons[i].name}) - Active: {buttonActive}, Enabled: {buttonEnabled}, isEnabled: {buttonIsEnabled}");
                
                // Verify collider exists and is enabled
                Collider checkCol = difficultyButtons[i].GetComponent<Collider>();
                Collider2D checkCol2D = difficultyButtons[i].GetComponent<Collider2D>();
                
                if (checkCol != null)
                {
                    BoxCollider boxCol = checkCol as BoxCollider;
                    Debug.Log($"DifficultySelectionScreen: Button {i} ({difficultyButtons[i].name}) - Collider: {checkCol.GetType().Name}, Enabled: {checkCol.enabled}, IsTrigger: {checkCol.isTrigger}, Size: {(boxCol != null ? boxCol.size.ToString() : "N/A")}, Center: {(boxCol != null ? boxCol.center.ToString() : "N/A")}");
                }
                else if (checkCol2D != null)
                {
                    BoxCollider2D boxCol = checkCol2D as BoxCollider2D;
                    Debug.Log($"DifficultySelectionScreen: Button {i} ({difficultyButtons[i].name}) - Collider2D: {checkCol2D.GetType().Name}, Enabled: {checkCol2D.enabled}, IsTrigger: {checkCol2D.isTrigger}, Size: {(boxCol != null ? boxCol.size.ToString() : "N/A")}");
                }
                else
                {
                    Debug.LogError($"DifficultySelectionScreen: Button {i} ({difficultyButtons[i].name}) - NO COLLIDER FOUND! Mouse clicks will NOT work!");
                }
                
                if (!buttonActive)
                {
                    Debug.LogWarning($"DifficultySelectionScreen: Button {i} GameObject is NOT ACTIVE! Mouse clicks will NOT work!");
                }
                if (!buttonIsEnabled)
                {
                    Debug.LogWarning($"DifficultySelectionScreen: Button {i} isEnabled is FALSE! Mouse clicks will NOT work!");
                }
            }

            // Setup settings button
            if (settingsButton != null)
            {
                EnsureButtonHasCollider(settingsButton);
                UIEventListener settingsListener = UIEventListener.Get(settingsButton.gameObject);
                if (settingsListener != null)
                {
                    settingsListener.onClick = (go) => {
                        Debug.Log($"DifficultySelectionScreen: ✓✓✓ MOUSE CLICKED (UIEventListener) on settings button ({go.name})!");
                        OnSettingsButtonClicked();
                    };
                    // settingsListener.onHover = (go, isOver) => {
                    //     if (isOver) Debug.Log($"DifficultySelectionScreen: Mouse hovered over settings button");
                    //     OnSettingsButtonHover(isOver);
                    // };
                }
                // Also use UIButton's onClick
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log($"DifficultySelectionScreen: ✓✓✓ MOUSE CLICKED (UIButton.onClick EventDelegate) on settings button!");
                    OnSettingsButtonClicked();
                });
                settingsButton.onClick.Add(onClickDelegate);
                
                // Add test component
                ButtonClickTest testComponent = settingsButton.gameObject.GetComponent<ButtonClickTest>();
                if (testComponent == null)
                {
                    testComponent = settingsButton.gameObject.AddComponent<ButtonClickTest>();
                    testComponent.buttonIndex = 6;
                    testComponent.buttonName = "SettingsButton";
                }
            }

            // Setup back button
            if (backButton != null)
            {
                EnsureButtonHasCollider(backButton);
                UIEventListener backListener = UIEventListener.Get(backButton.gameObject);
                if (backListener != null)
                {
                    backListener.onClick = (go) => {
                        Debug.Log($"DifficultySelectionScreen: ✓✓✓ MOUSE CLICKED (UIEventListener) on back button ({go.name})!");
                        OnBackButton();
                    };
                }
                // Also use UIButton's onClick
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log($"DifficultySelectionScreen: ✓✓✓ MOUSE CLICKED (UIButton.onClick EventDelegate) on back button!");
                    OnBackButton();
                });
                backButton.onClick.Add(onClickDelegate);
                
                // Add test component
                ButtonClickTest testComponent = backButton.gameObject.GetComponent<ButtonClickTest>();
                if (testComponent == null)
                {
                    testComponent = backButton.gameObject.AddComponent<ButtonClickTest>();
                    testComponent.buttonIndex = -1;
                    testComponent.buttonName = "BackButton";
                }
                // Back button doesn't need hover selection since it's not in the navigation grid
            }
            
            Debug.Log("DifficultySelectionScreen: SetupButtons completed");
        }

        // Helper method to ensure button has a collider for mouse clicks
        void EnsureButtonHasCollider(UIButton button)
        {
            if (button == null)
            {
                Debug.LogError("DifficultySelectionScreen: EnsureButtonHasCollider called with null button!");
                return;
            }
            
            // Check what type of collider UICamera expects for this button's layer
            UICamera uiCam = UICamera.FindCameraForLayer(button.gameObject.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
                Debug.Log($"DifficultySelectionScreen: Button {button.name} on layer {button.gameObject.layer}, UICamera eventType: {uiCam.eventType}, needs 2D collider: {needs2DCollider}");
            }
            
            // Check if button already has a collider
            Collider col = button.GetComponent<Collider>();
            Collider2D col2D = button.GetComponent<Collider2D>();
            
            // CRITICAL FIX: If we need 2D collider but have 3D (or vice versa), remove the wrong one
            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                Debug.LogWarning($"DifficultySelectionScreen: ⚠️ MISMATCH! Button {button.name} has 3D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_2D! Removing 3D collider...");
                DestroyImmediate(col);
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                Debug.LogWarning($"DifficultySelectionScreen: ⚠️ MISMATCH! Button {button.name} has 2D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_3D! Removing 2D collider...");
                DestroyImmediate(col2D);
                col2D = null;
                needsReplacement = true;
            }
            
            if (col == null && col2D == null || needsReplacement)
            {
                Debug.Log($"DifficultySelectionScreen: Button {button.name} has no collider, using NGUITools.AddWidgetCollider...");
                
                // Use NGUI's proper method to add collider (handles layer, size, trigger, etc.)
                // This will add the correct type based on UICamera.eventType
                NGUITools.AddWidgetCollider(button.gameObject);
                
                // Update the collider to match widget size
                NGUITools.UpdateWidgetCollider(button.gameObject);
                
                Debug.Log($"DifficultySelectionScreen: ✓ Added collider to button {button.name} using NGUITools");
            }
            else
            {
                Debug.Log($"DifficultySelectionScreen: Button {button.name} already has collider: {(col != null ? col.GetType().Name : col2D.GetType().Name)}");
                
                // Update existing collider size to match widget
                NGUITools.UpdateWidgetCollider(button.gameObject);
            }
            
            // Ensure collider is enabled
            col = button.GetComponent<Collider>();
            col2D = button.GetComponent<Collider2D>();
            if (col != null)
            {
                if (!col.enabled)
                {
                    Debug.LogWarning($"DifficultySelectionScreen: Collider on {button.name} was disabled, enabling it...");
                    col.enabled = true;
                }
                Debug.Log($"DifficultySelectionScreen: Collider on {button.name} is enabled: {col.enabled}");
            }
            else if (col2D != null)
            {
                if (!col2D.enabled)
                {
                    Debug.LogWarning($"DifficultySelectionScreen: Collider2D on {button.name} was disabled, enabling it...");
                    col2D.enabled = true;
                }
                Debug.Log($"DifficultySelectionScreen: Collider2D on {button.name} is enabled: {col2D.enabled}");
            }
            else
            {
                Debug.LogError($"DifficultySelectionScreen: Failed to get collider on {button.name} after adding!");
            }
        }

        void UpdateSelection()
        {
            if (settingsComponent != null && settingsComponent.IsOpen()) return;

            // Update button states based on selection
            for (int i = 0; i < difficultyButtons.Length && i < 6; i++)
            {
                if (difficultyButtons[i] != null)
                {
                    if (i == selectedIndex && !isConfirming)
                    {
                        buttonStates[i] = ButtonState.Selected;
                    }
                    else if (i == selectedIndex && isConfirming)
                    {
                        buttonStates[i] = ButtonState.Confirmed;
                    }
                    else
                    {
                        buttonStates[i] = ButtonState.Normal;
                    }
                }
            }

            // Update settings button state (index 6)
            if (selectedIndex == 6)
            {
                if (settingsButton != null)
                {
                    if (!isConfirming)
                    {
                        buttonStates[6] = ButtonState.Selected;
                    }
                    else
                    {
                        buttonStates[6] = ButtonState.Confirmed;
                    }
                }
                else
                {
                    Debug.LogWarning("DifficultySelectionScreen: Settings button is null but selectedIndex is 6!");
                }
            }
            else
            {
                // Not on settings button, set to Normal
                buttonStates[6] = ButtonState.Normal;
            }

            UpdateButtonImages();
            
            // Debug: Log settings button state when selected
            if (selectedIndex == 6)
            {
                Debug.Log($"Settings button state: {buttonStates[6]}, selectedIndex: {selectedIndex}, isConfirming: {isConfirming}, settingsButton null: {settingsButton == null}");
            }
        }

        void UpdateButtonImages()
        {
            if (settingsComponent != null && settingsComponent.IsOpen()) return;

            // Update button sprites based on state
            for (int i = 0; i < difficultyButtons.Length && i < 6; i++)
            {
                if (difficultyButtons[i] == null) continue;

                UITexture texture = difficultyButtons[i].GetComponent<UITexture>();
                if (texture == null) continue;

                string imageName = "";
                switch (buttonStates[i])
                {
                    case ButtonState.Normal:
                        imageName = buttonNormalImages[i];
                        break;
                    case ButtonState.Selected:
                        imageName = buttonSelectedImages[i];
                        break;
                    case ButtonState.Confirmed:
                        imageName = buttonConfirmedImages[i];
                        break;
                }

                // Load texture from Resources
                if (!string.IsNullOrEmpty(imageName))
                {
                    Texture2D tex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/A-1/{imageName}");
                    if (tex != null)
                    {
                        texture.mainTexture = tex;
                    }
                }
            }

            // Update settings button sprite based on state
            if (settingsButton != null)
            {
                string settingsImageName = "";
                switch (buttonStates[6])
                {
                    case ButtonState.Normal:
                        settingsImageName = settingsNormalSprite;
                        break;
                    case ButtonState.Selected:
                        settingsImageName = settingsSelectedSprite;
                        break;
                    case ButtonState.Confirmed:
                        settingsImageName = settingsConfirmedSprite;
                        break;
                }

                // Use the same SetButtonSprite method used for other buttons
                if (!string.IsNullOrEmpty(settingsImageName))
                {
                    if (selectedIndex == 6)
                    {
                        Debug.Log($"UpdateButtonImages: Setting settings button to {settingsImageName}, state: {buttonStates[6]}");
                    }
                    SetButtonSprite(settingsButton, settingsImageName);
                }
                else if (selectedIndex == 6)
                {
                    Debug.LogWarning($"UpdateButtonImages: settingsImageName is empty for state {buttonStates[6]}");
                }
            }
            else if (selectedIndex == 6)
            {
                Debug.LogWarning("UpdateButtonImages: Settings button is null!");
            }
        }

        // void OnDifficultyButtonHover(int index, bool isOver)
        // {
        //     if (isConfirming || settingsComponent != null && settingsComponent.IsOpen()) return;
            
        //     if (isOver)
        //     {
        //         // Mouse hovered over button - select it
        //         selectedIndex = index;
        //         UpdateSelection();
                
        //         if (SoundManager.ME != null)
        //         {
        //             SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
        //         }
        //     }
        // }

        // void OnSettingsButtonHover(bool isOver)
        // {
        //     if (isConfirming || settingsComponent != null && settingsComponent.IsOpen()) return;
            
        //     if (isOver)
        //     {
        //         // Mouse hovered over settings button - select it
        //         selectedIndex = 6;
        //         UpdateSelection();
                
        //         if (SoundManager.ME != null)
        //         {
        //             SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
        //         }
        //     }
        // }

        void OnDifficultyButtonClicked(int index)
        {
            if (isConfirming) return;

            selectedIndex = index;
            isConfirming = true;
            UpdateSelection();

            // Play sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            // Save selected difficulty
            SaveLastDifficulty();

            // Wait a frame to show confirmed state, then navigate
            StartCoroutine(ConfirmAndNavigate(index));
        }

        IEnumerator ConfirmAndNavigate(int index)
        {
            yield return new WaitForSeconds(0.1f); // Show confirmed state briefly

            DrillDifficulty difficulty = (DrillDifficulty)index;
            
            // Navigate to problem type selection
            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.SelectDifficulty(difficulty);
            }

            isConfirming = false;
        }

        void OnSettingsButtonClicked()
        {
            if (isConfirming) return;

            // Set confirmed state briefly
            isConfirming = true;
            if (selectedIndex == 6)
            {
                buttonStates[6] = ButtonState.Confirmed;
                UpdateButtonImages();
            }

            // Play sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            // Show settings window after brief delay
            StartCoroutine(ShowSettingsWindowDelayed());
        }

        IEnumerator ShowSettingsWindowDelayed()
        {
            yield return new WaitForSeconds(0.1f); // Show confirmed state briefly
            
            if (settingsComponent != null)
            {
                settingsComponent.OpenSettings();
            }
            else
            {
                Debug.LogError("DifficultySelectionScreen: Settings component is not assigned!");
            }
            
            isConfirming = false;
        }

        public void OnBackButton()
        {
            // Return to main menu
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }
            
            // Change back button image and wait before loading scene
            StartCoroutine(ChangeBackButtonImageAndLoad());
        }

        IEnumerator ChangeBackButtonImageAndLoad()
        {
            // Find and change the back button image
            GameObject backButtonObj = GameObject.Find("backbutton-01");
            if (backButtonObj != null)
            {
                UITexture texture = backButtonObj.GetComponent<UITexture>();
                if (texture == null)
                {
                    texture = backButtonObj.GetComponentInChildren<UITexture>();
                }
                
                if (texture != null)
                {
                    Texture2D tex = Resources.Load<Texture2D>("IgodrillAssets/css/img/A-1/Btn_a1_DX2_s");
                    if (tex != null)
                    {
                        texture.mainTexture = tex;
                    }
                }
            }
            
            // // Wait 0.1 seconds
            // yield return new WaitForSeconds(0.1f);
            
            // Load MainScene and switch to Title Panel (skip splash screen)
            yield return StartCoroutine(LoadMainSceneAndShowTitle());
        }

        IEnumerator LoadMainSceneAndShowTitle()
        {
            // Load MainScene asynchronously
            AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainScene");
            
            // Wait until scene is fully loaded
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
            
            // Wait a few frames for scene to fully initialize
            yield return null;
            yield return null;
            yield return null;
            
            // Find CGSShogiWndMgr in the loaded scene and switch to Title Panel
            // Use the same pattern as MenuPanelManager when going back to Title
            IgoGame.CGSShogiWndMgr windowManager = GameObject.FindFirstObjectByType<IgoGame.CGSShogiWndMgr>();
            if (windowManager != null)
            {
                // Switch directly to Title Panel (skip splash screen)
                // Use WND_NONE as previous window since we're coming from a different scene
                windowManager.SwitchWindow(IgoGame.WND_LIST.WND_NONE, IgoGame.WND_LIST.WND_TITLE, false);
            }
            else
            {
                Debug.LogWarning("DifficultySelectionScreen: Could not find CGSShogiWndMgr in MainScene!");
            }
        }

        // Controller navigation
        public override void OnKeyPress(KEYS key, int nController)
        {
            if (isConfirming) return;

            // Check if settings window is open
            if (settingsComponent != null && settingsComponent.IsOpen())
            {
                settingsComponent.HandleInput(key);
                return;
            }

            switch (key)
            {
                case KEYS.UP:
                    MoveSelection(KEYS.UP);
                    break;
                case KEYS.DOWN:
                    MoveSelection(KEYS.DOWN);
                    break;
                case KEYS.LEFT:
                    MoveSelection(KEYS.LEFT);
                    break;
                case KEYS.RIGHT:
                    MoveSelection(KEYS.RIGHT);
                    break;
                case KEYS.A:
                    // Confirm selection
                    if (selectedIndex >= 0 && selectedIndex < 6)
                    {
                        OnDifficultyButtonClicked(selectedIndex);
                    }
                    else if (selectedIndex == 6)
                    {
                        OnSettingsButtonClicked();
                    }
                    break;
                case KEYS.B:
                    // Return to main menu
                    OnBackButton();
                    break;
            }
        }

        void MoveSelection(KEYS direction)
        {
            // Explicit navigation map matching the provided arrow diagram
            // Index map:
            // 0: Beginner (top-left)
            // 1: Intermediate (top-mid)
            // 2: Advanced (top-right)
            // 3: Ranked I (bottom-left)
            // 4: Ranked II (bottom-mid)
            // 5: High (bottom-right)
            // 6: Settings (below left)

            int next = selectedIndex;

            switch (selectedIndex)
            {
                case 0: // Beginner
                    if (direction == KEYS.RIGHT) next = 1;
                    else if (direction == KEYS.LEFT) next = 2;
                    else if (direction == KEYS.DOWN) next = 3;
                    else if (direction == KEYS.UP) next = 6;
                    break;
                case 1: // Intermediate
                    if (direction == KEYS.RIGHT) next = 2;
                    else if (direction == KEYS.LEFT) next = 0;
                    else if (direction == KEYS.DOWN) next = 4;
                    else if (direction == KEYS.UP) next = 4;
                    break;
                case 2: // Advanced
                    if (direction == KEYS.RIGHT) next = 0;
                    else if (direction == KEYS.LEFT) next = 1;
                    else if (direction == KEYS.DOWN) next = 5;
                    else if (direction == KEYS.UP) next = 5;
                    break;
                case 3: // Ranked I
                    if (direction == KEYS.RIGHT) next = 4;
                    else if (direction == KEYS.LEFT) next = 5;
                    else if (direction == KEYS.UP) next = 0;
                    else if (direction == KEYS.DOWN) next = 6; // to settings
                    break;
                case 4: // Ranked II
                    if (direction == KEYS.RIGHT) next = 5;
                    else if (direction == KEYS.LEFT) next = 3;
                    else if (direction == KEYS.UP) next = 1;
                    else if (direction == KEYS.DOWN) next = 1;
                    break;
                case 5: // High
                    if (direction == KEYS.RIGHT) next = 3;
                    else if (direction == KEYS.LEFT) next = 4;
                    else if (direction == KEYS.UP) next = 2;
                    else if (direction == KEYS.DOWN) next = 2;
                    break;
                case 6: // Settings
                    if (direction == KEYS.UP) next = 3;
                    else if (direction == KEYS.DOWN) next = 0;
                    else if (direction == KEYS.LEFT || direction == KEYS.RIGHT) next = 6; // stay
                    else if (direction == KEYS.DOWN) next = 0; // wrap back to top-left
                    break;
            }

            if (next != selectedIndex)
            {
                selectedIndex = next;
                // track bottom column when on bottom row
                if (selectedIndex >= 3 && selectedIndex <= 5)
                    lastBottomColumn = selectedIndex - 3;
                UpdateSelection();
                if (SoundManager.ME != null)
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
        }

        public override void OnKeyHold(KEYS key, int nController)
        {
            // Not needed for this screen
        }

        // Helper method for updating button sprites (used for difficulty buttons)
        void SetButtonSprite(UIButton button, string spriteName)
        {
            if (button == null || string.IsNullOrEmpty(spriteName)) return;
            
            // Try to find UITexture on button or its children
            UITexture tex = button.GetComponent<UITexture>();
            if (tex == null)
            {
                tex = button.GetComponentInChildren<UITexture>();
            }
            
            if (tex == null)
            {
                Debug.LogWarning($"SetButtonSprite: Button {button.name} has no UITexture component!");
                return;
            }
            
            Texture2D t = Resources.Load<Texture2D>($"IgodrillAssets/css/img/A-1/{spriteName}");
            if (t != null)
            {
                tex.mainTexture = t;
            }
            else
            {
                Debug.LogWarning($"SetButtonSprite: Could not load texture: IgodrillAssets/css/img/A-1/{spriteName}");
            }
        }
    }
}
