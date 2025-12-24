using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Handles problem answering with board interaction
    /// </summary>
    public class ProblemAnswerScreen : MonoBehaviour
    {
        [Header("UI Elements (NGUI)")]
        public UILabel headerText;
        public UILabel questionText;
        public UITexture boardImage;

        [Header("Control Buttons (NGUI)")]
        public UIButton undoButton;      // 一手戻る (Y)
        public UIButton reviewButton;    // 検討 (X)
        public UIButton retryButton;     // もう一度 (R)
        public UIButton answerButton;    // 解答 (L)
        public UIButton problemButton;   // 問題 (B)
        public UIButton menuButton;      // メニュー (+)

        [Header("Game State")]
        private List<DrillMove> playerMoves;
        private int currentMoveIndex = 0;
        private bool isWaitingForInput = true;

        void Awake()
        {
            playerMoves = new List<DrillMove>();
        }

        void OnEnable()
        {
            SetupButtons();
            DisplayProblem();
            ResetProblem();
        }

        void SetupButtons()
        {
            if (undoButton != null)
            {
                UIEventListener.Get(undoButton.gameObject).onClick = (go) => OnUndoMove();
            }

            if (reviewButton != null)
            {
                UIEventListener.Get(reviewButton.gameObject).onClick = (go) => OnReviewMode();
            }

            if (retryButton != null)
            {
                UIEventListener.Get(retryButton.gameObject).onClick = (go) => OnRetry();
            }

            if (answerButton != null)
            {
                UIEventListener.Get(answerButton.gameObject).onClick = (go) => OnShowAnswer();
            }

            if (problemButton != null)
            {
                UIEventListener.Get(problemButton.gameObject).onClick = (go) => OnBackToProblem();
            }

            if (menuButton != null)
            {
                UIEventListener.Get(menuButton.gameObject).onClick = (go) => OnMenu();
            }
        }

        void DisplayProblem()
        {
            if (DrillManager.Instance == null) return;

            DrillProblem problem = DrillManager.Instance.GetCurrentProblem();
            if (problem == null) return;

            // Update header
            if (headerText != null)
            {
                headerText.text = $"{DrillManager.GetDifficultyName(problem.difficulty)} 問題 {problem.problemNumber:D2}【{DrillManager.GetProblemTypeName(problem.type)}】黒番 001手目";
            }

            // Update question
            if (questionText != null)
            {
                questionText.text = problem.question;
            }

            // TODO: Render board with stones
            RenderBoard(problem);
        }

        void RenderBoard(DrillProblem problem)
        {
            // TODO: Implement full board rendering with stones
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

        void ResetProblem()
        {
            playerMoves.Clear();
            currentMoveIndex = 0;
            isWaitingForInput = true;
        }

        void OnUndoMove()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }

            if (playerMoves.Count > 0)
            {
                playerMoves.RemoveAt(playerMoves.Count - 1);
                // TODO: Update board display
            }
        }

        void OnReviewMode()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.ReviewMode);
            }
        }

        void OnRetry()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            ResetProblem();
            DisplayProblem();
        }

        void OnShowAnswer()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            // TODO: Show confirmation dialog, then display answer
            // For now, just show the answer result screen
            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.AnswerResult);
            }
        }

        void OnBackToProblem()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }

            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.ProblemDisplay);
            }
        }

        void OnMenu()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            // TODO: Show menu popup
            Debug.Log("Menu button clicked");
        }

        /// <summary>
        /// Handle stone placement on the board
        /// </summary>
        public void OnBoardClick(int x, int y)
        {
            if (!isWaitingForInput) return;

            DrillProblem problem = DrillManager.Instance.GetCurrentProblem();
            if (problem == null) return;

        }
    }
}

