using System.Collections;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Modular settings window component that can be reused in any screen
    /// Handles BGM and Sound Effects toggles
    /// </summary>
    public class Settings : MonoBehaviour
    {
        [Header("Settings Window")]
        public GameObject settingsWindow;   // Panel for settings
        public UITexture settingsWindowBg;  // Background texture (Win_m2.png)

        [Header("Settings Buttons")]
        public UIButton bgmButton;          // BGM row button (Btn_m2_bgm_*)
        public UIButton seButton;           // SE row button (Btn_m2_se_*)
        public UIButton bgmOnButton;
        public UIButton bgmOffButton;
        public UIButton seOnButton;
        public UIButton seOffButton;
        public UIButton confirmButton;      // Btn2_m2_decision_*
        public UIButton cancelButton;       // Btn2_m2_cancel_*

        [Header("Settings Sprites")]
        public string settingsWindowSprite = "Win_m2";
        public string bgmNormalSprite = "Btn_m2_bgm_n";
        public string bgmSelectedSprite = "Btn_m2_bgm_f";
        public string seNormalSprite = "Btn_m2_se_n";
        public string seSelectedSprite = "Btn_m2_se_f";
        public string onNormalSprite = "Btn3_m2_on_n";
        public string onSelectedSprite = "Btn3_m2_on_f";
        public string offNormalSprite = "Btn3_m2_off_n";
        public string offSelectedSprite = "Btn3_m2_off_f";
        public string confirmNormalSprite = "Btn2_m2_decision_n";
        public string confirmPressedSprite = "Btn2_m2_decision_s";
        public string cancelNormalSprite = "Btn2_m2_cancel_n";
        public string cancelPressedSprite = "Btn2_m2_cancel_s";

        // Settings state
        private bool settingsOpen = false;
        private bool pendingBgmOn = true;
        private bool pendingSeOn = true;
        private int settingsFocus = 0; // 0 = BGM row, 1 = SE row
        private int settingsHoveredRow = -1; // -1 = none, 0 = BGM row, 1 = SE row (for mouse hover)

        // Save keys
        private const string SAVE_KEY_BGM = "Drill_Setting_BGM";
        private const string SAVE_KEY_SE = "Drill_Setting_SE";

        // Events
        public System.Action OnSettingsOpened;
        public System.Action OnSettingsClosed;
        public System.Action<bool> OnSettingsConfirmed; // bool = applyChanges

        void Start()
        {
            LoadSettings();
            ApplyAudioSettings(); // Apply saved settings on scene load
            if (settingsWindow != null)
            {
                settingsWindow.SetActive(false);
            }
        }

        /// <summary>
        /// Open the settings window
        /// </summary>
        public void OpenSettings()
        {
            if (settingsOpen) return;

            settingsOpen = true;
            settingsFocus = 0; // focus BGM row first
            settingsHoveredRow = -1; // Reset hover state

            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            if (settingsWindow != null)
            {
                // Ensure the settings window can be activated even if its parent screen is inactive
                // Activate the window and all necessary parents
                Transform current = settingsWindow.transform;
                while (current != null)
                {
                    if (!current.gameObject.activeSelf)
                    {
                        current.gameObject.SetActive(true);
                    }
                    current = current.parent;
                }
                
                // Ensure the window itself is active
                settingsWindow.SetActive(true);
            }

            // Load window background
            if (settingsWindowBg != null && !string.IsNullOrEmpty(settingsWindowSprite))
            {
                Texture2D tex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/M-2/{settingsWindowSprite}");
                if (tex != null)
                {
                    settingsWindowBg.mainTexture = tex;
                }
            }

            // Setup mouse click handlers for all buttons
            SetupButtons();

            ApplySettingsVisuals();

            if (OnSettingsOpened != null)
            {
                OnSettingsOpened();
            }
        }

        /// <summary>
        /// Close the settings window with a delay to show button confirmation
        /// </summary>
        /// <param name="applyChanges">If true, saves and applies settings. If false, discards changes.</param>
        IEnumerator CloseSettingsDelayed(bool applyChanges)
        {
            // Wait 0.1 seconds to show the confirmed button texture
            yield return new WaitForSeconds(0.1f);
            
            // Close the settings window
            CloseSettings(applyChanges);
        }
        
        /// <summary>
        /// Close the settings window
        /// </summary>
        /// <param name="applyChanges">If true, saves and applies settings. If false, discards changes.</param>
        public void CloseSettings(bool applyChanges)
        {
            if (!settingsOpen) return;

            if (applyChanges)
            {
                SaveSettings();
                ApplyAudioSettings();
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                }
            }
            else
            {
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                }
                // Reload saved settings to discard pending changes
                LoadSettings();
            }

            settingsOpen = false;
            if (settingsWindow != null)
            {
                settingsWindow.SetActive(false);
            }

            if (OnSettingsClosed != null)
            {
                OnSettingsClosed();
            }

            if (OnSettingsConfirmed != null)
            {
                OnSettingsConfirmed(applyChanges);
            }
        }

        /// <summary>
        /// Check if settings window is currently open
        /// </summary>
        public bool IsOpen()
        {
            return settingsOpen;
        }

        /// <summary>
        /// Handle input when settings window is open
        /// </summary>
        public void HandleInput(KEYS key)
        {
            if (!settingsOpen) return;

            switch (key)
            {
                case KEYS.UP:
                    settingsFocus = Mathf.Max(0, settingsFocus - 1);
                    settingsHoveredRow = -1; // Clear mouse hover when using keyboard
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                    break;

                case KEYS.DOWN:
                    settingsFocus = Mathf.Min(1, settingsFocus + 1);
                    settingsHoveredRow = -1; // Clear mouse hover when using keyboard
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                    break;

                case KEYS.LEFT:
                case KEYS.RIGHT:
                    // Toggle current row
                    if (settingsFocus == 0)
                    {
                        pendingBgmOn = !pendingBgmOn;
                    }
                    else
                    {
                        pendingSeOn = !pendingSeOn;
                    }
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                    break;

                case KEYS.A:
                    // Confirm and close
                    if (confirmButton != null)
                    {
                        SetButtonSprite(confirmButton, confirmPressedSprite);
                    }
                    StartCoroutine(CloseSettingsDelayed(true));
                    break;

                case KEYS.B:
                    // Cancel
                    if (cancelButton != null)
                    {
                        SetButtonSprite(cancelButton, cancelPressedSprite);
                    }
                    StartCoroutine(CloseSettingsDelayed(false));
                    break;
            }
        }

        void LoadSettings()
        {
            pendingBgmOn = PlayerPrefs.GetInt(SAVE_KEY_BGM, 1) == 1;
            pendingSeOn = PlayerPrefs.GetInt(SAVE_KEY_SE, 1) == 1;
            ApplySettingsVisuals();
        }

        void SaveSettings()
        {
            PlayerPrefs.SetInt(SAVE_KEY_BGM, pendingBgmOn ? 1 : 0);
            PlayerPrefs.SetInt(SAVE_KEY_SE, pendingSeOn ? 1 : 0);
            PlayerPrefs.Save();
        }

        void ApplyAudioSettings()
        {
            if (SoundManager.ME != null)
            {
                // Apply BGM setting
                SoundManager.ME.SetEnableBGM(pendingBgmOn);
                if (pendingBgmOn)
                {
                    // Play BGM if enabled (use BGM_SET for drill/selection screens)
                    SoundManager.ME.PlayBGM(SND_EFFECT.BGM_SET);
                }
                else
                {
                    SoundManager.ME.StopBGM();
                }
            }
            
            // Apply Sound Effect setting via global option (0 = ON, 1 = OFF)
            if (Globals.g_OptionInfo != null)
            {
                Globals.g_OptionInfo.GetOptionSetInfo().st_option.nSoundEffect = pendingSeOn ? 0 : 1;
            }
        }

        void ApplySettingsVisuals()
        {
            // Load window background
            if (settingsWindowBg != null && !string.IsNullOrEmpty(settingsWindowSprite))
            {
                Texture2D tex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/M-2/{settingsWindowSprite}");
                if (tex != null)
                {
                    settingsWindowBg.mainTexture = tex;
                }
            }

            // Row labels - BGM button
            if (bgmButton != null)
            {
                SetButtonSprite(bgmButton, settingsFocus == 0 ? bgmSelectedSprite : bgmNormalSprite);
            }

            // Row labels - SE button
            if (seButton != null)
            {
                SetButtonSprite(seButton, settingsFocus == 1 ? seSelectedSprite : seNormalSprite);
            }

            // BGM on/off buttons
            if (bgmOnButton != null)
            {
                SetButtonSprite(bgmOnButton, pendingBgmOn ? onSelectedSprite : onNormalSprite);
            }
            if (bgmOffButton != null)
            {
                SetButtonSprite(bgmOffButton, pendingBgmOn ? offNormalSprite : offSelectedSprite);
            }

            // SE on/off buttons
            if (seOnButton != null)
            {
                SetButtonSprite(seOnButton, pendingSeOn ? onSelectedSprite : onNormalSprite);
            }
            if (seOffButton != null)
            {
                SetButtonSprite(seOffButton, pendingSeOn ? offNormalSprite : offSelectedSprite);
            }

            // Confirm/Cancel buttons reset to normal (pressed only on click)
            if (confirmButton != null)
            {
                SetButtonSprite(confirmButton, confirmNormalSprite);
            }
            if (cancelButton != null)
            {
                SetButtonSprite(cancelButton, cancelNormalSprite);
            }
        }

        /// <summary>
        /// Handle mouse hover on settings row buttons
        /// </summary>
        void OnSettingsRowHover(int rowIndex, bool isOver)
        {
            if (!settingsOpen) return;
            
            if (isOver)
            {
                settingsHoveredRow = rowIndex;
            }
            else
            {
                // When mouse leaves, revert to keyboard selection state
                settingsHoveredRow = -1;
            }
            
            // Update button visuals (hover takes priority over keyboard selection)
            ApplySettingsVisuals();
        }
        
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
                Debug.LogWarning($"Settings.SetButtonSprite: Button {button.name} has no UITexture component!");
                return;
            }

            // Settings sprites are in M-2 folder, not A-1
            Texture2D t = Resources.Load<Texture2D>($"IgodrillAssets/css/img/M-2/{spriteName}");
            if (t != null)
            {
                tex.mainTexture = t;
            }
            else
            {
                Debug.LogWarning($"Settings.SetButtonSprite: Could not load texture: IgodrillAssets/css/img/M-2/{spriteName}");
            }
        }

        /// <summary>
        /// Setup mouse click handlers for all settings buttons
        /// </summary>
        void SetupButtons()
        {

            // Setup BGM row button
            if (bgmButton != null)
            {
                EnsureButtonHasCollider(bgmButton);
                UIEventListener listener = UIEventListener.Get(bgmButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("Settings: Mouse clicked on BGM button");
                        settingsFocus = 0;
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                        ApplySettingsVisuals();
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    settingsFocus = 0;
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                });
                bgmButton.onClick.Add(onClickDelegate);
            }

            // Setup SE row button
            if (seButton != null)
            {
                EnsureButtonHasCollider(seButton);
                UIEventListener listener = UIEventListener.Get(seButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        settingsFocus = 1;
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                        ApplySettingsVisuals();
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    settingsFocus = 1;
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                });
                seButton.onClick.Add(onClickDelegate);
            }

            // Setup BGM ON button
            if (bgmOnButton != null)
            {
                EnsureButtonHasCollider(bgmOnButton);
                UIEventListener listener = UIEventListener.Get(bgmOnButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        settingsFocus = 0; // Select BGM row
                        pendingBgmOn = true;
                        settingsHoveredRow = -1; // Clear hover when clicking
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                        ApplySettingsVisuals();
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    settingsFocus = 0; // Select BGM row
                    pendingBgmOn = true;
                    settingsHoveredRow = -1; // Clear hover when clicking
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                });
                bgmOnButton.onClick.Add(onClickDelegate);
            }

            // Setup BGM OFF button
            if (bgmOffButton != null)
            {
                EnsureButtonHasCollider(bgmOffButton);
                UIEventListener listener = UIEventListener.Get(bgmOffButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        settingsFocus = 0; // Select BGM row
                        pendingBgmOn = false;
                        settingsHoveredRow = -1; // Clear hover when clicking
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                        ApplySettingsVisuals();
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    settingsFocus = 0; // Select BGM row
                    pendingBgmOn = false;
                    settingsHoveredRow = -1; // Clear hover when clicking
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                });
                bgmOffButton.onClick.Add(onClickDelegate);
            }

            // Setup SE ON button
            if (seOnButton != null)
            {
                EnsureButtonHasCollider(seOnButton);
                UIEventListener listener = UIEventListener.Get(seOnButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        settingsFocus = 1; // Select SE row
                        pendingSeOn = true;
                        settingsHoveredRow = -1; // Clear hover when clicking
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                        ApplySettingsVisuals();
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    settingsFocus = 1; // Select SE row
                    pendingSeOn = true;
                    settingsHoveredRow = -1; // Clear hover when clicking
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                });
                seOnButton.onClick.Add(onClickDelegate);
            }

            // Setup SE OFF button
            if (seOffButton != null)
            {
                EnsureButtonHasCollider(seOffButton);
                UIEventListener listener = UIEventListener.Get(seOffButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        settingsFocus = 1; // Select SE row
                        pendingSeOn = false;
                        settingsHoveredRow = -1; // Clear hover when clicking
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                        ApplySettingsVisuals();
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    settingsFocus = 1; // Select SE row
                    pendingSeOn = false;
                    settingsHoveredRow = -1; // Clear hover when clicking
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    ApplySettingsVisuals();
                });
                seOffButton.onClick.Add(onClickDelegate);
            }

            // Setup Confirm button
            if (confirmButton != null)
            {
                EnsureButtonHasCollider(confirmButton);
                UIEventListener listener = UIEventListener.Get(confirmButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        SetButtonSprite(confirmButton, confirmPressedSprite);
                        StartCoroutine(CloseSettingsDelayed(true));
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    SetButtonSprite(confirmButton, confirmPressedSprite);
                    StartCoroutine(CloseSettingsDelayed(true));
                });
                confirmButton.onClick.Add(onClickDelegate);
            }

            // Setup Cancel button
            if (cancelButton != null)
            {
                EnsureButtonHasCollider(cancelButton);
                UIEventListener listener = UIEventListener.Get(cancelButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("Settings: Mouse clicked on Cancel button");
                        SetButtonSprite(cancelButton, cancelPressedSprite);
                        StartCoroutine(CloseSettingsDelayed(false));
                    };
                }
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    SetButtonSprite(cancelButton, cancelPressedSprite);
                    StartCoroutine(CloseSettingsDelayed(false));
                });
                cancelButton.onClick.Add(onClickDelegate);
            }
        }

        /// <summary>
        /// Helper method to ensure button has the correct collider type for mouse clicks
        /// </summary>
        void EnsureButtonHasCollider(UIButton button)
        {
            if (button == null)
            {
                Debug.LogError("Settings: EnsureButtonHasCollider called with null button!");
                return;
            }

            // Check what type of collider UICamera expects for this button's layer
            UICamera uiCam = UICamera.FindCameraForLayer(button.gameObject.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
            }

            // Check if button already has a collider
            Collider col = button.GetComponent<Collider>();
            Collider2D col2D = button.GetComponent<Collider2D>();

            // If we need 2D collider but have 3D (or vice versa), remove the wrong one
            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                Debug.LogWarning($"Settings: ⚠️ MISMATCH! Button {button.name} has 3D collider but UICamera is set to UI_2D! Removing 3D collider...");
                DestroyImmediate(col);
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                Debug.LogWarning($"Settings: ⚠️ MISMATCH! Button {button.name} has 2D collider but UICamera is set to UI_3D! Removing 2D collider...");
                DestroyImmediate(col2D);
                col2D = null;
                needsReplacement = true;
            }

            if (col == null && col2D == null || needsReplacement)
            {
                // Use NGUI's proper method to add collider (handles layer, size, trigger, etc.)
                NGUITools.AddWidgetCollider(button.gameObject);
                NGUITools.UpdateWidgetCollider(button.gameObject);
            }
            else
            {
                // Update existing collider size to match widget
                NGUITools.UpdateWidgetCollider(button.gameObject);
            }

            // Ensure collider is enabled
            col = button.GetComponent<Collider>();
            col2D = button.GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = true;
            }
            else if (col2D != null)
            {
                col2D.enabled = true;
            }
        }
    }
}

