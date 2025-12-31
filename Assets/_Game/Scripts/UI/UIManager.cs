using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// UI管理器：管理游戏界面的显示和更新
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI movesText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject pausePanel;

        [Header("Buttons")]
        [SerializeField] private Button undoButton;
        [SerializeField] private Button hintButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseButton;

        private void Start()
        {
            // 绑定按钮事件
            if (undoButton != null)
                undoButton.onClick.AddListener(OnUndoClicked);

            if (hintButton != null)
                hintButton.onClick.AddListener(OnHintClicked);

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (pauseButton != null)
                pauseButton.onClick.AddListener(OnPauseClicked);

            // 隐藏结束面板
            HideAllPanels();
        }

        private void Update()
        {
            // 每帧更新UI显示
            UpdateGameInfo();
        }

        /// <summary>
        /// 更新游戏信息显示
        /// </summary>
        private void UpdateGameInfo()
        {
            if (GameManager.Instance != null && movesText != null)
            {
                movesText.text = "Moves: " + GameManager.Instance.RemainingMoves.ToString();
            }
        }

        /// <summary>
        /// 显示胜利面板
        /// </summary>
        public void ShowVictoryPanel()
        {
            HideAllPanels();
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }
        }

        /// <summary>
        /// 显示失败面板
        /// </summary>
        public void ShowGameOverPanel()
        {
            HideAllPanels();
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }

        /// <summary>
        /// 显示暂停面板
        /// </summary>
        public void ShowPausePanel()
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(true);
            }
        }

        /// <summary>
        /// 隐藏暂停面板
        /// </summary>
        public void HidePausePanel()
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }
        }

        /// <summary>
        /// 隐藏所有面板
        /// </summary>
        private void HideAllPanels()
        {
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        #region Button Callbacks

        private void OnUndoClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UndoMove();
            }
        }

        private void OnHintClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ShowHint();
            }
        }

        private void OnRestartClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartGame();
            }
            HideAllPanels();
        }

        private void OnPauseClicked()
        {
            ShowPausePanel();
        }

        #endregion
    }
}
