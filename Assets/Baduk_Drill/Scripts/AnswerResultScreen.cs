using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Displays the result after answering a problem (correct or incorrect)
    /// Shows explanation and allows returning to problem display
    /// </summary>
    public class AnswerResultScreen : MonoBehaviour
    {
        [Header("UI Elements (NGUI)")]
        public UILabel headerText;
        public UILabel resultText;        // "正解!" or "残念でした"
        public UILabel explanationText;   // Explanation of the answer
        public UITexture boardImage;      // Board with solution displayed

        [Header("Buttons (NGUI)")]
        public UIButton okButton;        // Return to problem display (A)

        [Header("Result Graphics")]
        public GameObject correctIcon;   // Large O for correct
        public GameObject incorrectIcon; // Large X for incorrect

        private bool wasCorrect = false;

        void OnEnable()
        {
            SetupButtons();
            DisplayResult();
        }

        void SetupButtons()
        {
            if (okButton != null)
            {
                UIEventListener.Get(okButton.gameObject).onClick = (go) => OnOkButton();
            }
        }

        public void DisplayResult()
        {
            if (DrillManager.Instance == null) return;

            DrillProblem problem = DrillManager.Instance.GetCurrentProblem();
            if (problem == null) return;

            // Update header
            if (headerText != null)
            {
                headerText.text = $"{DrillManager.GetDifficultyName(problem.difficulty)} 問題 {problem.problemNumber:D2}【{DrillManager.GetProblemTypeName(problem.type)}】";
            }

            // TODO: Determine if answer was correct
            // For now, placeholder
            wasCorrect = true;

            // Show correct/incorrect icon
            if (correctIcon != null) correctIcon.SetActive(wasCorrect);
            if (incorrectIcon != null) incorrectIcon.SetActive(!wasCorrect);

            // Update result text
            if (resultText != null)
            {
                resultText.text = wasCorrect ? "正解!" : "残念でした";
            }

            // Update explanation
            if (explanationText != null)
            {
                explanationText.text = wasCorrect ? problem.correctExplanation : problem.incorrectExplanation;
            }

            // Render board with solution
            RenderBoard(problem);
        }

        void RenderBoard(DrillProblem problem)
        {
            // TODO: Render board with solution moves and markers
            if (boardImage != null)
            {
                Texture2D boardTexture = Resources.Load<Texture2D>("PNG/board/COMN_board19trim");
                if (boardTexture != null)
                {
                    boardImage.mainTexture = boardTexture;
                    boardImage.width = boardTexture.width;
                    boardImage.height = boardTexture.height;
                }
            }
        }

        void OnOkButton()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            // Update progress
            if (DrillManager.Instance != null && wasCorrect)
            {
                DrillProblem problem = DrillManager.Instance.GetCurrentProblem();
                if (problem != null)
                {
                    DrillManager.Instance.progress.SetStatus(
                        problem.difficulty,
                        problem.type,
                        problem.problemNumber,
                        AnswerStatus.Correct);
                }
            }

            // Return to problem display
            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.ProblemDisplay);
            }
        }
    }
}

