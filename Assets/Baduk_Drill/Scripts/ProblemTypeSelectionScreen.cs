using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Button state for visual feedback
    /// </summary>
    public enum ProblemTypeButtonState
    {
        Normal,     // _n.png
        Selected,   // _f.png (focused/hover)
        Confirmed   // _s.png (pressed)
    }

    /// <summary>
    /// Manages the problem type selection screen (B-1)
    /// Shows 5 problem types with progress counts
    /// </summary>
    public class ProblemTypeSelectionScreen : KeyEventHandler, IgoGame.MessageControlEvent
    {
        [Header("Header Images")]
        public UITexture mainHeaderTexture;      // Header_b1.png
        public UITexture difficultyHeaderTexture; // Header_b1_lv1~lv6.png

        [Header("Problem Type Buttons (NGUI UIButton)")]
        public UIButton[] typeButtons; // 5 NGUI buttons: Huseki, Tumego, Tesuji, Yose, Semeai

        [Header("Progress Labels (NGUI UILabel)")]
        public UILabel[] progressLabels; // 5 labels for each problem type's progress text (on buttons)

        [Header("Button Image Resources")]
        public string[] buttonNormalImages = new string[5] {
            "Btn_b1_huseki_n", "Btn_b1_tumego_n", "Btn_b1_tesuji_n",
            "Btn_b1_yose_n", "Btn_b1_semeai_n"
        };
        public string[] buttonSelectedImages = new string[5] {
            "Btn_b1_huseki_f", "Btn_b1_tumego_f", "Btn_b1_tesuji_f",
            "Btn_b1_yose_f", "Btn_b1_semeai_f"
        };
        public string[] buttonConfirmedImages = new string[5] {
            "Btn_b1_huseki_s", "Btn_b1_tumego_s", "Btn_b1_tesuji_s",
            "Btn_b1_yose_s", "Btn_b1_semeai_s"
        };

        [Header("Header Image Resources")]
        public string mainHeaderSprite = "Header_b1";
        public string[] difficultyHeaderSprites = new string[6] {
            "Header_b1_lv1", "Header_b1_lv2", "Header_b1_lv3",
            "Header_b1_lv4", "Header_b1_lv5", "Header_b1_lv6"
        };

        [Header("Font Settings")]
        public Font progressFont; // TT-MaruFoPro-Heavy.ttf
        public int progressFontSize = 62;

        // Total problems per type (same for all difficulties)
        private static readonly int[] TOTAL_PROBLEMS = new int[5] { 60, 180, 60, 30, 30 };

        private int selectedIndex = 0;
        private ProblemTypeButtonState[] buttonStates = new ProblemTypeButtonState[5];
        private bool isConfirming = false;
        private const string SAVE_KEY_LAST_TYPE = "Drill_LastType_"; // + difficulty
        
        [Header("Initialize Window")]
        public GameObject initializeWindow;       // InitializeWindows GameObject
        public UITexture initializeWindowBg;      // SettingBackground-01
        public UIButton cancelButton;             // Cancel-01 (いいえ / No)
        public UIButton acceptButton;             // Accept-01 (はい / Yes)
        public UILabel descriptionLabel;          // Description-initialize
        
        [Header("Initialize Button Sprites")]
        public string cancelNormalSprite = "Btn2_m3_no_n";
        public string cancelSelectedSprite = "Btn2_m3_no_f";
        public string cancelConfirmedSprite = "Btn2_m3_no_s";
        public string acceptNormalSprite = "Btn2_m3_yes_n";
        public string acceptSelectedSprite = "Btn2_m3_yes_f";
        public string acceptConfirmedSprite = "Btn2_m3_yes_s";
        
        // Initialize window state
        private bool isInitializeWindowOpen = false;
        private int initializeSelectedButton = 0; // 0 = No (Cancel), 1 = Yes (Accept)
        
        // Initialize confirmation messages per difficulty
        private static readonly string[] INITIALIZE_MESSAGES = new string[6]
        {
            "初級者編の進捗状況を初期化しますか？\n（復元はできません。ご注意ください。）",
            "中級者編の進捗状況を初期化しますか？\n（復元はできません。ご注意ください。）",
            "上級者編の進捗状況を初期化しますか？\n（復元はできません。ご注意ください。）",
            "有段者編Ⅰの進捗状況を初期化しますか？\n（復元はできません。ご注意ください。）",
            "有段者編Ⅱの進捗状況を初期化しますか？\n（復元はできません。ご注意ください。）",
            "高段者編の進捗状況を初期化しますか？\n（復元はできません。ご注意ください。）"
        };

        void OnEnable()
        {
            // Wait for DrillManager to be initialized
            StartCoroutine(InitializeWhenReady());
        }

        IEnumerator InitializeWhenReady()
        {
            // Wait until DrillManager is initialized
            while (DrillManager.Instance == null)
            {
                yield return null;
            }

            // Ensure we have the difficulty from DrillManager (saved from DifficultySelectionScreen)
            if (DrillManager.Instance != null)
            {
                Debug.Log($"ProblemTypeSelectionScreen: Enabled with difficulty: {DrillManager.Instance.selectedDifficulty}");
            }

            AutoFindInitializeWindow();
            LoadLastSelectedType();
            SetupButtons();
            UpdateHeader();
            UpdateSelection();
            UpdateButtonImages();
            UpdateProgressDisplay();
            
            // Hide initialize window initially
            if (initializeWindow != null)
            {
                initializeWindow.SetActive(false);
            }
        }
        
        void AutoFindInitializeWindow()
        {
            // Auto-find InitializeWindows
            if (initializeWindow == null)
            {
                Transform initWin = transform.Find("InitializeWindows");
                if (initWin != null)
                {
                    initializeWindow = initWin.gameObject;
                    Debug.Log("ProblemTypeSelectionScreen: Auto-found InitializeWindows");
                }
            }
            
            if (initializeWindow != null)
            {
                // Auto-find background
                if (initializeWindowBg == null)
                {
                    Transform bgTransform = initializeWindow.transform.Find("SettingBackground-01");
                    if (bgTransform != null)
                    {
                        initializeWindowBg = bgTransform.GetComponent<UITexture>();
                    }
                }
                
                // Auto-find Cancel button
                if (cancelButton == null)
                {
                    Transform cancelTransform = initializeWindow.transform.Find("Cancel-01");
                    if (cancelTransform != null)
                    {
                        cancelButton = cancelTransform.GetComponent<UIButton>();
                    }
                }
                
                // Auto-find Accept button
                if (acceptButton == null)
                {
                    Transform acceptTransform = initializeWindow.transform.Find("Accept-01");
                    if (acceptTransform != null)
                    {
                        acceptButton = acceptTransform.GetComponent<UIButton>();
                    }
                }
                
                // Auto-find Description label
                if (descriptionLabel == null)
                {
                    Transform descTransform = initializeWindow.transform.Find("Description-initialize");
                    if (descTransform != null)
                    {
                        descriptionLabel = descTransform.GetComponent<UILabel>();
                    }
                }
            }
        }

        void Start()
        {
            CheckKeyEvent();
        }

        void Update()
        {
            // Direct check for '+' key (handles keyboard '+' that might not map to KEYS.PLUS)
            if (!isConfirming && !isInitializeWindowOpen)
            {
                if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus))
                {
                    OnResetButton();
                    return;
                }
            }
            
            CheckKeyEvent();
        }

        void LoadLastSelectedType()
        {
            if (DrillManager.Instance == null) return;

            DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;
            string key = SAVE_KEY_LAST_TYPE + (int)difficulty;

            if (PlayerPrefs.HasKey(key))
            {
                selectedIndex = PlayerPrefs.GetInt(key, 0);
                if (selectedIndex < 0 || selectedIndex >= 5)
                    selectedIndex = 0;
            }
            else
            {
                // First time: select first type (Fuseki/Huseki)
                selectedIndex = 0;
            }
        }

        void SaveLastSelectedType()
        {
            if (DrillManager.Instance == null) return;

            DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;
            string key = SAVE_KEY_LAST_TYPE + (int)difficulty;
            PlayerPrefs.SetInt(key, selectedIndex);
            PlayerPrefs.Save();
        }

        void SetupButtons()
        {
            if (typeButtons == null || typeButtons.Length < 5)
            {
                Debug.LogError("ProblemTypeSelectionScreen: Need 5 type buttons!");
                return;
            }

            // Initialize button states
            for (int i = 0; i < 5; i++)
            {
                buttonStates[i] = ProblemTypeButtonState.Normal;
            }

            for (int i = 0; i < typeButtons.Length && i < 5; i++)
            {
                ProblemType type = (ProblemType)i;
                int index = i; // Capture for closure

                // Ensure button has a collider for mouse clicks
                EnsureButtonHasCollider(typeButtons[i]);

                // Add click and hover handlers (NGUI)
                UIEventListener listener = UIEventListener.Get(typeButtons[i].gameObject);
                listener.onClick = (go) => OnTypeButtonClicked(index);
                // listener.onHover = (go, isOver) => OnTypeButtonHover(index, isOver);
            }

            // Setup back button (backbutton-01)
            GameObject backButtonObj = GameObject.Find("backbutton-01");
            if (backButtonObj != null)
            {
                UIButton backButton = backButtonObj.GetComponent<UIButton>();
                if (backButton == null)
                {
                    backButton = backButtonObj.GetComponentInChildren<UIButton>();
                }
                
                if (backButton != null)
                {
                    EnsureButtonHasCollider(backButton);
                    UIEventListener backListener = UIEventListener.Get(backButton.gameObject);
                    if (backListener != null)
                    {
                        backListener.onClick = (go) => {
                            Debug.Log($"ProblemTypeSelectionScreen: Mouse clicked on back button ({go.name})!");
                            OnBackButton();
                        };
                    }
                    EventDelegate onClickDelegate = new EventDelegate(() => {
                        Debug.Log($"ProblemTypeSelectionScreen: Mouse clicked on back button (EventDelegate)!");
                        OnBackButton();
                    });
                    backButton.onClick.Add(onClickDelegate);
                }
                else
                {
                    // If no UIButton, try to add click handler directly to GameObject
                    EnsureGameObjectHasCollider(backButtonObj);
                    UIEventListener backListener = UIEventListener.Get(backButtonObj);
                    if (backListener != null)
                    {
                        backListener.onClick = (go) => {
                            Debug.Log($"ProblemTypeSelectionScreen: Mouse clicked on back button GameObject ({go.name})!");
                            OnBackButton();
                        };
                    }
                }
            }
            else
            {
                Debug.LogWarning("ProblemTypeSelectionScreen: Could not find backbutton-01 GameObject!");
            }

            // Setup initialize button (+ button) - this is handled by OnResetButton
            // Try multiple possible names for the initialize button
            GameObject initializeButtonObj = null;
            
            // Try "Initializebutton-01" first (as user specified)
            initializeButtonObj = GameObject.Find("Initializebutton-01");
            if (initializeButtonObj == null)
            {
                // Try as a child of this transform
                Transform initBtnTransform = transform.Find("Initializebutton-01");
                if (initBtnTransform != null)
                {
                    initializeButtonObj = initBtnTransform.gameObject;
                }
            }
            
            // Also try "Initialize-01" as backup
            if (initializeButtonObj == null)
            {
                initializeButtonObj = GameObject.Find("Initialize-01");
                if (initializeButtonObj == null)
                {
                    Transform initBtnTransform = transform.Find("Initialize-01");
                    if (initBtnTransform != null)
                    {
                        initializeButtonObj = initBtnTransform.gameObject;
                    }
                }
            }
            
            if (initializeButtonObj != null)
            {
                UIButton initButton = initializeButtonObj.GetComponent<UIButton>();
                if (initButton == null)
                {
                    initButton = initializeButtonObj.GetComponentInChildren<UIButton>();
                }
                
                if (initButton != null)
                {
                    EnsureButtonHasCollider(initButton);
                    UIEventListener initListener = UIEventListener.Get(initButton.gameObject);
                    if (initListener != null)
                    {
                        initListener.onClick = (go) => {
                            Debug.Log($"ProblemTypeSelectionScreen: Mouse clicked on Initialize button ({go.name})!");
                            OnResetButton();
                        };
                    }
                    EventDelegate onClickDelegate = new EventDelegate(() => {
                        Debug.Log($"ProblemTypeSelectionScreen: Mouse clicked on Initialize button (EventDelegate)!");
                        OnResetButton();
                    });
                    initButton.onClick.Add(onClickDelegate);
                }
                else
                {
                    // If no UIButton, try to add click handler directly to GameObject
                    EnsureGameObjectHasCollider(initializeButtonObj);
                    UIEventListener initListener = UIEventListener.Get(initializeButtonObj);
                    if (initListener != null)
                    {
                        initListener.onClick = (go) => {
                            Debug.Log($"ProblemTypeSelectionScreen: Mouse clicked on Initialize button GameObject ({go.name})!");
                            OnResetButton();
                        };
                    }
                }
            }
            else
            {
                Debug.LogWarning("ProblemTypeSelectionScreen: Could not find Initializebutton-01 or Initialize-01 GameObject! Initialize button may need to be manually assigned.");
            }
        }

        // Helper method to ensure button has a collider for mouse clicks
        void EnsureButtonHasCollider(UIButton button)
        {
            if (button == null)
            {
                Debug.LogError("ProblemTypeSelectionScreen: EnsureButtonHasCollider called with null button!");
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
                Debug.LogWarning($"ProblemTypeSelectionScreen: ⚠️ MISMATCH! Button {button.name} has 3D collider but UICamera needs 2D collider! Removing 3D collider...");
                DestroyImmediate(col);
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                Debug.LogWarning($"ProblemTypeSelectionScreen: ⚠️ MISMATCH! Button {button.name} has 2D collider but UICamera needs 3D collider! Removing 2D collider...");
                DestroyImmediate(col2D);
                col2D = null;
                needsReplacement = true;
            }

            if (col == null && col2D == null || needsReplacement)
            {
                NGUITools.AddWidgetCollider(button.gameObject);
                NGUITools.UpdateWidgetCollider(button.gameObject);
            }
            else
            {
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

        /// <summary>
        /// Helper method to ensure GameObject has collider (when no UIButton component)
        /// </summary>
        void EnsureGameObjectHasCollider(GameObject go)
        {
            if (go == null) return;

            UICamera uiCam = UICamera.FindCameraForLayer(go.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
            }

            Collider col = go.GetComponent<Collider>();
            Collider2D col2D = go.GetComponent<Collider2D>();

            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                DestroyImmediate(col);
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                DestroyImmediate(col2D);
                col2D = null;
                needsReplacement = true;
            }

            if (col == null && col2D == null || needsReplacement)
            {
                NGUITools.AddWidgetCollider(go);
                NGUITools.UpdateWidgetCollider(go);
            }
            else
            {
                NGUITools.UpdateWidgetCollider(go);
            }

            col = go.GetComponent<Collider>();
            col2D = go.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
            else if (col2D != null) col2D.enabled = true;
        }

        void UpdateHeader()
        {
            // Load main header
            if (mainHeaderTexture != null && !string.IsNullOrEmpty(mainHeaderSprite))
            {
                Texture2D tex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/B-1/{mainHeaderSprite}");
                if (tex != null)
                {
                    mainHeaderTexture.mainTexture = tex;
                }
                else
                {
                    Debug.LogWarning($"ProblemTypeSelectionScreen: Could not load main header: IgodrillAssets/css/img/B-1/{mainHeaderSprite}");
                }
            }

            // Load difficulty-specific header based on saved difficulty
            if (difficultyHeaderTexture == null)
            {
                Debug.LogWarning("ProblemTypeSelectionScreen: difficultyHeaderTexture is not assigned in Inspector!");
                return;
            }

            if (DrillManager.Instance == null)
            {
                Debug.LogWarning("ProblemTypeSelectionScreen: DrillManager.Instance is null! Cannot load difficulty header.");
                return;
            }

            DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;
            int difficultyIndex = (int)difficulty;
            
            Debug.Log($"ProblemTypeSelectionScreen: Loading header for difficulty {difficulty} (index {difficultyIndex})");
            
            if (difficultyIndex >= 0 && difficultyIndex < difficultyHeaderSprites.Length)
            {
                string headerSprite = difficultyHeaderSprites[difficultyIndex];
                Texture2D tex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/B-1/{headerSprite}");
                if (tex != null)
                {
                    difficultyHeaderTexture.mainTexture = tex;
                    Debug.Log($"ProblemTypeSelectionScreen: Loaded header image: {headerSprite}");
                }
                else
                {
                    Debug.LogWarning($"ProblemTypeSelectionScreen: Could not load difficulty header: IgodrillAssets/css/img/B-1/{headerSprite}");
                }
            }
            else
            {
                Debug.LogWarning($"ProblemTypeSelectionScreen: Invalid difficulty index: {difficultyIndex}");
            }
        }

        void UpdateSelection()
        {
            // Update button states based on selection
            for (int i = 0; i < typeButtons.Length && i < 5; i++)
            {
                if (i == selectedIndex && !isConfirming)
                {
                    buttonStates[i] = ProblemTypeButtonState.Selected;
                }
                else if (i == selectedIndex && isConfirming)
                {
                    buttonStates[i] = ProblemTypeButtonState.Confirmed;
                }
                else
                {
                    buttonStates[i] = ProblemTypeButtonState.Normal;
                }
            }
            UpdateButtonImages();
        }

        void UpdateButtonImages()
        {
            // Update button sprites based on state
            for (int i = 0; i < typeButtons.Length && i < 5; i++)
            {
                if (typeButtons[i] == null) continue;

                UITexture texture = typeButtons[i].GetComponent<UITexture>();
                if (texture == null) continue;

                string imageName = "";
                switch (buttonStates[i])
                {
                    case ProblemTypeButtonState.Normal:
                        imageName = buttonNormalImages[i];
                        break;
                    case ProblemTypeButtonState.Selected:
                        imageName = buttonSelectedImages[i];
                        break;
                    case ProblemTypeButtonState.Confirmed:
                        imageName = buttonConfirmedImages[i];
                        break;
                }

                // Load texture from Resources
                if (!string.IsNullOrEmpty(imageName))
                {
                    Texture2D tex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/B-1/{imageName}");
                    if (tex != null)
                    {
                        texture.mainTexture = tex;
                    }
                }
            }
        }

        void UpdateProgressDisplay()
        {
            DrillDifficulty difficulty = DrillDifficulty.Beginner;
            if (DrillManager.Instance != null)
            {
                difficulty = DrillManager.Instance.selectedDifficulty;
            }

            for (int i = 0; i < typeButtons.Length && i < 5; i++)
            {
                if (typeButtons[i] == null) continue;

                ProblemType type = (ProblemType)i;
                int correctCount = GetCorrectCount(difficulty, type);
                int totalCount = TOTAL_PROBLEMS[i];

                // Format: "correct/total" (no spaces, simple format like "0/60" or "11/180")
                string progressText = $"{correctCount}/{totalCount}";

                // Find progress label - try assigned array first, then search in button children
                UILabel progressLabel = null;
                
                // First, try to use assigned progress label
                if (progressLabels != null && i < progressLabels.Length && progressLabels[i] != null)
                {
                    progressLabel = progressLabels[i];
                }
                else
                {
                    // Search for UILabel in button's children (should be in the white section on right)
                    UILabel[] labels = typeButtons[i].GetComponentsInChildren<UILabel>();
                    // Usually the second label is the progress (first might be the type name with 【】)
                    if (labels != null && labels.Length > 1)
                    {
                        progressLabel = labels[1]; // Second label is usually progress
                    }
                    else if (labels != null && labels.Length > 0)
                    {
                        // If only one label, check if it's not the type name
                        // Type name usually has 【】 brackets, progress doesn't
                        if (!labels[0].text.Contains("【") && !labels[0].text.Contains("】"))
                        {
                            progressLabel = labels[0];
                        }
                    }
                }

                if (progressLabel != null)
                {
                    progressLabel.text = progressText;
                    Debug.Log($"ProblemTypeSelectionScreen: {type} progress: {progressText} (Difficulty: {difficulty})");
                }
                else
                {
                    Debug.LogWarning($"ProblemTypeSelectionScreen: Could not find progress label for button {i} ({type})! Please assign progressLabels[{i}] in Inspector or add UILabel child to button's white section.");
                }
            }
        }

        string FormatProgressText(int correct, int total)
        {
            // Right-align correct count, center "/", left-align total
            // Example: " 11/60" or "  5/60" or " 30/30"
            string correctStr = correct.ToString();
            string totalStr = total.ToString();
            
            // Calculate spacing for right alignment
            // Max digits for total is 3 (180), so align to 3 digits
            int maxDigits = 3;
            int spaces = maxDigits - correctStr.Length;
            string spacing = new string(' ', spaces);
            
            return spacing + correctStr + " / " + totalStr;
        }

        int GetCorrectCount(DrillDifficulty difficulty, ProblemType type)
        {
            // For now, return 0 since we don't have actual progress data yet
            // TODO: Implement actual progress tracking
            if (DrillManager.Instance == null || DrillManager.Instance.progress == null)
            {
                return 0;
            }

            int correctCount = 0;
            int totalCount = TOTAL_PROBLEMS[(int)type];

            for (int i = 1; i <= totalCount; i++)
            {
                // Use GetStatusWithPersistence to load from PlayerPrefs if not in memory
                AnswerStatus status = DrillManager.Instance.progress.GetStatusWithPersistence(difficulty, type, i);
                if (status == AnswerStatus.Correct || status == AnswerStatus.CorrectRetry)
                {
                    correctCount++;
                }
            }

            return correctCount;
        }

        // void OnTypeButtonHover(int index, bool isOver)
        // {
        //     if (isConfirming || isInitializeWindowOpen) return;
            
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

        void OnTypeButtonClicked(int index)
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

            // Save selected type
            SaveLastSelectedType();

            // Wait a frame to show confirmed state, then navigate
            StartCoroutine(ConfirmAndNavigate(index));
        }

        IEnumerator ConfirmAndNavigate(int index)
        {
            yield return new WaitForSeconds(0.1f); // Show confirmed state briefly

            ProblemType type = (ProblemType)index;

            // Navigate to problem list with both difficulty and problem type
            if (DrillManager.Instance != null)
            {
                // Ensure difficulty is set (should already be set from DifficultySelectionScreen)
                // Verify difficulty is valid
                if (DrillManager.Instance.selectedDifficulty < 0 || (int)DrillManager.Instance.selectedDifficulty >= 6)
                {
                    Debug.LogWarning("ProblemTypeSelectionScreen: Invalid difficulty! Defaulting to Beginner.");
                    DrillManager.Instance.selectedDifficulty = DrillDifficulty.Beginner;
                }

                // Set problem type and navigate
                DrillManager.Instance.selectedProblemType = type;
                DrillManager.Instance.SelectProblemType(type);
                
                Debug.Log($"ProblemTypeSelectionScreen: Navigating to ProblemList with Difficulty: {DrillManager.Instance.selectedDifficulty}, Type: {type}");
            }
            else
            {
                Debug.LogError("ProblemTypeSelectionScreen: DrillManager.Instance is null!");
            }

            isConfirming = false;
        }

        public void OnBackButton()
        {
            // Return to difficulty selection
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }

            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.DifficultySelection);
            }
        }

        public void OnResetButton()
        {
            if (isInitializeWindowOpen) return;
            
            // Play sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }
            
            OpenInitializeWindow();
        }
        
        void OpenInitializeWindow()
        {
            if (initializeWindow == null)
            {
                Debug.LogWarning("ProblemTypeSelectionScreen: InitializeWindow is null!");
                return;
            }
            
            isInitializeWindowOpen = true;
            initializeSelectedButton = 0; // Default to "No" (Cancel)
            
            // Show the window
            initializeWindow.SetActive(true);
            
            // Set the description message based on difficulty
            if (descriptionLabel != null && DrillManager.Instance != null)
            {
                int diffIndex = (int)DrillManager.Instance.selectedDifficulty;
                if (diffIndex >= 0 && diffIndex < INITIALIZE_MESSAGES.Length)
                {
                    descriptionLabel.text = INITIALIZE_MESSAGES[diffIndex];
                }
            }
            
            // Setup button click and hover handlers
            if (cancelButton != null)
            {
                EnsureButtonHasCollider(cancelButton);
                UIEventListener cancelListener = UIEventListener.Get(cancelButton.gameObject);
                cancelListener.onClick = (go) => {
                    if (initializeSelectedButton == 0)
                    {
                        CloseInitializeWindow(false);
                    }
                    else
                    {
                        initializeSelectedButton = 0;
                        UpdateInitializeWindowButtons();
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                    }
                };
                // cancelListener.onHover = (go, isOver) => {
                //     if (isOver && initializeSelectedButton != 0)
                //     {
                //         initializeSelectedButton = 0;
                //         UpdateInitializeWindowButtons();
                //         if (SoundManager.ME != null)
                //         {
                //             SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                //         }
                //     }
                // };
            }
            
            if (acceptButton != null)
            {
                EnsureButtonHasCollider(acceptButton);
                UIEventListener acceptListener = UIEventListener.Get(acceptButton.gameObject);
                acceptListener.onClick = (go) => {
                    if (initializeSelectedButton == 1)
                    {
                        // Yes - confirm reset
                        if (acceptButton != null)
                        {
                            SetInitializeButtonSprite(acceptButton, acceptConfirmedSprite);
                        }
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        }
                        CloseInitializeWindow(true);
                    }
                    else
                    {
                        initializeSelectedButton = 1;
                        UpdateInitializeWindowButtons();
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                        }
                    }
                };
                // acceptListener.onHover = (go, isOver) => {
                //     if (isOver && initializeSelectedButton != 1)
                //     {
                //         initializeSelectedButton = 1;
                //         UpdateInitializeWindowButtons();
                //         if (SoundManager.ME != null)
                //         {
                //             SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                //         }
                //     }
                // };
            }
            
            // Update button visuals
            UpdateInitializeWindowButtons();
        }
        
        void CloseInitializeWindow(bool confirmed)
        {
            if (!isInitializeWindowOpen) return;
            
            if (confirmed)
            {
                // Show confirmed state briefly
                StartCoroutine(CloseInitializeWindowDelayed(true));
            }
            else
            {
                // Cancel - close immediately
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                }
                isInitializeWindowOpen = false;
                if (initializeWindow != null)
                {
                    initializeWindow.SetActive(false);
                }
            }
        }
        
        IEnumerator CloseInitializeWindowDelayed(bool doReset)
        {
            // Wait to show confirmed button
            yield return new WaitForSeconds(0.1f);
            
            isInitializeWindowOpen = false;
            if (initializeWindow != null)
            {
                initializeWindow.SetActive(false);
            }
            
            if (doReset)
            {
                ResetProgress();
            }
        }
        
        void UpdateInitializeWindowButtons()
        {
            // Cancel button (No)
            if (cancelButton != null)
            {
                string sprite = initializeSelectedButton == 0 ? cancelSelectedSprite : cancelNormalSprite;
                SetInitializeButtonSprite(cancelButton, sprite);
            }
            
            // Accept button (Yes)
            if (acceptButton != null)
            {
                string sprite = initializeSelectedButton == 1 ? acceptSelectedSprite : acceptNormalSprite;
                SetInitializeButtonSprite(acceptButton, sprite);
            }
        }
        
        void SetInitializeButtonSprite(UIButton button, string spriteName)
        {
            if (button == null || string.IsNullOrEmpty(spriteName)) return;
            
            UITexture tex = button.GetComponent<UITexture>();
            if (tex == null)
            {
                tex = button.GetComponentInChildren<UITexture>();
            }
            
            if (tex != null)
            {
                Texture2D t = Resources.Load<Texture2D>($"IgodrillAssets/css/img/M-3/{spriteName}");
                if (t != null)
                {
                    tex.mainTexture = t;
                }
            }
        }
        
        void HandleInitializeWindowInput(KEYS key)
        {
            switch (key)
            {
                case KEYS.LEFT:
                case KEYS.RIGHT:
                    // Toggle between No and Yes
                    initializeSelectedButton = initializeSelectedButton == 0 ? 1 : 0;
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    UpdateInitializeWindowButtons();
                    break;
                    
                case KEYS.A:
                    // Confirm selected button
                    if (initializeSelectedButton == 0)
                    {
                        // No - cancel
                        CloseInitializeWindow(false);
                    }
                    else
                    {
                        // Yes - confirm reset
                        // Show confirmed sprite
                        if (acceptButton != null)
                        {
                            SetInitializeButtonSprite(acceptButton, acceptConfirmedSprite);
                        }
                        if (SoundManager.ME != null)
                        {
                            SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                        }
                        CloseInitializeWindow(true);
                    }
                    break;
                    
                case KEYS.B:
                    // Cancel (same as confirming No)
                    CloseInitializeWindow(false);
                    break;
            }
        }
        
        /// <summary>
        /// Called by MessageControl when user clicks Yes/No in confirmation dialog
        /// </summary>
        public void OnClick_MessageControl(int callbackID, int btnIndex)
        {
            // Not used anymore - using custom initialize window
        }

        void ResetProgress()
        {
            if (DrillManager.Instance == null || DrillManager.Instance.progress == null)
            {
                Debug.LogWarning("ProblemTypeSelectionScreen: Cannot reset progress - DrillManager or progress is null!");
                return;
            }

            DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;

            // Reset all problems for this difficulty
            for (int typeIndex = 0; typeIndex < 5; typeIndex++)
            {
                ProblemType type = (ProblemType)typeIndex;
                int totalCount = TOTAL_PROBLEMS[typeIndex];

                for (int i = 1; i <= totalCount; i++)
                {
                    DrillManager.Instance.progress.SetStatus(difficulty, type, i, AnswerStatus.Unanswered);
                }
            }

            // Save progress
            // TODO: Implement save/load for DrillProgress

            // Update display
            UpdateProgressDisplay();

            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            Debug.Log($"ProblemTypeSelectionScreen: Progress reset for difficulty {difficulty}");
        }

        // Controller navigation
        public override void OnKeyPress(KEYS key, int nController)
        {
            // Handle initialize window input first
            if (isInitializeWindowOpen)
            {
                HandleInitializeWindowInput(key);
                return;
            }
            
            if (isConfirming) return;

            switch (key)
            {
                case KEYS.UP:
                    MoveSelection(-1); // Move up
                    break;
                case KEYS.DOWN:
                    MoveSelection(1);  // Move down
                    break;
                case KEYS.A:
                    // Confirm selection
                    if (selectedIndex >= 0 && selectedIndex < 5)
                    {
                        OnTypeButtonClicked(selectedIndex);
                    }
                    break;
                case KEYS.B:
                    // Return to difficulty selection
                    OnBackButton();
                    break;
                case KEYS.PLUS:
                    // Show initialize confirmation window
                    OnResetButton();
                    break;
            }
        }

        void MoveSelection(int delta)
        {
            // Loop navigation: Up/Down wraps around
            int newIndex = selectedIndex + delta;

            // Wrap around
            if (newIndex < 0)
                newIndex = 4; // Last item
            else if (newIndex >= 5)
                newIndex = 0; // First item

            if (newIndex != selectedIndex)
            {
                selectedIndex = newIndex;
                UpdateSelection();

                // Play cursor sound
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                }
            }
        }

        public override void OnKeyHold(KEYS key, int nController)
        {
            // Not needed for this screen
        }
    }
}
