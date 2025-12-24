using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IgoGame;

namespace BadukDrill
{
    /// <summary>
    /// Review mode allows free stone placement for problem analysis
    /// </summary>
    public class ReviewModeScreen : MonoBehaviour
    {
        [Header("UI Elements (NGUI)")]
        public UILabel headerText;
        public UILabel statusText;
        public UITexture boardImage;

        [Header("Control Buttons (NGUI)")]
        public UIButton undoButton;       // 一手戻る (Y)
        public UIButton exitReviewButton; // 検討終了 (X)
        public UIButton retryButton;      // もう一度 (R)

        [Header("Game State")]
        private List<DrillMove> reviewMoves;
        private int nextStoneColor = 1; // 1=black, 2=white

        void Awake()
        {
            reviewMoves = new List<DrillMove>();
        }

        void OnEnable()
        {
            SetupButtons();
            DisplayProblem();
            ResetReview();
        }

        void SetupButtons()
        {
            if (undoButton != null)
            {
                UIEventListener.Get(undoButton.gameObject).onClick = (go) => OnUndoMove();
            }

            if (exitReviewButton != null)
            {
                UIEventListener.Get(exitReviewButton.gameObject).onClick = (go) => OnExitReview();
            }

            if (retryButton != null)
            {
                UIEventListener.Get(retryButton.gameObject).onClick = (go) => OnRetry();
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
                headerText.text = $"{DrillManager.GetDifficultyName(problem.difficulty)} 問題 {problem.problemNumber:D2}【{DrillManager.GetProblemTypeName(problem.type)}】";
            }

            // Update status
            if (statusText != null)
            {
                statusText.text = "検討画面です。";
            }

            // Render board
            RenderBoard(problem);
        }

        void RenderBoard(DrillProblem problem)
        {
            // TODO: Implement full board rendering with stones and move numbers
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

        void ResetReview()
        {
            reviewMoves.Clear();
            nextStoneColor = 1; // Start with black
        }

        void OnUndoMove()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CURSOR);
            }

            if (reviewMoves.Count > 0)
            {
                reviewMoves.RemoveAt(reviewMoves.Count - 1);
                nextStoneColor = (nextStoneColor == 1) ? 2 : 1; // Toggle color
                // TODO: Update board display
            }
        }

        void OnExitReview()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_CANCEL);
            }

            if (DrillManager.Instance != null)
            {
                DrillManager.Instance.ShowScreen(DrillScreen.ProblemAnswer);
            }
        }

        void OnRetry()
        {
            if (SoundManager.ME != null)
            {
                SoundManager.ME.PlayEM(SND_EFFECT.SE_SET);
            }

            ResetReview();
            DisplayProblem();
        }

        /// <summary>
        /// Handle stone placement in review mode
        /// </summary>
        public void OnBoardClick(int x, int y)
        {
            DrillMove move = new DrillMove();
            move.x = x;
            move.y = y;
            move.stoneColor = nextStoneColor;

            reviewMoves.Add(move);
            
            // Toggle stone color
            nextStoneColor = (nextStoneColor == 1) ? 2 : 1;

            // TODO: Update board display with move number
        }
    }
}

