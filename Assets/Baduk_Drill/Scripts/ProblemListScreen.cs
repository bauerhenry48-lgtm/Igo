using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Manages the problem list screen (C-1)
    /// Shows a grid of problems with status icons
    /// Supports pagination (25 buttons at a time, 5x5 grid)
    /// Navigates to Problem Display Screen (D-1) when a problem is selected
    /// </summary>
    public class ProblemListScreen : KeyEventHandler
    {
        [Header("Problem Grid")]
        [Tooltip("The ButtonContainer Transform that contains the 25 existing problem buttons (type_selection_lv-01 through type_selection_lv-25)")]
        public Transform problemGridContainer; // ButtonContainer
        [Tooltip("NOT USED - You already have 25 buttons in the scene. Leave this empty.")]
        public GameObject problemButtonPrefab; // Not used - buttons already exist in scene
        public int gridColumns = 5; // 5 columns
        public int gridRows = 5;    // 5 rows = 25 buttons visible at once

        [Header("UI Elements (NGUI)")]
        [Tooltip("UITexture for problem type image. Auto-finds 'Header-01' GameObject's UITexture if not assigned. Shows Btn_b1_huseki_f.png, Btn_b1_tumego_f.png, etc. based on problem type.")]
        public UITexture header01; // Problem type display - UITexture showing problem type button image
        [Tooltip("UILabel for progress (24/60). Should be 'ProgressLabel_1' child of 'Header-01'. You can drag the 'ProgressLabel_1' GameObject here.")]
        public UILabel progressLabel1; // Progress display (24/60)
        [Tooltip("UITexture for difficulty header image. Auto-finds 'Header-02' GameObject's UITexture if not assigned. Shows Header_b1_lv1~lv6.png based on difficulty (same as ProblemTypeSelectionScreen).")]
        public UITexture header02; // Difficulty display - UITexture showing difficulty header image (Header_b1_lv1~lv6.png)
        [Tooltip("UIButton for scrolling up. Should be 'Uppage-01' child of 'Header-01'. You can drag the 'Uppage-01' GameObject here.")]
        public UIButton upButton; // Uppage-01
        [Tooltip("UIButton for scrolling down. Should be 'Downpage-01' child of 'Header-01'. You can drag the 'Downpage-01' GameObject here.")]
        public UIButton downButton; // Downpage-01
        [Tooltip("UIButton for going back. Should be 'backbutton-01'. You can drag the 'backbutton-01' GameObject here.")]
        public UIButton backButton; // backbutton-01

        [Header("Button Image Resources")]
        public string numberButtonNormal = "Btn_c1_number_n";
        public string numberButtonSelected = "Btn_c1_number_f";
        public string numberButtonConfirmed = "Btn_c1_number_s";
        public string upButtonNormal = "Btn_c1_up_n";
        public string upButtonConfirmed = "Btn_c1_up_s";
        public string downButtonNormal = "Btn_c1_down_n";
        public string downButtonConfirmed = "Btn_c1_down_s";

        [Header("Status Icon Resources")]
        [Tooltip("Sprite name for correct answer icon. The 'Correct' UITexture child of each button will use this.")]
        public string correctIconSprite = "Correct"; // Orange circle for correct answers - used by "Correct" UITexture child of each button

        [Header("Header Image Resources")]
        [Tooltip("Problem type button images for Header-01 (Btn_b1_huseki_f.png, etc.)")]
        public string[] problemTypeHeaderImages = new string[5] {
            "Btn_b1_huseki_f",    // Fuseki (type 0)
            "Btn_b1_tumego_f",    // Tsumego (type 1)
            "Btn_b1_tesuji_f",    // Tesuji (type 2)
            "Btn_b1_yose_f",      // Yose (type 3)
            "Btn_b1_semeai_f"     // Semeai (type 4)
        };
        
        [Tooltip("Difficulty header images for Header-02 (Header_b1_lv1~lv6.png)")]
        public string[] difficultyHeaderSprites = new string[6] {
            "Header_b1_lv1", "Header_b1_lv2", "Header_b1_lv3",
            "Header_b1_lv4", "Header_b1_lv5", "Header_b1_lv6"
        };

        // Total problems per type (same as ProblemTypeSelectionScreen)
        private static readonly int[] TOTAL_PROBLEMS = new int[5] { 60, 180, 60, 30, 30 };

        private List<UIButton> problemButtons = new List<UIButton>();
        private List<UILabel> problemNumberLabels = new List<UILabel>();
        private List<UITexture> problemStatusIcons = new List<UITexture>();
        
        private int selectedIndex = 0; // Selected button index (0-24, relative to visible buttons)
        private int firstVisibleProblem = 1; // First problem number visible (1-based)
        private int totalProblems = 0; // Total number of problems for current type
        private bool isConfirming = false;
        
        // Continuous cursor movement (hold direction key)
        private KEYS? heldDirectionKey = null;
        private float directionKeyHoldStartTime = 0f;
        private float lastContinuousMoveTime = 0f;
        private const float INITIAL_HOLD_DELAY = 0.3f; // First 0.3s: only 1 move (from OnKeyPress)
        private const float CONTINUOUS_MOVE_INTERVAL = 0.05f; // After initial delay: move every 0.05s
        
        private enum ButtonState { Normal, Selected, Confirmed }
        private ButtonState[] buttonStates = new ButtonState[25]; // 25 visible buttons

        private const string SAVE_KEY_LAST_PROBLEM = "Drill_LastProblem_"; // + difficulty_type
        private const string SAVE_KEY_FIRST_VISIBLE = "Drill_FirstVisible_"; // + difficulty_type

        void OnEnable()
        {
            // Wait for DrillManager to be initialized
            StartCoroutine(InitializeWhenReady());
        }

        void OnDisable()
        {
            // Save current selection when leaving the screen
            // Only save if we have valid state (screen was properly initialized)
            if (DrillManager.Instance != null && totalProblems > 0)
            {
                int problemNumber = GetSelectedProblemNumber();
                // Only save if we have a valid problem number for the current type/difficulty
                if (problemNumber >= 1 && problemNumber <= totalProblems)
                {
                    SaveLastSelectedProblem();
                }
            }
        }

        IEnumerator InitializeWhenReady()
        {
            // Wait until DrillManager is initialized
            while (DrillManager.Instance == null)
            {
                yield return null;
            }

            // Fix UICamera settings for mouse clicks
            FixUICameraSettings();
            
            // Wait a frame to ensure UICamera settings are applied
            yield return null;

            // Auto-find headers first (before UpdateHeader is called)
            AutoFindHeaders();
            
            UpdateHeader();
            LoadLastSelectedProblem();
            GenerateProblemGrid();
            UpdateSelection();
            UpdateButtonImages();
            
            // Wait another frame to ensure all colliders and handlers are properly initialized
            yield return null;
            
            // Re-setup button handlers to ensure they're properly connected after colliders are set up
            SetupAllButtonHandlers();
            
            // Wait one more frame after setting up handlers to ensure everything is fully initialized
            yield return null;
            
            // Final verification - re-setup navigation buttons one more time to ensure they work
            Debug.Log("ProblemListScreen: Final setup of navigation buttons...");
            SetupNavigationButtons();
        }
        
        /// <summary>
        /// Setup all button handlers (called after initialization to ensure everything is ready)
        /// </summary>
        void SetupAllButtonHandlers()
        {
            Debug.Log("ProblemListScreen: Setting up all button handlers...");
            
            // Setup navigation buttons (up/down/back)
            SetupNavigationButtons();
            
            // Setup problem buttons
            SetupProblemButtonHandlers();
            
            Debug.Log("ProblemListScreen: All button handlers setup complete.");
        }
        
        /// <summary>
        /// Setup navigation button handlers (up/down/back)
        /// </summary>
        void SetupNavigationButtons()
        {
            Debug.Log($"ProblemListScreen: SetupNavigationButtons - upButton: {(upButton != null ? upButton.name : "NULL")}, downButton: {(downButton != null ? downButton.name : "NULL")}, backButton: {(backButton != null ? backButton.name : "NULL")}");
            
            if (upButton != null)
            {
                // Ensure button is active
                if (!upButton.gameObject.activeInHierarchy)
                {
                    Debug.LogWarning($"ProblemListScreen: upButton {upButton.name} is not active, activating it...");
                    upButton.gameObject.SetActive(true);
                }
                
                EnsureButtonHasCollider(upButton);
                
                // Wait a frame to ensure collider is ready
                UIEventListener listener = UIEventListener.Get(upButton.gameObject);
                if (listener == null)
                {
                    Debug.LogError($"ProblemListScreen: Failed to get UIEventListener for upButton {upButton.name}!");
                }
                else
                {
                    listener.onClick = (go) => {
                        Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED on up button!");
                        OnUpButton(go);
                    };
                    Debug.Log($"ProblemListScreen: Set up UIEventListener for upButton {upButton.name}");
                }
                
                // Clear existing delegates and add fresh one
                upButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED (UIButton.onClick EventDelegate) on up button!");
                    OnUpButton(null);
                });
                upButton.onClick.Add(onClickDelegate);
                Debug.Log($"ProblemListScreen: Set up EventDelegate for upButton {upButton.name}");
            }
            else
            {
                Debug.LogError("ProblemListScreen: upButton is NULL! Cannot set up handlers.");
            }
            
            if (downButton != null)
            {
                // Ensure button is active
                if (!downButton.gameObject.activeInHierarchy)
                {
                    Debug.LogWarning($"ProblemListScreen: downButton {downButton.name} is not active, activating it...");
                    downButton.gameObject.SetActive(true);
                }
                
                EnsureButtonHasCollider(downButton);
                
                UIEventListener listener = UIEventListener.Get(downButton.gameObject);
                if (listener == null)
                {
                    Debug.LogError($"ProblemListScreen: Failed to get UIEventListener for downButton {downButton.name}!");
                }
                else
                {
                    listener.onClick = (go) => {
                        Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED on down button!");
                        OnDownButton(go);
                    };
                    Debug.Log($"ProblemListScreen: Set up UIEventListener for downButton {downButton.name}");
                }
                
                // Clear existing delegates and add fresh one
                downButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED (UIButton.onClick EventDelegate) on down button!");
                    OnDownButton(null);
                });
                downButton.onClick.Add(onClickDelegate);
                Debug.Log($"ProblemListScreen: Set up EventDelegate for downButton {downButton.name}");
            }
            else
            {
                Debug.LogError("ProblemListScreen: downButton is NULL! Cannot set up handlers.");
            }
            
            if (backButton != null)
            {
                // Ensure button is active
                if (!backButton.gameObject.activeInHierarchy)
                {
                    Debug.LogWarning($"ProblemListScreen: backButton {backButton.name} is not active, activating it...");
                    backButton.gameObject.SetActive(true);
                }
                
                EnsureButtonHasCollider(backButton);
                
                UIEventListener listener = UIEventListener.Get(backButton.gameObject);
                if (listener == null)
                {
                    Debug.LogError($"ProblemListScreen: Failed to get UIEventListener for backButton {backButton.name}!");
                }
                else
                {
                    listener.onClick = (go) => {
                        Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED on back button!");
                        OnBackButton(go);
                    };
                    Debug.Log($"ProblemListScreen: Set up UIEventListener for backButton {backButton.name}");
                }
                
                // Clear existing delegates and add fresh one
                backButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED (UIButton.onClick EventDelegate) on back button!");
                    OnBackButton(null);
                });
                backButton.onClick.Add(onClickDelegate);
                Debug.Log($"ProblemListScreen: Set up EventDelegate for backButton {backButton.name}");
            }
            else
            {
                Debug.LogError("ProblemListScreen: backButton is NULL! Cannot set up handlers.");
            }
        }
        
        /// <summary>
        /// Setup problem button handlers (called after GenerateProblemGrid to ensure buttons are ready)
        /// </summary>
        void SetupProblemButtonHandlers()
        {
            for (int i = 0; i < problemButtons.Count && i < 25; i++)
            {
                if (problemButtons[i] == null) continue;
                
                int index = i; // Capture for closure
                GameObject btnObj = problemButtons[i].gameObject;
                
                // Ensure button has collider
                EnsureButtonHasCollider(problemButtons[i]);
                
                // Setup UIEventListener
                UIEventListener listener = UIEventListener.Get(btnObj);
                if (listener == null)
                {
                    Debug.LogError($"ProblemListScreen: Failed to get UIEventListener for problem button {i} ({btnObj.name})!");
                    continue;
                }
                
                listener.onClick = (go) => {
                    Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED (UIEventListener) on problem button {index} ({go.name})!");
                    OnProblemButtonClicked(index);
                };
                // listener.onHover = (go, isOver) => {
                //     if (isOver)
                //     {
                //         Debug.Log($"ProblemListScreen: Mouse hovered over problem button {index} ({go.name})");
                //     }
                //     OnProblemButtonHover(index, isOver);
                // };
                
                // Clear existing delegates and add fresh one
                problemButtons[i].onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log($"ProblemListScreen: ✓✓✓ MOUSE CLICKED (UIButton.onClick EventDelegate) on problem button {index}!");
                    OnProblemButtonClicked(index);
                });
                problemButtons[i].onClick.Add(onClickDelegate);
            }
        }

        void AutoFindHeaders()
        {
            // Auto-find header textures if not assigned
            Transform header01Parent = transform.Find("Header-01");
            
            // Auto-find navigation buttons if not assigned
            if (upButton == null && header01Parent != null)
            {
                Transform uppageTransform = header01Parent.Find("Uppage-01");
                if (uppageTransform != null)
                {
                    upButton = uppageTransform.GetComponent<UIButton>();
                    if (upButton == null)
                    {
                        Debug.LogWarning("ProblemListScreen: Found Uppage-01 GameObject but it has no UIButton component!");
                    }
                    else
                    {
                        Debug.Log("ProblemListScreen: Auto-found Uppage-01 button");
                    }
                }
            }
            
            if (downButton == null && header01Parent != null)
            {
                Transform downpageTransform = header01Parent.Find("Downpage-01");
                if (downpageTransform != null)
                {
                    downButton = downpageTransform.GetComponent<UIButton>();
                    if (downButton == null)
                    {
                        Debug.LogWarning("ProblemListScreen: Found Downpage-01 GameObject but it has no UIButton component!");
                    }
                    else
                    {
                        Debug.Log("ProblemListScreen: Auto-found Downpage-01 button");
                    }
                }
            }
            
            if (backButton == null)
            {
                Transform backTransform = transform.Find("backbutton-01");
                if (backTransform != null)
                {
                    backButton = backTransform.GetComponent<UIButton>();
                    if (backButton == null)
                    {
                        Debug.LogWarning("ProblemListScreen: Found backbutton-01 GameObject but it has no UIButton component!");
                    }
                    else
                    {
                        Debug.Log("ProblemListScreen: Auto-found backbutton-01 button");
                    }
                }
            }
            
            // Log if buttons are still null
            if (upButton == null)
            {
                Debug.LogWarning("ProblemListScreen: upButton is null! Please assign Uppage-01 button in Inspector or ensure it exists in Header-01.");
            }
            if (downButton == null)
            {
                Debug.LogWarning("ProblemListScreen: downButton is null! Please assign Downpage-01 button in Inspector or ensure it exists in Header-01.");
            }
            if (backButton == null)
            {
                Debug.LogWarning("ProblemListScreen: backButton is null! Please assign backbutton-01 button in Inspector or ensure it exists.");
            }
            
            if (header01 == null)
            {
                // Find "Header-01" GameObject itself - it should have a UITexture component
                if (header01Parent != null)
                {
                    header01 = header01Parent.GetComponent<UITexture>();
                }
                
                // If not found, search for any UITexture in Header-01
                if (header01 == null && header01Parent != null)
                {
                    UITexture[] textures = header01Parent.GetComponentsInChildren<UITexture>();
                    if (textures.Length > 0)
                    {
                        // Use the first UITexture found (usually the one on Header-01 itself)
                        header01 = textures[0];
                    }
                }
            }

            if (header02 == null)
            {
                // Method 1: Find "Header-02" child of "Header-01" - it should have a UITexture component
                if (header01Parent != null)
                {
                    Transform header02Transform = header01Parent.Find("Header-02");
                    if (header02Transform != null)
                    {
                        header02 = header02Transform.GetComponent<UITexture>();
                        if (header02 == null)
                        {
                            Debug.LogWarning("ProblemListScreen: Found Header-02 GameObject but it has no UITexture component!");
                        }
                    }
                    else
                    {
                        Debug.LogWarning("ProblemListScreen: Could not find Header-02 child of Header-01. Trying alternative search...");
                    }
                }
                
                // Method 2: Search recursively if direct find failed
                if (header02 == null && header01Parent != null)
                {
                    UITexture[] textures = header01Parent.GetComponentsInChildren<UITexture>();
                    foreach (UITexture texture in textures)
                    {
                        if (texture.name == "Header-02")
                        {
                            header02 = texture;
                            break;
                        }
                    }
                }
                
                // Method 3: Try finding Header-02 at root level (not child of Header-01)
                if (header02 == null)
                {
                    Transform header02Root = transform.Find("Header-02");
                    if (header02Root != null)
                    {
                        header02 = header02Root.GetComponent<UITexture>();
                        if (header02 == null)
                        {
                            // Check if it has a UILabel instead (old setup) - we need UITexture
                            UILabel oldLabel = header02Root.GetComponent<UILabel>();
                            if (oldLabel != null)
                            {
                                Debug.LogWarning("ProblemListScreen: Header-02 has a UILabel component, but we need UITexture! Please add a UITexture component to Header-02 GameObject.");
                            }
                        }
                    }
                }
                
                if (header02 == null)
                {
                    Debug.LogError("ProblemListScreen: Could not auto-find header02 UITexture! Please:\n" +
                        "1. Find the 'Header-02' GameObject in the Hierarchy\n" +
                        "2. Make sure it has a UITexture component (not UILabel)\n" +
                        "3. Drag it to the 'Header 02' field in the ProblemListScreen Inspector");
                }
            }
        }

        void Start()
        {
            // Fix UICamera settings for mouse clicks
            FixUICameraSettings();
            CheckKeyEvent();
        }
        
        /// <summary>
        /// Fix UICamera settings to ensure mouse events work correctly
        /// </summary>
        void FixUICameraSettings()
        {
            // Find all UICamera instances and ensure eventsGoToColliders is true for UI_3D and UI_2D event types
            UICamera[] allUICameras = FindObjectsByType<UICamera>(FindObjectsSortMode.None);
            foreach (UICamera uiCam in allUICameras)
            {
                if (uiCam != null && (uiCam.eventType == UICamera.EventType.UI_3D || uiCam.eventType == UICamera.EventType.UI_2D))
                {
                    if (!uiCam.eventsGoToColliders)
                    {
                        Debug.Log($"ProblemListScreen: Fixing UICamera ({uiCam.gameObject.name}) - setting eventsGoToColliders to true");
                        uiCam.eventsGoToColliders = true;
                    }
                }
            }
        }

        void Update()
        {
            CheckKeyEvent();
        }

        void UpdateHeader()
        {
            if (DrillManager.Instance == null) return;

            // Update header-01: Problem type image (Btn_b1_huseki_f.png, etc.)
            if (header01 != null)
            {
                ProblemType type = DrillManager.Instance.selectedProblemType;
                int typeIndex = (int)type;
                
                if (typeIndex >= 0 && typeIndex < problemTypeHeaderImages.Length)
                {
                    string imageName = problemTypeHeaderImages[typeIndex];
                    Texture2D tex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/B-1/{imageName}");
                    if (tex != null)
                    {
                        header01.mainTexture = tex;
                    }
                    else
                    {
                        Debug.LogWarning($"ProblemListScreen: Could not load problem type header: IgodrillAssets/css/img/B-1/{imageName}");
                    }
                }
                else
                {
                    Debug.LogWarning($"ProblemListScreen: Invalid problem type index: {typeIndex}");
                }
            }

            // Update header-02: Difficulty header image (Header_b1_lv1~lv6.png) - same as ProblemTypeSelectionScreen
            if (header02 != null)
            {
                DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;
                int difficultyIndex = (int)difficulty;
                
                if (difficultyIndex >= 0 && difficultyIndex < difficultyHeaderSprites.Length)
                {
                    string headerSprite = difficultyHeaderSprites[difficultyIndex];
                    string fullPath = $"IgodrillAssets/css/img/B-1/{headerSprite}";
                    Texture2D tex = Resources.Load<Texture2D>(fullPath);
                    if (tex != null)
                    {
                        header02.mainTexture = tex;
                    }
                    else
                    {
                        Debug.LogError($"ProblemListScreen: Could not load difficulty header texture at path: {fullPath}. Make sure the file exists in Resources folder!");
                    }
                }
                else
                {
                    Debug.LogError($"ProblemListScreen: Invalid difficulty index: {difficultyIndex} (valid range: 0-{difficultyHeaderSprites.Length - 1})");
                }
            }
            else
            {
                Debug.LogWarning("ProblemListScreen: header02 is null! Cannot update difficulty header image. Check AutoFindHeaders() or assign manually in Inspector.");
            }

            // Update progressLabel_1: correct/total
            if (progressLabel1 != null)
            {
                int correct = GetCorrectCount();
                int total = GetTotalProblems();
                progressLabel1.text = $"{correct}/{total}";
            }

            // Note: Button handlers are set up in SetupNavigationButtons() after initialization
            // This ensures UICamera settings and colliders are ready first
        }

        // Helper method to ensure button has a collider for mouse clicks
        void EnsureButtonHasCollider(UIButton button)
        {
            if (button == null)
            {
                Debug.LogError("ProblemListScreen: EnsureButtonHasCollider called with null button!");
                return;
            }
            
            // Ensure GameObject is active
            if (!button.gameObject.activeInHierarchy)
            {
                Debug.LogWarning($"ProblemListScreen: Button {button.name} is not active, activating it...");
                button.gameObject.SetActive(true);
            }
            
            // Check what type of collider UICamera expects for this button's layer
            UICamera uiCam = UICamera.FindCameraForLayer(button.gameObject.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
                Debug.Log($"ProblemListScreen: Button {button.name} on layer {button.gameObject.layer}, UICamera eventType: {uiCam.eventType}, needs 2D collider: {needs2DCollider}");
            }
            else
            {
                Debug.LogWarning($"ProblemListScreen: Could not find UICamera for layer {button.gameObject.layer} on button {button.name}!");
            }
            
            // Check if button already has a collider
            Collider col = button.GetComponent<Collider>();
            Collider2D col2D = button.GetComponent<Collider2D>();
            
            // CRITICAL FIX: If we need 2D collider but have 3D (or vice versa), remove the wrong one
            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                Debug.LogWarning($"ProblemListScreen: ⚠️ MISMATCH! Button {button.name} has 3D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_2D! Removing 3D collider...");
                if (Application.isPlaying)
                {
                    Destroy(col);
            }
                else
                {
                    DestroyImmediate(col);
                }
                col = null;
                needsReplacement = true;
            }
            else if (!needs2DCollider && col2D != null && col == null)
            {
                Debug.LogWarning($"ProblemListScreen: ⚠️ MISMATCH! Button {button.name} has 2D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_3D! Removing 2D collider...");
                if (Application.isPlaying)
                {
                    Destroy(col2D);
                }
                else
                {
                    DestroyImmediate(col2D);
                }
                col2D = null;
                needsReplacement = true;
            }
            
            if (col == null && col2D == null || needsReplacement)
            {
                Debug.Log($"ProblemListScreen: Button {button.name} has no collider, using NGUITools.AddWidgetCollider...");
                
                // Use NGUI's proper method to add collider (handles layer, size, trigger, etc.)
                // This will add the correct type based on UICamera.eventType
                NGUITools.AddWidgetCollider(button.gameObject);
                
                // Update the collider to match widget size
                NGUITools.UpdateWidgetCollider(button.gameObject);
                
                // Verify collider was added
                col = button.GetComponent<Collider>();
                col2D = button.GetComponent<Collider2D>();
                if (col != null)
                {
                    Debug.Log($"ProblemListScreen: ✓ Added 3D collider ({col.GetType().Name}) to button {button.name}");
            }
                else if (col2D != null)
                {
                    Debug.Log($"ProblemListScreen: ✓ Added 2D collider ({col2D.GetType().Name}) to button {button.name}");
                }
                else
                {
                    Debug.LogError($"ProblemListScreen: ✗ FAILED to add collider to button {button.name}!");
                }
            }
            else
            {
                Debug.Log($"ProblemListScreen: Button {button.name} already has collider: {(col != null ? col.GetType().Name : col2D.GetType().Name)}");
                
                // Update existing collider size to match widget
                NGUITools.UpdateWidgetCollider(button.gameObject);
            }
            
            // Ensure collider is enabled and verify final state
            col = button.GetComponent<Collider>();
            col2D = button.GetComponent<Collider2D>();
            if (col != null)
            {
                if (!col.enabled)
                {
                    Debug.LogWarning($"ProblemListScreen: Collider on {button.name} was disabled, enabling it...");
                    col.enabled = true;
                }
                Debug.Log($"ProblemListScreen: Final state - Button {button.name} has enabled 3D collider: {col.enabled}, GameObject active: {button.gameObject.activeInHierarchy}");
            }
            else if (col2D != null)
            {
                if (!col2D.enabled)
                {
                    Debug.LogWarning($"ProblemListScreen: Collider2D on {button.name} was disabled, enabling it...");
                    col2D.enabled = true;
                }
                Debug.Log($"ProblemListScreen: Final state - Button {button.name} has enabled 2D collider: {col2D.enabled}, GameObject active: {button.gameObject.activeInHierarchy}");
            }
            else
            {
                Debug.LogError($"ProblemListScreen: ✗ Button {button.name} has NO collider after EnsureButtonHasCollider!");
            }
        }

        int GetTotalProblems()
        {
            if (DrillManager.Instance == null) return 0;
            ProblemType type = DrillManager.Instance.selectedProblemType;
            if ((int)type >= 0 && (int)type < TOTAL_PROBLEMS.Length)
            {
                return TOTAL_PROBLEMS[(int)type];
            }
            return 0;
        }

        int GetCorrectCount()
        {
            if (DrillManager.Instance == null || DrillManager.Instance.progress == null)
                return 0;

            DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;
            ProblemType type = DrillManager.Instance.selectedProblemType;
            int total = GetTotalProblems();
            int correctCount = 0;

            for (int i = 1; i <= total; i++)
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

        void LoadLastSelectedProblem()
        {
            if (DrillManager.Instance == null) return;

            DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;
            ProblemType type = DrillManager.Instance.selectedProblemType;
            string keyProblem = $"{SAVE_KEY_LAST_PROBLEM}{difficulty}_{type}";
            string keyFirstVisible = $"{SAVE_KEY_FIRST_VISIBLE}{difficulty}_{type}";

            totalProblems = GetTotalProblems();
            int savedProblem = PlayerPrefs.GetInt(keyProblem, 1);
            
            // Always use the saved value for this specific difficulty+type combination
            // This ensures each difficulty+type has its own independent selection state
            // The DrillManager.selectedProblemNumber might be from a different type/difficulty,
            // so we always use the saved value which is specific to the current type/difficulty
            int lastProblem = savedProblem;

            // Clamp to valid range
            if (lastProblem < 1) lastProblem = 1;
            if (lastProblem > totalProblems) lastProblem = totalProblems;

            // Try to load the saved first visible problem to preserve the exact range
            int savedFirstVisible = PlayerPrefs.GetInt(keyFirstVisible, -1);
            
            if (savedFirstVisible > 0 && savedFirstVisible <= totalProblems)
            {
                // Restore the exact range that was visible when we left
                firstVisibleProblem = savedFirstVisible;
                
                // Ensure we don't go below 1
                if (firstVisibleProblem < 1) firstVisibleProblem = 1;
                
                // Ensure we don't show beyond total
                if (firstVisibleProblem + 24 > totalProblems)
                {
                    firstVisibleProblem = Mathf.Max(1, totalProblems - 24);
                }
                
                // Calculate selected index based on saved first visible
                selectedIndex = lastProblem - firstVisibleProblem;
                if (selectedIndex < 0) selectedIndex = 0;
                if (selectedIndex >= 25) selectedIndex = 24;
            }
            else
            {
                // No saved range, center the view on the last problem (first time or fallback)
                firstVisibleProblem = Mathf.Max(1, lastProblem - 12); // Center it (12 buttons before)
                
                // Ensure we don't go below 1
                if (firstVisibleProblem < 1) firstVisibleProblem = 1;
                
                // Ensure we don't show beyond total
                if (firstVisibleProblem + 24 > totalProblems)
                {
                    firstVisibleProblem = Mathf.Max(1, totalProblems - 24);
                }

                // Calculate selected index (which button in the grid)
                selectedIndex = lastProblem - firstVisibleProblem;
                if (selectedIndex < 0) selectedIndex = 0;
                if (selectedIndex >= 25) selectedIndex = 24;
            }

        }

        void SaveLastSelectedProblem()
        {
            if (DrillManager.Instance == null) return;

            int problemNumber = GetSelectedProblemNumber();
            if (problemNumber < 1) return;

            DrillDifficulty difficulty = DrillManager.Instance.selectedDifficulty;
            ProblemType type = DrillManager.Instance.selectedProblemType;
            string keyProblem = $"{SAVE_KEY_LAST_PROBLEM}{difficulty}_{type}";
            string keyFirstVisible = $"{SAVE_KEY_FIRST_VISIBLE}{difficulty}_{type}";

            PlayerPrefs.SetInt(keyProblem, problemNumber);
            
            // Also save the first visible problem to preserve the exact range
            PlayerPrefs.SetInt(keyFirstVisible, firstVisibleProblem);
            
            PlayerPrefs.Save();
        }

        int GetSelectedProblemNumber()
        {
            if (selectedIndex < 0 || selectedIndex >= 25) return 1;
            return firstVisibleProblem + selectedIndex;
        }

        void GenerateProblemGrid()
        {
            if (problemGridContainer == null)
            {
                Debug.LogError("ProblemListScreen: Missing problem grid container!");
                return;
            }

            totalProblems = GetTotalProblems();
            if (totalProblems == 0)
            {
                Debug.LogWarning("ProblemListScreen: No problems available!");
                return;
            }

            // Clear lists (but don't destroy existing buttons - they're already in the scene)
            problemButtons.Clear();
            problemNumberLabels.Clear();
            problemStatusIcons.Clear();

            // Initialize button states
            for (int i = 0; i < 25; i++)
            {
                buttonStates[i] = ButtonState.Normal;
            }

            // Find existing buttons in the ButtonContainer (they're already created in the scene)
            // Look for type_selection_lv-01 through type_selection_lv-25
            List<GameObject> existingButtons = new List<GameObject>();
            for (int i = 1; i <= 25; i++)
            {
                string buttonName = $"type_selection_lv-{i:D2}";
                Transform buttonTransform = problemGridContainer.Find(buttonName);
                if (buttonTransform != null)
                {
                    existingButtons.Add(buttonTransform.gameObject);
                }
            }

            if (existingButtons.Count < 25)
            {
                Debug.LogWarning($"ProblemListScreen: Expected 25 buttons but found {existingButtons.Count}. Make sure all buttons (type_selection_lv-01 through type_selection_lv-25) exist in ButtonContainer!");
            }

            // Use existing buttons only - don't create new ones
            for (int i = 0; i < 25; i++)
            {
                int problemNumber = firstVisibleProblem + i;
                GameObject btnObj;
                
                if (i < existingButtons.Count)
                {
                    // Use existing button
                    btnObj = existingButtons[i];
                }
                else
                {
                    Debug.LogError($"ProblemListScreen: Missing button type_selection_lv-{(i+1):D2}! Cannot proceed without all 25 buttons.");
                    continue; // Skip if button doesn't exist
                }

                // Ensure button GameObject is active before setting up handlers
                if (!btnObj.activeInHierarchy)
                {
                    Debug.LogWarning($"ProblemListScreen: Button {btnObj.name} is not active in hierarchy, activating it...");
                    btnObj.SetActive(true);
                }

                UIButton btnComponent = btnObj.GetComponent<UIButton>();
                if (btnComponent == null)
                {
                    btnComponent = btnObj.AddComponent<UIButton>();
                    Debug.Log($"ProblemListScreen: Added UIButton component to {btnObj.name}");
                }

                // Ensure button has a collider for mouse clicks (must be done before getting UIEventListener)
                EnsureButtonHasCollider(btnComponent);

                problemButtons.Add(btnComponent);

                // Find problem number label - MUST find the "ProblemNumber" child specifically
                // Don't use GetComponentInChildren as it might find wrong label
                UILabel numberLabel = null;
                Transform labelTransform = btnObj.transform.Find("ProblemNumber");
                if (labelTransform != null)
                {
                    numberLabel = labelTransform.GetComponent<UILabel>();
                }
                
                // If still not found, try to find any UILabel that's a direct child
                if (numberLabel == null)
                {
                    // Check direct children only
                    for (int j = 0; j < btnObj.transform.childCount; j++)
                    {
                        Transform child = btnObj.transform.GetChild(j);
                        UILabel childLabel = child.GetComponent<UILabel>();
                        if (childLabel != null && child.name != "Correct")
                        {
                            numberLabel = childLabel;
                            break;
                        }
                    }
                }
                
                if (numberLabel != null)
                {
                    // IMPORTANT: Set the text for THIS specific button's label
                    if (problemNumber <= totalProblems)
                    {
                        numberLabel.text = problemNumber.ToString();
                        btnObj.SetActive(true);
                    }
                    else
                    {
                        // Hide button if beyond total (but keep in list for grid layout)
                        btnObj.SetActive(false);
                    }
                }
                else
                {
                    Debug.LogWarning($"ProblemListScreen: Could not find ProblemNumber label for button {i} (type_selection_lv-{problemNumber:D2})!");
                    // If no label found, still show/hide based on problem number
                    if (problemNumber <= totalProblems)
                    {
                        btnObj.SetActive(true);
                    }
                    else
                    {
                        btnObj.SetActive(false);
                    }
                }
                problemNumberLabels.Add(numberLabel);

                // Find or create status icon (Correct)
                UITexture statusIcon = null;
                Transform correctTransform = btnObj.transform.Find("Correct");
                if (correctTransform != null)
                {
                    statusIcon = correctTransform.GetComponent<UITexture>();
                }
                problemStatusIcons.Add(statusIcon);

                // Update button state based on problem status (check with persistence)
                if (problemNumber <= totalProblems && DrillManager.Instance != null)
                {
                    // Use GetStatusWithPersistence to load from PlayerPrefs if not in memory
                    AnswerStatus status = DrillManager.Instance.progress.GetStatusWithPersistence(
                        DrillManager.Instance.selectedDifficulty,
                        DrillManager.Instance.selectedProblemType,
                        problemNumber);

                    // Show correct icon if answered correctly
                    if (statusIcon != null)
                    {
                        if (status == AnswerStatus.Correct || status == AnswerStatus.CorrectRetry)
                        {
                            statusIcon.gameObject.SetActive(true);
                            // Load correct icon texture
                            Texture2D iconTex = Resources.Load<Texture2D>($"IgodrillAssets/css/img/C-1/{correctIconSprite}");
                            if (iconTex != null)
                            {
                                statusIcon.mainTexture = iconTex;
                            }
                        }
                        else
                        {
                            statusIcon.gameObject.SetActive(false);
                        }
                    }
                }

                // Note: Button handlers are set up in SetupProblemButtonHandlers() after initialization
                // This ensures UICamera settings and colliders are ready first
            }

            UpdateButtonImages();
        }

        // void OnProblemButtonHover(int index, bool isOver)
        // {
        //     if (isConfirming) return;
            
        //     if (isOver)
        //     {
        //         // Mouse hovered over button - select it
        //         int problemNumber = firstVisibleProblem + index;
        //         if (problemNumber >= 1 && problemNumber <= totalProblems)
        //         {
        //             selectedIndex = index;
        //             UpdateSelection();
                    
        //             if (SoundManager.ME != null)
        //             {
        //                 SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
        //             }
        //         }
        //     }
        // }

        void OnProblemButtonClicked(int index)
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

            // Wait a frame to show confirmed state, then navigate
            StartCoroutine(ConfirmAndNavigate());
        }

        IEnumerator ConfirmAndNavigate()
        {
            yield return new WaitForSeconds(0.1f);

            int problemNumber = GetSelectedProblemNumber();
            if (problemNumber >= 1 && problemNumber <= totalProblems)
            {
                SaveLastSelectedProblem();
                
                if (DrillManager.Instance != null)
                {
                    DrillManager.Instance.SelectProblem(problemNumber);
                }
            }

            isConfirming = false;
        }

        public override void OnKeyPress(KEYS key, int nController)
        {
            if (isConfirming) return;

            switch (key)
            {
                case KEYS.UP:
                case KEYS.DOWN:
                case KEYS.LEFT:
                case KEYS.RIGHT:
                    // Reset continuous movement tracking for new key press
                    heldDirectionKey = key;
                    directionKeyHoldStartTime = Time.time;
                    lastContinuousMoveTime = Time.time;
                    HandleDirectionKey(key);
                    break;
                case KEYS.A:
                    OnConfirmButton();
                    break;
                case KEYS.B:
                    OnBackButton(null);
                    break;
            }
        }

        public override void OnKeyHold(KEYS key, int nController)
        {
            // Handle continuous cursor movement when direction key is held
            if (key == KEYS.UP || key == KEYS.DOWN || key == KEYS.LEFT || key == KEYS.RIGHT)
            {
                if (isConfirming) return;
                
                float currentTime = Time.time;
                
                // If this is a new direction key being held, start tracking
                if (heldDirectionKey != key)
                {
                    heldDirectionKey = key;
                    directionKeyHoldStartTime = currentTime;
                    lastContinuousMoveTime = currentTime;
                    return; // First move already handled by OnKeyPress
                }
                
                // Check if we've passed the initial delay
                float holdDuration = currentTime - directionKeyHoldStartTime;
                if (holdDuration < INITIAL_HOLD_DELAY)
                    return;
                
                // Check if enough time has passed for the next continuous move
                if (currentTime - lastContinuousMoveTime >= CONTINUOUS_MOVE_INTERVAL)
                {
                    HandleDirectionKey(key);
                    lastContinuousMoveTime = currentTime;
                }
            }
            else
            {
                // Non-direction key pressed, reset held direction tracking
                heldDirectionKey = null;
            }
        }
        
        void HandleDirectionKey(KEYS key)
        {
            switch (key)
            {
                case KEYS.UP:
                    MoveSelection(0, -1);
                    break;
                case KEYS.DOWN:
                    MoveSelection(0, 1);
                    break;
                case KEYS.LEFT:
                    MoveSelection(-1, 0);
                    break;
                case KEYS.RIGHT:
                    MoveSelection(1, 0);
                    break;
            }
        }

        void MoveSelection(int deltaX, int deltaY)
        {
            int currentProblem = firstVisibleProblem + selectedIndex;
            
            // Handle horizontal movement (Left/Right = Prev/Next problem)
            if (deltaX != 0)
            {
                int newProblem = currentProblem + deltaX;
                
                // Wrap around
                if (newProblem < 1)
                {
                    newProblem = totalProblems; // Go to last problem
                }
                else if (newProblem > totalProblems)
                {
                    newProblem = 1; // Go to first problem
                }
                
                GoToProblem(newProblem);
                return;
            }

            // Handle vertical movement (Up/Down = move by row)
            if (deltaY != 0)
            {
                int currentRow = selectedIndex / gridColumns;
                int currentCol = selectedIndex % gridColumns;
                int newRow = currentRow + deltaY;
                
                if (newRow < 0)
                {
                    // At top, try to scroll up
                    if (firstVisibleProblem > 1)
                    {
                        ScrollUp();
                        return;
                    }
                    else
                    {
                        // Can't scroll, stay at top
                        newRow = 0;
                    }
                }
                else if (newRow >= gridRows)
                {
                    // At bottom, try to scroll down
                    int lastVisibleProblem = firstVisibleProblem + 24;
                    if (lastVisibleProblem < totalProblems)
                    {
                        ScrollDown();
                        return;
                    }
                    else
                    {
                        // Can't scroll, stay at bottom
                        newRow = gridRows - 1;
                    }
                }

                int newIndex = newRow * gridColumns + currentCol;
                if (newIndex >= 0 && newIndex < 25)
                {
                    int problemNumber = firstVisibleProblem + newIndex;
                    if (problemNumber >= 1 && problemNumber <= totalProblems)
                    {
                        if (problemButtons[newIndex] != null && problemButtons[newIndex].gameObject.activeSelf)
                        {
                            selectedIndex = newIndex;
                            UpdateSelection();
                            
                            if (SoundManager.ME != null)
                            {
                                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                            }
                        }
                    }
                }
            }
        }
        
        void GoToProblem(int problemNumber)
        {
            // Check if problem is in current visible range
            int lastVisible = firstVisibleProblem + 24;
            
            if (problemNumber >= firstVisibleProblem && problemNumber <= lastVisible)
            {
                // Problem is visible, just select it
                selectedIndex = problemNumber - firstVisibleProblem;
            }
            else if(problemNumber < firstVisibleProblem)
            {
                // Need to scroll - center the problem in view if possible
                int newFirstVisible = problemNumber - 24;
                if (newFirstVisible < 1) newFirstVisible = 1;
                int maxFirstVisible = Mathf.Max(1, totalProblems - 24);
                if (newFirstVisible > maxFirstVisible) newFirstVisible = maxFirstVisible;
                
                firstVisibleProblem = newFirstVisible;
                selectedIndex = problemNumber - firstVisibleProblem;
                GenerateProblemGrid();
            }
            else
            {
                int newFirstVisible = problemNumber;
                if (newFirstVisible < 1) newFirstVisible = 1;
                int maxFirstVisible = Mathf.Max(1, totalProblems - 24);
                if (newFirstVisible > maxFirstVisible) newFirstVisible = maxFirstVisible;
                
                firstVisibleProblem = newFirstVisible;
                selectedIndex = problemNumber - firstVisibleProblem;
                GenerateProblemGrid();
                SetupProblemButtonHandlers(); // Re-setup handlers after regenerating grid
            }
            
            UpdateSelection();
            
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
        }

        void ScrollUp()
        {
            if (firstVisibleProblem <= 1) return;

            // Scroll up by one row (5 buttons)
            firstVisibleProblem = Mathf.Max(1, firstVisibleProblem - gridColumns);
            
            // Adjust selected index to stay on the same relative position
            int currentRow = selectedIndex / gridColumns;
            int currentCol = selectedIndex % gridColumns;
            
            if (currentRow == 0)
            {
                // Was at top row, keep at top row (same column) after scrolling
                selectedIndex = currentCol; // Stay at top row, same column
            }
            else
            {
                // Move selection up one row
                selectedIndex = Mathf.Max(0, selectedIndex - gridColumns);
            }
            
            // Ensure selected index is valid
            int problemNumber = firstVisibleProblem + selectedIndex;
            if (problemNumber > totalProblems)
            {
                selectedIndex = totalProblems - firstVisibleProblem;
            }
            
            // Regenerate grid
            GenerateProblemGrid();
            SetupProblemButtonHandlers(); // Re-setup handlers after regenerating grid
            UpdateSelection();
        }

        void ScrollDown()
        {
            int lastVisibleProblem = firstVisibleProblem + 24;
            if (lastVisibleProblem >= totalProblems) return;

            // Scroll down by one row (5 buttons)
            firstVisibleProblem = Mathf.Min(firstVisibleProblem + gridColumns, totalProblems - 24);
            
            // Adjust selected index to stay on the same relative position
            // If we were at the bottom row, move selection up one row
            int currentRow = selectedIndex / gridColumns;
            if (currentRow == gridRows - 1)
            {
                // Was at bottom, move to second-to-last row
                selectedIndex = (gridRows - 2) * gridColumns + (selectedIndex % gridColumns);
            }
            else
            {
                // Move selection down one row
                selectedIndex = Mathf.Min(24, selectedIndex + gridColumns);
            }
            
            // Ensure selected index is valid
            int problemNumber = firstVisibleProblem + selectedIndex;
            if (problemNumber > totalProblems)
            {
                selectedIndex = totalProblems - firstVisibleProblem;
            }
            
            // Regenerate grid
            GenerateProblemGrid();
            SetupProblemButtonHandlers(); // Re-setup handlers after regenerating grid
            UpdateSelection();
        }

        void OnUpButton(GameObject go)
        {
            if (isConfirming) return;
            ScrollUp();
            
            // Play sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }
        }

        void OnDownButton(GameObject go)
        {
            if (isConfirming) return;
            ScrollDown();
            
            // Play sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }
        }

        void OnConfirmButton()
        {
            if (isConfirming) return;

            int problemNumber = GetSelectedProblemNumber();
            if (problemNumber < 1 || problemNumber > totalProblems) return;

            selectedIndex = problemNumber - firstVisibleProblem;
            isConfirming = true;
            UpdateSelection();

            // Play sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            StartCoroutine(ConfirmAndNavigate());
        }

        void UpdateSelection()
        {
            // Update button states
            for (int i = 0; i < 25; i++)
            {
                if (i == selectedIndex)
                {
                    buttonStates[i] = isConfirming ? ButtonState.Confirmed : ButtonState.Selected;
                }
                else
                {
                    buttonStates[i] = ButtonState.Normal;
                }
            }

            UpdateButtonImages();
        }

        void UpdateButtonImages()
        {
            // Update problem number buttons
            for (int i = 0; i < problemButtons.Count && i < 25; i++)
            {
                if (problemButtons[i] == null) continue;

                string imageName = "";
                switch (buttonStates[i])
                {
                    case ButtonState.Normal:
                        imageName = numberButtonNormal;
                        break;
                    case ButtonState.Selected:
                        imageName = numberButtonSelected;
                        break;
                    case ButtonState.Confirmed:
                        imageName = numberButtonConfirmed;
                        break;
                }

                SetButtonSprite(problemButtons[i], imageName);
            }

            // Update up/down buttons (always show normal state for now)
            // TODO: Add selected/confirmed states if needed
            if (upButton != null)
            {
                SetButtonSprite(upButton, upButtonNormal);
            }
            if (downButton != null)
            {
                SetButtonSprite(downButton, downButtonNormal);
            }
        }

        void SetButtonSprite(UIButton button, string spriteName)
        {
            if (button == null || string.IsNullOrEmpty(spriteName)) return;

            UITexture tex = button.GetComponent<UITexture>();
            if (tex == null)
            {
                tex = button.GetComponentInChildren<UITexture>();
            }

            if (tex == null)
            {
                Debug.LogWarning($"ProblemListScreen.SetButtonSprite: Button {button.name} has no UITexture component!");
                return;
            }

            Texture2D t = Resources.Load<Texture2D>($"IgodrillAssets/css/img/C-1/{spriteName}");
            if (t != null)
            {
                tex.mainTexture = t;
            }
            else
            {
                Debug.LogWarning($"ProblemListScreen.SetButtonSprite: Could not load texture: IgodrillAssets/css/img/C-1/{spriteName}");
            }
        }

        public void OnBackButton(GameObject go = null)
        {
            if (isConfirming) return;

            // Play sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }

            // Save current selection
            SaveLastSelectedProblem();

            // Return to problem type selection
            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.ProblemTypeSelection);
            }
        }
    }
}
