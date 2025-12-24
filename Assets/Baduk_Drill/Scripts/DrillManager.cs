using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Screen states for drill mode
    /// </summary>
    public enum DrillScreen
    {
        DifficultySelection,
        ProblemTypeSelection,
        ProblemList,
        ProblemDisplay,
        ProblemAnswer,
        AnswerResult,
        ReviewMode
    }

    /// <summary>
    /// Main manager for drill mode
    /// Handles screen navigation and problem management
    /// </summary>
    public class DrillManager : KeyEventHandler
    {
        public static DrillManager Instance { get; private set; }

        [Header("Screen GameObjects")]
        public GameObject difficultySelectionScreen;
        public GameObject problemTypeSelectionScreen;
        public GameObject problemListScreen;
        public GameObject problemDisplayScreen;
        public GameObject problemAnswerScreen;
        public GameObject answerResultScreen;
        public GameObject reviewModeScreen;

        [Header("Current State")]
        public DrillScreen currentScreen = DrillScreen.DifficultySelection;
        public DrillDifficulty selectedDifficulty;
        public ProblemType selectedProblemType;
        public int selectedProblemNumber;

        [Header("Data")]
        public DrillProgress progress;
        private List<DrillProblem> currentProblems;
        private DrillProblem currentProblem;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Initialize progress
            if (progress == null)
            {
                progress = new DrillProgress();
            }

            currentProblems = new List<DrillProblem>();
        }

        void Start()
        {
            // Initialize controller
            if (Globals.applet_Mode != Applet_MODE.One_Mode)
            {
                try
                {
                    bool bol_value = ControllerAppletScript.ShowControllerSupportApplet(1);
                    Globals.applet_Mode = bol_value ? Applet_MODE.One_Mode : Applet_MODE.Two_Mode;
                }
                catch (System.Exception)
                {
                    Globals.applet_Mode = Applet_MODE.One_Mode;
                }
            }
            SetControllerMode((int)Globals.applet_Mode);

            // Show initial screen
            ShowScreen(DrillScreen.DifficultySelection);
        }

        void Update()
        {
            // Only handle keys globally if no child screen is active
            // Child screens (ProblemDisplayScreen, ProblemListScreen, etc.) handle their own keys
            // We only need to handle global keys like B (back) when appropriate
            if (currentScreen == DrillScreen.DifficultySelection || 
                currentScreen == DrillScreen.ProblemTypeSelection ||
                currentScreen == DrillScreen.ProblemList ||
                currentScreen == DrillScreen.ProblemDisplay)
            {
                // Let child screens handle their own keys - they call CheckKeyEvent() themselves
                // We only handle global B button here if needed
                // Debug log to confirm we're skipping CheckKeyEvent for ProblemDisplayScreen
                if (currentScreen == DrillScreen.ProblemDisplay && Time.frameCount % 60 == 0)
                {
                    Debug.Log($"DrillManager: Skipping CheckKeyEvent() because currentScreen is {currentScreen}");
                }
                return;
            }
            
            // For other screens or when no specific screen is active, handle keys globally
            CheckKeyEvent();
        }

        /// <summary>
        /// Switch to a different screen
        /// </summary>
        public void ShowScreen(DrillScreen screen)
        {
            // Hide all screens
            if (difficultySelectionScreen != null) difficultySelectionScreen.SetActive(false);
            if (problemTypeSelectionScreen != null) problemTypeSelectionScreen.SetActive(false);
            if (problemListScreen != null) problemListScreen.SetActive(false);
            if (problemDisplayScreen != null) problemDisplayScreen.SetActive(false);
            if (problemAnswerScreen != null) problemAnswerScreen.SetActive(false);
            if (answerResultScreen != null) answerResultScreen.SetActive(false);
            if (reviewModeScreen != null) reviewModeScreen.SetActive(false);

            // Show requested screen
            currentScreen = screen;
            switch (screen)
            {
                case DrillScreen.DifficultySelection:
                    if (difficultySelectionScreen != null) difficultySelectionScreen.SetActive(true);
                    break;
                case DrillScreen.ProblemTypeSelection:
                    if (problemTypeSelectionScreen != null) problemTypeSelectionScreen.SetActive(true);
                    break;
                case DrillScreen.ProblemList:
                    if (problemListScreen != null) problemListScreen.SetActive(true);
                    LoadProblemList();
                    break;
                case DrillScreen.ProblemDisplay:
                    if (problemDisplayScreen != null) problemDisplayScreen.SetActive(true);
                    break;
                case DrillScreen.ProblemAnswer:
                    if (problemAnswerScreen != null) problemAnswerScreen.SetActive(true);
                    break;
                case DrillScreen.AnswerResult:
                    if (answerResultScreen != null) answerResultScreen.SetActive(true);
                    break;
                case DrillScreen.ReviewMode:
                    if (reviewModeScreen != null) reviewModeScreen.SetActive(true);
                    break;
            }
        }

        public void SelectDifficulty(DrillDifficulty difficulty)
        {
            selectedDifficulty = difficulty;
            ShowScreen(DrillScreen.ProblemTypeSelection);
        }

        public void SelectProblemType(ProblemType type)
        {
            selectedProblemType = type;
            ShowScreen(DrillScreen.ProblemList);
        }

        public void SelectProblem(int problemNumber)
        {
            selectedProblemNumber = problemNumber;
            LoadProblem(problemNumber);
            ShowScreen(DrillScreen.ProblemDisplay);
        }

        void LoadProblemList()
        {
            // TODO: Load problems from data files
            currentProblems.Clear();
            int GetTotalProblemsForType(ProblemType type)
            {
                // Total problems per type (same as ProblemTypeSelectionScreen and ProblemListScreen)
                switch (type)
                {
                    case ProblemType.Fuseki: return 60;
                    case ProblemType.Tsumego: return 180;
                    case ProblemType.Tesuji: return 60;
                    case ProblemType.Yose: return 30;
                    case ProblemType.Semeai: return 30;
                    default: return 60;
                }
            }
            // Get total problems for the selected type
            int totalProblems = GetTotalProblemsForType(selectedProblemType);
            
            // Create problem objects for all available problems
            for (int i = 1; i <= totalProblems; i++)
            {
                DrillProblem problem = new DrillProblem();
                problem.problemNumber = i;
                problem.difficulty = selectedDifficulty;
                problem.type = selectedProblemType;
                problem.title = $"Problem {i}";
                currentProblems.Add(problem);
            }
        }

        void LoadProblem(int problemNumber)
        {
            // TODO: Load specific problem data
            currentProblem = currentProblems.Find(p => p.problemNumber == problemNumber);
        }

        public DrillProblem GetCurrentProblem()
        {
            return currentProblem;
        }

        public List<DrillProblem> GetCurrentProblemList()
        {
            return currentProblems;
        }

        // Required by KeyEventHandler
        public override void OnKeyPress(KEYS key, int nController)
        {
            // Handle back button globally
            if (key == KEYS.B)
            {
                OnBackButton();
            }
        }

        public override void OnKeyHold(KEYS key, int nController)
        {
            // Not needed for drill mode
        }

        void OnBackButton()
        {
            switch (currentScreen)
            {
                case DrillScreen.ProblemTypeSelection:
                    ShowScreen(DrillScreen.DifficultySelection);
                    break;
                case DrillScreen.ProblemList:
                    ShowScreen(DrillScreen.ProblemTypeSelection);
                    break;
                case DrillScreen.ProblemDisplay:
                    ShowScreen(DrillScreen.ProblemList);
                    break;
                case DrillScreen.ProblemAnswer:
                    ShowScreen(DrillScreen.ProblemDisplay);
                    break;
                case DrillScreen.ReviewMode:
                    ShowScreen(DrillScreen.ProblemAnswer);
                    break;
            }
        }

        /// <summary>
        /// Get difficulty display name in Japanese
        /// </summary>
        public static string GetDifficultyName(DrillDifficulty difficulty)
        {
            switch (difficulty)
            {
                case DrillDifficulty.Beginner: return "初級者編";
                case DrillDifficulty.Intermediate: return "中級者編";
                case DrillDifficulty.Advanced: return "上級者編";
                case DrillDifficulty.DanPlayer1: return "有段者編 I";
                case DrillDifficulty.DanPlayer2: return "有段者編 II";
                case DrillDifficulty.HighDan: return "高段者編";
                default: return "";
            }
        }

        /// <summary>
        /// Get difficulty level range text
        /// </summary>
        public static string GetDifficultyRange(DrillDifficulty difficulty)
        {
            switch (difficulty)
            {
                case DrillDifficulty.Beginner: return "入門~7級";
                case DrillDifficulty.Intermediate: return "6級~4級";
                case DrillDifficulty.Advanced: return "3級~1級";
                case DrillDifficulty.DanPlayer1: return "初段~二段";
                case DrillDifficulty.DanPlayer2: return "三段~四段";
                case DrillDifficulty.HighDan: return "五段~七段";
                default: return "";
            }
        }

        /// <summary>
        /// Get problem type display name in Japanese
        /// </summary>
        public static string GetProblemTypeName(ProblemType type)
        {
            switch (type)
            {
                case ProblemType.Fuseki: return "布石";
                case ProblemType.Tsumego: return "詰碁";
                case ProblemType.Tesuji: return "手筋";
                case ProblemType.Yose: return "ヨセ";
                case ProblemType.Semeai: return "攻め合い";
                default: return "";
            }
        }
    }
}

