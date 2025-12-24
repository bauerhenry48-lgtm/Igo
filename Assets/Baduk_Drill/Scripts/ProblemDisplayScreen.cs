using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Holds mark prefabs for a single board type
    /// </summary>
    [System.Serializable]
    public class BoardMarkPrefabs
    {
        [Header("Letters A-F (codes 500-505)")]
        [Tooltip("Mark prefabs for letters. Index 0=A, 1=B, 2=C, 3=D, 4=E, 5=F.")]
        public GameObject[] letterMarks = new GameObject[6]; // A, B, C, D, E, F
        
        [Header("Japanese Hiragana (codes 600-604)")]
        [Tooltip("Mark prefabs for Japanese characters. Index 0=あ, 1=い, 2=う, 3=え, 4=お.")]
        public GameObject[] hiraganaMarks = new GameObject[5]; // あ, い, う, え, お
        
        [Header("Symbols (codes 700-706)")]
        [Tooltip("Mark prefabs for symbols. Index 0=▲, 1=■, 2=×, 3=←, 4=→, 5=↑, 6=↓.")]
        public GameObject[] symbolMarks = new GameObject[7]; // ▲, ■, ×, ←, →, ↑, ↓
    }
    
    /// <summary>
    /// Displays the problem and allows viewing/attempting it
    /// </summary>
    public class ProblemDisplayScreen : KeyEventHandler
    {
        [Header("UI Elements (NGUI)")]
        public UILabel headerText;      // Problem header (difficulty, number, type)
        public UILabel questionText;    // Problem question
        public UITexture boardImage;    // Go board rendering
        
        [Tooltip("UITexture for problem type label image. Auto-finds 'ProblemTypeLabel' GameObject's UITexture if not assigned. Shows Win_d1_huseki.png, Win_d1_tsumego.png, etc. based on problem type.")]
        public UITexture problemTypeLabel;  // Problem type image (Win_d1_huseki.png, Win_d1_tsumego.png, etc.)
        
        [Tooltip("UITexture for difficulty level window image. Auto-finds 'Window-01' GameObject's UITexture if not assigned. Shows Win_d1_lv1.png through Win_d1_lv6.png based on difficulty.")]
        public UITexture window01;      // Difficulty level window image (Win_d1_lv1~lv6.png)
        
        [Tooltip("UILabel for order display (黒番 001手目 or 白番 001手目). Auto-finds 'order-01' GameObject's UILabel if not assigned.")]
        public UILabel orderLabel;      // Order label (order-01)
        
        [Tooltip("UILabel for problem description. Auto-finds 'Description-01' GameObject's UILabel (child of Window-01) if not assigned.")]
        public UILabel descriptionLabel; // Description label (Description-01)
        
        [Tooltip("UILabel for current problem number (Number-01, child of Window-01). 90px, right-aligned.")]
        public UILabel numberLabel;      // Number label (Number-01) - displays current problem number
        
        [Tooltip("UILabel for total problem number (TotalNumber-01, child of Window-01). 48px, left-aligned. Shows '/total'.")]
        public UILabel totalNumberLabel; // TotalNumber label (TotalNumber-01) - displays "/total"
        
        [Header("Board GameObjects")]
        [Tooltip("Board-01 through Board-05 GameObjects. Auto-found if not assigned.")]
        public GameObject[] boards = new GameObject[5]; // Board-01 through Board-05
        
        [Header("Stone Prefabs (5 styles - one per board)")]
        [Tooltip("Black stone prefabs for each board. Index 0=Board-01, 1=Board-02, 2=Board-03, 3=Board-04, 4=Board-05. Should be GameObjects with UITexture or SpriteRenderer.")]
        public GameObject[] blackStonePrefabs = new GameObject[5]; // One per board type
        
        [Tooltip("White stone prefabs for each board. Index 0=Board-01, 1=Board-02, 2=Board-03, 3=Board-04, 4=Board-05. Should be GameObjects with UITexture or SpriteRenderer.")]
        public GameObject[] whiteStonePrefabs = new GameObject[5]; // One per board type
        
        [Header("Mark Prefabs (5 styles - one per board)")]
        [Tooltip("Mark prefabs for each board. Index 0=Board-01, 1=Board-02, 2=Board-03, 3=Board-04, 4=Board-05. Each contains letter marks (A-F), hiragana marks (あ-お), and symbol marks (▲, ■, ×, ←, →, ↑, ↓).")]
        public BoardMarkPrefabs[] markPrefabs = new BoardMarkPrefabs[5]; // 5 boards, each with all mark types
        
        [Header("Cursor Prefabs (one per board)")]
        [Tooltip("Cursor-01 prefabs for each board. Index 0=Board-01, 1=Board-02, 2=Board-03, 3=Board-04, 4=Board-05. Each board has its own cursor.")]
        public GameObject[] cursorPrefabs = new GameObject[5]; // One cursor per board type

        [Header("Number & Result Prefabs (per board)")]
        [Tooltip("Number prefabs that are children of stones. One per board type.")]
        public GameObject[] numberPrefabs = new GameObject[5];
        [Tooltip("Correct indicator prefabs (child of board). One per board type.")]
        public GameObject[] correctPrefabs = new GameObject[5];
        [Tooltip("Incorrect indicator prefabs (child of board). One per board type.")]
        public GameObject[] incorrectPrefabs = new GameObject[5];

        [Header("Container GameObjects")]
        [Tooltip("SelectContainer GameObject. Hidden when A button is pressed (shows GamePlayButton instead).")]
        public GameObject selectContainer;  // SelectContainer
        
        [Tooltip("GamePlayButton GameObject. Shown when A button is pressed (hides SelectContainer).")]
        public GameObject gamePlayButton;   // GamePlayButton
        
        [Tooltip("Result/Description window (Window-02).")]
        public GameObject window02;         // Window-02
        
        [Tooltip("Description-02 UILabel (child of Window-02).")]
        public UILabel descriptionLabel2;   // Description-02
        
        [Tooltip("OK button (child of Window-02).")]
        public UIButton okButton;           // Btn OK in Window-02
        
        [Tooltip("Solved indicator (Solved-01, child of Window-01).")]
        public GameObject solved01;         // Solved-01 indicator
        
        [Header("Navigation Buttons (NGUI UIButton)")]
        [Tooltip("Decision-01 button (A button). Changes texture when confirmed.")]
        public UIButton decisionButton;     // Decision-01 (A)
        
        [Tooltip("PrevProblem-01 button (L button). Changes texture when confirmed.")]
        public UIButton previousButton;     // PrevProblem-01 (L) - 前の問題
        
        [Tooltip("NextProblem-01 button (R button). Changes texture when confirmed.")]
        public UIButton nextButton;        // NextProblem-01 (R) - 次の問題
        
        [Tooltip("ProblemList-01 button (Y button). Changes texture when confirmed.")]
        public UIButton listButton;        // ProblemList-01 (Y) - 問題一覧
        
        [Header("GamePlayButton Mode Buttons")]
        [Tooltip("Back/Undo button (B button) in GamePlayButton mode. Disabled when no moves made.")]
        public UIButton backButton;        // Back/Undo button (B) - 待った
        
        [Tooltip("SelectProblem button (Y button) in GamePlayButton mode.")]
        public UIButton selectProblemButton; // SelectProblem button (Y)
        
        [Tooltip("Review button (R button) in GamePlayButton mode.")]
        public UIButton reviewButton;      // Review button (R) - 検討
        
        [Tooltip("Restart button (L button) in GamePlayButton mode.")]
        public UIButton restartButton;     // Restart button (L) - リセット
        
        [Tooltip("ShowAnswer button (X button) in GamePlayButton mode.")]
        public UIButton showAnswerButton;  // ShowAnswer button (X) - 解答
        
        [Tooltip("Menu button (+ button) in GamePlayButton mode.")]
        public UIButton menuButton;        // Menu button (+)
        
        [Tooltip("Menu GameObject (child of ProblemDisplayScreen).")]
        public GameObject menuObject;      // Menu GameObject
        
        [Header("Menu Window Buttons")]
        [Tooltip("GoToProblemList button in Menu window.")]
        public UIButton menuGoToProblemListButton;
        
        [Tooltip("GoToProblemTypeSelection button in Menu window.")]
        public UIButton menuGoToProblemTypeSelectionButton;
        
        [Tooltip("GoToDifficultySelection button in Menu window.")]
        public UIButton menuGoToDifficultySelectionButton;
        
        [Tooltip("Settings button in Menu window.")]
        public UIButton menuSettingsButton;
        
        [Tooltip("Cancel button in Menu window.")]
        public UIButton menuCancelButton;
        
        [Tooltip("Review GameObject (shown instead of GamePlayButton when Review button is pressed).")]
        public GameObject reviewObject;    // Review GameObject
        
        [Header("Answer Dialog")]
        [Tooltip("AnswerDialog GameObject (shown when ShowAnswer button is pressed).")]
        public GameObject answerDialog;       // AnswerDialog GameObject
        public UIButton answerCancelButton;   // Cancel-01 (いいえ / No)
        public UIButton answerAcceptButton;   // Accept-01 (はい / Yes)
        public UILabel answerMessageLabel;    // Message label
        
        [Header("Answer Dialog Button Sprites")]
        public string answerCancelNormalSprite = "Btn2_m3_no_n";
        public string answerCancelSelectedSprite = "Btn2_m3_no_f";
        public string answerCancelConfirmedSprite = "Btn2_m3_no_s";
        public string answerAcceptNormalSprite = "Btn2_m3_yes_n";
        public string answerAcceptSelectedSprite = "Btn2_m3_yes_f";
        public string answerAcceptConfirmedSprite = "Btn2_m3_yes_s";
        
        // Answer dialog state
        private bool isAnswerDialogOpen = false;
        private int answerSelectedButton = 0; // 0 = No (Cancel), 1 = Yes (Accept)
        private int answerHoveredButton = -1; // -1 = none, 0 = Cancel, 1 = Accept (for mouse hover)
        
        [Header("Button Texture Resources")]
        [Tooltip("Decision-01 button textures")]
        public string decisionButtonNormal = "Btn_d1_decision_n";
        public string decisionButtonConfirmed = "Btn_d1_decision_s";
        
        [Tooltip("PrevProblem-01 button textures")]
        public string previousButtonNormal = "Btn_d1_previous_n";
        public string previousButtonConfirmed = "Btn_d1_previous_s";
        public string previousButtonDisabled = "Btn_d1_previous_d"; // Disabled image for Previous button (when first problem)
        
        [Tooltip("NextProblem-01 button textures")]
        public string nextButtonNormal = "Btn_d1_next_n";
        public string nextButtonConfirmed = "Btn_d1_next_s";
        public string nextButtonDisabled = "Btn_d1_next_d"; // Disabled image for Next button (when last problem)
        
        [Tooltip("ProblemList-01 button textures")]
        public string listButtonNormal = "Btn_d1_list_n";
        public string listButtonConfirmed = "Btn_d1_list_s";
        
        [Header("Window-02 OK Button Textures")]
        public string okButtonNormal = "Btn_d1_ok_n";
        public string okButtonConfirmed = "Btn_d1_ok_s";
        
        [Header("GamePlayButton Mode Button Textures")]
        [Tooltip("Back/Undo button textures")]
        public string backButtonNormal = "Btn_d1_matta_n";
        public string backButtonDisabled = "Btn_d1_matta_d";
        public string backButtonConfirmed = "Btn_d1_matta_s";
        
        [Tooltip("SelectProblem button textures")]
        public string selectProblemButtonNormal = "Btn_d1_select_n";
        public string selectProblemButtonConfirmed = "Btn_d1_select_s";
        
        [Tooltip("Review button textures")]
        public string reviewButtonNormal = "Btn_d1_consider_n";
        public string reviewButtonConfirmed = "Btn_d1_consider_s";
        
        [Tooltip("Restart button textures")]
        public string restartButtonNormal = "Btn_d1_reset_n";
        public string restartButtonConfirmed = "Btn_d1_reset_s";
        
        [Tooltip("ShowAnswer button textures")]
        public string showAnswerButtonNormal = "Btn_d1_answer_n";
        public string showAnswerButtonConfirmed = "Btn_d1_answer_s";
        
        [Tooltip("Menu button textures")]
        public string menuButtonNormal = "Btn_d1_menu_n";
        public string menuButtonConfirmed = "Btn_d1_menu_s";
        
        [Header("Menu Window Button Textures")]
        [Tooltip("GoToProblemList button textures")]
        public string menuGoToProblemListNormal = "Btn_m1_list_n";
        public string menuGoToProblemListSelected = "Btn_m1_list_f";
        public string menuGoToProblemListConfirmed = "Btn_m1_list_s";
        
        [Tooltip("GoToProblemTypeSelection button textures")]
        public string menuGoToProblemTypeSelectionNormal = "Btn_m1_type_n";
        public string menuGoToProblemTypeSelectionSelected = "Btn_m1_type_f";
        public string menuGoToProblemTypeSelectionConfirmed = "Btn_m1_type_s";
        
        [Tooltip("GoToDifficultySelection button textures")]
        public string menuGoToDifficultySelectionNormal = "Btn_m1_top_n";
        public string menuGoToDifficultySelectionSelected = "Btn_m1_top_f";
        public string menuGoToDifficultySelectionConfirmed = "Btn_m1_top_s";
        
        [Tooltip("Settings button textures")]
        public string menuSettingsNormal = "Btn_m1_setting_n";
        public string menuSettingsSelected = "Btn_m1_setting_f";
        public string menuSettingsConfirmed = "Btn_m1_setting_s";
        
        [Tooltip("Cancel button textures")]
        public string menuCancelNormal = "Btn2_m1_cancel_n";
        public string menuCancelConfirmed = "Btn2_m1_cancel_s";
        
        [Header("Settings Component")]
        [Tooltip("Settings component (reusable, same as in DifficultySelectionScreen).")]
        public Settings settingsComponent;
        
        private bool isConfirming = false;
        private bool isResultWindow = false;
        private int currentRouteIndex = -1;
        
        // GF5 gameplay state tracking
        private List<int> placedMoves = new List<int>(); // Positions of placed stones (in order)
        private List<int> validRouteIndices = new List<int>(); // Routes that match placed moves so far
        private int currentMoveNumber = 0; // Current move number (1, 2, 3, ...)
        private bool isPlayingGF5Route = false; // True when playing a GF5 route (prevents input)
        
        // Internal Go board state (0 = empty, 1 = black, 2 = white)
        private const int BOARD_SIZE = 20;
        private int[] boardState = new int[BOARD_SIZE * BOARD_SIZE];

        // Review mode state (free play with Go rules)
        private class ReviewMove
        {
            public int position;                    // board index (0-399)
            public int color;                       // 1=black, 2=white
            public GameObject stone;                // instantiated stone GameObject
            public List<int> capturedPositions;     // positions captured by this move
            public List<int> capturedColors;        // colors for captured positions
            public List<int> capturedMoveNumbers;   // move numbers for captured positions (for restoration)
            public List<GameObject> restoredStones; // GameObjects of stones restored from previous captures
        }

        private List<ReviewMove> reviewMoveHistory = new List<ReviewMove>();
        private int reviewNextColor = 1; // 1=black, 2=white
        
        // Track all restored stones (bug stones) created by undoing moves
        // Key: move number of the move that originally placed the stone (before it was captured),
        //      Value: list of restored stone GameObjects for that move number
        // This allows us to only remove restored stones if their original move is being undone
        private Dictionary<int, List<GameObject>> restoredStonesByMoveNumber = new Dictionary<int, List<GameObject>>();
        
        // Track initial board state when entering Review mode (to restore on exit)
        private int[] reviewInitialBoardState = null; // Snapshot of boardState when entering Review
        private List<GameObject> reviewInitialStones = null; // Snapshot of instantiatedStones when entering Review

        // Review mode buttons (children of Review GameObject)
        public UIButton reviewBackButton;           // Back (B) in Review mode
        public UIButton reviewRestartButton;        // FromInitial (L) in Review mode
        public UIButton reviewReturnPlayModeButton; // ReturnPlayMode (R) in Review mode

        // Review mode button textures
        public string reviewBackNormal = "Btn_d1_matta_n";
        public string reviewBackDisabled = "Btn_d1_matta_d";
        public string reviewBackConfirmed = "Btn_d1_matta_s";
        public string reviewRestartNormal = "Btn_d1_reset_n";
        public string reviewRestartConfirmed = "Btn_d1_reset_n"; // same as normal per spec
        public string reviewReturnNormal = "Btn_d1_consider2_n";
        public string reviewReturnConfirmed = "Btn_d1_consider2_s";
        
        // GamePlayButton mode move tracking (for undo functionality)
        private class PlayerMove
        {
            public int position;      // Position of player's stone
            public bool isBlack;     // Color of player's stone
            public int moveNumber;   // Move number
            public int autoPosition; // Position of auto-placed stone (if any), -1 if none
            public bool autoIsBlack; // Color of auto-placed stone
            public GameObject playerStone; // Reference to player's stone GameObject
            public GameObject autoStone;   // Reference to auto-placed stone GameObject (if any)
        }
        private List<PlayerMove> playerMoveHistory = new List<PlayerMove>(); // History of player moves (excluding auto-placed)
        private List<GameObject> allPlacedStones = new List<GameObject>(); // All stones placed during gameplay (for cleanup)
        private bool isReviewMode = false; // True when Review is shown instead of GamePlayButton
        
        // Menu window state
        private bool isMenuOpen = false; // True when Menu window is shown
        private int selectedMenuButtonIndex = 0; // 0=GoToProblemList, 1=GoToProblemTypeSelection, 2=GoToDifficultySelection, 3=Settings
        private int menuHoveredButtonIndex = -1; // -1 = none, 0-3 = hovered button index (for mouse hover)
        
        // Continuous cursor movement (hold direction key)
        private KEYS? heldDirectionKey = null;
        private float directionKeyHoldStartTime = 0f;
        private float lastContinuousMoveTime = 0f;
        private const float INITIAL_HOLD_DELAY = 0.3f; // First 0.3s: only 1 move (from OnKeyPress)
        private const float CONTINUOUS_MOVE_INTERVAL = 0.05f; // After initial delay: move every 0.05s
        [System.NonSerialized]
        private UIButton[] menuButtons; // Array of selectable menu buttons (excluding Cancel) - runtime only, not serialized
        
        /// <summary>
        /// Gets the color for a given move number in GF5 gameplay.
        /// Odd moves (1, 3, 5...) use firstColor, even moves (2, 4, 6...) use opposite color.
        /// </summary>
        int GetColorForMove(int moveNumber)
        {
            if (currentProblemData == null) return 1;
            int firstColor = currentProblemData.firstColor; // 1=black, 2=white
            // Odd moves: firstColor, Even moves: opposite
            return (moveNumber % 2 == 1) ? firstColor : (firstColor == 1 ? 2 : 1);
        }
        
        // Problem type image names
        private readonly string[] problemTypeImages = new string[]
        {
            "Win_d1_huseki",   // Fuseki (type 0)
            "Win_d1_tsumego",  // Tsumego (type 1)
            "Win_d1_tesuji",   // Tesuji (type 2)
            "Win_d1_yose",     // Yose (type 3)
            "Win_d1_semeai"    // Semeai (type 4)
        };
        
        // Difficulty level image names
        private readonly string[] difficultyLevelImages = new string[]
        {
            "Win_d1_lv1",  // Beginner (level 0)
            "Win_d1_lv2",  // Intermediate (level 1)
            "Win_d1_lv3",  // Advanced (level 2)
            "Win_d1_lv4",  // DanPlayer1 (level 3)
            "Win_d1_lv5",  // DanPlayer2 (level 4)
            "Win_d1_lv6"   // HighDan (level 5)
        };
        
        // Current problem data
        private ProblemDataDecoder.DecodedProblem currentProblemData;
        
        // Instantiated stones and marks (for cleanup)
        private List<GameObject> instantiatedStones = new List<GameObject>();
        private List<GameObject> instantiatedMarks = new List<GameObject>();
        private List<GameObject> instantiatedIndicators = new List<GameObject>();
        
        // Cursor management
        private GameObject currentCursor = null;
        private Vector2 cursorPosition = new Vector2(-468f, 468f); // Start position
        private const float CURSOR_START_X = -468f;
        private const float CURSOR_START_Y = 468f;
        private const float CURSOR_MIN_X = -468f;
        private const float CURSOR_MAX_X = 468f;
        private const float CURSOR_MIN_Y = -468f;
        private const float CURSOR_MAX_Y = 468f;
        private const float CURSOR_STEP_BOARD01 = 52f; // Board-01 movement step
        private const float CURSOR_STEP_OTHER = 78f;   // Other boards movement step
        private bool isGamePlayMode = false; // True when GamePlayButton is shown
        private bool isMouseOverBoard = false; // Track if mouse is currently over the board
        
        // Cursor texture names
        private const string CURSOR_BOARD01_NORMAL = "Cursor19_d1_n";
        private const string CURSOR_BOARD01_CONFIRMED = "Cursor19_d1_s";
        private const string CURSOR_OTHER_NORMAL = "Cursor13_d1_n";
        private const string CURSOR_OTHER_CONFIRMED = "Cursor13_d1_s";
        
        void Awake()
        {
            // Ensure arrays are initialized (defensive check for Unity Editor serialization issues)
            if (markPrefabs == null) markPrefabs = new BoardMarkPrefabs[5];
            if (boards == null) boards = new GameObject[5];
            if (blackStonePrefabs == null) blackStonePrefabs = new GameObject[5];
            if (whiteStonePrefabs == null) whiteStonePrefabs = new GameObject[5];
            if (cursorPrefabs == null) cursorPrefabs = new GameObject[5];
            if (numberPrefabs == null) numberPrefabs = new GameObject[5];
            if (correctPrefabs == null) correctPrefabs = new GameObject[5];
            if (incorrectPrefabs == null) incorrectPrefabs = new GameObject[5];
            
            // Initialize mark prefabs arrays
            for (int i = 0; i < markPrefabs.Length; i++)
            {
                if (markPrefabs[i] == null)
                {
                    markPrefabs[i] = new BoardMarkPrefabs();
                }
                if (markPrefabs[i] != null)
                {
                    if (markPrefabs[i].letterMarks == null)
                    {
                        markPrefabs[i].letterMarks = new GameObject[6]; // A, B, C, D, E, F
                    }
                    if (markPrefabs[i].hiraganaMarks == null)
                    {
                        markPrefabs[i].hiraganaMarks = new GameObject[5]; // あ, い, う, え, お
                    }
                    if (markPrefabs[i].symbolMarks == null)
                    {
                        markPrefabs[i].symbolMarks = new GameObject[7]; // ▲, ■, ×, ←, →, ↑, ↓
                    }
                }
            }
        }
        
        /// <summary>
        /// Called by Unity Editor when script is reset or first added to GameObject
        /// </summary>
        void Reset()
        {
            // Initialize arrays for Unity Editor
            if (markPrefabs == null || markPrefabs.Length != 5)
            {
                markPrefabs = new BoardMarkPrefabs[5];
                for (int i = 0; i < 5; i++)
                {
                    markPrefabs[i] = new BoardMarkPrefabs();
                }
            }
        }

        void OnEnable()
        {
            Debug.Log("ProblemDisplayScreen: OnEnable() called - GameObject active: " + gameObject.activeInHierarchy + ", enabled: " + enabled);
            
            // Fix UICamera settings for mouse clicks
            FixUICameraSettings();
            
            // Auto-find UI elements if not assigned
            AutoFindUIElements();
            
            // Auto-find containers if not assigned
            AutoFindContainers();
            
            SetupButtons();
            DisplayProblem();
        }
        
        private int updateCount = 0;
        
        void Start()
        {
            Debug.Log("ProblemDisplayScreen: Start() called - GameObject active: " + gameObject.activeInHierarchy + ", enabled: " + enabled);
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
                        Debug.Log($"ProblemDisplayScreen: Fixing UICamera ({uiCam.gameObject.name}) - setting eventsGoToColliders to true");
                        uiCam.eventsGoToColliders = true;
                    }
                }
            }
        }
        
        void Update()
        {
            // Only check keys if this GameObject is active and enabled
            if (!gameObject.activeInHierarchy || !enabled)
            {
                return;
            }
            
            updateCount++;
            
            // Continuously track mouse position over board when in gameplay mode
            // Don't track if dialog, menu, or settings window is open (modal behavior)
            bool isSettingsOpen = (settingsComponent != null && settingsComponent.IsOpen());
            if (isGamePlayMode && !isAnswerDialogOpen && !isMenuOpen && !isConfirming && !isSettingsOpen && boardImage != null && currentProblemData != null && currentCursor != null)
            {
                // Check if mouse is over the board using UICamera.hoveredObject or perform raycast
                UICamera uiCam = UICamera.FindCameraForLayer(boardImage.gameObject.layer);
                if (uiCam != null && uiCam.cachedCamera != null)
                {
                    GameObject hoveredObj = UICamera.hoveredObject;
                    bool mouseOverBoardByHover = (hoveredObj == boardImage.gameObject || 
                                                  (hoveredObj != null && (hoveredObj.transform.IsChildOf(boardImage.transform) || hoveredObj.transform == boardImage.transform)));
                    
                    // Also check if any child of board (like stones, cursor) is hovered
                    if (!mouseOverBoardByHover && hoveredObj != null)
                    {
                        // Check if any board child is hovered (stones, cursor, etc.)
                        Transform boardParent = boardImage.transform.parent;
                        if (boardParent != null && hoveredObj.transform.IsChildOf(boardParent))
                        {
                            mouseOverBoardByHover = true;
                        }
                    }
                    
                    // Update hover state
                    if (mouseOverBoardByHover != isMouseOverBoard)
                    {
                        isMouseOverBoard = mouseOverBoardByHover;
                    }
                    
                    // If mouse is over board, continuously update cursor position using screen-to-world conversion
                    if (isMouseOverBoard)
                    {
                        // Convert mouse screen position to local board coordinates
                        // This is the same approach as OnBoardImageClicked but for continuous tracking
                        Vector3 mouseScreenPos = Input.mousePosition;
                        Camera cam = uiCam.cachedCamera;
                        
                        // Convert screen to viewport coordinates
                        float viewportX = Mathf.Clamp01(mouseScreenPos.x / Screen.width);
                        float viewportY = Mathf.Clamp01(mouseScreenPos.y / Screen.height);
                        
                        // Get board's world position
                        Vector3 boardWorldPos = boardImage.transform.position;
                        
                        // Calculate Z distance based on camera type
                        float zDistance;
                        if (cam.orthographic)
                        {
                            zDistance = Mathf.Abs(boardWorldPos.z - cam.transform.position.z);
                        }
                        else
                        {
                            zDistance = Vector3.Distance(cam.transform.position, boardWorldPos);
                        }
                        
                        // Convert viewport to world position
                        Vector3 worldPos = cam.ViewportToWorldPoint(new Vector3(viewportX, viewportY, zDistance));
                        
                        // Convert to local position relative to board image
                        Vector3 localPos = boardImage.transform.InverseTransformPoint(worldPos);
                        
                        // Snap to nearest valid cursor position
                        Vector2 snappedPos = SnapMousePositionToValidCursorPosition(new Vector2(localPos.x, localPos.y));
                        
                        // Update cursor position if it changed
                        if (Vector2.Distance(cursorPosition, snappedPos) > 0.1f)
                        {
                            cursorPosition = snappedPos;
                            
                            // Update cursor GameObject position
                            if (currentCursor != null)
                            {
                                currentCursor.transform.localPosition = new Vector3(cursorPosition.x, cursorPosition.y, 0f);
                            }
                        }
                    }
                }
            }
            
            // Direct check for '+' key (handles keyboard '+' that might not map to KEYS.PLUS)
            // Check for equals key (=) or keypad plus - these are common ways to get '+' on keyboard
            if (isGamePlayMode && !isReviewMode && !isConfirming)
            {
                if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus))
                {
                    OnMenuButton();
                    return;
                }
            }
            
            CheckKeyEvent();
        }
        
        void AutoFindContainers()
        {
            // Auto-find SelectContainer
            if (selectContainer == null)
            {
                Transform selectContainerTransform = transform.Find("SelectContainer");
                if (selectContainerTransform != null)
                {
                    selectContainer = selectContainerTransform.gameObject;
                }
            }
            
            // Auto-find GamePlayButton
            if (gamePlayButton == null)
            {
                Transform gamePlayButtonTransform = transform.Find("GamePlayButton");
                if (gamePlayButtonTransform != null)
                {
                    gamePlayButton = gamePlayButtonTransform.gameObject;
                }
            }
            
            // Auto-find Window-02
            if (window02 == null)
            {
                Transform w2 = transform.Find("Window-02");
                if (w2 != null)
                {
                    window02 = w2.gameObject;
                }
            }
            
            // Auto-find Description-02 (child of Window-02)
            if (descriptionLabel2 == null && window02 != null)
            {
                Transform desc2 = window02.transform.Find("Description-02");
                if (desc2 != null)
                {
                    descriptionLabel2 = desc2.GetComponent<UILabel>();
                    if (descriptionLabel2 != null)
                    {
                        // Configure for text wrapping
                        ConfigureLabelForWrapping(descriptionLabel2);
                    }
                }
            }
            else if (descriptionLabel2 != null)
            {
                // Configure for text wrapping if already assigned
                ConfigureLabelForWrapping(descriptionLabel2);
            }
            
            // Auto-find OK button (child of Window-02)
            if (okButton == null && window02 != null)
            {
                Transform ok = window02.transform.Find("Btn_d1_ok");
                if (ok != null)
                {
                    okButton = ok.GetComponent<UIButton>();
                }
            }
            
            // Auto-find Solved-01 (child of Window-01)
            if (solved01 == null)
            {
                Transform win1 = transform.Find("Window-01");
                if (win1 != null)
                {
                    Transform solved = win1.Find("Solved-01");
                    if (solved != null) solved01 = solved.gameObject;
                }
            }
            
            // Auto-find Decision-01 button if not assigned
            if (decisionButton == null)
            {
                Transform decisionTransform = transform.Find("Decision-01");
                if (decisionTransform != null)
                {
                    decisionButton = decisionTransform.GetComponent<UIButton>();
                }
            }
            
            // Auto-find PrevProblem-01 button if not assigned
            if (previousButton == null)
            {
                Transform prevTransform = transform.Find("PrevProblem-01");
                if (prevTransform != null)
                {
                    previousButton = prevTransform.GetComponent<UIButton>();
                }
            }
            
            // Auto-find NextProblem-01 button if not assigned
            if (nextButton == null)
            {
                Transform nextTransform = transform.Find("NextProblem-01");
                if (nextTransform != null)
                {
                    nextButton = nextTransform.GetComponent<UIButton>();
                }
            }
            
            // Auto-find ProblemList-01 button if not assigned
            if (listButton == null)
            {
                Transform listTransform = transform.Find("ProblemList-01");
                if (listTransform != null)
                {
                    listButton = listTransform.GetComponent<UIButton>();
                }
            }
            
            // Auto-find GamePlayButton mode buttons
            if (gamePlayButton != null)
            {
                // Back/Undo button (B)
                if (backButton == null)
                {
                    Transform backTransform = gamePlayButton.transform.Find("Back-01") ?? gamePlayButton.transform.Find("Matta-01");
                    if (backTransform != null)
                    {
                        backButton = backTransform.GetComponent<UIButton>();
                    }
                }
                
                // SelectProblem button (Y)
                if (selectProblemButton == null)
                {
                    Transform selectTransform = gamePlayButton.transform.Find("SelectProblem-01") ?? gamePlayButton.transform.Find("Select-01");
                    if (selectTransform != null)
                    {
                        selectProblemButton = selectTransform.GetComponent<UIButton>();
                    }
                }
                
                // Review button (R)
                if (reviewButton == null)
                {
                    Transform reviewTransform = gamePlayButton.transform.Find("Review-01") ?? gamePlayButton.transform.Find("Consider-01");
                    if (reviewTransform != null)
                    {
                        reviewButton = reviewTransform.GetComponent<UIButton>();
                    }
                }
                
                // Restart button (L)
                if (restartButton == null)
                {
                    Transform restartTransform = gamePlayButton.transform.Find("Restart-01") ?? gamePlayButton.transform.Find("Reset-01");
                    if (restartTransform != null)
                    {
                        restartButton = restartTransform.GetComponent<UIButton>();
                    }
                }
                
                // ShowAnswer button (X)
                if (showAnswerButton == null)
                {
                    Transform answerTransform = gamePlayButton.transform.Find("ShowAnswer-01") ?? gamePlayButton.transform.Find("Answer-01");
                    if (answerTransform != null)
                    {
                        showAnswerButton = answerTransform.GetComponent<UIButton>();
                    }
                }
                
                // Menu button (+)
                if (menuButton == null)
                {
                    Transform menuTransform = gamePlayButton.transform.Find("Menu-01");
                    if (menuTransform != null)
                    {
                        menuButton = menuTransform.GetComponent<UIButton>();
                    }
                }
            }
            
            // Auto-find Menu GameObject
            if (menuObject == null)
            {
                Transform menuTransform = transform.Find("Menu");
                if (menuTransform != null)
                {
                    menuObject = menuTransform.gameObject;
                }
            }
            
            // Auto-find Review GameObject
            if (reviewObject == null)
            {
                Transform reviewTransform = transform.Find("Review");
                if (reviewTransform != null)
                {
                    reviewObject = reviewTransform.gameObject;
                }
            }

            // Auto-find Review mode buttons (children of Review GameObject)
            if (reviewObject != null)
            {
                if (reviewBackButton == null)
                {
                    Transform backTr = reviewObject.transform.Find("Back");
                    if (backTr != null)
                    {
                        reviewBackButton = backTr.GetComponent<UIButton>();
                    }
                }

                if (reviewRestartButton == null)
                {
                    Transform restartTr = reviewObject.transform.Find("FromInitial");
                    if (restartTr != null)
                    {
                        reviewRestartButton = restartTr.GetComponent<UIButton>();
                    }
                }

                if (reviewReturnPlayModeButton == null)
                {
                    Transform returnTr = reviewObject.transform.Find("ReturnPlayMode");
                    if (returnTr != null)
                    {
                        reviewReturnPlayModeButton = returnTr.GetComponent<UIButton>();
                    }
                }
            }
            
            // Auto-find Settings component
            if (settingsComponent == null)
            {
                // First, try to find it as a child of ProblemDisplayScreen (preferred - uses local Settings window)
                Settings foundSettings = GetComponentInChildren<Settings>(true);
                if (foundSettings != null)
                {
                    settingsComponent = foundSettings;
                    Debug.Log("ProblemDisplayScreen: Auto-found Settings component in children (using local Settings window)");
                }
                else
                {
                    // Try to find it by name "SettingManager" (common name used in DifficultySelectionScreen)
                    GameObject settingManagerObj = GameObject.Find("SettingManager");
                    if (settingManagerObj != null)
                    {
                        foundSettings = settingManagerObj.GetComponent<Settings>();
                        if (foundSettings != null)
                        {
                            settingsComponent = foundSettings;
                            Debug.Log("ProblemDisplayScreen: Auto-found Settings component on SettingManager GameObject");
                        }
                    }
                }
                
                if (settingsComponent == null)
                {
                    // Try to find it in sibling screens (e.g., DifficultySelectionScreen's children)
                    Transform screensParent = transform.parent;
                    if (screensParent != null)
                    {
                        // Look for DifficultySelectionScreen and check its children
                        Transform difficultyScreen = screensParent.Find("DifficultySelectionScreen");
                        if (difficultyScreen != null)
                        {
                            foundSettings = difficultyScreen.GetComponentInChildren<Settings>(true);
                            if (foundSettings != null)
                            {
                                settingsComponent = foundSettings;
                                Debug.Log("ProblemDisplayScreen: Auto-found Settings component in DifficultySelectionScreen's children (fallback)");
                            }
                        }
                    }
                }
                
                if (settingsComponent == null)
                {
                    // Last resort: find any Settings component in the scene
                    foundSettings = FindFirstObjectByType<Settings>();
                    if (foundSettings != null)
                    {
                        settingsComponent = foundSettings;
                        Debug.Log("ProblemDisplayScreen: Auto-found Settings component anywhere in scene");
                    }
                }
                
                if (settingsComponent == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find Settings component! Please assign it manually in Inspector or ensure a Settings component exists in the scene.");
                }
            }
            
            // Auto-find Settings window UI elements if Settings component exists but window is not assigned
            if (settingsComponent != null && settingsComponent.settingsWindow == null)
            {
                // Try to find "SettingWindows" GameObject (the duplicated window in ProblemDisplayScreen)
                Transform settingWindowsTransform = transform.Find("SettingWindows");
                if (settingWindowsTransform != null)
                {
                    settingsComponent.settingsWindow = settingWindowsTransform.gameObject;
                    Debug.Log("ProblemDisplayScreen: Auto-found SettingWindows GameObject");
                    
                    // Auto-find Settings window background
                    if (settingsComponent.settingsWindowBg == null)
                    {
                        Transform bgTransform = settingWindowsTransform.Find("SettingBackground-01") ?? settingWindowsTransform.Find("SettingBackground");
                        if (bgTransform != null)
                        {
                            settingsComponent.settingsWindowBg = bgTransform.GetComponent<UITexture>();
                        }
                    }
                    
                    // Auto-find BGM button
                    if (settingsComponent.bgmButton == null)
                    {
                        Transform bgmTransform = settingWindowsTransform.Find("BGM-01") ?? settingWindowsTransform.Find("BGM");
                        if (bgmTransform != null)
                        {
                            settingsComponent.bgmButton = bgmTransform.GetComponent<UIButton>();
                        }
                    }
                    
                    // Auto-find SE button
                    if (settingsComponent.seButton == null)
                    {
                        Transform seTransform = settingWindowsTransform.Find("SoundEffect") ?? settingWindowsTransform.Find("SE");
                        if (seTransform != null)
                        {
                            settingsComponent.seButton = seTransform.GetComponent<UIButton>();
                        }
                    }
                    
                    // Auto-find BGM ON/OFF buttons
                    if (settingsComponent.bgmOnButton == null || settingsComponent.bgmOffButton == null)
                    {
                        Transform bgmTransform = settingWindowsTransform.Find("BGM-01") ?? settingWindowsTransform.Find("BGM");
                        if (bgmTransform != null)
                        {
                            if (settingsComponent.bgmOnButton == null)
                            {
                                Transform onTransform = bgmTransform.Find("ON-01") ?? bgmTransform.Find("ON");
                                if (onTransform != null)
                                {
                                    settingsComponent.bgmOnButton = onTransform.GetComponent<UIButton>();
                                }
                            }
                            if (settingsComponent.bgmOffButton == null)
                            {
                                Transform offTransform = bgmTransform.Find("OFF-01") ?? bgmTransform.Find("OFF");
                                if (offTransform != null)
                                {
                                    settingsComponent.bgmOffButton = offTransform.GetComponent<UIButton>();
                                }
                            }
                        }
                    }
                    
                    // Auto-find SE ON/OFF buttons
                    if (settingsComponent.seOnButton == null || settingsComponent.seOffButton == null)
                    {
                        Transform seTransform = settingWindowsTransform.Find("SoundEffect") ?? settingWindowsTransform.Find("SE");
                        if (seTransform != null)
                        {
                            if (settingsComponent.seOnButton == null)
                            {
                                Transform onTransform = seTransform.Find("ON-01") ?? seTransform.Find("ON");
                                if (onTransform != null)
                                {
                                    settingsComponent.seOnButton = onTransform.GetComponent<UIButton>();
                                }
                            }
                            if (settingsComponent.seOffButton == null)
                            {
                                Transform offTransform = seTransform.Find("OFF-01") ?? seTransform.Find("OFF");
                                if (offTransform != null)
                                {
                                    settingsComponent.seOffButton = offTransform.GetComponent<UIButton>();
                                }
                            }
                        }
                    }
                    
                    // Auto-find Confirm button
                    if (settingsComponent.confirmButton == null)
                    {
                        Transform confirmTransform = settingWindowsTransform.Find("Accept-01") ?? settingWindowsTransform.Find("Accept") ?? settingWindowsTransform.Find("Confirm");
                        if (confirmTransform != null)
                        {
                            settingsComponent.confirmButton = confirmTransform.GetComponent<UIButton>();
                        }
                    }
                    
                    // Auto-find Cancel button
                    if (settingsComponent.cancelButton == null)
                    {
                        Transform cancelTransform = settingWindowsTransform.Find("Cancel-01") ?? settingWindowsTransform.Find("Cancel");
                        if (cancelTransform != null)
                        {
                            settingsComponent.cancelButton = cancelTransform.GetComponent<UIButton>();
                        }
                    }
                }
            }
        }
        
        void AutoFindAnswerDialog()
            {
            // Auto-find AnswerDialog
            if (answerDialog == null)
                {
                Transform answerDialogTransform = transform.Find("AnswerDialog");
                if (answerDialogTransform != null)
                    {
                    answerDialog = answerDialogTransform.gameObject;
                }
            }
            
            if (answerDialog != null)
                    {
                // Auto-find Cancel button (No)
                if (answerCancelButton == null)
                {
                    Transform cancelTransform = answerDialog.transform.Find("Cancel-01");
                    if (cancelTransform != null)
                    {
                        answerCancelButton = cancelTransform.GetComponent<UIButton>();
                    }
                }
                
                // Auto-find Accept button (Yes)
                if (answerAcceptButton == null)
                {
                    Transform acceptTransform = answerDialog.transform.Find("Accept-01");
                    if (acceptTransform != null)
                    {
                        answerAcceptButton = acceptTransform.GetComponent<UIButton>();
                    }
                }
                
                // Auto-find Message label
                if (answerMessageLabel == null)
                {
                    Transform messageTransform = answerDialog.transform.Find("Message");
                    if (messageTransform != null)
                    {
                        answerMessageLabel = messageTransform.GetComponent<UILabel>();
                    }
                }
                
                // Hide dialog initially
                answerDialog.SetActive(false);
            }
        }
        
        void OnDisable()
        {
            // Clean up when screen is disabled
            ClearBoard();
            HideCursor();
        }
        
        void AutoFindUIElements()
        {
            // Auto-find ProblemTypeLabel UITexture
            if (problemTypeLabel == null)
            {
                Transform problemTypeLabelTransform = transform.Find("ProblemTypeLabel");
                if (problemTypeLabelTransform != null)
                {
                    problemTypeLabel = problemTypeLabelTransform.GetComponent<UITexture>();
                    if (problemTypeLabel != null)
                    {
                        Debug.Log("ProblemDisplayScreen: Auto-found problemTypeLabel (ProblemTypeLabel UITexture)");
                    }
                    else
                    {
                        // Try finding in children
                        UITexture[] textures = problemTypeLabelTransform.GetComponentsInChildren<UITexture>();
                        if (textures.Length > 0)
                        {
                            problemTypeLabel = textures[0];
                            Debug.Log($"ProblemDisplayScreen: Auto-found problemTypeLabel (UITexture on {textures[0].name})");
                        }
                    }
                }
                
                if (problemTypeLabel == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find problemTypeLabel! Please assign it manually in Inspector.");
                }
            }
            
            // Auto-find Window-01 UITexture
            if (window01 == null)
            {
                Transform window01Transform = transform.Find("Window-01");
                if (window01Transform != null)
                {
                    window01 = window01Transform.GetComponent<UITexture>();
                    if (window01 != null)
                    {
                        Debug.Log("ProblemDisplayScreen: Auto-found window01 (Window-01 UITexture)");
                    }
                    else
                    {
                        // Try finding in children
                        UITexture[] textures = window01Transform.GetComponentsInChildren<UITexture>();
                        if (textures.Length > 0)
                        {
                            window01 = textures[0];
                            Debug.Log($"ProblemDisplayScreen: Auto-found window01 (UITexture on {textures[0].name})");
                        }
                    }
                }
                
                if (window01 == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find window01! Please assign it manually in Inspector.");
                }
            }
            
            // Auto-find order-01 UILabel
            if (orderLabel == null)
            {
                Transform orderTransform = transform.Find("order-01");
                if (orderTransform == null)
                {
                    // Try finding in Window-01
                    Transform window01Transform = transform.Find("Window-01");
                    if (window01Transform != null)
                    {
                        orderTransform = window01Transform.Find("order-01");
                    }
                }
                
                // Try recursive search if still not found
                if (orderTransform == null)
                {
                    orderTransform = FindChildRecursive(transform, "order-01");
                }
                
                if (orderTransform != null)
                {
                    orderLabel = orderTransform.GetComponent<UILabel>();
                    if (orderLabel != null)
                    {
                        Debug.Log("ProblemDisplayScreen: Auto-found orderLabel (order-01 UILabel)");
                        // Ensure it's visible
                        orderLabel.gameObject.SetActive(true);
                        if (orderLabel.transform.parent != null)
                        {
                            orderLabel.transform.parent.gameObject.SetActive(true);
                        }
                    }
                }
                
                if (orderLabel == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find orderLabel! Please assign it manually in Inspector.");
                }
            }
            else
            {
                // Ensure assigned label is visible
                orderLabel.gameObject.SetActive(true);
                if (orderLabel.transform.parent != null)
                {
                    orderLabel.transform.parent.gameObject.SetActive(true);
                }
            }
            
            // Auto-find Description-01 UILabel (child of Window-01)
            if (descriptionLabel == null)
            {
                Transform window01Transform = transform.Find("Window-01");
                if (window01Transform != null)
                {
                    Transform descTransform = window01Transform.Find("Description-01");
                    if (descTransform == null)
                    {
                        // Try recursive search
                        descTransform = FindChildRecursive(window01Transform, "Description-01");
                    }
                    if (descTransform != null)
                    {
                        descriptionLabel = descTransform.GetComponent<UILabel>();
                        if (descriptionLabel != null)
                        {
                            Debug.Log("ProblemDisplayScreen: Auto-found descriptionLabel (Description-01 UILabel)");
                            // Configure for text wrapping
                            ConfigureLabelForWrapping(descriptionLabel);
                            // Ensure it's visible
                            descriptionLabel.gameObject.SetActive(true);
                            if (descriptionLabel.transform.parent != null)
                            {
                                descriptionLabel.transform.parent.gameObject.SetActive(true);
                            }
                        }
                    }
                }
                
                // Try recursive search from root if still not found
                if (descriptionLabel == null)
                {
                    Transform descTransform = FindChildRecursive(transform, "Description-01");
                    if (descTransform != null)
                    {
                        descriptionLabel = descTransform.GetComponent<UILabel>();
                        if (descriptionLabel != null)
                        {
                            Debug.Log("ProblemDisplayScreen: Auto-found descriptionLabel (Description-01 UILabel) via recursive search");
                            // Configure for text wrapping
                            ConfigureLabelForWrapping(descriptionLabel);
                            descriptionLabel.gameObject.SetActive(true);
                            if (descriptionLabel.transform.parent != null)
                            {
                                descriptionLabel.transform.parent.gameObject.SetActive(true);
                            }
                        }
                    }
                }
                
                if (descriptionLabel == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find descriptionLabel! Please assign it manually in Inspector.");
                }
            }
            
            // Auto-find Number-01 UILabel (child of Window-01)
            if (numberLabel == null)
            {
                Transform window01Transform = transform.Find("Window-01");
                if (window01Transform != null)
                {
                    Transform numberTransform = window01Transform.Find("Number-01");
                    if (numberTransform == null)
                    {
                        // Try recursive search
                        numberTransform = FindChildRecursive(window01Transform, "Number-01");
                    }
                    if (numberTransform != null)
                    {
                        numberLabel = numberTransform.GetComponent<UILabel>();
                        if (numberLabel != null)
                        {
                            Debug.Log("ProblemDisplayScreen: Auto-found numberLabel (Number-01 UILabel)");
                            // Set font if available
                            Font numberFont = Resources.Load<Font>("TT-MaruFoPro-Heavy");
                            if (numberFont != null)
                            {
                                numberLabel.trueTypeFont = numberFont;
                                Debug.Log("ProblemDisplayScreen: Set numberLabel font to TT-MaruFoPro-Heavy");
                            }
                            else
                            {
                                Debug.LogWarning("ProblemDisplayScreen: Could not load font TT-MaruFoPro-Heavy.ttf. Please ensure it's in Resources folder.");
                            }
                            // Set font size to 90px and right alignment
                            numberLabel.fontSize = 90;
                            // Set overflow to ClampContent so alignment works properly (not ResizeHeight)
                            numberLabel.overflowMethod = UILabel.Overflow.ClampContent;
                            // Explicitly set alignment (not Automatic) to ensure it works
                            // Note: Setting alignment automatically calls ProcessAndRequest() internally
                            numberLabel.alignment = NGUIText.Alignment.Right;
                            // Ensure label has a width set (required for alignment to work)
                            // Width should accommodate 3-digit numbers (e.g., 180) with 90px font
                            if (numberLabel.width <= 0)
                            {
                                numberLabel.width = 300; // Set a default width to fit 3-digit numbers
                            }
                            else if (numberLabel.width < 300)
                            {
                                // If width is set but too small, increase it to fit 3-digit numbers
                                numberLabel.width = 300;
                            }
                            // Ensure it's visible
                            numberLabel.gameObject.SetActive(true);
                            if (numberLabel.transform.parent != null)
                            {
                                numberLabel.transform.parent.gameObject.SetActive(true);
                            }
                        }
                    }
                }
                
                if (numberLabel == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find numberLabel! Please assign it manually in Inspector.");
                }
            }
            
            // Auto-find TotalNumber-01 UILabel (child of Window-01) - total problem number
            if (totalNumberLabel == null)
            {
                Transform window01Transform = transform.Find("Window-01");
                if (window01Transform != null)
                {
                    Transform totalNumberTransform = window01Transform.Find("TotalNumber-01");
                    if (totalNumberTransform == null)
                    {
                        // Try recursive search
                        totalNumberTransform = FindChildRecursive(window01Transform, "TotalNumber-01");
                    }
                    if (totalNumberTransform != null)
                    {
                        totalNumberLabel = totalNumberTransform.GetComponent<UILabel>();
                        if (totalNumberLabel != null)
                        {
                            Debug.Log("ProblemDisplayScreen: Auto-found totalNumberLabel (TotalNumber-01 UILabel)");
                            // Set font if available
                            Font numberFont = Resources.Load<Font>("TT-MaruFoPro-Heavy");
                            if (numberFont != null)
                            {
                                totalNumberLabel.trueTypeFont = numberFont;
                                Debug.Log("ProblemDisplayScreen: Set totalNumberLabel font to TT-MaruFoPro-Heavy");
                            }
                            else
                            {
                                Debug.LogWarning("ProblemDisplayScreen: Could not load font TT-MaruFoPro-Heavy.ttf. Please ensure it's in Resources folder.");
                            }
                            // Set font size to 48px and left alignment
                            totalNumberLabel.fontSize = 48;
                            // Set overflow to ClampContent so alignment works properly (not ResizeHeight)
                            totalNumberLabel.overflowMethod = UILabel.Overflow.ClampContent;
                            // Explicitly set alignment (not Automatic) to ensure it works
                            // Note: Setting alignment automatically calls ProcessAndRequest() internally
                            totalNumberLabel.alignment = NGUIText.Alignment.Left;
                            // Ensure label has a width set (required for alignment to work)
                            if (totalNumberLabel.width <= 0)
                            {
                                totalNumberLabel.width = 200; // Set a default width if not set
                            }
                            // Ensure it's visible
                            totalNumberLabel.gameObject.SetActive(true);
                            if (totalNumberLabel.transform.parent != null)
                            {
                                totalNumberLabel.transform.parent.gameObject.SetActive(true);
                            }
                        }
                    }
                }
                
                if (totalNumberLabel == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find totalNumberLabel! Please assign it manually in Inspector.");
                }
            }
            
            if (descriptionLabel != null)
            {
                // Configure for text wrapping
                ConfigureLabelForWrapping(descriptionLabel);
                // Ensure assigned label is visible
                descriptionLabel.gameObject.SetActive(true);
                if (descriptionLabel.transform.parent != null)
                {
                    descriptionLabel.transform.parent.gameObject.SetActive(true);
                }
            }
            
            // Auto-find Board GameObjects (Board-01 through Board-05)
            for (int i = 0; i < boards.Length; i++)
            {
                if (boards[i] == null)
                {
                    string boardName = $"Board-{(i + 1):D2}";
                    Transform boardTransform = transform.Find(boardName);
                    if (boardTransform != null)
                    {
                        boards[i] = boardTransform.gameObject;
                        }
                }
            }
            
            // Auto-find boardImage UITexture from the active board (or first available board)
            if (boardImage == null)
            {
                for (int i = 0; i < boards.Length; i++)
                {
                    if (boards[i] != null)
                    {
                        // First try: find UITexture directly on the board GameObject
                        boardImage = boards[i].GetComponent<UITexture>();
                        if (boardImage != null)
                        {
                            Debug.Log($"ProblemDisplayScreen: Auto-found boardImage from {boards[i].name} (UITexture component)");
                            break;
                        }
                        
                        // Second try: find UITexture in children
                        UITexture[] textures = boards[i].GetComponentsInChildren<UITexture>();
                        if (textures.Length > 0)
                        {
                            boardImage = textures[0];
                            Debug.Log($"ProblemDisplayScreen: Auto-found boardImage from {boards[i].name} children (UITexture: {textures[0].name})");
                            break;
                        }
                    }
                }
                
                if (boardImage == null)
                {
                    Debug.LogWarning("ProblemDisplayScreen: Could not auto-find boardImage UITexture! Please assign it manually in Inspector.");
                }
            }
            
            // Auto-find Menu window buttons
            if (menuObject != null)
            {
                // GoToProblemList button
                if (menuGoToProblemListButton == null)
                {
                    Transform btnTransform = menuObject.transform.Find("GoToProblemList-01") ?? menuObject.transform.Find("GoToProblemList");
                    if (btnTransform != null)
                    {
                        menuGoToProblemListButton = btnTransform.GetComponent<UIButton>();
                    }
                }
                
                // GoToProblemTypeSelection button
                if (menuGoToProblemTypeSelectionButton == null)
                {
                    Transform btnTransform = menuObject.transform.Find("GoToProblemTypeSelection-01") ?? menuObject.transform.Find("GoToProblemTypeSelection");
                    if (btnTransform != null)
                    {
                        menuGoToProblemTypeSelectionButton = btnTransform.GetComponent<UIButton>();
                    }
                }
                
                // GoToDifficultySelection button
                if (menuGoToDifficultySelectionButton == null)
                {
                    Transform btnTransform = menuObject.transform.Find("GoToDifficultySelection-01") ?? menuObject.transform.Find("GoToDifficultySelection");
                    if (btnTransform != null)
                    {
                        menuGoToDifficultySelectionButton = btnTransform.GetComponent<UIButton>();
                    }
                }
                
                // Settings button
                if (menuSettingsButton == null)
                {
                    Transform btnTransform = menuObject.transform.Find("Settings-01") ?? menuObject.transform.Find("Settings");
                    if (btnTransform != null)
                    {
                        menuSettingsButton = btnTransform.GetComponent<UIButton>();
                    }
                }
                
                // Cancel button
                if (menuCancelButton == null)
                {
                    Transform btnTransform = menuObject.transform.Find("Cancel-01") ?? menuObject.transform.Find("Cancel");
                    if (btnTransform != null)
                    {
                        menuCancelButton = btnTransform.GetComponent<UIButton>();
                    }
                }
                
                // Initialize menu buttons array (excluding Cancel)
                if (menuButtons == null || menuButtons.Length == 0)
                {
                    menuButtons = new UIButton[4];
                    menuButtons[0] = menuGoToProblemListButton;
                    menuButtons[1] = menuGoToProblemTypeSelectionButton;
                    menuButtons[2] = menuGoToDifficultySelectionButton;
                    menuButtons[3] = menuSettingsButton;
                }
            }
        }
        
        /// <summary>
        /// Recursively searches for a child Transform by name
        /// </summary>
        Transform FindChildRecursive(Transform parent, string name)
        {
            if (parent == null) return null;
            
            // Check direct children first
            Transform found = parent.Find(name);
            if (found != null) return found;
            
            // Recursively search children
            for (int i = 0; i < parent.childCount; i++)
            {
                found = FindChildRecursive(parent.GetChild(i), name);
                if (found != null) return found;
            }
            
            return null;
        }

        void SetupButtons()
        {
            // Decision-01 button (A) - SelectContainer mode
            if (decisionButton != null)
            {
                EnsureButtonHasCollider(decisionButton);
                UIEventListener decisionListener = UIEventListener.Get(decisionButton.gameObject);
                if (decisionListener != null)
                {
                    decisionListener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Decision button!");
                        OnDecisionButton();
                    };
                }
                decisionButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Decision button!");
                    OnDecisionButton();
                });
                decisionButton.onClick.Add(onClickDelegate);
            }
            
            // PrevProblem-01 button (L) - SelectContainer mode
            if (previousButton != null)
            {
                EnsureButtonHasCollider(previousButton);
                UIEventListener prevListener = UIEventListener.Get(previousButton.gameObject);
                if (prevListener != null)
                {
                    prevListener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Previous button!");
                        OnPreviousProblem();
                    };
                }
                previousButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Previous button!");
                    OnPreviousProblem();
                });
                previousButton.onClick.Add(onClickDelegate);
            }

            // NextProblem-01 button (R) - SelectContainer mode
            if (nextButton != null)
            {
                EnsureButtonHasCollider(nextButton);
                UIEventListener nextListener = UIEventListener.Get(nextButton.gameObject);
                if (nextListener != null)
                {
                    nextListener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Next button!");
                        OnNextProblem();
                    };
                }
                nextButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Next button!");
                    OnNextProblem();
                });
                nextButton.onClick.Add(onClickDelegate);
            }

            // ProblemList-01 button (Y) - SelectContainer mode
            if (listButton != null)
            {
                EnsureButtonHasCollider(listButton);
                UIEventListener listListener = UIEventListener.Get(listButton.gameObject);
                if (listListener != null)
                {
                    listListener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on List button!");
                        OnListButton();
                    };
                }
                listButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on List button!");
                    OnListButton();
                });
                listButton.onClick.Add(onClickDelegate);
            }
            
            // OK button in Window-02
            if (okButton != null)
            {
                EnsureButtonHasCollider(okButton);
                UIEventListener okListener = UIEventListener.Get(okButton.gameObject);
                if (okListener != null)
                {
                    okListener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on OK button!");
                        OnOkButton();
                    };
                }
                okButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on OK button!");
                    OnOkButton();
                });
                okButton.onClick.Add(onClickDelegate);
            }
            
            // Setup GamePlayButton mode buttons
            SetupGamePlayButtonHandlers();
            
            // Setup Review mode buttons
            SetupReviewButtonHandlers();
            
            // Setup Answer dialog buttons
            SetupAnswerDialogHandlers();
            
            // Setup board image click and hover handlers for stone placement and cursor tracking
            // Try to get boardImage from the currently active board if it's not set
            if (boardImage == null && currentProblemData != null)
            {
                int boardIndex = currentProblemData.boardType - 1;
                if (boardIndex >= 0 && boardIndex < boards.Length && boards[boardIndex] != null)
            {
                    boardImage = boards[boardIndex].GetComponent<UITexture>();
                    if (boardImage == null)
                    {
                        UITexture[] textures = boards[boardIndex].GetComponentsInChildren<UITexture>();
                        if (textures.Length > 0)
                        {
                            boardImage = textures[0];
                        }
                    }
                }
            }
            
            if (boardImage != null)
            {
                EnsureImageHasCollider(boardImage);
                UIEventListener boardListener = UIEventListener.Get(boardImage.gameObject);
                if (boardListener != null)
                {
                    boardListener.onClick = (go) => OnBoardImageClicked();
                    boardListener.onHover = (go, isOver) => OnBoardImageHover(go, isOver);
                }
                else
                {
                    Debug.LogError($"ProblemDisplayScreen: Failed to get UIEventListener for board image {boardImage.name}!");
                }
            }
            else
            {
                Debug.LogError("ProblemDisplayScreen: boardImage is null in SetupButtons! Cannot set up hover handler.");
            }
            
            // Setup Menu window buttons
            SetupMenuButtonHandlers();
            
            // Initialize UI state
            if (selectContainer != null)
            {
                selectContainer.SetActive(true);
            }
            if (gamePlayButton != null)
            {
                gamePlayButton.SetActive(false);
            }
            if (window02 != null)
            {
                window02.SetActive(false);
            }
            if (solved01 != null)
            {
                solved01.SetActive(false);
            }
            
            // Ensure menu is closed initially
            if (menuObject != null)
            {
                menuObject.SetActive(false);
            }
            isMenuOpen = false;
        }
        
        /// <summary>
        /// Setup GamePlayButton mode button handlers
        /// </summary>
        void SetupGamePlayButtonHandlers()
        {
            // Back/Undo button (B)
            if (backButton != null)
            {
                EnsureButtonHasCollider(backButton);
                UIEventListener listener = UIEventListener.Get(backButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Back button!");
                        OnBackButton();
                    };
                }
                backButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Back button!");
                    OnBackButton();
                });
                backButton.onClick.Add(onClickDelegate);
            }
            
            // SelectProblem button (Y)
            if (selectProblemButton != null)
            {
                EnsureButtonHasCollider(selectProblemButton);
                UIEventListener listener = UIEventListener.Get(selectProblemButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on SelectProblem button!");
                        OnSelectProblemButton();
                    };
                }
                selectProblemButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on SelectProblem button!");
                    OnSelectProblemButton();
                });
                selectProblemButton.onClick.Add(onClickDelegate);
            }
            
            // Review button (R)
            if (reviewButton != null)
            {
                EnsureButtonHasCollider(reviewButton);
                UIEventListener listener = UIEventListener.Get(reviewButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Review button!");
                        OnReviewButton();
                    };
                }
                reviewButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Review button!");
                    OnReviewButton();
                });
                reviewButton.onClick.Add(onClickDelegate);
            }
            
            // Restart button (L)
            if (restartButton != null)
            {
                EnsureButtonHasCollider(restartButton);
                UIEventListener listener = UIEventListener.Get(restartButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Restart button!");
                        OnRestartButton();
                    };
                }
                restartButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Restart button!");
                    OnRestartButton();
                });
                restartButton.onClick.Add(onClickDelegate);
            }
            
            // ShowAnswer button (X)
            if (showAnswerButton != null)
            {
                EnsureButtonHasCollider(showAnswerButton);
                UIEventListener listener = UIEventListener.Get(showAnswerButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on ShowAnswer button!");
                        OnShowAnswerButton();
                    };
                }
                showAnswerButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on ShowAnswer button!");
                    OnShowAnswerButton();
                });
                showAnswerButton.onClick.Add(onClickDelegate);
            }
            
            // Menu button (+)
            if (menuButton != null)
            {
                EnsureButtonHasCollider(menuButton);
                UIEventListener listener = UIEventListener.Get(menuButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Menu button!");
                        OnMenuButton();
                    };
                }
                menuButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Menu button!");
                    OnMenuButton();
                });
                menuButton.onClick.Add(onClickDelegate);
            }
        }
        
        /// <summary>
        /// Setup Review mode button handlers
        /// </summary>
        void SetupReviewButtonHandlers()
        {
            // Review Back button (B)
            if (reviewBackButton != null)
            {
                EnsureButtonHasCollider(reviewBackButton);
                UIEventListener listener = UIEventListener.Get(reviewBackButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Review Back button!");
                        OnReviewBackButton();
                    };
                }
                reviewBackButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Review Back button!");
                    OnReviewBackButton();
                });
                reviewBackButton.onClick.Add(onClickDelegate);
            }
            
            // Review Restart button (L)
            if (reviewRestartButton != null)
            {
                EnsureButtonHasCollider(reviewRestartButton);
                UIEventListener listener = UIEventListener.Get(reviewRestartButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Review Restart button!");
                        OnReviewRestart();
                    };
                }
                reviewRestartButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Review Restart button!");
                    OnReviewRestart();
                });
                reviewRestartButton.onClick.Add(onClickDelegate);
            }
            
            // Review Return button (R)
            if (reviewReturnPlayModeButton != null)
            {
                EnsureButtonHasCollider(reviewReturnPlayModeButton);
                UIEventListener listener = UIEventListener.Get(reviewReturnPlayModeButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Review Return button!");
                        OnReviewReturnToGameplay();
                    };
                }
                reviewReturnPlayModeButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED (EventDelegate) on Review Return button!");
                    OnReviewReturnToGameplay();
                });
                reviewReturnPlayModeButton.onClick.Add(onClickDelegate);
            }
        }
        
        /// <summary>
        /// Setup Answer dialog button handlers
        /// </summary>
        void SetupAnswerDialogHandlers()
        {
            // Answer Cancel button (No)
            if (answerCancelButton != null)
            {
                EnsureButtonHasCollider(answerCancelButton);
                UIEventListener listener = UIEventListener.Get(answerCancelButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        // Show confirmed state briefly, then cancel
                        StartCoroutine(OnAnswerCancelButtonClicked());
                    };
                    // listener.onHover = (go, isOver) => {
                    //     OnAnswerButtonHover(0, isOver); // 0 = Cancel button
                    // };
                }
                answerCancelButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    StartCoroutine(OnAnswerCancelButtonClicked());
                });
                answerCancelButton.onClick.Add(onClickDelegate);
            }
            
            // Answer Accept button (Yes)
            if (answerAcceptButton != null)
            {
                EnsureButtonHasCollider(answerAcceptButton);
                UIEventListener listener = UIEventListener.Get(answerAcceptButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        // Show confirmed state briefly, then accept
                        StartCoroutine(OnAnswerAcceptButtonClicked());
                    };
                    // listener.onHover = (go, isOver) => {
                    //     OnAnswerButtonHover(1, isOver); // 1 = Accept button
                    // };
                }
                answerAcceptButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    StartCoroutine(OnAnswerAcceptButtonClicked());
                });
                answerAcceptButton.onClick.Add(onClickDelegate);
            }
        }
        
        /// <summary>
        /// Handle mouse hover on answer dialog buttons
        /// </summary>
        // void OnAnswerButtonHover(int buttonIndex, bool isOver)
        // {
        //     if (!isAnswerDialogOpen) return;
            
        //     if (isOver)
        //     {
        //         // When mouse hovers, set as hovered button and update selection
        //         answerHoveredButton = buttonIndex;
        //         answerSelectedButton = buttonIndex; // Remember this as the selected button
        //     }
        //     else
        //     {
        //         // When mouse leaves, clear hover state but keep answerSelectedButton
        //         // This way the last hovered button remains selected
        //         answerHoveredButton = -1;
        //     }
            
        //     // Update button visuals
        //     UpdateAnswerDialogButtons();
        // }
        
        /// <summary>
        /// Handle Cancel button click with visual feedback
        /// </summary>
        IEnumerator OnAnswerCancelButtonClicked()
        {
            // Show confirmed state
            answerSelectedButton = 0; // Set to cancel for confirmed state
            answerHoveredButton = -1; // Clear hover
            UpdateAnswerDialogButtons(true);
            
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }
            
            yield return new WaitForSeconds(0.1f);
            
            CloseAnswerDialog(false);
        }
        
        /// <summary>
        /// Handle Accept button click with visual feedback
        /// </summary>
        IEnumerator OnAnswerAcceptButtonClicked()
        {
            // Show confirmed state
            answerSelectedButton = 1; // Set to accept for confirmed state
            answerHoveredButton = -1; // Clear hover
            UpdateAnswerDialogButtons(true);
            
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }
            
            yield return new WaitForSeconds(0.1f);
            
            CloseAnswerDialog(true);
        }
        
        /// <summary>
        /// Setup Menu window button handlers
        /// </summary>
        void SetupMenuButtonHandlers()
        {
            // Menu GoToProblemList button
            if (menuGoToProblemListButton != null)
            {
                EnsureButtonHasCollider(menuGoToProblemListButton);
                UIEventListener listener = UIEventListener.Get(menuGoToProblemListButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        selectedMenuButtonIndex = 0;
                        ConfirmMenuButton();
                    };
                    // listener.onHover = (go, isOver) => {
                    //     OnMenuButtonHover(0, isOver); // 0 = GoToProblemList
                    // };
                }
                menuGoToProblemListButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    selectedMenuButtonIndex = 0;
                    ConfirmMenuButton();
                });
                menuGoToProblemListButton.onClick.Add(onClickDelegate);
            }
            
            // Menu GoToProblemTypeSelection button
            if (menuGoToProblemTypeSelectionButton != null)
            {
                EnsureButtonHasCollider(menuGoToProblemTypeSelectionButton);
                UIEventListener listener = UIEventListener.Get(menuGoToProblemTypeSelectionButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        selectedMenuButtonIndex = 1;
                        ConfirmMenuButton();
                    };
                    // listener.onHover = (go, isOver) => {
                    //     OnMenuButtonHover(1, isOver); // 1 = GoToProblemTypeSelection
                    // };
                }
                menuGoToProblemTypeSelectionButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    selectedMenuButtonIndex = 1;
                    ConfirmMenuButton();
                });
                menuGoToProblemTypeSelectionButton.onClick.Add(onClickDelegate);
            }
            
            // Menu GoToDifficultySelection button
            if (menuGoToDifficultySelectionButton != null)
            {
                EnsureButtonHasCollider(menuGoToDifficultySelectionButton);
                UIEventListener listener = UIEventListener.Get(menuGoToDifficultySelectionButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        selectedMenuButtonIndex = 2;
                        ConfirmMenuButton();
                    };
                    // listener.onHover = (go, isOver) => {
                    //     OnMenuButtonHover(2, isOver); // 2 = GoToDifficultySelection
                    // };
                }
                menuGoToDifficultySelectionButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    selectedMenuButtonIndex = 2;
                    ConfirmMenuButton();
                });
                menuGoToDifficultySelectionButton.onClick.Add(onClickDelegate);
            }
            
            // Menu Settings button
            if (menuSettingsButton != null)
            {
                EnsureButtonHasCollider(menuSettingsButton);
                UIEventListener listener = UIEventListener.Get(menuSettingsButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        selectedMenuButtonIndex = 3;
                        ConfirmMenuButton();
                    };
                    // listener.onHover = (go, isOver) => {
                    //     OnMenuButtonHover(3, isOver); // 3 = Settings
                    // };
                }
                menuSettingsButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    selectedMenuButtonIndex = 3;
                    ConfirmMenuButton();
                });
                menuSettingsButton.onClick.Add(onClickDelegate);
            }
            
            // Menu Cancel button
            if (menuCancelButton != null)
            {
                EnsureButtonHasCollider(menuCancelButton);
                UIEventListener listener = UIEventListener.Get(menuCancelButton.gameObject);
                if (listener != null)
                {
                    listener.onClick = (go) => {
                        Debug.Log("ProblemDisplayScreen: ✓✓✓ MOUSE CLICKED on Menu Cancel button!");
                        OnMenuCancelButton();
                    };
                }
                menuCancelButton.onClick.Clear();
                EventDelegate onClickDelegate = new EventDelegate(() => {
                    OnMenuCancelButton();
                });
                menuCancelButton.onClick.Add(onClickDelegate);
            }
        }
        
        void OnDecisionButton()
        {
            Debug.Log("ProblemDisplayScreen: OnDecisionButton called");
            
            if (isConfirming)
            {
                Debug.LogWarning("ProblemDisplayScreen: OnDecisionButton - isConfirming is true, returning early");
                return;
            }
            
            isConfirming = true;
            StartCoroutine(OnDecisionButtonDelayed());
        }
        
        IEnumerator OnDecisionButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }
            
            // Change button texture to confirmed first (only if button exists)
            if (decisionButton != null)
            {
                SetButtonTexture(decisionButton, decisionButtonConfirmed);
            }
            else
            {
                Debug.LogWarning("ProblemDisplayScreen: decisionButton is null, skipping texture change");
            }
            
            // Wait 0.1 seconds for visual feedback
            yield return new WaitForSeconds(0.1f);
            
            // Show GamePlayButton, hide SelectContainer
            if (selectContainer != null)
            {
                Debug.Log("ProblemDisplayScreen: Hiding SelectContainer");
                selectContainer.SetActive(false);
            }
            else
            {
                Debug.LogWarning("ProblemDisplayScreen: selectContainer is null!");
            }
            
            if (gamePlayButton != null)
            {
                Debug.Log("ProblemDisplayScreen: Showing GamePlayButton");
                gamePlayButton.SetActive(true);
            }
            else
            {
                Debug.LogWarning("ProblemDisplayScreen: gamePlayButton is null!");
            }
            
            // Reset GF5 gameplay state when entering gameplay mode
            ResetGF5State();
            
            // Clear move history when entering gameplay mode
            playerMoveHistory.Clear();
            allPlacedStones.Clear();
            currentMoveNumber = 1;
            
            // Show cursor and enter gameplay mode
            isGamePlayMode = true;
            isReviewMode = false;
            ShowCursor();
            
            // Initialize back button state (disabled at first)
            UpdateBackButtonState();
            
            // Reset button texture to normal after action completes
            ResetButtonTexture(decisionButton, decisionButtonNormal);
            
            yield return new WaitForSeconds(0.1f);
            isConfirming = false;
        }
        
        void ShowCursor()
        {
            // Hide previous cursor if any
            if (currentCursor != null)
            {
                currentCursor.SetActive(false);
                currentCursor = null;
            }
            
            if (currentProblemData == null) return;
            
            int boardIndex = currentProblemData.boardType - 1; // Convert 1-5 to 0-4
            if (boardIndex < 0 || boardIndex >= cursorPrefabs.Length || cursorPrefabs[boardIndex] == null)
            {
                Debug.LogWarning($"ProblemDisplayScreen: Cursor prefab not assigned for board type {currentProblemData.boardType}!");
                return;
            }
            
            if (boardIndex < 0 || boardIndex >= boards.Length || boards[boardIndex] == null)
            {
                Debug.LogWarning($"ProblemDisplayScreen: Board not found for board type {currentProblemData.boardType}!");
                return;
            }
            
            GameObject board = boards[boardIndex];
            GameObject cursorPrefab = cursorPrefabs[boardIndex];
            
            // Reset cursor position to start
            cursorPosition = new Vector2(CURSOR_START_X, CURSOR_START_Y);
            
            // Instantiate cursor as child of the active board
            currentCursor = NGUITools.AddChild(board, cursorPrefab);
            if (currentCursor == null || currentCursor == cursorPrefab)
            {
                // Fallback to GameObject.Instantiate
                currentCursor = GameObject.Instantiate(cursorPrefab, board.transform);
            }
            
            if (currentCursor != null)
            {
                currentCursor.transform.localPosition = new Vector3(cursorPosition.x, cursorPosition.y, 0f);
                currentCursor.transform.localRotation = Quaternion.identity;
                currentCursor.SetActive(true);
                
                // Set cursor to normal texture
                SetCursorTexture(true); // true = normal
                
            }
        }
        
        void HideCursor()
        {
            if (currentCursor != null)
            {
                currentCursor.SetActive(false);
                currentCursor = null;
            }
            isGamePlayMode = false;
        }
        
        void MoveCursor(KEYS direction)
        {
            if (!isGamePlayMode || currentCursor == null || currentProblemData == null) return;
            
            // Determine movement step based on board type
            float step = (currentProblemData.boardType == 1) ? CURSOR_STEP_BOARD01 : CURSOR_STEP_OTHER;
            
            Vector2 newPosition = cursorPosition;
            
            switch (direction)
            {
                case KEYS.UP:
                    newPosition.y += step; // Move up (increase Y)
                    if (newPosition.y > CURSOR_MAX_Y)
                        newPosition.y = CURSOR_MIN_Y; // Wrap to bottom
                    break;
                case KEYS.DOWN:
                    newPosition.y -= step; // Move down (decrease Y)
                    if (newPosition.y < CURSOR_MIN_Y)
                        newPosition.y = CURSOR_MAX_Y; // Wrap to top
                    break;
                case KEYS.LEFT:
                    newPosition.x -= step; // Move left (decrease X)
                    if (newPosition.x < CURSOR_MIN_X)
                        newPosition.x = CURSOR_MAX_X; // Wrap to right
                    break;
                case KEYS.RIGHT:
                    newPosition.x += step; // Move right (increase X)
                    if (newPosition.x > CURSOR_MAX_X)
                        newPosition.x = CURSOR_MIN_X; // Wrap to left
                    break;
            }
            
            // Update cursor position
            cursorPosition = newPosition;
            
            // Update cursor GameObject position
            if (currentCursor != null)
            {
                currentCursor.transform.localPosition = new Vector3(cursorPosition.x, cursorPosition.y, 0f);
                
                // Change cursor texture to confirmed
                SetCursorTexture(false); // false = confirmed
                
                // Reset to normal texture after 0.3s delay
                StartCoroutine(ResetCursorTextureAfterDelay());
            }
            
            // Play cursor movement sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
        }
        
        /// <summary>
        /// Handle mouse hover over board image - update cursor to follow mouse
        /// </summary>
        /// <summary>
        /// Handle mouse hover over board image - track hover state for continuous updates
        /// </summary>
        void OnBoardImageHover(GameObject go, bool isOver)
        {
            // Don't handle hover if dialog or menu is open (modal behavior)
            if (isAnswerDialogOpen || isMenuOpen || isConfirming) return;
            
            // Only handle hover in gameplay mode (both normal and review mode)
            if (!isGamePlayMode || currentProblemData == null || boardImage == null) return;
            
            isMouseOverBoard = isOver;
            
            if (isOver)
            {
                // Immediately update cursor position when mouse enters board
                UpdateCursorFromMousePosition();
            }
        }
        
        /// <summary>
        /// Convert mouse position to nearest valid cursor position based on board type
        /// </summary>
        Vector2 SnapMousePositionToValidCursorPosition(Vector2 mouseLocalPos)
        {
            if (currentProblemData == null) return mouseLocalPos;
            
            // Clamp to bounds first
            mouseLocalPos.x = Mathf.Clamp(mouseLocalPos.x, CURSOR_MIN_X, CURSOR_MAX_X);
            mouseLocalPos.y = Mathf.Clamp(mouseLocalPos.y, CURSOR_MIN_Y, CURSOR_MAX_Y);
            
            int boardType = currentProblemData.boardType;
            float step;
            int xMin = 0, xMax = 19, yMin = 0, yMax = 19;
            
            // Determine step size and valid coordinate ranges based on board type
            switch (boardType)
            {
                case 1: // Board-01: step = 52f, full board (0-19)
                    step = CURSOR_STEP_BOARD01;
                    break;
                case 2: // Board-02: step = 78f, full board (0-19)
                    step = CURSOR_STEP_OTHER;
                    break;
                case 3: // Board-03: step = 78f, x offset +6 (6-19), y (0-19)
                    step = CURSOR_STEP_OTHER;
                    xMin = 6;
                    break;
                case 4: // Board-04: step = 78f, x offset +6 (6-19), y offset +6 (6-19)
                    step = CURSOR_STEP_OTHER;
                    xMin = 6;
                    yMin = 6;
                    break;
                case 5: // Board-05: step = 78f, x (0-19), y offset +6 (6-19)
                    step = CURSOR_STEP_OTHER;
                    yMin = 6;
                    break;
                default:
                    step = CURSOR_STEP_OTHER;
                    break;
            }
            
            // Convert mouse position to grid coordinates (using same formulas as GetPositionFromCursor)
            int x, y;
            switch (boardType)
            {
                case 1:
                    x = Mathf.RoundToInt((mouseLocalPos.x + 468f) / 52f);
                    y = Mathf.RoundToInt((468f - mouseLocalPos.y) / 52f);
                    break;
                case 2:
                    x = Mathf.RoundToInt((mouseLocalPos.x + 468f) / 78f);
                    y = Mathf.RoundToInt((468f - mouseLocalPos.y) / 78f);
                    break;
                case 3:
                    x = Mathf.RoundToInt((mouseLocalPos.x + 468f) / 78f) + 6;
                    y = Mathf.RoundToInt((468f - mouseLocalPos.y) / 78f);
                    break;
                case 4:
                    x = Mathf.RoundToInt((mouseLocalPos.x + 468f) / 78f) + 6;
                    y = Mathf.RoundToInt((468f - mouseLocalPos.y) / 78f) + 6;
                    break;
                case 5:
                    x = Mathf.RoundToInt((mouseLocalPos.x + 468f) / 78f);
                    y = Mathf.RoundToInt((468f - mouseLocalPos.y) / 78f) + 6;
                    break;
                default:
                    x = Mathf.RoundToInt((mouseLocalPos.x + 468f) / step);
                    y = Mathf.RoundToInt((468f - mouseLocalPos.y) / step);
                    break;
            }
            
            // Clamp to valid grid range
            x = Mathf.Clamp(x, xMin, xMax);
            y = Mathf.Clamp(y, yMin, yMax);
            
            // Convert back to local position (reverse of GetPositionFromCursor formulas)
            Vector2 snappedPos;
            switch (boardType)
            {
                case 1:
                    snappedPos.x = -468f + x * 52f;
                    snappedPos.y = 468f - y * 52f;
                    break;
                case 2:
                    snappedPos.x = -468f + x * 78f;
                    snappedPos.y = 468f - y * 78f;
                    break;
                case 3:
                    snappedPos.x = -468f + (x - 6) * 78f;
                    snappedPos.y = 468f - y * 78f;
                    break;
                case 4:
                    snappedPos.x = -468f + (x - 6) * 78f;
                    snappedPos.y = 468f - (y - 6) * 78f;
                    break;
                case 5:
                    snappedPos.x = -468f + x * 78f;
                    snappedPos.y = 468f - (y - 6) * 78f;
                    break;
                default:
                    snappedPos.x = -468f + x * step;
                    snappedPos.y = 468f - y * step;
                    break;
            }
            
            return snappedPos;
        }
        
        /// <summary>
        /// Update cursor position from current mouse position
        /// Uses UICamera's raycast hit information for accurate positioning
        /// </summary>
        void UpdateCursorFromMousePosition()
        {
            if (boardImage == null || currentProblemData == null) return;
            
            // Get the UICamera for this layer
            UICamera uiCam = UICamera.FindCameraForLayer(boardImage.gameObject.layer);
            if (uiCam == null || uiCam.cachedCamera == null) return;
            
            Vector3 localPos;
            Vector3 mouseScreenPos = Input.mousePosition;
            Camera cam = uiCam.cachedCamera;
            
            // Try to use UICamera's lastWorldPosition if available (from raycast)
            // This is more accurate as it uses the actual hit point
            if (UICamera.lastWorldPosition != Vector3.zero)
            {
                // Check if the hit object is the board image
                Collider hitCollider = UICamera.lastHit.collider;
                if (hitCollider != null && (hitCollider.gameObject == boardImage.gameObject || hitCollider.transform.IsChildOf(boardImage.transform)))
                {
                    // Use the hit point directly
                    localPos = boardImage.transform.InverseTransformPoint(UICamera.lastWorldPosition);
                }
                else
                {
                    // Fallback to viewport conversion
                    localPos = ConvertScreenToLocalPosition(mouseScreenPos, cam);
                }
            }
            else
            {
                // Fallback: convert screen position to local
                localPos = ConvertScreenToLocalPosition(mouseScreenPos, cam);
            }
            
            // Snap to nearest valid cursor position
            Vector2 snappedPos = SnapMousePositionToValidCursorPosition(new Vector2(localPos.x, localPos.y));
            
            // Only update if position changed (to avoid unnecessary updates)
            if (Vector2.Distance(cursorPosition, snappedPos) > 0.1f)
            {
                cursorPosition = snappedPos;
                
                // Update cursor GameObject position
                if (currentCursor != null)
                {
                    currentCursor.transform.localPosition = new Vector3(cursorPosition.x, cursorPosition.y, 0f);
                }
            }
        }
        
        /// <summary>
        /// Helper method to convert screen position to local position relative to board image
        /// </summary>
        Vector3 ConvertScreenToLocalPosition(Vector3 mouseScreenPos, Camera cam)
        {
            // Convert mouse screen position to viewport coordinates (0-1 range)
            float viewportX = Mathf.Clamp01(mouseScreenPos.x / Screen.width);
            float viewportY = Mathf.Clamp01(mouseScreenPos.y / Screen.height);
            
            // Get the board image's world position
            Vector3 boardWorldPos = boardImage.transform.position;
            
            // Calculate Z distance from camera
            float zDistance;
            if (cam.orthographic)
            {
                // For orthographic cameras, calculate distance based on board's Z position
                zDistance = Mathf.Abs(boardWorldPos.z - cam.transform.position.z);
            }
            else
            {
                // For perspective cameras
                zDistance = Vector3.Distance(cam.transform.position, boardWorldPos);
            }
            
            // Convert viewport to world position
            Vector3 worldPos = cam.ViewportToWorldPoint(new Vector3(viewportX, viewportY, zDistance));
            
            // Convert world position to local position relative to board image
            return boardImage.transform.InverseTransformPoint(worldPos);
        }
        
        void OnBoardImageClicked()
        {
            // Don't handle clicks if dialog, menu, or settings window is open (modal behavior)
            if (isAnswerDialogOpen || isMenuOpen || isConfirming || (settingsComponent != null && settingsComponent.IsOpen())) return;
            
            // Only handle clicks in gameplay mode
            if (!isGamePlayMode || currentProblemData == null || boardImage == null) return;
            
            // Update cursor to nearest valid position from mouse click
            UpdateCursorFromMousePosition();
            
            // Update cursor GameObject position (in case it wasn't updated by hover)
            if (currentCursor != null)
            {
                currentCursor.transform.localPosition = new Vector3(cursorPosition.x, cursorPosition.y, 0f);
                
                // Change cursor texture to confirmed
                SetCursorTexture(false); // false = confirmed
                
                // Reset to normal texture after 0.3s delay
                StartCoroutine(ResetCursorTextureAfterDelay());
            }
            
            // Play cursor movement sound
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
            
            // Try to place stone at cursor position (same as pressing A)
            // This handles route selection for GF5/GFS files
            if (!isReviewMode && TryHandleRouteSelection())
            {
                // Stone was placed via route selection
                return;
            }
            
            // For review mode, place stone directly
            if (isReviewMode)
            {
                HandleReviewPlaceStone();
            }
            // Note: For normal gameplay mode, stone placement is handled via route selection above
            // If no route matches, the click just moves the cursor (which is already done above)
        }
        
        // Helper method to ensure button has a collider for mouse clicks
        void EnsureButtonHasCollider(UIButton button)
        {
            if (button == null)
            {
                Debug.LogError("ProblemDisplayScreen: EnsureButtonHasCollider called with null button!");
                return;
            }
            
            // Ensure GameObject is active
            if (!button.gameObject.activeInHierarchy)
            {
                button.gameObject.SetActive(true);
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
            
            // CRITICAL FIX: If we need 2D collider but have 3D (or vice versa), remove the wrong one
            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                Debug.LogWarning($"ProblemDisplayScreen: ⚠️ MISMATCH! Button {button.name} has 3D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_2D! Removing 3D collider...");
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
                Debug.LogWarning($"ProblemDisplayScreen: ⚠️ MISMATCH! Button {button.name} has 2D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_3D! Removing 2D collider...");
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
                Debug.Log($"ProblemDisplayScreen: Button {button.name} has no collider, using NGUITools.AddWidgetCollider...");
                
                // Use NGUI's proper method to add collider (handles layer, size, trigger, etc.)
                // This will add the correct type based on UICamera.eventType
                NGUITools.AddWidgetCollider(button.gameObject);
                
                // Update the collider to match widget size
                NGUITools.UpdateWidgetCollider(button.gameObject);
                
                Debug.Log($"ProblemDisplayScreen: ✓ Added collider to button {button.name} using NGUITools");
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
                if (!col.enabled)
                {
                    col.enabled = true;
                }
            }
            else if (col2D != null)
            {
                if (!col2D.enabled)
                {
                    col2D.enabled = true;
                }
            }
        }

        // Helper method to ensure image/texture has a collider for mouse clicks
        void EnsureImageHasCollider(UITexture texture)
        {
            if (texture == null)
            {
                Debug.LogError("ProblemDisplayScreen: EnsureImageHasCollider called with null texture!");
                return;
            }
            
            // Check what type of collider UICamera expects for this texture's layer
            UICamera uiCam = UICamera.FindCameraForLayer(texture.gameObject.layer);
            bool needs2DCollider = false;
            if (uiCam != null)
            {
                needs2DCollider = (uiCam.eventType == UICamera.EventType.UI_2D || uiCam.eventType == UICamera.EventType.World_2D);
            }
            
            // Check if texture already has a collider
            Collider col = texture.GetComponent<Collider>();
            Collider2D col2D = texture.GetComponent<Collider2D>();
            
            // CRITICAL FIX: If we need 2D collider but have 3D (or vice versa), remove the wrong one
            bool needsReplacement = false;
            if (needs2DCollider && col != null && col2D == null)
            {
                Debug.LogWarning($"ProblemDisplayScreen: ⚠️ MISMATCH! Image {texture.name} has 3D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_2D! Removing 3D collider...");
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
                Debug.LogWarning($"ProblemDisplayScreen: ⚠️ MISMATCH! Image {texture.name} has 2D collider but UICamera ({uiCam?.gameObject.name}) is set to UI_3D! Removing 2D collider...");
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
                Debug.Log($"ProblemDisplayScreen: Image {texture.name} has no collider, using NGUITools.AddWidgetCollider...");
                
                // Use NGUI's proper method to add collider (handles layer, size, trigger, etc.)
                // This will add the correct type based on UICamera.eventType
                NGUITools.AddWidgetCollider(texture.gameObject);
                
                // Update the collider to match widget size
                NGUITools.UpdateWidgetCollider(texture.gameObject);
                
                Debug.Log($"ProblemDisplayScreen: ✓ Added collider to image {texture.name} using NGUITools");
            }
            else
            {
                // Update existing collider size to match widget
                NGUITools.UpdateWidgetCollider(texture.gameObject);
            }
            
            // Ensure collider is enabled
            col = texture.GetComponent<Collider>();
            col2D = texture.GetComponent<Collider2D>();
            if (col != null)
            {
                if (!col.enabled)
                {
                    col.enabled = true;
                }
            }
            else if (col2D != null)
            {
                if (!col2D.enabled)
                {
                    col2D.enabled = true;
                }
            }
        }
        
        void SetCursorTexture(bool isNormal)
        {
            if (currentCursor == null || currentProblemData == null) return;
            
            // Determine texture name based on board type and state
            string textureName;
            if (currentProblemData.boardType == 1)
            {
                // Board-01
                textureName = isNormal ? CURSOR_BOARD01_NORMAL : CURSOR_BOARD01_CONFIRMED;
            }
            else
            {
                // Other boards
                textureName = isNormal ? CURSOR_OTHER_NORMAL : CURSOR_OTHER_CONFIRMED;
            }
            
            // Find UITexture on cursor or its children
            UITexture tex = currentCursor.GetComponent<UITexture>();
            if (tex == null)
            {
                tex = currentCursor.GetComponentInChildren<UITexture>();
            }
            
            if (tex != null)
            {
                Texture2D texture = Resources.Load<Texture2D>($"IgodrillAssets/css/img/D-1/{textureName}");
                if (texture != null)
                {
                    tex.mainTexture = texture;
                }
                else
                {
                    Debug.LogWarning($"ProblemDisplayScreen: Could not load cursor texture: IgodrillAssets/css/img/D-1/{textureName}");
                }
            }
            else
            {
                Debug.LogWarning($"ProblemDisplayScreen: Cursor GameObject has no UITexture component!");
            }
        }
        
        IEnumerator ResetCursorTextureAfterDelay()
        {
            yield return new WaitForSeconds(0.1f);
            SetCursorTexture(true); // Reset to normal
        }

        void SetOrderLabelForMove(int color, int moveNumber)
        {
            if (orderLabel == null) return;
            string colorText = (color == 1) ? "黒番" : "白番";
            orderLabel.text = $"{colorText} {moveNumber:000}手目";
        }
        
        /// <summary>
        /// Reset UI back to selection state (after finishing a route)
        /// </summary>
        void ResetToSelectState()
        {
            isGamePlayMode = false;
            isResultWindow = false;
            isReviewMode = false;
            currentRouteIndex = -1;
            HideCursor();
            
            // Reset GF5 gameplay state
            ResetGF5State();
            
            // Clear move history
            playerMoveHistory.Clear();
            allPlacedStones.Clear();
            currentMoveNumber = 1;
            
            if (window02 != null) window02.SetActive(false);
            if (gamePlayButton != null) gamePlayButton.SetActive(false);
            // TODO: Hide Review GameObject if it exists
            if (selectContainer != null) selectContainer.SetActive(true);
            
            // Reload problem to restore initial board/labels
            DisplayProblem();
        }
        
        void SetButtonTexture(UIButton button, string spriteName)
        {
            if (button == null)
            {
                Debug.LogWarning($"ProblemDisplayScreen: SetButtonTexture - button is null for sprite {spriteName}. Attempting to auto-find buttons...");
                // Try to auto-find buttons one more time
                AutoFindContainers();
                return;
            }
            
            if (string.IsNullOrEmpty(spriteName))
            {
                Debug.LogWarning($"ProblemDisplayScreen: SetButtonTexture - spriteName is null or empty for button {button.name}");
                return;
            }
            
            // Find ALL UITexture components on button and its children
            UITexture[] textures = button.GetComponentsInChildren<UITexture>(false);
            
            if (textures == null || textures.Length == 0)
            {
                Debug.LogWarning($"ProblemDisplayScreen: SetButtonTexture - No UITexture found on button {button.name}");
                return;
            }
            
            // Determine the correct directory based on sprite name
            // Menu buttons (Btn_m1_*, Btn2_m1_*) use M-1 directory
            // Other buttons use D-1 directory
            string directory = "D-1";
            if (spriteName.StartsWith("Btn_m1_") || spriteName.StartsWith("Btn2_m1_") || spriteName.StartsWith("Btn3_m1_"))
            {
                directory = "M-1";
            }
            
            string texturePath = $"IgodrillAssets/css/img/{directory}/{spriteName}";
            Texture2D texture = Resources.Load<Texture2D>(texturePath);
            
            if (texture == null)
            {
                Debug.LogError($"ProblemDisplayScreen: Could not load button texture from Resources: {texturePath}");
                return;
            }
            
            // Update ALL UITexture components to use the same texture
            // This ensures no duplicate textures are visible
            foreach (UITexture tex in textures)
            {
                if (tex != null)
                {
                    tex.mainTexture = texture;
                    // Force update to ensure texture is applied immediately
                    tex.MarkAsChanged();
                }
            }
        }
        
        void ResetButtonTexture(UIButton button, string spriteName)
        {
            if (button == null) return;
            SetButtonTexture(button, spriteName);
        }

        void DisplayProblem()
        {
            if (DrillManager.Instance == null) return;

            DrillProblem problem = DrillManager.Instance.GetCurrentProblem();
            if (problem == null) return;
            
            // Reset GF5 gameplay state when loading a new problem
            ResetGF5State();
            
            // Load problem data from file
            currentProblemData = ProblemDataDecoder.LoadProblem(
                problem.difficulty,
                problem.type,
                problem.problemNumber
            );
            
            if (currentProblemData == null)
            {
                Debug.LogError($"ProblemDisplayScreen: Failed to load problem data for {problem.difficulty}, {problem.type}, {problem.problemNumber}");
                return;
            }
            
            Debug.Log($"ProblemDisplayScreen: Problem {problem.problemNumber} loaded successfully. Board type: {currentProblemData.boardType}, Black stones: {currentProblemData.blackStones?.Count ?? 0}, White stones: {currentProblemData.whiteStones?.Count ?? 0}");

            // Update header
            if (headerText != null)
            {
                headerText.text = $"{DrillManager.GetDifficultyName(problem.difficulty)} 問題 {problem.problemNumber:D2}【{DrillManager.GetProblemTypeName(problem.type)}】";
            }
            
            // Update order label (黒番 001手目 or 白番 001手目)
            UpdateOrderLabel();
            
            // Update problem number display (Number-01)
            UpdateProblemNumberDisplay();

            // Update description
            UpdateDescription();

            // Update problem type label image
            UpdateProblemTypeLabel(problem.type);
            
            // Update difficulty level window image
            UpdateDifficultyWindow(problem.difficulty);

            // Check and display solved status if problem was solved before
            CheckAndDisplaySolvedStatus(problem);

            // Render Go board with stones and marks
            RenderBoard(problem);
            
            // Always update navigation buttons, even during confirmation
            // This ensures buttons show correct state (normal/disabled) after navigation
            UpdateNavigationButtons();
        }
        
        /// <summary>
        /// Checks if the problem was solved before and displays the solved indicator
        /// </summary>
        void CheckAndDisplaySolvedStatus(DrillProblem problem)
        {
            if (DrillManager.Instance == null || DrillManager.Instance.progress == null) return;
            
            // Check status with persistence (will load from PlayerPrefs if needed)
            AnswerStatus status = DrillManager.Instance.progress.GetStatusWithPersistence(
                problem.difficulty,
                problem.type,
                problem.problemNumber
            );
            
            // Show solved indicator if problem was solved correctly
            if (status == AnswerStatus.Correct || status == AnswerStatus.CorrectRetry)
            {
                if (solved01 != null)
                {
                    solved01.SetActive(true);
                    UILabel solvedLabel = solved01.GetComponent<UILabel>() ?? solved01.GetComponentInChildren<UILabel>();
                    if (solvedLabel != null)
                    {
                        solvedLabel.text = "Solved";
                    }
                    Debug.Log($"ProblemDisplayScreen: Problem {problem.problemNumber} was previously solved, showing Solved indicator");
                }
            }
            else
            {
                if (solved01 != null)
                {
                    solved01.SetActive(false);
                }
            }
        }
        
        /// <summary>
        /// Updates navigation button states (Previous/Next) based on problem position.
        /// Disables Previous button if first problem, disables Next button if last problem.
        /// </summary>
        void UpdateNavigationButtons()
        {
            if (DrillManager.Instance == null) return;
            
            int currentNumber = DrillManager.Instance.selectedProblemNumber;
            List<DrillProblem> problems = DrillManager.Instance.GetCurrentProblemList();
            int totalProblems = problems != null ? problems.Count : 0;
            
            bool isFirstProblem = (currentNumber <= 1);
            bool isLastProblem = (currentNumber >= totalProblems);
            
            // Update Previous button - ensure we properly replace any existing texture (including confirmed state)
            if (previousButton != null)
            {
                // Force reset to ensure no confirmed texture remains
                if (isFirstProblem)
                {
                    // First problem: disable Previous button
                    SetButtonTexture(previousButton, previousButtonDisabled);
                    previousButton.isEnabled = false;
                }
                else
                {
                    // Not first problem: enable Previous button and reset to normal
                    previousButton.isEnabled = true;
                    SetButtonTexture(previousButton, previousButtonNormal);
                }
            }
            
            // Update Next button - ensure we properly replace any existing texture (including confirmed state)
            if (nextButton != null)
            {
                // Force reset to ensure no confirmed texture remains
                if (isLastProblem)
                {
                    // Last problem: disable Next button
                    SetButtonTexture(nextButton, nextButtonDisabled);
                    nextButton.isEnabled = false;
                }
                else
                {
                    // Not last problem: enable Next button and reset to normal
                    nextButton.isEnabled = true;
                    SetButtonTexture(nextButton, nextButtonNormal);
                }
            }
        }
        
        // Total problems per type (same as ProblemListScreen and DrillManager)
        private static readonly int[] TOTAL_PROBLEMS = new int[5] { 60, 180, 60, 30, 30 };
        
        /// <summary>
        /// Gets the total number of problems for the selected problem type.
        /// </summary>
        int GetTotalProblemsForType()
        {
            if (DrillManager.Instance == null) return 0;
            ProblemType type = DrillManager.Instance.selectedProblemType;
            if ((int)type >= 0 && (int)type < TOTAL_PROBLEMS.Length)
            {
                return TOTAL_PROBLEMS[(int)type];
            }
            return 0;
        }
        
        /// <summary>
        /// Updates the problem number display using two separate labels:
        /// Number-01: current problem number (90px, right-aligned) - e.g., "11"
        /// TotalNumber-01: "/total" (48px, left-aligned) - e.g., "/180"
        /// </summary>
        void UpdateProblemNumberDisplay()
        {
            if (DrillManager.Instance == null) return;
            
            int currentNumber = DrillManager.Instance.selectedProblemNumber;
            int totalProblems = GetTotalProblemsForType();
            
            if (currentNumber < 1) currentNumber = 1;
            if (totalProblems < 1) totalProblems = 1;
            
            // Update Number-01 label (current problem number)
            if (numberLabel != null)
            {
                numberLabel.text = currentNumber.ToString();
                // Ensure font size is 90px and right-aligned
                numberLabel.fontSize = 90;
                // Set overflow to ClampContent so alignment works properly
                numberLabel.overflowMethod = UILabel.Overflow.ClampContent;
                // Explicitly set alignment (not Automatic) to ensure it works
                // Note: Setting alignment automatically calls ProcessAndRequest() internally
                numberLabel.alignment = NGUIText.Alignment.Right;
                // Ensure label has a width set (required for alignment to work)
                // Width should accommodate 3-digit numbers (e.g., 180) with 90px font
                if (numberLabel.width <= 0)
                {
                    numberLabel.width = 300; // Set a default width to fit 3-digit numbers
                }
                else if (numberLabel.width < 300)
                {
                    // If width is set but too small, increase it to fit 3-digit numbers
                    numberLabel.width = 300;
                }
                numberLabel.MarkAsChanged();
            }
            
            // Update TotalNumber-01 label (total number with "/" prefix)
            if (totalNumberLabel != null)
            {
                totalNumberLabel.text = $"/{totalProblems}";
                // Ensure font size is 48px and left-aligned
                totalNumberLabel.fontSize = 48;
                // Set overflow to ClampContent so alignment works properly
                totalNumberLabel.overflowMethod = UILabel.Overflow.ClampContent;
                // Explicitly set alignment (not Automatic) to ensure it works
                // Note: Setting alignment automatically calls ProcessAndRequest() internally
                totalNumberLabel.alignment = NGUIText.Alignment.Left;
                // Ensure label has a width set (required for alignment to work)
                if (totalNumberLabel.width <= 0)
                {
                    totalNumberLabel.width = 200; // Set a default width if not set
                }
                totalNumberLabel.MarkAsChanged();
            }
        }
        
        void UpdateOrderLabel()
        {
            if (orderLabel == null || currentProblemData == null) return;
            
            string orderText;
            if (currentProblemData.firstColor == 1)
            {
                orderText = "黒番 001手目";
            }
            else
            {
                orderText = "白番 001手目";
            }
            
            orderLabel.text = orderText;
            // Ensure order label is visible
            orderLabel.gameObject.SetActive(true);
            if (orderLabel.transform.parent != null)
            {
                orderLabel.transform.parent.gameObject.SetActive(true);
            }
        }
        
        void UpdateDescription()
        {
            if (descriptionLabel == null || currentProblemData == null) return;
            
            // Configure label for text wrapping within container bounds
            ConfigureLabelForWrapping(descriptionLabel);
            
            string description = ProblemDataDecoder.FormatDescription(currentProblemData.description);
            descriptionLabel.text = description;
            // Ensure description label is visible
            descriptionLabel.gameObject.SetActive(true);
            if (descriptionLabel.transform.parent != null)
            {
                descriptionLabel.transform.parent.gameObject.SetActive(true);
            }
        }
        
        /// <summary>
        /// Configures a UILabel to wrap text within its container bounds
        /// </summary>
        void ConfigureLabelForWrapping(UILabel label)
        {
            if (label == null) return;
            
            // Enable multi-line support for text wrapping
            label.multiLine = true;
            
            // Try to get the container width from parent UIWidget (like Window-01 or Window-02)
            // This ensures the label width matches the visible container area
            if (label.transform.parent != null)
            {
                UIWidget parentWidget = label.transform.parent.GetComponent<UIWidget>();
                if (parentWidget != null && parentWidget.width > 0)
                {
                    // Set label width to match parent container width (with some padding)
                    // Leave some margin for padding (typically 20-40 pixels on each side)
                    int padding = 40; // Adjust this value based on your UI design
                    int containerWidth = parentWidget.width - padding;
                    
                    if (containerWidth > 0 && containerWidth < label.width)
                    {
                        label.width = containerWidth;
                        Debug.Log($"ProblemDisplayScreen: Set label '{label.name}' width to {containerWidth} (parent width: {parentWidget.width})");
                    }
                }
            }
            
            // Use ResizeHeight to wrap text within the label's width and resize height as needed
            // This allows text to wrap to multiple lines instead of being cut off
            label.overflowMethod = UILabel.Overflow.ResizeHeight;
            
            // Ensure encoding is enabled to support newlines (from @@ in descriptions)
            label.supportEncoding = true;
            
            // Force text reprocessing to apply changes
            label.MarkAsChanged();
            
            Debug.Log($"ProblemDisplayScreen: Configured label '{label.name}' for wrapping - MultiLine: {label.multiLine}, Overflow: {label.overflowMethod}, Width: {label.width}, Height: {label.height}");
        }
        
        void UpdateProblemTypeLabel(ProblemType type)
        {
            if (problemTypeLabel == null) return;
            
            int typeIndex = (int)type;
            if (typeIndex >= 0 && typeIndex < problemTypeImages.Length)
            {
                string imageName = problemTypeImages[typeIndex];
                string fullPath = $"IgodrillAssets/css/img/D-1/{imageName}";
                Texture2D tex = Resources.Load<Texture2D>(fullPath);
                if (tex != null)
                {
                    problemTypeLabel.mainTexture = tex;
                    Debug.Log($"ProblemDisplayScreen: Loaded problem type image: {fullPath}");
                }
                else
                {
                    Debug.LogWarning($"ProblemDisplayScreen: Could not load problem type image: {fullPath}");
                }
            }
            else
            {
                Debug.LogWarning($"ProblemDisplayScreen: Invalid problem type index: {typeIndex}");
            }
        }
        
        void UpdateDifficultyWindow(DrillDifficulty difficulty)
        {
            if (window01 == null) return;
            
            int difficultyIndex = (int)difficulty;
            if (difficultyIndex >= 0 && difficultyIndex < difficultyLevelImages.Length)
            {
                string imageName = difficultyLevelImages[difficultyIndex];
                string fullPath = $"IgodrillAssets/css/img/D-1/{imageName}";
                Texture2D tex = Resources.Load<Texture2D>(fullPath);
                if (tex != null)
                {
                    window01.mainTexture = tex;
                    Debug.Log($"ProblemDisplayScreen: Loaded difficulty window image: {fullPath}");
                }
                else
                {
                    Debug.LogWarning($"ProblemDisplayScreen: Could not load difficulty window image: {fullPath}");
                }
            }
            else
            {
                Debug.LogWarning($"ProblemDisplayScreen: Invalid difficulty index: {difficultyIndex}");
            }
        }

        void RenderBoard(DrillProblem problem)
        {
            if (currentProblemData == null) return;
            
            // Clean up previous stones and marks
            ClearBoard();
            
            // Hide cursor when switching problems (will be shown again if in gameplay mode)
            HideCursor();
            
            // Activate the appropriate board (Board-01 through Board-05)
            int boardIndex = currentProblemData.boardType - 1; // Convert 1-5 to 0-4
            if (boardIndex >= 0 && boardIndex < boards.Length && boards[boardIndex] != null)
            {
                // Deactivate all boards first
                for (int i = 0; i < boards.Length; i++)
                {
                    if (boards[i] != null)
                    {
                        boards[i].SetActive(i == boardIndex);
                    }
                }
                
                GameObject activeBoard = boards[boardIndex];
                
                // Update boardImage reference to point to the active board's UITexture
                boardImage = activeBoard.GetComponent<UITexture>();
                if (boardImage == null)
                {
                    UITexture[] textures = activeBoard.GetComponentsInChildren<UITexture>();
                    if (textures.Length > 0)
                    {
                        boardImage = textures[0];
                    }
                }
                
                // Re-setup hover handler on the new board image
                if (boardImage != null)
                {
                    EnsureImageHasCollider(boardImage);
                    UIEventListener boardListener = UIEventListener.Get(boardImage.gameObject);
                    if (boardListener != null)
                    {
                        boardListener.onClick = (go) => OnBoardImageClicked();
                        boardListener.onHover = (go, isOver) => OnBoardImageHover(go, isOver);
                    }
                }
                
                // Place stones and marks on the active board
                PlaceStones(activeBoard);
                PlaceMarks(activeBoard);
                
                // If in gameplay mode, show cursor again on the new board
                if (isGamePlayMode)
                {
                    ShowCursor();
                }
            }
            else
            {
                Debug.LogError($"ProblemDisplayScreen: Invalid board type {currentProblemData.boardType} or board not found!");
            }
        }
        
        void ClearBoard()
        {
            // Clear internal board state
            ClearBoardState();

            // Destroy all instantiated stones
            foreach (GameObject stone in instantiatedStones)
            {
                if (stone != null)
                {
                    Destroy(stone);
                }
            }
            instantiatedStones.Clear();
            
            // Destroy all instantiated marks
            foreach (GameObject mark in instantiatedMarks)
            {
                if (mark != null)
                {
                    Destroy(mark);
                }
            }
            instantiatedMarks.Clear();
            
            // Destroy all instantiated indicators
            foreach (GameObject indicator in instantiatedIndicators)
            {
                if (indicator != null)
                {
                    Destroy(indicator);
                }
            }
            instantiatedIndicators.Clear();
        }

        /// <summary>
        /// Clears the internal Go board state array.
        /// </summary>
        void ClearBoardState()
        {
            if (boardState == null || boardState.Length != BOARD_SIZE * BOARD_SIZE)
            {
                boardState = new int[BOARD_SIZE * BOARD_SIZE];
            }
            System.Array.Clear(boardState, 0, boardState.Length);
        }

        /// <summary>
        /// Returns board bounds (maxXY, offsetX, offsetY) matching the original igodrill JS logic.
        /// type 1 = 19x19 full board, 2-5 = 13x13 boards in different quadrants.
        /// </summary>
        void GetBoardBounds(out int maxXY, out int ofsX, out int ofsY)
        {
            maxXY = 13;
            ofsX = 0;
            ofsY = 0;

            if (currentProblemData == null)
            {
                return;
            }

            int type = currentProblemData.boardType;
            if (type == 1)
            {
                // 19x19 full board
                maxXY = 19;
            }
            else if (type == 3)
            {
                // 13x13 board (right-top)
                ofsX = 6;
            }
            else if (type == 4)
            {
                // 13x13 board (right-bottom)
                ofsX = 6;
                ofsY = 6;
            }
            else if (type == 5)
            {
                // 13x13 board (left-bottom)
                ofsY = 6;
            }
        }

        /// <summary>
        /// Returns true if the given position index is on the active board.
        /// </summary>
        bool IsOnBoard(int position)
        {
            if (currentProblemData == null) return false;
            if (position < 0 || position >= BOARD_SIZE * BOARD_SIZE) return false;

            int x = position % BOARD_SIZE;
            int y = position / BOARD_SIZE;

            GetBoardBounds(out int maxXY, out int ofsX, out int ofsY);

            return x >= ofsX && x < ofsX + maxXY && y >= ofsY && y < ofsY + maxXY;
        }

        /// <summary>
        /// Gets the stone color at a board position (0 = empty, 1 = black, 2 = white).
        /// </summary>
        int GetStoneColor(int position)
        {
            if (!IsOnBoard(position)) return 0;
            return (boardState != null && position >= 0 && position < boardState.Length)
                ? boardState[position]
                : 0;
        }

        /// <summary>
        /// Sets the stone color at a board position (0 = empty, 1 = black, 2 = white).
        /// </summary>
        void SetStoneColor(int position, int color)
        {
            if (!IsOnBoard(position)) return;
            if (boardState == null || boardState.Length != BOARD_SIZE * BOARD_SIZE)
            {
                boardState = new int[BOARD_SIZE * BOARD_SIZE];
            }
            boardState[position] = color;
        }

        // ===================== Go rules: capture logic (Review mode only) =====================

        /// <summary>
        /// Enumerates orthogonal neighbour positions (up, down, left, right) that are on the board.
        /// </summary>
        IEnumerable<int> GetNeighbourPositions(int position)
        {
            int up = position - BOARD_SIZE;
            int down = position + BOARD_SIZE;
            int left = position - 1;
            int right = position + 1;

            if (IsOnBoard(up)) yield return up;
            if (IsOnBoard(down)) yield return down;
            if (IsOnBoard(left)) yield return left;
            if (IsOnBoard(right)) yield return right;
        }

        /// <summary>
        /// Finds the connected group starting at startPosition and all its liberties on the
        /// given board array (0 = empty, 1 = black, 2 = white).
        /// </summary>
        void FindGroupAndLiberties(int[] board, int startPosition, int color, HashSet<int> group, HashSet<int> liberties)
        {
            if (board == null) return;
            if (startPosition < 0 || startPosition >= board.Length) return;

            var stack = new Stack<int>();
            stack.Push(startPosition);

            while (stack.Count > 0)
            {
                int pos = stack.Pop();
                if (!IsOnBoard(pos)) continue;
                if (group.Contains(pos)) continue;

                int stoneColor = board[pos];
                if (stoneColor != color) continue;

                group.Add(pos);

                foreach (int n in GetNeighbourPositions(pos))
                {
                    int nColor = board[n];
                    if (nColor == 0)
                    {
                        liberties.Add(n);
                    }
                    else if (nColor == color && !group.Contains(n))
                    {
                        stack.Push(n);
                    }
                }
            }
        }

        /// <summary>
        /// Applies capture rules after a move by the given color (works in both Review and GamePlayButton modes).
        /// It checks only the opponent groups adjacent to the last move and removes those
        /// that have no liberties. Returns the list of captured positions and optionally
        /// fills capturedColorsOut with the captured color for each position, and
        /// capturedMoveNumbersOut with the move number for each captured stone.
        /// </summary>
        List<int> ApplyCaptureRules(int lastMovePosition, int lastMoveColor, List<int> capturedColorsOut = null, List<int> capturedMoveNumbersOut = null)
        {
            var captured = new List<int>();

            // Validate move color
            if (lastMoveColor != 1 && lastMoveColor != 2) return captured;

            int opponentColor = (lastMoveColor == 1) ? 2 : 1;

            // Only groups adjacent to the last move can change status.
            foreach (int neighbour in GetNeighbourPositions(lastMovePosition))
            {
                if (GetStoneColor(neighbour) != opponentColor) continue;

                var group = new HashSet<int>();
                var liberties = new HashSet<int>();
                FindGroupAndLiberties(boardState, neighbour, opponentColor, group, liberties);

                if (liberties.Count == 0 && group.Count > 0)
                {
                    foreach (int pos in group)
                    {
                        // Get move number before removing
                        int moveNumber = GetStoneMoveNumber(pos);
                        RemoveStoneAt(pos);
                        captured.Add(pos);
                        if (capturedColorsOut != null) capturedColorsOut.Add(opponentColor);
                        if (capturedMoveNumbersOut != null) capturedMoveNumbersOut.Add(moveNumber);
                    }
                }
            }

            return captured;
        }
        
        /// <summary>
        /// Gets the move number from a stone at the given position by finding its GameObject
        /// and reading the UILabel text. Returns 0 if not found or no number label exists.
        /// </summary>
        int GetStoneMoveNumber(int position)
        {
            if (!IsOnBoard(position)) return 0;
            
            Vector3 targetPos = CalculateStonePosition(position);
            
            // Find the stone GameObject at this position
            foreach (GameObject stone in instantiatedStones)
            {
                if (stone == null) continue;
                if (Vector3.Distance(stone.transform.localPosition, targetPos) < 0.1f)
                {
                    // Look for UILabel child with move number - search recursively in all children
                    UILabel[] labels = stone.GetComponentsInChildren<UILabel>(true); // Include inactive labels
                    foreach (UILabel label in labels)
                    {
                        if (label != null && !string.IsNullOrEmpty(label.text))
                        {
                            // Trim whitespace and try to parse
                            string text = label.text.Trim();
                            int moveNum;
                            if (int.TryParse(text, out moveNum) && moveNum > 0)
                            {
                                return moveNum;
                            }
                        }
                    }
                    break;
                }
            }
            
            return 0; // No move number found (might be an initial stone without a number)
        }

        /// <summary>
        /// Removes a stone at the specified board position from both the internal board
        /// state and the instantiated stone GameObjects (if present).
        /// </summary>
        void RemoveStoneAt(int position)
        {
            if (!IsOnBoard(position)) return;

            // Clear board state entry
            SetStoneColor(position, 0);

            // Approximate world position for this intersection
            Vector3 targetPos = CalculateStonePosition(position);

            // Find the matching stone GameObject (if any) in instantiatedStones
            GameObject toRemove = null;
            for (int i = instantiatedStones.Count - 1; i >= 0; i--)
            {
                GameObject s = instantiatedStones[i];
                if (s == null) continue;

                // Use small distance threshold to match by position
                if (Vector3.Distance(s.transform.localPosition, targetPos) < 0.1f)
                {
                    toRemove = s;
                    instantiatedStones.RemoveAt(i);
                    break;
                }
            }

            if (toRemove != null)
            {
                allPlacedStones.Remove(toRemove);
                Destroy(toRemove);
            }
        }

        // ===================== Go rules: forbidden move / suicide check =====================

        /// <summary>
        /// Returns true if placing a stone of the given color at the specified position
        /// is forbidden (suicide). The move is considered illegal if,
        /// after capturing any adjacent opponent groups, the group containing the new
        /// stone has no liberties.
        /// Note: In GamePlayButton mode, this check can be used but problem routes should
        /// be valid moves, so suicide moves in routes are allowed by design.
        /// </summary>
        bool IsForbiddenMove(int position, int color)
        {
            // In GamePlayButton mode, we don't enforce suicide rules since problem routes
            // are predefined and should be followed. Only enforce in Review mode for free play.
            if (!isReviewMode) return false;

            // Off-board or already occupied is always illegal.
            if (!IsOnBoard(position)) return true;
            if (GetStoneColor(position) != 0) return true;

            // Clone current board state.
            if (boardState == null || boardState.Length != BOARD_SIZE * BOARD_SIZE)
            {
                boardState = new int[BOARD_SIZE * BOARD_SIZE];
            }
            int[] tmpBoard = new int[boardState.Length];
            System.Array.Copy(boardState, tmpBoard, boardState.Length);

            // Place the stone on the temporary board.
            tmpBoard[position] = color;
            int opponentColor = (color == 1) ? 2 : 1;

            // First, simulate captures of any adjacent opponent groups.
            foreach (int neighbour in GetNeighbourPositions(position))
            {
                if (tmpBoard[neighbour] != opponentColor) continue;

                var oppGroup = new HashSet<int>();
                var oppLibs = new HashSet<int>();
                FindGroupAndLiberties(tmpBoard, neighbour, opponentColor, oppGroup, oppLibs);

                if (oppLibs.Count == 0)
                {
                    foreach (int p in oppGroup)
                    {
                        tmpBoard[p] = 0;
                    }
                }
            }

            // Now check liberties of the placed stone's own group.
            var selfGroup = new HashSet<int>();
            var selfLibs = new HashSet<int>();
            FindGroupAndLiberties(tmpBoard, position, color, selfGroup, selfLibs);

            // Illegal (suicide) if the new group has no liberties.
            return selfLibs.Count == 0;
        }

        /// <summary>
        /// Captures all groups of the given color that have no liberties on the provided
        /// temporary board array. Returns the list of removed positions.
        /// This does not modify the real boardState or GameObjects.
        /// </summary>
        List<int> CaptureGroupsOnBoard(int[] tmpBoard, int color, int maxXY, int ofsX, int ofsY)
        {
            var captured = new List<int>();
            if (tmpBoard == null) return captured;

            HashSet<int> visited = new HashSet<int>();

            for (int y = 0; y < maxXY; y++)
            {
                for (int x = 0; x < maxXY; x++)
                {
                    int pos = (y + ofsY) * BOARD_SIZE + (x + ofsX);
                    if (visited.Contains(pos)) continue;

                    if (GetStoneColorFromArray(tmpBoard, pos) == color)
                    {
                        bool hasLiberty = false;
                        List<int> group = new List<int>();
                        ExploreGroupOnBoard(tmpBoard, pos, color, maxXY, ofsX, ofsY, visited, group, ref hasLiberty);

                        if (!hasLiberty && group.Count > 0)
                        {
                            captured.AddRange(group);
                        }
                    }
                }
            }

            return captured;
        }

        int GetStoneColorFromArray(int[] tmpBoard, int position)
        {
            if (position < 0 || position >= tmpBoard.Length) return 0;
            return tmpBoard[position];
        }

        void ExploreGroupOnBoard(int[] tmpBoard, int position, int color, int maxXY, int ofsX, int ofsY, HashSet<int> visited, List<int> group, ref bool hasLiberty)
        {
            if (hasLiberty) return;
            if (position < 0 || position >= tmpBoard.Length) return;
            if (visited.Contains(position)) return;

            // Check if position is within active region
            int x = position % BOARD_SIZE;
            int y = position / BOARD_SIZE;
            if (x < ofsX || x >= ofsX + maxXY || y < ofsY || y >= ofsY + maxXY) return;

            int stoneColor = GetStoneColorFromArray(tmpBoard, position);
            if (stoneColor != color) return;

            visited.Add(position);
            group.Add(position);

            int up = position - BOARD_SIZE;
            int down = position + BOARD_SIZE;
            int left = position - 1;
            int right = position + 1;

            CheckNeighbourOnBoard(tmpBoard, up, color, maxXY, ofsX, ofsY, visited, group, ref hasLiberty);
            CheckNeighbourOnBoard(tmpBoard, down, color, maxXY, ofsX, ofsY, visited, group, ref hasLiberty);
            CheckNeighbourOnBoard(tmpBoard, left, color, maxXY, ofsX, ofsY, visited, group, ref hasLiberty);
            CheckNeighbourOnBoard(tmpBoard, right, color, maxXY, ofsX, ofsY, visited, group, ref hasLiberty);
        }

        void CheckNeighbourOnBoard(int[] tmpBoard, int position, int color, int maxXY, int ofsX, int ofsY, HashSet<int> visited, List<int> group, ref bool hasLiberty)
        {
            if (hasLiberty) return;

            // Off-board relative to full 20x20 is not necessarily off active region,
            // but for simplicity we treat indices outside [0, len) as wall (no liberty).
            if (position < 0 || position >= tmpBoard.Length)
            {
                return;
            }

            int x = position % BOARD_SIZE;
            int y = position / BOARD_SIZE;
            if (x < ofsX || x >= ofsX + maxXY || y < ofsY || y >= ofsY + maxXY)
            {
                // Outside active board area: treat as wall, no liberty.
                return;
            }

            int stoneColor = GetStoneColorFromArray(tmpBoard, position);

            if (stoneColor == 0)
            {
                hasLiberty = true;
                return;
            }

            if (stoneColor == color)
            {
                ExploreGroupOnBoard(tmpBoard, position, color, maxXY, ofsX, ofsY, visited, group, ref hasLiberty);
            }
        }
        
        void PlaceStones(GameObject board)
        {
            if (currentProblemData == null || board == null)
            {
                Debug.LogWarning("ProblemDisplayScreen: Cannot place stones - problem data or board is null!");
                return;
            }
            
            if (currentProblemData.blackStones == null || currentProblemData.whiteStones == null)
            {
                Debug.LogError("ProblemDisplayScreen: Stone lists are null! BlackStones: " + (currentProblemData.blackStones == null ? "null" : "not null") + 
                              ", WhiteStones: " + (currentProblemData.whiteStones == null ? "null" : "not null"));
                return;
            }
            
            int boardIndex = currentProblemData.boardType - 1; // Convert 1-5 to 0-4
            bool isBoard01 = (currentProblemData.boardType == 1);
            
            Debug.Log($"ProblemDisplayScreen: Placing stones on Board-{(boardIndex + 1):D2}. Black: {currentProblemData.blackStones.Count}, White: {currentProblemData.whiteStones.Count}");
            
            if (currentProblemData.blackStones.Count == 0 && currentProblemData.whiteStones.Count == 0)
            {
                Debug.LogWarning($"ProblemDisplayScreen: No stones to place for problem {DrillManager.Instance.selectedProblemNumber}! Problem data may be empty or incorrectly parsed.");
                Debug.LogWarning($"ProblemDisplayScreen: Black stones list: {(currentProblemData.blackStones == null ? "null" : $"count={currentProblemData.blackStones.Count}")}, White stones list: {(currentProblemData.whiteStones == null ? "null" : $"count={currentProblemData.whiteStones.Count}")}");
            }
            
            // Place black stones
            foreach (int position in currentProblemData.blackStones)
            {
                PlaceStone(board, position, true, isBoard01, boardIndex, false, 0);
            }
            
            // Place white stones
            foreach (int position in currentProblemData.whiteStones)
            {
                PlaceStone(board, position, false, isBoard01, boardIndex, false, 0);
            }
            
            Debug.Log($"ProblemDisplayScreen: Finished placing {instantiatedStones.Count} stones total.");
        }
        
        void PlaceStone(GameObject board, int position, bool isBlack, bool isBoard01, int boardIndex, bool attachNumber, int moveNumber)
        {
            if (board == null)
            {
                Debug.LogError("ProblemDisplayScreen: PlaceStone - board is null!");
                return;
            }
            
            // Get the appropriate stone prefab for this board type
            GameObject[] stonePrefabArray = isBlack ? blackStonePrefabs : whiteStonePrefabs;
            
            if (stonePrefabArray == null)
            {
                Debug.LogError($"ProblemDisplayScreen: {(isBlack ? "Black" : "White")} stone prefabs array is null!");
                return;
            }
            
            if (boardIndex < 0 || boardIndex >= stonePrefabArray.Length)
            {
                Debug.LogError($"ProblemDisplayScreen: Invalid board index {boardIndex} for stone placement! Array length: {stonePrefabArray.Length}");
                return;
            }
            
            GameObject stonePrefab = stonePrefabArray[boardIndex];
            if (stonePrefab == null)
            {
                Debug.LogWarning($"ProblemDisplayScreen: {(isBlack ? "Black" : "White")} stone prefab for Board-{(boardIndex + 1):D2} is not assigned in Inspector!");
                return;
            }
            
            // Calculate position
            Vector3 worldPos = CalculateStonePosition(position);
            
            // Instantiate stone using NGUI's AddChild for proper NGUI setup
            GameObject stone = null;
            
            try
            {
                stone = NGUITools.AddChild(board, stonePrefab);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"ProblemDisplayScreen: NGUITools.AddChild threw exception: {e.Message}");
            }
            
            // Fallback to GameObject.Instantiate if NGUITools.AddChild fails
            if (stone == null || stone == stonePrefab)
            {
                Debug.LogWarning($"ProblemDisplayScreen: NGUITools.AddChild failed or returned prefab, trying GameObject.Instantiate...");
                stone = GameObject.Instantiate(stonePrefab, board.transform);
                
                if (stone == null)
                {
                    Debug.LogError($"ProblemDisplayScreen: GameObject.Instantiate also failed! Prefab: {stonePrefab.name}, Board: {board.name}");
                    return;
                }
            }
            
            stone.transform.localPosition = worldPos;
            stone.transform.localRotation = Quaternion.identity;
            // NGUITools.AddChild preserves scale automatically, but ensure it's active
            stone.SetActive(true);
            
            // Attach number label if requested (only during gameplay)
            if (attachNumber)
            {
                GameObject numberPrefab = (boardIndex >= 0 && boardIndex < numberPrefabs.Length) ? numberPrefabs[boardIndex] : null;
                if (numberPrefab != null)
                {
                    GameObject numObj = NGUITools.AddChild(stone, numberPrefab);
                    if (numObj == null || numObj == numberPrefab)
                    {
                        numObj = GameObject.Instantiate(numberPrefab, stone.transform);
                    }
                    UILabel numLabel = null;
                    if (numObj != null)
                    {
                        numLabel = numObj.GetComponent<UILabel>();
                        if (numLabel == null)
                        {
                            numLabel = numObj.GetComponentInChildren<UILabel>();
                        }
                        if (numLabel != null)
                        {
                            numLabel.text = moveNumber.ToString();
                            // Set color: black numbers for white stones, white numbers for black stones
                            if (isBlack)
                            {
                                // Black stone: use white/light color for number (default)
                                numLabel.color = Color.white;
                            }
                            else
                            {
                                // White stone: use black color for number (so it's visible)
                                numLabel.color = Color.black;
                            }
                            // Ensure number is visible during gameplay
                            numObj.SetActive(true);
                        }
                    }
                }
            }
            else
            {
                // In normal state, disable any number children that might exist in the prefab
                // Search for number children and disable them
                for (int i = 0; i < stone.transform.childCount; i++)
                {
                    Transform child = stone.transform.GetChild(i);
                    // Check if this child looks like a number (has UILabel or name contains "number", "Number", etc.)
                    if (child.GetComponent<UILabel>() != null || 
                        child.name.ToLower().Contains("number") || 
                        child.name.ToLower().Contains("num"))
                    {
                        child.gameObject.SetActive(false);
                    }
                }
            }
            
            // Verify it's actually a clone (has "(Clone)" in name or is different object)
            if (!stone.name.Contains("(Clone)") && stone.name == stonePrefab.name)
            {
                Debug.LogWarning($"ProblemDisplayScreen: Stone name doesn't contain '(Clone)' - might not be a proper clone. Name: {stone.name}");
            }
            
            // Debug log for first few stones
            if (instantiatedStones.Count < 5)
            {
                Debug.Log($"ProblemDisplayScreen: Placed {(isBlack ? "Black" : "White")} stone at position {position} -> localPos: {worldPos}, board: Board-{(boardIndex + 1):D2}, clone name: {stone.name}");
            }
            
            instantiatedStones.Add(stone);

            // Update internal board state for Go logic
            SetStoneColor(position, isBlack ? 1 : 2);
        }
        
        void PlaceMarks(GameObject board)
        {
            if (currentProblemData == null || board == null)
            {
                Debug.LogWarning("ProblemDisplayScreen: Cannot place marks - problem data or board is null!");
                return;
            }
            
            int boardIndex = currentProblemData.boardType - 1; // Convert 1-5 to 0-4
            bool isBoard01 = (currentProblemData.boardType == 1);
            
            // Get the mark prefabs array for this board type
            if (boardIndex < 0 || boardIndex >= markPrefabs.Length || markPrefabs[boardIndex] == null)
            {
                Debug.LogError($"ProblemDisplayScreen: Invalid board index {boardIndex} for mark placement!");
                return;
            }
            
            BoardMarkPrefabs boardMarkPrefabs = markPrefabs[boardIndex];
            if (boardMarkPrefabs == null)
            {
                Debug.LogError($"ProblemDisplayScreen: Mark prefabs for Board-{(boardIndex + 1):D2} is null!");
                return;
            }
            
            Debug.Log($"ProblemDisplayScreen: Placing {currentProblemData.marks.Count} marks on Board-{(boardIndex + 1):D2}.");
            
            foreach (var markData in currentProblemData.marks)
            {
                GameObject markPrefab = null;
                string markName = "";
                
                // Handle different mark code ranges
                if (markData.code >= 500 && markData.code <= 505)
                {
                    // Letters A-F (codes 500-505)
                    int markIndex = markData.code - 500; // 0=A, 1=B, etc.
                    if (boardMarkPrefabs.letterMarks != null && 
                        markIndex >= 0 && markIndex < boardMarkPrefabs.letterMarks.Length)
                    {
                        markPrefab = boardMarkPrefabs.letterMarks[markIndex];
                        markName = $"Letter-{(char)('A' + markIndex)}";
                    }
                }
                else if (markData.code >= 600 && markData.code <= 604)
                {
                    // Japanese Hiragana (codes 600-604)
                    int markIndex = markData.code - 600; // 0=あ, 1=い, etc.
                    if (boardMarkPrefabs.hiraganaMarks != null && 
                        markIndex >= 0 && markIndex < boardMarkPrefabs.hiraganaMarks.Length)
                    {
                        markPrefab = boardMarkPrefabs.hiraganaMarks[markIndex];
                        string[] hiragana = { "あ", "い", "う", "え", "お" };
                        markName = $"Hiragana-{hiragana[markIndex]}";
                    }
                }
                else if (markData.code >= 700 && markData.code <= 706)
                {
                    // Symbols (codes 700-706)
                    int markIndex = markData.code - 700; // 0=▲, 1=■, etc.
                    if (boardMarkPrefabs.symbolMarks != null && 
                        markIndex >= 0 && markIndex < boardMarkPrefabs.symbolMarks.Length)
                    {
                        markPrefab = boardMarkPrefabs.symbolMarks[markIndex];
                        string[] symbols = { "▲", "■", "×", "←", "→", "↑", "↓" };
                        markName = $"Symbol-{symbols[markIndex]}";
                    }
                }
                
                if (markPrefab != null)
                {
                    PlaceMark(board, markData.position, markPrefab, markName);
                }
                else
                {
                    Debug.LogWarning($"ProblemDisplayScreen: Mark prefab for Board-{(boardIndex + 1):D2}, code {markData.code} ({markName}) is not assigned!");
                }
            }
            
            Debug.Log($"ProblemDisplayScreen: Finished placing {instantiatedMarks.Count} marks total.");
        }
        
        void PlaceMark(GameObject board, int position, GameObject markPrefab, string markName)
        {
            if (board == null)
            {
                Debug.LogError("ProblemDisplayScreen: PlaceMark - board is null!");
                return;
            }
            
            if (markPrefab == null)
            {
                Debug.LogWarning($"ProblemDisplayScreen: PlaceMark - markPrefab is null for {markName}!");
                return;
            }
            
            // Calculate position
            Vector3 worldPos = CalculateStonePosition(position);
            
            // Instantiate mark using NGUI's AddChild for proper NGUI setup
            GameObject mark = null;
            
            try
            {
                mark = NGUITools.AddChild(board, markPrefab);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"ProblemDisplayScreen: NGUITools.AddChild threw exception for mark: {e.Message}");
            }
            
            // Fallback to GameObject.Instantiate if NGUITools.AddChild fails
            if (mark == null || mark == markPrefab)
            {
                Debug.LogWarning($"ProblemDisplayScreen: NGUITools.AddChild failed for mark, trying GameObject.Instantiate...");
                mark = GameObject.Instantiate(markPrefab, board.transform);
                
                if (mark == null)
                {
                    Debug.LogError($"ProblemDisplayScreen: GameObject.Instantiate also failed for mark! Prefab: {markPrefab.name}, Board: {board.name}");
                    return;
                }
            }
            
            mark.transform.localPosition = worldPos;
            mark.transform.localRotation = Quaternion.identity;
            // NGUITools.AddChild preserves scale automatically, but ensure it's active
            mark.SetActive(true);
            
            // Debug log for first few marks
            if (instantiatedMarks.Count < 5)
            {
                Debug.Log($"ProblemDisplayScreen: Placed mark {markName} at position {position} -> localPos: {worldPos}, clone name: {mark.name}");
            }
            
            instantiatedMarks.Add(mark);
        }
        
        Vector3 CalculateStonePosition(int position)
        {
            if (currentProblemData == null)
            {
                Debug.LogError("ProblemDisplayScreen: currentProblemData is null in CalculateStonePosition!");
                return Vector3.zero;
            }
            
            // Position is stored as: position = (y * 20) + x
            int x = position % 20;
            int y = position / 20;
            
            float posX, posY;
            
            switch (currentProblemData.boardType)
            {
                case 1:
                    // Board-01 formula: Position_X = -468 + (number % 20) * 52
                    //                  Position_Y = 468 - int(number / 20) * 52
                    posX = -468f + (x * 52f);
                    posY = 468f - (y * 52f);
                    break;
                    
                case 2:
                    // Board-02 formula: Position_X = -468 + (number % 20) * 78
                    //                  Position_Y = 468 - int(number / 20) * 78
                    posX = -468f + (x * 78f);
                    posY = 468f - (y * 78f);
                    break;
                    
                case 3:
                    // Board-03 formula: Position_X = -468 + ((number % 20) - 6) * 78
                    //                  Position_Y = 468 - int(number / 20) * 78
                    posX = -468f + ((x - 6) * 78f);
                    posY = 468f - (y * 78f);
                    break;
                    
                case 4:
                    // Board-04 formula: Position_X = -468 + ((number % 20) - 6) * 78
                    //                  Position_Y = 468 - (int(number / 20) - 6) * 78
                    posX = -468f + ((x - 6) * 78f);
                    posY = 468f - ((y - 6) * 78f);
                    break;
                    
                case 5:
                    // Board-05 formula: Position_X = -468 + (number % 20) * 78
                    //                  Position_Y = 468 - (int(number / 20) - 6) * 78
                    posX = -468f + (x * 78f);
                    posY = 468f - ((y - 6) * 78f);
                    break;
                    
                default:
                    Debug.LogWarning($"ProblemDisplayScreen: Unknown board type {currentProblemData.boardType}, using Board-01 formula");
                    posX = -468f + (x * 52f);
                    posY = 468f - (y * 52f);
                    break;
            }
            
            return new Vector3(posX, posY, 0f);
        }

        /// <summary>
        /// Checks if cursor is on a valid move position and handles route selection.
        /// For GFS files: plays the route if cursor is on first stone.
        /// For GF5 files: progressive route matching - checks if cursor matches next move in valid routes.
        /// </summary>
        bool TryHandleRouteSelection()
        {
            if (!isGamePlayMode || isPlayingGF5Route || currentProblemData == null || currentProblemData.routes == null || currentProblemData.routes.Count == 0)
            {
                return false;
            }
            
            int boardIndex = currentProblemData.boardType - 1;
            if (boardIndex < 0 || boardIndex >= boards.Length || boards[boardIndex] == null) return false;
            
            // Check if this is a GF5 file (answerNumber == -1)
            bool isGF5 = (currentProblemData.answerNumber < 0);
            
            if (isGF5)
            {
                return TryHandleGF5RouteSelection();
            }
            else
            {
                // GFS file: check if cursor is on first stone of any route
                for (int i = 0; i < currentProblemData.routes.Count; i++)
                {
                    var route = currentProblemData.routes[i];
                    if (route == null || route.moves == null || route.moves.Count == 0) continue;
                    
                    Vector3 firstPos = CalculateStonePosition(route.moves[0]);
                    float dist = Vector2.Distance(new Vector2(firstPos.x, firstPos.y), cursorPosition);
                    if (dist <= 0.1f)
                    {
                        currentRouteIndex = i;
                        StartCoroutine(PlayRoute(i));
                        return true;
                    }
                }
            }
            return false;
        }
        
        /// <summary>
        /// Handles GF5 file route selection with progressive matching.
        /// Tracks placed moves and valid routes, placing stones progressively.
        /// </summary>
        bool TryHandleGF5RouteSelection()
        {
            // Initialize valid routes on first move
            if (placedMoves.Count == 0)
            {
                validRouteIndices.Clear();
                for (int i = 0; i < currentProblemData.routes.Count; i++)
                {
                    if (currentProblemData.routes[i] != null && currentProblemData.routes[i].moves != null && currentProblemData.routes[i].moves.Count > 0)
                    {
                        validRouteIndices.Add(i);
                    }
                }
                currentMoveNumber = 1;
            }
            
            if (validRouteIndices.Count == 0) return false;
            
            // Find which move index we're at (0-based index in route)
            int moveIndex = placedMoves.Count;
            
            // Check if cursor is at the next move position for any valid route
            List<int> matchingRoutes = new List<int>();
            int cursorPosition3D = GetPositionFromCursor(); // Convert cursor position to 3-digit coordinate
            
            foreach (int routeIdx in validRouteIndices)
            {
                var route = currentProblemData.routes[routeIdx];
                if (route == null || route.moves == null) continue;
                
                // Find route end (999 marker)
                int routeEndIndex = route.moves.Count;
                for (int i = 0; i < route.moves.Count; i++)
                {
                    if (route.moves[i] == 999)
                    {
                        routeEndIndex = i;
                        break;
                    }
                }
                
                // Check if this route matches all placed moves so far (up to route end)
                bool matchesSoFar = true;
                for (int i = 0; i < placedMoves.Count; i++)
                {
                    if (i >= routeEndIndex || route.moves[i] != placedMoves[i])
                    {
                        matchesSoFar = false;
                        break;
                    }
                }
                
                if (!matchesSoFar) continue;
                
                // Check if cursor matches the next move in this route (and route hasn't ended)
                if (moveIndex < routeEndIndex && route.moves[moveIndex] == cursorPosition3D)
                {
                    matchingRoutes.Add(routeIdx);
                }
            }
            
            if (matchingRoutes.Count == 0) return false;
            
            // Place stone at cursor position
            StartCoroutine(PlayGF5Move(cursorPosition3D, matchingRoutes));
            return true;
        }
        
        /// <summary>
        /// Converts cursor position (Vector2) to 3-digit coordinate (int).
        /// Reverses the CalculateStonePosition formulas.
        /// </summary>
        int GetPositionFromCursor()
        {
            if (currentProblemData == null) return -1;
            
            int boardType = currentProblemData.boardType;
            int x, y;
            
            // Reverse the coordinate formulas based on board type
            switch (boardType)
            {
                case 1: // Board-01: posX = -468 + x * 52, posY = 468 - y * 52
                    x = Mathf.RoundToInt((cursorPosition.x + 468f) / 52f);
                    y = Mathf.RoundToInt((468f - cursorPosition.y) / 52f);
                    if (x >= 0 && x < 20 && y >= 0 && y < 20)
                    {
                        return y * 20 + x;
                    }
                    break;
                    
                case 2: // Board-02: posX = -468 + x * 78, posY = 468 - y * 78
                    x = Mathf.RoundToInt((cursorPosition.x + 468f) / 78f);
                    y = Mathf.RoundToInt((468f - cursorPosition.y) / 78f);
                    if (x >= 0 && x < 20 && y >= 0 && y < 20)
                    {
                        return y * 20 + x;
                    }
                    break;
                    
                case 3: // Board-03: posX = -468 + (x - 6) * 78, posY = 468 - y * 78
                    x = Mathf.RoundToInt((cursorPosition.x + 468f) / 78f) + 6;
                    y = Mathf.RoundToInt((468f - cursorPosition.y) / 78f);
                    if (x >= 0 && x < 20 && y >= 0 && y < 20)
                    {
                        return y * 20 + x;
                    }
                    break;
                    
                case 4: // Board-04: posX = -468 + (x - 6) * 78, posY = 468 - (y - 6) * 78
                    x = Mathf.RoundToInt((cursorPosition.x + 468f) / 78f) + 6;
                    y = Mathf.RoundToInt((468f - cursorPosition.y) / 78f) + 6;
                    if (x >= 0 && x < 20 && y >= 0 && y < 20)
                    {
                        return y * 20 + x;
                    }
                    break;
                    
                case 5: // Board-05: posX = -468 + x * 78, posY = 468 - (y - 6) * 78
                    x = Mathf.RoundToInt((cursorPosition.x + 468f) / 78f);
                    y = Mathf.RoundToInt((468f - cursorPosition.y) / 78f) + 6;
                    if (x >= 0 && x < 20 && y >= 0 && y < 20)
                    {
                        return y * 20 + x;
                    }
                    break;
            }
            
            return -1; // Invalid position
        }
        
        /// <summary>
        /// Plays a single move in GF5 gameplay, then auto-places next stone and checks for route completion.
        /// </summary>
        IEnumerator PlayGF5Move(int position, List<int> matchingRoutes)
        {
            isPlayingGF5Route = true;
            isGamePlayMode = false; // Prevent input during playback

            // Sync currentMoveNumber with actual number of stones already placed on board.
            // This makes the move numbering robust even if currentMoveNumber was reset elsewhere.
            currentMoveNumber = placedMoves.Count + 1;
            
            // Place player's stone (color based on move number: odd = firstColor, even = opposite)
            int moveColor = GetColorForMove(currentMoveNumber);
            GameObject playerStone = PlaceInteractiveStone(position, moveColor == 1, currentMoveNumber);
            SetOrderLabelForMove(moveColor, currentMoveNumber);
            placedMoves.Add(position);
            
            // Track as player move
            PlayerMove playerMove = new PlayerMove
            {
                position = position,
                isBlack = (moveColor == 1),
                moveNumber = currentMoveNumber,
                autoPosition = -1, // Will be set if auto-place happens
                autoIsBlack = false,
                playerStone = playerStone,
                autoStone = null
            };
            
            currentMoveNumber++;

            // Apply capture rules after player's move
            ApplyCaptureRules(position, moveColor);
            
            yield return new WaitForSeconds(0.1f);
            
            // Filter valid routes to only those that match the placed move
            List<int> newValidRoutes = new List<int>();
            foreach (int routeIdx in matchingRoutes)
            {
                var route = currentProblemData.routes[routeIdx];
                if (route == null || route.moves == null) continue;
                
                // Find route end (999 marker)
                int routeEndIndex = route.moves.Count;
                for (int i = 0; i < route.moves.Count; i++)
                {
                    if (route.moves[i] == 999)
                    {
                        routeEndIndex = i;
                        break;
                    }
                }
                
                // Check if route matches all placed moves (up to route end)
                bool matches = true;
                for (int i = 0; i < placedMoves.Count; i++)
                {
                    if (i >= routeEndIndex || route.moves[i] != placedMoves[i])
                    {
                        matches = false;
                        break;
                    }
                }
                
                // Route is still valid if it matches and has more moves (not at 999)
                if (matches && placedMoves.Count < routeEndIndex)
                {
                    newValidRoutes.Add(routeIdx);
                }
            }
            validRouteIndices = newValidRoutes;
            
            // Auto-place next stone (opposite color) if routes continue
            if (validRouteIndices.Count > 0)
            {
                // Find the next move position (should be same for all valid routes at this point)
                int nextMoveIndex = placedMoves.Count;
                int nextPosition = -1;
                
                foreach (int routeIdx in validRouteIndices)
                {
                    var route = currentProblemData.routes[routeIdx];
                    if (route != null && route.moves != null && nextMoveIndex < route.moves.Count)
                    {
                        nextPosition = route.moves[nextMoveIndex];
                        break; // All valid routes should have same next move
                    }
                }
                
                if (nextPosition >= 0 && nextPosition != 999)
                {
                    // Auto-place next stone (color based on move number: odd = firstColor, even = opposite)
                    int autoMoveColor = GetColorForMove(currentMoveNumber);
                    GameObject autoStone = PlaceInteractiveStone(nextPosition, autoMoveColor == 1, currentMoveNumber);
                    SetOrderLabelForMove(autoMoveColor, currentMoveNumber);
                    placedMoves.Add(nextPosition);
                    
                    // Update player move with auto-placed stone info
                    playerMove.autoPosition = nextPosition;
                    playerMove.autoIsBlack = (autoMoveColor == 1);
                    playerMove.autoStone = autoStone;
                    
                    currentMoveNumber++;
                    
                    // Apply capture rules after auto move
                    ApplyCaptureRules(nextPosition, autoMoveColor);
                    
                    yield return new WaitForSeconds(0.5f);
                    
                    // Update valid routes again after auto-place
                    newValidRoutes = new List<int>();
                    foreach (int routeIdx in validRouteIndices)
                    {
                        var route = currentProblemData.routes[routeIdx];
                        if (route == null || route.moves == null) continue;
                        
                        bool matches = true;
                        for (int i = 0; i < placedMoves.Count; i++)
                        {
                            if (i >= route.moves.Count || route.moves[i] == 999 || route.moves[i] != placedMoves[i])
                            {
                                matches = false;
                                break;
                            }
                        }
                        
                        // Check if route has more moves (not at 999)
                        int nextIdx = placedMoves.Count;
                        if (matches && nextIdx < route.moves.Count && route.moves[nextIdx] != 999)
                        {
                            newValidRoutes.Add(routeIdx);
                        }
                    }
                    validRouteIndices = newValidRoutes;
                }
            }
            
            // Check if a route is complete (reached 999 or all moves placed)
            int completedRouteIndex = -1;
            foreach (int routeIdx in validRouteIndices)
            {
                var route = currentProblemData.routes[routeIdx];
                if (route == null || route.moves == null) continue;
                
                // Find where 999 appears in the route (end marker)
                int routeEndIndex = route.moves.Count;
                for (int i = 0; i < route.moves.Count; i++)
                {
                    if (route.moves[i] == 999)
                    {
                        routeEndIndex = i;
                        break;
                    }
                }
                
                // Check if all moves up to 999 have been placed
                if (placedMoves.Count >= routeEndIndex)
                {
                    bool isComplete = true;
                    for (int i = 0; i < routeEndIndex; i++)
                    {
                        if (i >= placedMoves.Count || route.moves[i] != placedMoves[i])
                        {
                            isComplete = false;
                            break;
                        }
                    }
                    
                    if (isComplete)
                    {
                        completedRouteIndex = routeIdx;
                        break;
                    }
                }
            }
            
            // Also check matchingRoutes for completion (in case route completed immediately after player move)
            if (completedRouteIndex < 0)
            {
                foreach (int routeIdx in matchingRoutes)
                {
                    var route = currentProblemData.routes[routeIdx];
                    if (route == null || route.moves == null) continue;
                    
                    // Find where 999 appears
                    int routeEndIndex = route.moves.Count;
                    for (int i = 0; i < route.moves.Count; i++)
                    {
                        if (route.moves[i] == 999)
                        {
                            routeEndIndex = i;
                            break;
                        }
                    }
                    
                    // Check if all moves up to 999 have been placed
                    if (placedMoves.Count >= routeEndIndex)
                    {
                        bool isComplete = true;
                        for (int i = 0; i < routeEndIndex; i++)
                        {
                            if (i >= placedMoves.Count || route.moves[i] != placedMoves[i])
                            {
                                isComplete = false;
                                break;
                            }
                        }
                        
                        if (isComplete)
                        {
                            completedRouteIndex = routeIdx;
                            break;
                        }
                    }
                }
            }
            
            if (completedRouteIndex >= 0)
            {
                // Route completed - show result
                var completedRoute = currentProblemData.routes[completedRouteIndex];
                
                // GF5 correct route logic: Route 0 is correct, OR route length is odd
                bool isCorrect = false;
                if (completedRouteIndex == 0)
                {
                    // First route (index 0) is always correct
                    isCorrect = true;
                }
                else
                {
                    // Check if route length is odd (number of moves before 999)
                    int routeEndIndex = completedRoute.moves.Count;
                    for (int i = 0; i < completedRoute.moves.Count; i++)
                    {
                        if (completedRoute.moves[i] == 999)
                        {
                            routeEndIndex = i;
                            break;
                        }
                    }
                    // Route length is odd if routeEndIndex is odd
                    isCorrect = (routeEndIndex % 2 == 1);
                }
                
            yield return new WaitForSeconds(0.1f);
            ShowRouteIndicator(isCorrect);
            yield return new WaitForSeconds(0.1f);
            ShowResultWindow(completedRoute.description, isCorrect);
                
                // Reset GF5 state
                ResetGF5State();
            }
            else
            {
                // Continue gameplay - allow input again
                isGamePlayMode = true;
                // Add player move to history if not already added
                if (playerMoveHistory.Count == 0 || playerMoveHistory[playerMoveHistory.Count - 1].position != position)
                {
                    playerMoveHistory.Add(playerMove);
                }
                
                // Update back button state
                UpdateBackButtonState();
                
                isPlayingGF5Route = false;
            }
        }
        
        /// <summary>
        /// Resets GF5 gameplay state.
        /// </summary>
        void ResetGF5State()
        {
            placedMoves.Clear();
            validRouteIndices.Clear();
            currentMoveNumber = 0;
            isPlayingGF5Route = false;
        }
        
        IEnumerator PlayRoute(int routeIndex, bool saveStatus = true)
        {
            if (currentProblemData == null || routeIndex < 0 || routeIndex >= currentProblemData.routes.Count) yield break;
            var route = currentProblemData.routes[routeIndex];
            if (route == null || route.moves == null || route.moves.Count == 0) yield break;
            
            isGamePlayMode = false; // prevent other input during playback
            
            int currentColor = currentProblemData.firstColor; // 1=black,2=white
            int moveNumber = 1;
            // Answer number maps directly to route index: answerNumber 0 = route index 0 (first route), answerNumber 1 = route index 1 (second route), etc.
            // answerNumber -1 means no answer number (GF5 files), treat as 0 (first route is correct)
            int effectiveAnswerNumber = (currentProblemData.answerNumber < 0) ? 0 : currentProblemData.answerNumber;
            bool isCorrectRoute = (routeIndex == effectiveAnswerNumber);
            Debug.Log($"+++++++ effectiveAnswerNumber: {effectiveAnswerNumber}, +++++++++");
            
            // First move
            PlaceInteractiveStone(route.moves[0], currentColor == 1, moveNumber);
            SetOrderLabelForMove(currentColor, moveNumber);

            // Apply capture rules for first move in route
            ApplyCaptureRules(route.moves[0], currentColor);

            moveNumber++;
            
            // Indicator after 0.1s (only show for player answers, not when showing answer)
            yield return new WaitForSeconds(0.1f);
            ShowRouteIndicator(isCorrectRoute, saveStatus);
            
            // Remaining moves
            for (int i = 1; i < route.moves.Count; i++)
            {
                currentColor = (currentColor == 1) ? 2 : 1; // alternate color
                yield return new WaitForSeconds(0.5f);
                PlaceInteractiveStone(route.moves[i], currentColor == 1, moveNumber);
                SetOrderLabelForMove(currentColor, moveNumber);

                // Apply capture rules after each move in route playback
                ApplyCaptureRules(route.moves[i], currentColor);

                moveNumber++;
            }
            
            // Finish with result window
            // saveStatus: true for player answers, false for showing answer
            yield return new WaitForSeconds(0.1f);
            ShowResultWindow(route.description, isCorrectRoute, saveStatus);
        }
        
        /// <summary>
        /// Plays the answer route based on answerNumber from the gfs file.
        /// For GFS files: uses answerNumber to select the correct route.
        /// For GF5 files: uses route index 0 (first route).
        /// This is for showing the answer, NOT for player answers, so it doesn't save status.
        /// </summary>
        IEnumerator PlayAnswerRoute()
        {
            if (currentProblemData == null || currentProblemData.routes == null || currentProblemData.routes.Count == 0)
                yield break;
            
            // Determine which route to play based on answerNumber
            // answerNumber -1 means GF5 file (no answer number), use route 0
            // answerNumber >= 0 means GFS file, use that route index
            int routeIndex = (currentProblemData.answerNumber < 0) ? 0 : currentProblemData.answerNumber;
            
            if (routeIndex < 0 || routeIndex >= currentProblemData.routes.Count)
            {
                Debug.LogWarning($"ProblemDisplayScreen: Invalid route index {routeIndex} (answerNumber: {currentProblemData.answerNumber}, routes count: {currentProblemData.routes.Count})");
                yield break;
            }
            
            // Use PlayRoute coroutine with saveStatus = false (don't save status when showing answer)
            yield return StartCoroutine(PlayRoute(routeIndex, false));
        }
        
        void ShowResultWindow(string routeDescription, bool isCorrect, bool saveStatus = true)
        {
            isResultWindow = true;
            isGamePlayMode = false;
            HideCursor();
            
            if (selectContainer != null) selectContainer.SetActive(false);
            if (gamePlayButton != null) gamePlayButton.SetActive(false);
            if (window02 != null) window02.SetActive(true);
            
            if (descriptionLabel2 != null)
            {
                // Configure label for text wrapping within container bounds
                ConfigureLabelForWrapping(descriptionLabel2);
                descriptionLabel2.text = ProblemDataDecoder.FormatDescription(routeDescription);
            }
            
            // Only update status and show solved indicator if this is a player answer (saveStatus = true)
            // When showing the answer (saveStatus = false), don't change the problem's solved status
            if (saveStatus)
            {
                // Correct handling - only save status for player answers
                if (isCorrect)
                {
                    if (solved01 != null)
                    {
                        solved01.SetActive(true);
                        UILabel solvedLabel = solved01.GetComponent<UILabel>() ?? solved01.GetComponentInChildren<UILabel>();
                        if (solvedLabel != null) solvedLabel.text = "Solved";
                    }
                    
                    if (DrillManager.Instance != null && DrillManager.Instance.progress != null)
                    {
                        DrillManager.Instance.progress.SetStatus(DrillManager.Instance.selectedDifficulty, DrillManager.Instance.selectedProblemType, DrillManager.Instance.selectedProblemNumber, AnswerStatus.Correct);
                    }
                }
                else
                {
                    if (solved01 != null) solved01.SetActive(false);
                }
            }
            else
            {
                // Showing answer - don't show solved indicator or change status
                if (solved01 != null) solved01.SetActive(false);
            }
        }

        void OnPreviousProblem()
        {
            Debug.Log("ProblemDisplayScreen: OnPreviousProblem called");
            
            if (isConfirming)
            {
                Debug.LogWarning("ProblemDisplayScreen: OnPreviousProblem - isConfirming is true, returning early");
                return;
            }
            
            isConfirming = true;
            StartCoroutine(OnPreviousProblemDelayed());
        }
        
        IEnumerator OnPreviousProblemDelayed()
        {
            Debug.Log("ProblemDisplayScreen: OnPreviousProblemDelayed - Coroutine started");
            try
            {
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                }
                
                // Check if we're already at the first problem - if so, don't show confirmed texture
                int currentNumber = DrillManager.Instance.selectedProblemNumber;
                bool isFirstProblem = (currentNumber <= 1);
                
                if (!isFirstProblem)
                {
                    // Change button texture to confirmed first (only if not disabled)
                    SetButtonTexture(previousButton, previousButtonConfirmed);
                    
                    // Wait 0.3 seconds for visual feedback
                    yield return new WaitForSeconds(0.3f);
                }

                if (DrillManager.Instance == null)
                {
                    Debug.LogError("ProblemDisplayScreen: OnPreviousProblem - DrillManager.Instance is null!");
                    UpdateNavigationButtons(); // Restore correct button state
                    isConfirming = false; // Reset before yield break
                    yield break;
                }
                
                int newNumber = currentNumber - 1;
                Debug.Log($"ProblemDisplayScreen: OnPreviousProblem - current: {currentNumber}, new: {newNumber}");
                
                if (newNumber >= 1)
                {
                    Debug.Log($"ProblemDisplayScreen: OnPreviousProblem - Navigating to problem {newNumber}");
                    try
                    {
                        DrillManager.Instance.SelectProblem(newNumber);
                        DisplayProblem(); // This calls UpdateNavigationButtons() which resets button texture
                        // Reset confirming flag immediately after navigation completes
                        isConfirming = false;
                        Debug.Log("ProblemDisplayScreen: OnPreviousProblemDelayed - Navigation complete, isConfirming reset");
                    }
                    catch (System.Exception ex)
                    {
                        Debug.LogError($"ProblemDisplayScreen: OnPreviousProblem - Exception during navigation: {ex.Message}");
                        UpdateNavigationButtons(); // Ensure buttons are in correct state
                        isConfirming = false; // Reset even on error
                    }
                    
                    // Small delay to ensure button texture update completes
                    yield return new WaitForSeconds(0.1f);
                }
                else
                {
                    Debug.LogWarning($"ProblemDisplayScreen: OnPreviousProblem - Cannot go to problem {newNumber} (must be >= 1)");
                    // Already at first problem - ensure disabled state is shown
                    UpdateNavigationButtons();
                }
            }
            finally
            {
                // ALWAYS reset confirming flag - this MUST execute
                isConfirming = false;
                Debug.Log("ProblemDisplayScreen: OnPreviousProblemDelayed - isConfirming reset to false (finally block)");
            }
        }

        void OnNextProblem()
        {
            Debug.Log("ProblemDisplayScreen: OnNextProblem called");
            
            if (isConfirming)
            {
                Debug.LogWarning("ProblemDisplayScreen: OnNextProblem - isConfirming is true, returning early");
                return;
            }
            
            isConfirming = true;
            StartCoroutine(OnNextProblemDelayed());
        }
        
        IEnumerator OnNextProblemDelayed()
        {
            Debug.Log("ProblemDisplayScreen: OnNextProblemDelayed - Coroutine started");
            try
            {
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                }
                
                // Check if we're already at the last problem - if so, don't show confirmed texture
                int currentNumber = DrillManager.Instance.selectedProblemNumber;
                List<DrillProblem> problems = DrillManager.Instance.GetCurrentProblemList();
                int totalProblems = problems != null ? problems.Count : 0;
                bool isLastProblem = (currentNumber >= totalProblems);
                
                if (!isLastProblem && nextButton != null)
                {
                    // Change button texture to confirmed first (only if not disabled)
                    SetButtonTexture(nextButton, nextButtonConfirmed);
                    
                    // Wait 0.3 seconds for visual feedback
                    yield return new WaitForSeconds(0.3f);
                }

                if (DrillManager.Instance == null)
                {
                    Debug.LogError("ProblemDisplayScreen: OnNextProblem - DrillManager.Instance is null!");
                    UpdateNavigationButtons(); // Restore correct button state
                    isConfirming = false; // Reset before yield break
                    yield break;
                }
                
                int newNumber = currentNumber + 1;
                
                Debug.Log($"ProblemDisplayScreen: OnNextProblem - current: {currentNumber}, new: {newNumber}, total: {totalProblems}");
                
                if (newNumber <= totalProblems)
                {
                    Debug.Log($"ProblemDisplayScreen: OnNextProblem - Navigating to problem {newNumber}");
                    try
                    {
                        DrillManager.Instance.SelectProblem(newNumber);
                        DisplayProblem(); // This calls UpdateNavigationButtons() which resets button texture
                        // Reset confirming flag immediately after navigation completes
                        isConfirming = false;
                        Debug.Log("ProblemDisplayScreen: OnNextProblemDelayed - Navigation complete, isConfirming reset");
                    }
                    catch (System.Exception ex)
                    {
                        Debug.LogError($"ProblemDisplayScreen: OnNextProblem - Exception during navigation: {ex.Message}");
                        UpdateNavigationButtons(); // Ensure buttons are in correct state
                        isConfirming = false; // Reset even on error
                    }
                    
                    // Small delay to ensure button texture update completes
                    yield return new WaitForSeconds(0.1f);
                }
                else
                {
                    Debug.LogWarning($"ProblemDisplayScreen: OnNextProblem - Cannot go to problem {newNumber} (total: {totalProblems})");
                    // Already at last problem - ensure disabled state is shown
                    UpdateNavigationButtons();
                }
            }
            finally
            {
                // ALWAYS reset confirming flag - this MUST execute
                isConfirming = false;
                Debug.Log("ProblemDisplayScreen: OnNextProblemDelayed - isConfirming reset to false (finally block)");
            }
        }

        void OnListButton()
        {
            if (isConfirming) return;
            
            isConfirming = true;
            StartCoroutine(OnListButtonDelayed());
        }
        
        IEnumerator OnListButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }
            
            // Change button texture to confirmed first
            SetButtonTexture(listButton, listButtonConfirmed);
            
            // Wait 0.1 seconds for visual feedback
            yield return new WaitForSeconds(0.1f);

            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.ProblemList);
            }
            
            // Reset button texture to normal after action completes (only if button exists)
            if (listButton != null)
            {
                ResetButtonTexture(listButton, listButtonNormal);
            }
            
            isConfirming = false;
        }

        void OnOkButton()
        {
            if (isConfirming) return;
            if (!isResultWindow) return;
            isConfirming = true;
            StartCoroutine(OnOkButtonDelayed());
        }
        
        IEnumerator OnOkButtonDelayed()
        {
            // Change OK button texture
            SetButtonTexture(okButton, okButtonConfirmed);
            yield return new WaitForSeconds(0.3f);
            ResetButtonTexture(okButton, okButtonNormal);
            
            // Return to initial state
            ResetToSelectState();
            isConfirming = false;
        }
        
        // ========== GamePlayButton Mode Button Handlers ==========
        
        void OnBackButton()
        {
            if (isConfirming || playerMoveHistory.Count == 0) return;
            
            isConfirming = true;
            StartCoroutine(OnBackButtonDelayed());
        }
        
        IEnumerator OnBackButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
            
            SetButtonTexture(backButton, backButtonConfirmed);
            yield return new WaitForSeconds(0.3f);
            
            // Undo last player move (and its auto-placed stone if any)
            UndoLastMove();
            
            ResetButtonTexture(backButton, playerMoveHistory.Count > 0 ? backButtonNormal : backButtonDisabled);
            UpdateBackButtonState();
            isConfirming = false;
        }
        
        void OnSelectProblemButton()
        {
            if (isConfirming) return;
            
            isConfirming = true;
            StartCoroutine(OnSelectProblemButtonDelayed());
        }
        
        IEnumerator OnSelectProblemButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }
            
            SetButtonTexture(selectProblemButton, selectProblemButtonConfirmed);
            yield return new WaitForSeconds(0.3f);
            
            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.ProblemList);
            }
            
            ResetButtonTexture(selectProblemButton, selectProblemButtonNormal);
            isConfirming = false;
        }
        
        void OnReviewButton()
        {
            if (isConfirming) return;
            
            isConfirming = true;
            StartCoroutine(OnReviewButtonDelayed());
        }
        
        IEnumerator OnReviewButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
            
            SetButtonTexture(reviewButton, reviewButtonConfirmed);
            yield return new WaitForSeconds(0.3f);
            
            // Show Review instead of GamePlayButton
            if (gamePlayButton != null) gamePlayButton.SetActive(false);
            if (reviewObject != null) reviewObject.SetActive(true);

            // Enter Review mode with free placement and Go rules
            isReviewMode = true;
            isGamePlayMode = true; // Enable cursor movement in Review mode

            // Reset review history and next color, and back-button state
            ResetReviewMode();

            // Ensure cursor is visible for review input
            ShowCursor();
            
            ResetButtonTexture(reviewButton, reviewButtonNormal);
            isConfirming = false;
        }
        
        void OnReviewBackButton()
        {
            if (isConfirming) return;
            
            // Return from Review to GamePlayButton
            isReviewMode = false;
            if (reviewObject != null) reviewObject.SetActive(false);
            if (gamePlayButton != null) gamePlayButton.SetActive(true);
        }
        
        void OnRestartButton()
        {
            if (isConfirming) return;
            
            isConfirming = true;
            StartCoroutine(OnRestartButtonDelayed());
        }
        
        IEnumerator OnRestartButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
            
            SetButtonTexture(restartButton, restartButtonConfirmed);
            yield return new WaitForSeconds(0.3f);
            
            // Restart gameplay: clear all moves and restore initial state
            RestartGameplay();
            
            ResetButtonTexture(restartButton, restartButtonNormal);
            isConfirming = false;
        }
        
        void OnShowAnswerButton()
        {
            if (isConfirming || isAnswerDialogOpen || currentProblemData == null || currentProblemData.routes == null || currentProblemData.routes.Count == 0) return;
            
            isConfirming = true;
            StartCoroutine(OnShowAnswerButtonDelayed());
        }
        
        IEnumerator OnShowAnswerButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
            
            SetButtonTexture(showAnswerButton, showAnswerButtonConfirmed);
            yield return new WaitForSeconds(0.1f);
            
            ResetButtonTexture(showAnswerButton, showAnswerButtonNormal);
            isConfirming = false;
            
            // Open answer confirmation dialog
            OpenAnswerDialog();
        }
        
        void OpenAnswerDialog()
        {
            if (answerDialog == null)
            {
                Debug.LogWarning("ProblemDisplayScreen: AnswerDialog is null!");
                return;
            }
            
            // Ensure buttons are found
            AutoFindAnswerDialog();
            
            isAnswerDialogOpen = true;
            answerSelectedButton = 0; // Default to "No" (Cancel)
            answerHoveredButton = -1; // Reset hover state
            
            // Show the dialog
            answerDialog.SetActive(true);
            
            // Re-setup button handlers now that dialog is active (ensures colliders and event handlers work)
            SetupAnswerDialogHandlers();
            
            // Set the message text
            if (answerMessageLabel != null)
            {
                answerMessageLabel.text = "解答を表示しますか?";
            }
            
            // Update button visuals
            UpdateAnswerDialogButtons();
        }
        
        void CloseAnswerDialog(bool confirmed)
        {
            if (!isAnswerDialogOpen) return;
            
            if (confirmed)
            {
                // Show confirmed state briefly, then play route
                StartCoroutine(CloseAnswerDialogDelayed(true));
            }
            else
            {
                // Cancel - close immediately
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                }
                isAnswerDialogOpen = false;
                if (answerDialog != null)
                {
                    answerDialog.SetActive(false);
                }
            }
        }
        
        IEnumerator CloseAnswerDialogDelayed(bool playRoute)
        {
            // Show confirmed button state
            UpdateAnswerDialogButtons(true);
            
            yield return new WaitForSeconds(0.1f);
            
            isAnswerDialogOpen = false;
            if (answerDialog != null)
            {
                answerDialog.SetActive(false);
            }
            
            if (playRoute)
            {
                // Play the answer route
                yield return StartCoroutine(PlayAnswerRoute());
            }
        }
        
        void UpdateAnswerDialogButtons(bool confirmed = false)
        {
            // Determine which button should be visually selected
            // If mouse is currently hovering, use hovered button, otherwise use keyboard selection
            // answerHoveredButton is only set when actively hovering, so we check if it's >= 0
            int visualSelectedButton = (answerHoveredButton >= 0) ? answerHoveredButton : answerSelectedButton;
            
            // Cancel button (No)
            if (answerCancelButton != null)
            {
                string sprite;
                if (confirmed && answerSelectedButton == 0)
                {
                    sprite = answerCancelConfirmedSprite;
                }
                else
                {
                    // Only show selected if this button is visually selected
                    sprite = (visualSelectedButton == 0) ? answerCancelSelectedSprite : answerCancelNormalSprite;
                }
                SetAnswerDialogButtonSprite(answerCancelButton, sprite);
            }
            
            // Accept button (Yes)
            if (answerAcceptButton != null)
            {
                string sprite;
                if (confirmed && answerSelectedButton == 1)
                {
                    sprite = answerAcceptConfirmedSprite;
                }
                else
                {
                    // Only show selected if this button is visually selected
                    sprite = (visualSelectedButton == 1) ? answerAcceptSelectedSprite : answerAcceptNormalSprite;
                }
                SetAnswerDialogButtonSprite(answerAcceptButton, sprite);
            }
        }
        
        void SetAnswerDialogButtonSprite(UIButton button, string spriteName)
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
        
        void HandleAnswerDialogInput(KEYS key)
        {
            switch (key)
            {
                case KEYS.LEFT:
                case KEYS.RIGHT:
                    // Toggle between No and Yes
                    answerSelectedButton = answerSelectedButton == 0 ? 1 : 0;
                    answerHoveredButton = -1; // Clear mouse hover when using keyboard
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                    }
                    UpdateAnswerDialogButtons();
                    break;
                    
                case KEYS.A:
                    // Confirm selected button
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
                    }
                    CloseAnswerDialog(answerSelectedButton == 1); // Yes = 1, No = 0
                    break;
                    
                case KEYS.B:
                    // Same as confirming "No"
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                    }
                    CloseAnswerDialog(false);
                    break;
            }
        }
        
        void OnMenuButton()
        {
            if (isConfirming) return;
            
            isConfirming = true;
            StartCoroutine(OnMenuButtonDelayed());
        }
        
        IEnumerator OnMenuButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }
            
            SetButtonTexture(menuButton, menuButtonConfirmed);
            yield return new WaitForSeconds(0.1f);
            
            // Show Menu
            OpenMenu();
            
            ResetButtonTexture(menuButton, menuButtonNormal);
            isConfirming = false;
        }
        
        /// <summary>
        /// Opens the Menu window and initializes button selection.
        /// </summary>
        void OpenMenu()
        {
            if (menuObject != null)
            {
                menuObject.SetActive(true);
                isMenuOpen = true;
                selectedMenuButtonIndex = 0; // Default to GoToProblemList
                menuHoveredButtonIndex = -1; // Reset hover state
                
                // Load menu window background texture (Win_m3.png)
                UITexture menuWindowBg = menuObject.GetComponent<UITexture>();
                if (menuWindowBg == null)
                {
                    menuWindowBg = menuObject.GetComponentInChildren<UITexture>();
                }
                if (menuWindowBg != null)
                {
                    Texture2D bgTexture = Resources.Load<Texture2D>("IgodrillAssets/css/img/M-3/Win_m3");
                    if (bgTexture != null)
                    {
                        menuWindowBg.mainTexture = bgTexture;
                    }
                }
                
                UpdateMenuButtonSelection();
            }
        }
        
        /// <summary>
        /// Closes the Menu window.
        /// </summary>
        void CloseMenu()
        {
            if (menuObject != null)
            {
                menuObject.SetActive(false);
            }
            isMenuOpen = false;
        }
        
        /// <summary>
        /// Handle mouse hover on menu buttons
        /// </summary>
        // void OnMenuButtonHover(int buttonIndex, bool isOver)
        // {
        //     if (!isMenuOpen) return;
            
        //     if (isOver)
        //     {
        //         menuHoveredButtonIndex = buttonIndex;
        //     }
        //     else
        //     {
        //         // When mouse leaves, revert to keyboard selection state
        //         menuHoveredButtonIndex = -1;
        //     }
            
        //     // Update button visuals (hover takes priority over keyboard selection)
        //     UpdateMenuButtonSelection();
        // }
        
        /// <summary>
        /// Updates menu button textures based on selection.
        /// </summary>
        void UpdateMenuButtonSelection()
        {
            if (menuButtons == null) return;
            
            // Determine which button should be visually selected
            // Mouse hover takes priority over keyboard selection
            int visualSelectedIndex = (menuHoveredButtonIndex >= 0) ? menuHoveredButtonIndex : selectedMenuButtonIndex;
            
            for (int i = 0; i < menuButtons.Length; i++)
            {
                if (menuButtons[i] == null) continue;
                
                // Only show selected if this button is visually selected
                bool isSelected = (i == visualSelectedIndex);
                SetMenuButtonTexture(menuButtons[i], i, isSelected);
            }
        }
        
        /// <summary>
        /// Sets the texture for a menu button based on its index and selection state.
        /// </summary>
        void SetMenuButtonTexture(UIButton button, int index, bool isSelected)
        {
            if (button == null) return;
            
            string textureName = "";
            switch (index)
            {
                case 0: // GoToProblemList
                    textureName = isSelected ? menuGoToProblemListSelected : menuGoToProblemListNormal;
                    break;
                case 1: // GoToProblemTypeSelection
                    textureName = isSelected ? menuGoToProblemTypeSelectionSelected : menuGoToProblemTypeSelectionNormal;
                    break;
                case 2: // GoToDifficultySelection
                    textureName = isSelected ? menuGoToDifficultySelectionSelected : menuGoToDifficultySelectionNormal;
                    break;
                case 3: // Settings
                    textureName = isSelected ? menuSettingsSelected : menuSettingsNormal;
                    break;
            }
            
            if (!string.IsNullOrEmpty(textureName))
            {
                SetButtonTexture(button, textureName);
            }
        }
        
        /// <summary>
        /// Moves menu selection up or down.
        /// </summary>
        void NavigateMenu(KEYS direction)
        {
            if (!isMenuOpen || menuButtons == null) return;
            
            int newIndex = selectedMenuButtonIndex;
            if (direction == KEYS.UP)
            {
                newIndex = (selectedMenuButtonIndex > 0) ? selectedMenuButtonIndex - 1 : menuButtons.Length - 1;
            }
            else if (direction == KEYS.DOWN)
            {
                newIndex = (selectedMenuButtonIndex < menuButtons.Length - 1) ? selectedMenuButtonIndex + 1 : 0;
            }
            
            if (newIndex != selectedMenuButtonIndex)
            {
                selectedMenuButtonIndex = newIndex;
                menuHoveredButtonIndex = -1; // Clear mouse hover when using keyboard
                UpdateMenuButtonSelection();
                
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
                }
            }
        }
        
        /// <summary>
        /// Confirms the selected menu button.
        /// </summary>
        void ConfirmMenuButton()
        {
            if (!isMenuOpen || menuButtons == null || selectedMenuButtonIndex < 0 || selectedMenuButtonIndex >= menuButtons.Length)
                return;
            
            if (isConfirming) return;
            
            isConfirming = true;
            StartCoroutine(ConfirmMenuButtonDelayed());
        }
        
        IEnumerator ConfirmMenuButtonDelayed()
        {
            // Show confirmed texture
            string confirmedTexture = "";
            switch (selectedMenuButtonIndex)
            {
                case 0: confirmedTexture = menuGoToProblemListConfirmed; break;
                case 1: confirmedTexture = menuGoToProblemTypeSelectionConfirmed; break;
                case 2: confirmedTexture = menuGoToDifficultySelectionConfirmed; break;
                case 3: confirmedTexture = menuSettingsConfirmed; break;
            }
            if (!string.IsNullOrEmpty(confirmedTexture) && menuButtons[selectedMenuButtonIndex] != null)
            {
                SetButtonTexture(menuButtons[selectedMenuButtonIndex], confirmedTexture);
            }
            
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }
            
            yield return new WaitForSeconds(0.1f);
            
            // Execute action based on selected button
            switch (selectedMenuButtonIndex)
            {
                case 0: // GoToProblemList
                    CloseMenu();
                    if (DrillManager.Instance != null)
                    {
                        DrillManager.Instance.ShowScreen(DrillScreen.ProblemList);
                    }
                    break;
                    
                case 1: // GoToProblemTypeSelection
                    CloseMenu();
                    if (DrillManager.Instance != null)
                    {
                        DrillManager.Instance.ShowScreen(DrillScreen.ProblemTypeSelection);
                    }
                    break;
                    
                case 2: // GoToDifficultySelection
                    CloseMenu();
                    if (DrillManager.Instance != null)
                    {
                        DrillManager.Instance.ShowScreen(DrillScreen.DifficultySelection);
                    }
                    break;
                    
                case 3: // Settings
                    CloseMenu();
                    if (settingsComponent != null)
                    {
                        settingsComponent.OpenSettings();
                    }
                    else
                    {
                        Debug.LogWarning("ProblemDisplayScreen: Settings component is not assigned!");
                    }
                    break;
            }
            
            // Reset button texture
            UpdateMenuButtonSelection();
            isConfirming = false;
        }
        
        /// <summary>
        /// Handles Cancel button in menu (closes menu).
        /// </summary>
        void OnMenuCancelButton()
        {
            if (!isMenuOpen || isConfirming) return;
            
            isConfirming = true;
            StartCoroutine(OnMenuCancelButtonDelayed());
        }
        
        IEnumerator OnMenuCancelButtonDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }
            
            if (menuCancelButton != null)
            {
                SetButtonTexture(menuCancelButton, menuCancelConfirmed);
            }
            
            yield return new WaitForSeconds(0.1f);
            
            CloseMenu();
            
            if (menuCancelButton != null)
            {
                SetButtonTexture(menuCancelButton, menuCancelNormal);
            }
            
            isConfirming = false;
        }
        
        // ========== Helper Methods for GamePlayButton Mode ==========
        
        /// <summary>
        /// Undoes the last player move (and its auto-placed stone if any).
        /// </summary>
        void UndoLastMove()
        {
            if (playerMoveHistory.Count == 0) return;
            
            PlayerMove lastMove = playerMoveHistory[playerMoveHistory.Count - 1];
            playerMoveHistory.RemoveAt(playerMoveHistory.Count - 1);
            
            // Remove player's stone
            if (lastMove.playerStone != null)
            {
                // Clear board state for this stone
                SetStoneColor(lastMove.position, 0);

                Destroy(lastMove.playerStone);
                allPlacedStones.Remove(lastMove.playerStone);
            }
            
            // Remove auto-placed stone if any
            if (lastMove.autoPosition >= 0 && lastMove.autoStone != null)
            {
                // Clear board state for auto stone
                SetStoneColor(lastMove.autoPosition, 0);

                Destroy(lastMove.autoStone);
                allPlacedStones.Remove(lastMove.autoStone);
            }
            
            // Update move number and order label
            currentMoveNumber = playerMoveHistory.Count > 0 
                ? playerMoveHistory[playerMoveHistory.Count - 1].moveNumber + 1 
                : 1;
            
            // Update order label
            if (currentMoveNumber > 1)
            {
                int prevMoveNum = playerMoveHistory[playerMoveHistory.Count - 1].moveNumber;
                bool prevIsBlack = playerMoveHistory[playerMoveHistory.Count - 1].isBlack;
                SetOrderLabelForMove(prevIsBlack ? 1 : 2, prevMoveNum);
            }
            else
            {
                UpdateOrderLabel(); // Reset to initial state
            }
            
            // Update GF5 state if applicable
            if (placedMoves.Count > 0)
            {
                placedMoves.RemoveAt(placedMoves.Count - 1);
                if (lastMove.autoPosition >= 0 && placedMoves.Count > 0)
                {
                    placedMoves.RemoveAt(placedMoves.Count - 1);
                }
            }
        }

        // ===================== Review mode helpers =====================

        /// <summary>
        /// Places a stone in Review mode (no route logic), updates internal board state,
        /// attaches a move number label, and returns the created stone GameObject.
        /// </summary>
        GameObject PlaceReviewStone(int position, int color, int moveNumber)
        {
            if (currentProblemData == null) return null;

            int boardIndex = currentProblemData.boardType - 1;
            if (boardIndex < 0 || boardIndex >= boards.Length) return null;
            GameObject board = boards[boardIndex];
            if (board == null) return null;

            bool isBoard01 = (currentProblemData.boardType == 1);
            bool isBlack = (color == 1);

            // In review we DO attach move numbers according to move order
            PlaceStone(board, position, isBlack, isBoard01, boardIndex, true, moveNumber);

            GameObject stone = instantiatedStones.Count > 0 ? instantiatedStones[instantiatedStones.Count - 1] : null;
            if (stone != null && !allPlacedStones.Contains(stone))
            {
                allPlacedStones.Add(stone);
            }
            return stone;
        }

        /// <summary>
        /// Updates the Review back button (B) enabled/disabled appearance.
        /// </summary>
        void UpdateReviewBackButtonState()
        {
            if (reviewBackButton == null) return;
            string sprite = reviewMoveHistory.Count > 0 ? reviewBackNormal : reviewBackDisabled;
            SetButtonTexture(reviewBackButton, sprite);
        }

        /// <summary>
        /// Undo a single review move (stone + captured stones).
        /// Also removes any bug stones (restored stones) from moves that are no longer in history.
        /// </summary>
        void UndoLastReviewMove()
        {
            if (reviewMoveHistory.Count == 0) return;

            int moveIndex = reviewMoveHistory.Count - 1; // Index of move being undone
            ReviewMove last = reviewMoveHistory[moveIndex];
            reviewMoveHistory.RemoveAt(moveIndex);

            // Determine the move number of the move being undone (move index + 1, since moves are numbered starting from 1)
            int undoneMoveNumber = moveIndex + 1;
            
            // Remove only the restored stones that belong to this move (i.e., stones that were originally placed
            // by this move number before being captured and then restored)
            RemoveRestoredStonesForMoveNumber(undoneMoveNumber);

            // Remove the stone placed for this move
            if (last.stone != null)
            {
                instantiatedStones.Remove(last.stone);
                allPlacedStones.Remove(last.stone);
                Destroy(last.stone);
            }
            SetStoneColor(last.position, 0);

            // Restore captured stones (if any) with their original move numbers
            // These restored stones become "bug stones" and are tracked by their original move numbers
            if (last.capturedPositions != null && last.capturedColors != null && last.capturedPositions.Count > 0)
            {
                int count = Mathf.Min(last.capturedPositions.Count, last.capturedColors.Count);
                List<int> capturedMoveNumbers = last.capturedMoveNumbers ?? new List<int>();
                
                for (int i = 0; i < count; i++)
                {
                    int pos = last.capturedPositions[i];
                    int col = last.capturedColors[i];
                    bool isBlack = (col == 1);
                    int moveNumber = (i < capturedMoveNumbers.Count) ? capturedMoveNumbers[i] : 0;

                    // Always restore captured stones, regardless of move number
                    // (moveNumber may be 0 for initial stones or if we couldn't determine it)
                    if (currentProblemData != null)
                    {
                        int boardIndex = currentProblemData.boardType - 1;
                        if (boardIndex >= 0 && boardIndex < boards.Length && boards[boardIndex] != null)
                        {
                            bool isBoard01 = (currentProblemData.boardType == 1);
                            
                            // Always try to restore with move number if we have one
                            // If moveNumber is 0, it means we couldn't determine it (might be an initial stone)
                            // but we should still restore the stone visually
                            bool attachNumber = (moveNumber > 0);
                            PlaceStone(boards[boardIndex], pos, isBlack, isBoard01, boardIndex, attachNumber, moveNumber);
                            
                            // Track ALL restored stones, but only by move number if we have one
                            // For stones with moveNumber > 0, track by their move number for proper cleanup
                            if (instantiatedStones.Count > 0)
                            {
                                GameObject restoredStone = instantiatedStones[instantiatedStones.Count - 1];
                                if (restoredStone != null)
                                {
                                    if (moveNumber > 0)
                                    {
                                        // Track by original move number (for stones placed in Review mode)
                                        if (!restoredStonesByMoveNumber.ContainsKey(moveNumber))
                                        {
                                            restoredStonesByMoveNumber[moveNumber] = new List<GameObject>();
                                        }
                                        restoredStonesByMoveNumber[moveNumber].Add(restoredStone);
                                    }
                                    else
                                    {
                                        // For stones with unknown move number (0), track them by the move that captured them
                                        // This way they can still be cleaned up when that move is undone again
                                        if (!restoredStonesByMoveNumber.ContainsKey(undoneMoveNumber))
                                        {
                                            restoredStonesByMoveNumber[undoneMoveNumber] = new List<GameObject>();
                                        }
                                        restoredStonesByMoveNumber[undoneMoveNumber].Add(restoredStone);
                                    }
                                }
                            }
                        }
                    }

                    SetStoneColor(pos, col);
                }
            }

            // After undo, side to move becomes the color of the undone move
            reviewNextColor = last.color;

            UpdateReviewBackButtonState();
        }
        
        /// <summary>
        /// Removes all restored stones (bug stones) that belong to the given move number.
        /// This is called when undoing a move - we only remove restored stones that were originally
        /// placed by that move number (before being captured and restored).
        /// </summary>
        void RemoveRestoredStonesForMoveNumber(int moveNumber)
        {
            if (!restoredStonesByMoveNumber.ContainsKey(moveNumber))
            {
                return; // No restored stones for this move number
            }
            
            List<GameObject> restoredStones = restoredStonesByMoveNumber[moveNumber];
            foreach (GameObject restoredStone in restoredStones)
            {
                if (restoredStone != null)
                {
                    instantiatedStones.Remove(restoredStone);
                    allPlacedStones.Remove(restoredStone);
                    // Clear board state for the restored stone
                    Vector3 pos = restoredStone.transform.localPosition;
                    int boardPos = GetPositionFromWorldPos(pos);
                    if (boardPos >= 0)
                    {
                        SetStoneColor(boardPos, 0);
                    }
                    Destroy(restoredStone);
                }
            }
            
            // Remove entry from dictionary
            restoredStonesByMoveNumber.Remove(moveNumber);
        }
        
        /// <summary>
        /// Helper: Gets board position from world position (reverse of CalculateStonePosition).
        /// Returns -1 if position cannot be determined.
        /// </summary>
        int GetPositionFromWorldPos(Vector3 worldPos)
        {
            // This is approximate - we'd need to reverse the calculation from CalculateStonePosition
            // For now, iterate through all positions to find the closest match
            for (int pos = 0; pos < BOARD_SIZE * BOARD_SIZE; pos++)
            {
                Vector3 stonePos = CalculateStonePosition(pos);
                if (Vector3.Distance(stonePos, worldPos) < 0.1f)
                {
                    return pos;
                }
            }
            return -1;
        }

        /// <summary>
        /// Resets Review mode board to the state before any review moves.
        /// Clears all review stones including bug stones (restored from captures).
        /// </summary>
        void ResetReviewMode()
        {
            // Undo all review moves (this will remove all review stones and bug stones)
            while (reviewMoveHistory.Count > 0)
            {
                UndoLastReviewMove();
            }
            
            // Clear any remaining restored stones (should be none, but be safe)
            restoredStonesByMoveNumber.Clear();

            // Reset next color to problem's firstColor (or black as fallback)
            reviewNextColor = (currentProblemData != null && (currentProblemData.firstColor == 1 || currentProblemData.firstColor == 2))
                ? currentProblemData.firstColor
                : 1;

            UpdateReviewBackButtonState();
        }
        
        /// <summary>
        /// Saves the current board state when entering Review mode (to restore on exit).
        /// </summary>
        void SaveReviewInitialState()
        {
            // Save boardState snapshot
            if (boardState != null && boardState.Length == BOARD_SIZE * BOARD_SIZE)
            {
                reviewInitialBoardState = new int[boardState.Length];
                System.Array.Copy(boardState, reviewInitialBoardState, boardState.Length);
            }
            else
            {
                reviewInitialBoardState = null;
            }
            
            // Save snapshot of instantiated stones (copy the list of references)
            reviewInitialStones = new List<GameObject>(instantiatedStones);
            
            // Clear restored stones tracking (start fresh when entering Review)
            restoredStonesByMoveNumber.Clear();
        }
        
        /// <summary>
        /// Restores the board state to when Review mode was entered.
        /// Removes all Review stones (including bug stones) and restores the exact GamePlayButton state.
        /// </summary>
        void RestoreReviewInitialState()
        {
            // First, undo all review moves to remove all review stones and bug stones
            ResetReviewMode();
            
            // Clear and restore boardState from snapshot
            if (reviewInitialBoardState != null && reviewInitialBoardState.Length == BOARD_SIZE * BOARD_SIZE)
            {
                System.Array.Copy(reviewInitialBoardState, boardState, reviewInitialBoardState.Length);
            }
            
            // Remove all stones that weren't in the initial snapshot (should be none after ResetReviewMode, but be safe)
            // Actually, ResetReviewMode should have already removed all review stones.
            // The remaining stones should be the initial ones, so we don't need to do anything here.
            // But let's verify: if any stones exist that weren't in reviewInitialStones, remove them.
            // Actually, this is complex because stones might have been moved/destroyed. Let's trust ResetReviewMode.
            
            // Clear the saved state
            reviewInitialBoardState = null;
            reviewInitialStones = null;
        }

        /// <summary>
        /// Handles placing a stone in Review mode (A button).
        /// </summary>
        void HandleReviewPlaceStone()
        {
            if (!isReviewMode || currentProblemData == null) return;

            // Maximum 20 turns restriction in Review mode
            if (reviewMoveHistory.Count >= 20)
            {
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                }
                return;
            }

            int pos = GetPositionFromCursor();
            if (pos < 0) return;

            // Can't place on occupied point
            if (GetStoneColor(pos) != 0) return;

            int color = reviewNextColor;

            // Determine move number: existing review moves + 1
            int moveNumber = reviewMoveHistory.Count + 1;

            // Forbidden move / suicide check (Review mode only)
            if (IsForbiddenMove(pos, color))
            {
                if (SoundManager.ME != null)
                {
                    SoundManager.ME.PlayEM(SND_EFFECT.SE_NO);
                }
                return;
            }

            // Place stone visually and in board state, with move number
            GameObject stone = PlaceReviewStone(pos, color, moveNumber);

            // Apply capture rules and record captured stones for undo (including move numbers)
            List<int> capturedColors = new List<int>();
            List<int> capturedMoveNumbers = new List<int>();
            List<int> capturedPositions = ApplyCaptureRules(pos, color, capturedColors, capturedMoveNumbers);

            ReviewMove move = new ReviewMove
            {
                position = pos,
                color = color,
                stone = stone,
                capturedPositions = capturedPositions,
                capturedColors = capturedColors,
                capturedMoveNumbers = capturedMoveNumbers,
                restoredStones = null // Not used anymore - we track restored stones globally
            };
            reviewMoveHistory.Add(move);

            // Alternate color
            reviewNextColor = (color == 1) ? 2 : 1;

            // Enable back button
            UpdateReviewBackButtonState();

            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_STONE);
            }
        }

        /// <summary>
        /// Review mode: undo one move (B button).
        /// </summary>
        void OnReviewUndo()
        {
            if (!isReviewMode) return;
            if (reviewMoveHistory.Count == 0) return;

            StartCoroutine(OnReviewUndoDelayed());
        }

        IEnumerator OnReviewUndoDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }

            if (reviewBackButton != null)
            {
                SetButtonTexture(reviewBackButton, reviewBackConfirmed);
            }

            yield return new WaitForSeconds(0.1f);

            UndoLastReviewMove();

            if (reviewBackButton != null)
            {
                UpdateReviewBackButtonState();
            }
        }

        /// <summary>
        /// Review mode: restart from the position at which Review was entered (L button).
        /// </summary>
        void OnReviewRestart()
        {
            if (!isReviewMode) return;
            StartCoroutine(OnReviewRestartDelayed());
        }

        IEnumerator OnReviewRestartDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }

            if (reviewRestartButton != null)
            {
                SetButtonTexture(reviewRestartButton, reviewRestartConfirmed);
            }

            yield return new WaitForSeconds(0.1f);

            ResetReviewMode();

            if (reviewRestartButton != null)
            {
                SetButtonTexture(reviewRestartButton, reviewRestartNormal);
            }
        }

        /// <summary>
        /// Review mode: exit to GamePlayButton mode (R button).
        /// </summary>
        void OnReviewReturnToGameplay()
        {
            if (!isReviewMode) return;
            StartCoroutine(OnReviewReturnToGameplayDelayed());
        }

        IEnumerator OnReviewReturnToGameplayDelayed()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }

            if (reviewReturnPlayModeButton != null)
            {
                SetButtonTexture(reviewReturnPlayModeButton, reviewReturnConfirmed);
            }

            yield return new WaitForSeconds(0.1f);

            // Undo all review moves and restore initial GamePlayButton state
            RestoreReviewInitialState();

            // Exit review: hide Review UI and show GamePlayButton UI
            isReviewMode = false;
            if (reviewObject != null) reviewObject.SetActive(false);
            if (gamePlayButton != null) gamePlayButton.SetActive(true);

            if (reviewReturnPlayModeButton != null)
            {
                SetButtonTexture(reviewReturnPlayModeButton, reviewReturnNormal);
            }
        }
        
        /// <summary>
        /// Restarts gameplay mode: clears all moves and restores initial state.
        /// </summary>
        void RestartGameplay()
        {
            // Clear all placed stones
            foreach (GameObject stone in allPlacedStones)
            {
                if (stone != null) Destroy(stone);
            }
            allPlacedStones.Clear();
            playerMoveHistory.Clear();
            
            // Reset GF5 state
            ResetGF5State();
            currentMoveNumber = 1;

            // Reset board state to initial problem position (visual stones are unchanged)
            ClearBoardState();
            if (currentProblemData != null)
            {
                foreach (int position in currentProblemData.blackStones)
                {
                    SetStoneColor(position, 1);
                }
                foreach (int position in currentProblemData.whiteStones)
                {
                    SetStoneColor(position, 2);
                }
            }
            
            // Reset order label
            UpdateOrderLabel();
            
            // Update back button state
            UpdateBackButtonState();
        }
        
        /// <summary>
        /// Updates the back button state (enabled/disabled) based on whether moves have been made.
        /// </summary>
        void UpdateBackButtonState()
        {
            if (backButton == null) return;
            
            if (playerMoveHistory.Count == 0)
            {
                // No moves made - disable back button
                SetButtonTexture(backButton, backButtonDisabled);
                backButton.isEnabled = false;
            }
            else
            {
                // Moves made - enable back button
                SetButtonTexture(backButton, backButtonNormal);
                backButton.isEnabled = true;
            }
        }
        
        public override void OnKeyPress(KEYS key, int nController)
        {
            Debug.Log($"ProblemDisplayScreen: OnKeyPress called - key: {key} (value: {(int)key}), isConfirming: {isConfirming}, GameObject active: {gameObject.activeInHierarchy}");
            
            if (isConfirming)
            {
                Debug.LogWarning("ProblemDisplayScreen: OnKeyPress - isConfirming is true, returning early");
                return;
            }
            
            // Check if settings window is open - if so, pass input to Settings component FIRST
            // This must be checked before menu and gameplay mode to prevent input conflicts
            if (settingsComponent != null && settingsComponent.IsOpen())
            {
                settingsComponent.HandleInput(key);
                return; // Important: return early to prevent other input handling
            }
            
            // If answer dialog is open, handle dialog input FIRST
            if (isAnswerDialogOpen)
            {
                HandleAnswerDialogInput(key);
                return; // Important: return early to prevent other input handling
            }
            
            // If menu is open, handle menu navigation
            if (isMenuOpen)
            {
                switch (key)
                {
                    case KEYS.UP:
                    case KEYS.DOWN:
                        NavigateMenu(key);
                        return;
                    
                    case KEYS.A:
                        ConfirmMenuButton();
                        return;
                    
                    case KEYS.B:
                        OnMenuCancelButton();
                        return;
                    
                    default:
                        // Ignore other keys when menu is open
                        return;
                }
            }
            
            // If result window is open, only allow OK via A
            if (isResultWindow)
            {
                if (key == KEYS.A)
                {
                    OnOkButton();
                }
                return;
            }
            
            // If in gameplay mode, handle cursor movement and gameplay buttons
            if (isGamePlayMode && !isReviewMode)
            {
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
                        MoveCursor(key);
                        return; // Don't process other keys when in gameplay mode
                    
                    case KEYS.A:
                        if (TryHandleRouteSelection())
                        {
                            return;
                        }
                        break;
                    
                    case KEYS.B:
                        // Back/Undo button - only if moves have been made
                        if (playerMoveHistory.Count > 0)
                        {
                            OnBackButton();
                        }
                        return;
                    
                    case KEYS.Y:
                        // SelectProblem button - go to ProblemListScreen
                        OnSelectProblemButton();
                        return;
                    
                    case KEYS.R:
                        // Review button - show Review
                        OnReviewButton();
                        return;
                    
                    case KEYS.L:
                        // Restart button - restart gameplay
                        OnRestartButton();
                        return;
                    
                    case KEYS.X:
                        // ShowAnswer button - play first route
                        OnShowAnswerButton();
                        return;
                    
                    case KEYS.PLUS:
                    case KEYS.MINUS:
                        // Menu button - show Menu
                        OnMenuButton();
                        return;
                }
            }
            
            // Also check for keyboard '+' key directly (handles cases where KeyCode.Plus doesn't match)
            // This checks for equals key (=) which produces '+' when Shift is held, or keypad plus
            if (isGamePlayMode && !isReviewMode && !isConfirming)
            {
                if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus))
                {
                    OnMenuButton();
                    return;
                }
            }
            
            // If in review mode, handle review-specific keys (free Go play)
            if (isReviewMode)
            {
                switch (key)
                {
                    case KEYS.UP:
                    case KEYS.DOWN:
                    case KEYS.LEFT:
                    case KEYS.RIGHT:
                        // Use the same cursor as gameplay
                        MoveCursor(key);
                        return;

                    case KEYS.A:
                        // Place stone alternating colors with Go rules
                        HandleReviewPlaceStone();
                        return;

                    case KEYS.B:
                        // Undo one move
                        OnReviewUndo();
                        return;

                    case KEYS.L:
                        // Restart review
                        OnReviewRestart();
                        return;

                    case KEYS.R:
                        // Exit review and return to GamePlayButton mode
                        OnReviewReturnToGameplay();
                        return;
                }
            }
            
            // Normal button handling
            switch (key)
            {
                case KEYS.A:
                    // Decision-01 button (A)
                    Debug.Log("ProblemDisplayScreen: A button pressed - calling OnDecisionButton");
                    OnDecisionButton();
                    break;
                    
                case KEYS.L:
                    // PrevProblem-01 button (L) - only if not in gameplay mode
                    if (!isGamePlayMode)
                    {
                        Debug.Log($"ProblemDisplayScreen: L button pressed (KEYS.L = {(int)KEYS.L}) - calling OnPreviousProblem");
                        OnPreviousProblem();
                    }
                    break;
                    
                case KEYS.R:
                    // NextProblem-01 button (R) - only if not in gameplay mode
                    if (!isGamePlayMode)
                    {
                        Debug.Log($"ProblemDisplayScreen: R button pressed (KEYS.R = {(int)KEYS.R}) - calling OnNextProblem");
                        OnNextProblem();
                    }
                    break;
                    
                case KEYS.Y:
                    // ProblemList-01 button (Y) - only if not in gameplay mode
                    if (!isGamePlayMode)
                    {
                        Debug.Log("ProblemDisplayScreen: Y button pressed - calling OnListButton");
                        OnListButton();
                    }
                    break;
                    
                case KEYS.B:
                    // Back button - return to Problem List
                    Debug.Log("ProblemDisplayScreen: B button pressed - returning to Problem List");
                    if (SoundManager.ME != null)
                    {
                        SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
                    }
                    if (DrillManager.Instance != null)
                    {
                        DrillManager.Instance.ShowScreen(DrillScreen.ProblemList);
                    }
                    break;
                    
                default:
                    Debug.Log($"ProblemDisplayScreen: OnKeyPress - Unhandled key: {key} (value: {(int)key})");
                    break;
            }
        }

        GameObject PlaceInteractiveStone(int position, bool isBlack, int moveNumber)
        {
            if (currentProblemData == null) return null;
            int boardIndex = currentProblemData.boardType - 1;
            if (boardIndex < 0 || boardIndex >= boards.Length) return null;
            GameObject board = boards[boardIndex];
            PlaceStone(board, position, isBlack, currentProblemData.boardType == 1, boardIndex, true, moveNumber);
            // Last added stone is at end of instantiatedStones
            GameObject stone = instantiatedStones.Count > 0 ? instantiatedStones[instantiatedStones.Count - 1] : null;
            if (stone != null && !allPlacedStones.Contains(stone))
            {
                allPlacedStones.Add(stone);
            }
            return stone;
        }
        
        void ShowRouteIndicator(bool isCorrect, bool saveStatus = true)
        {
            // Don't show indicator when showing answer (saveStatus = false)
            if (!saveStatus) return;
            
            if (currentProblemData == null) return;
            int boardIndex = currentProblemData.boardType - 1;
            if (boardIndex < 0 || boardIndex >= boards.Length) return;
            GameObject board = boards[boardIndex];
            GameObject prefab = isCorrect ? (boardIndex < correctPrefabs.Length ? correctPrefabs[boardIndex] : null)
                                          : (boardIndex < incorrectPrefabs.Length ? incorrectPrefabs[boardIndex] : null);
            if (prefab == null || board == null) return;
            
            GameObject indicator = NGUITools.AddChild(board, prefab);
            if (indicator == null || indicator == prefab)
            {
                indicator = GameObject.Instantiate(prefab, board.transform);
            }
            if (indicator != null)
            {
                indicator.transform.localPosition = Vector3.zero;
                indicator.transform.localRotation = Quaternion.identity;
                indicator.SetActive(true);
                instantiatedIndicators.Add(indicator);
            }
        }
        
        public override void OnKeyHold(KEYS key, int nController)
        {
            // Handle continuous cursor movement when direction key is held
            if (key == KEYS.UP || key == KEYS.DOWN || key == KEYS.LEFT || key == KEYS.RIGHT)
            {
                // Only in gameplay mode, not in menu/settings/review/result
                if (!isGamePlayMode || isReviewMode || isMenuOpen || isResultWindow || isConfirming)
                    return;
                if (settingsComponent != null && settingsComponent.IsOpen())
                    return;
                
                float currentTime = Time.time;
                
                // If this is a new direction key being held, start tracking
                if (heldDirectionKey != key)
                {
                    heldDirectionKey = key;
                    directionKeyHoldStartTime = currentTime;
                    lastContinuousMoveTime = currentTime;
                    return; // First move already handled by OnKeyPress
                }
                
                // Check if we've passed the initial delay (0.5s)
                float holdDuration = currentTime - directionKeyHoldStartTime;
                if (holdDuration < INITIAL_HOLD_DELAY)
                    return;
                
                // Check if enough time has passed for the next continuous move (0.2s)
                if (currentTime - lastContinuousMoveTime >= CONTINUOUS_MOVE_INTERVAL)
                {
                    MoveCursor(key);
                    lastContinuousMoveTime = currentTime;
                }
            }
            else
            {
                // Non-direction key pressed, reset held direction tracking
                heldDirectionKey = null;
            }
        }
    }
}

