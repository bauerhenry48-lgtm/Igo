using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BadukDrill
{
    /// <summary>
    /// Difficulty levels for drill problems
    /// </summary>
    public enum DrillDifficulty
    {
        Beginner = 0,    // 入門~7級
        Intermediate,    // 6級~4級
        Advanced,        // 3級~1級
        DanPlayer1,      // 初段~二段
        DanPlayer2,      // 三段~四段
        HighDan          // 五段~七段
    }

    /// <summary>
    /// Problem types
    /// </summary>
    public enum ProblemType
    {
        Fuseki = 0,      // 布石 (Opening)
        Tsumego,         // 詰碁 (Life and Death)
        Tesuji,          // 手筋 (Skillful moves)
        Yose,            // ヨセ (Endgame)
        Semeai           // 攻め合い (Capturing race)
    }

    /// <summary>
    /// Problem answer status
    /// </summary>
    public enum AnswerStatus
    {
        Unanswered,      // Not attempted
        Correct,         // Answered correctly on first try (orange circle)
        CorrectRetry,    // Answered correctly after mistakes (blue circle)
        Incorrect        // Answered incorrectly (red X)
    }

    /// <summary>
    /// Represents a single move in the problem
    /// </summary>
    [System.Serializable]
    public class DrillMove
    {
        public int x;           // Board position X
        public int y;           // Board position Y
        public int stoneColor;  // 0=empty, 1=black, 2=white
        public string comment;  // Explanation text
        public bool isCorrect;  // Is this a correct move?
        
        [System.NonSerialized]
        public List<DrillMove> responses; // Computer responses to this move (non-serialized to avoid depth limit)

        public DrillMove()
        {
            responses = new List<DrillMove>();
        }
    }

    /// <summary>
    /// Represents a single drill problem
    /// </summary>
    [System.Serializable]
    public class DrillProblem
    {
        public int problemNumber;
        public DrillDifficulty difficulty;
        public ProblemType type;
        public string title;
        public string question;
        public int boardSize;           // 9, 13, or 19
        public byte[] initialBoard;     // Board state at start
        public List<DrillMove> correctMoves;   // Correct solution sequences
        public List<DrillMove> incorrectMoves; // Incorrect sequences with explanations
        public string correctExplanation;
        public string incorrectExplanation;
        
        public DrillProblem()
        {
            correctMoves = new List<DrillMove>();
            incorrectMoves = new List<DrillMove>();
        }
    }

    /// <summary>
    /// Manages drill progress and statistics
    /// </summary>
    [System.Serializable]
    public class DrillProgress
    {
        public Dictionary<string, AnswerStatus> problemStatus;
        
        public DrillProgress()
        {
            problemStatus = new Dictionary<string, AnswerStatus>();
        }

        public string GetProblemKey(DrillDifficulty difficulty, ProblemType type, int problemNumber)
        {
            return $"{difficulty}_{type}_{problemNumber}";
        }

        public AnswerStatus GetStatus(DrillDifficulty difficulty, ProblemType type, int problemNumber)
        {
            string key = GetProblemKey(difficulty, type, problemNumber);
            if (problemStatus.ContainsKey(key))
            {
                return problemStatus[key];
            }
            return AnswerStatus.Unanswered;
        }

        public void SetStatus(DrillDifficulty difficulty, ProblemType type, int problemNumber, AnswerStatus status)
        {
            string key = GetProblemKey(difficulty, type, problemNumber);
            problemStatus[key] = status;
            // Save to PlayerPrefs for persistence
            SaveStatusToPlayerPrefs(key, status);
        }
        
        /// <summary>
        /// Saves a problem status to PlayerPrefs for persistence across app restarts
        /// </summary>
        private void SaveStatusToPlayerPrefs(string key, AnswerStatus status)
        {
            string prefKey = $"DrillProgress_{key}";
            PlayerPrefs.SetInt(prefKey, (int)status);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Loads a problem status from PlayerPrefs
        /// </summary>
        private AnswerStatus LoadStatusFromPlayerPrefs(string key)
        {
            string prefKey = $"DrillProgress_{key}";
            if (PlayerPrefs.HasKey(prefKey))
            {
                int statusValue = PlayerPrefs.GetInt(prefKey);
                if (System.Enum.IsDefined(typeof(AnswerStatus), statusValue))
                {
                    return (AnswerStatus)statusValue;
                }
            }
            return AnswerStatus.Unanswered;
        }
        
        /// <summary>
        /// Gets status, checking PlayerPrefs if not in memory
        /// </summary>
        public AnswerStatus GetStatusWithPersistence(DrillDifficulty difficulty, ProblemType type, int problemNumber)
        {
            string key = GetProblemKey(difficulty, type, problemNumber);
            
            // First check in-memory dictionary
            if (problemStatus.ContainsKey(key))
            {
                return problemStatus[key];
            }
            
            // If not in memory, try loading from PlayerPrefs
            AnswerStatus savedStatus = LoadStatusFromPlayerPrefs(key);
            if (savedStatus != AnswerStatus.Unanswered)
            {
                // Restore to in-memory dictionary
                problemStatus[key] = savedStatus;
            }
            
            return savedStatus;
        }
    }
}

