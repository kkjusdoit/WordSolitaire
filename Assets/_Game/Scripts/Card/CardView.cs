using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// Card视图：管理卡牌的UI显示
    /// </summary>
    public class CardView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image cardBackground;
        [SerializeField] private Image cardFaceImage;
        [SerializeField] private TextMeshProUGUI cardNameText;
        [SerializeField] private Image cardBackImage;

        [Header("Visual Settings")]
        [SerializeField] private Color itemCardColor = new Color(0.8f, 0.9f, 1f); // 浅蓝色
        [SerializeField] private Color categoryCardColor = new Color(1f, 0.8f, 0.8f); // 浅红色
        [SerializeField] private Color cardBackColor = new Color(0.3f, 0.3f, 0.4f); // 深灰色

        private CardModel model;
        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (cardBackground == null)
                cardBackground = GetComponent<Image>();
        }

        /// <summary>
        /// 初始化卡牌视图
        /// </summary>
        public void Initialize(CardModel cardModel)
        {
            model = cardModel;
            UpdateDisplay();
        }

        /// <summary>
        /// 更新显示
        /// </summary>
        public void UpdateDisplay()
        {
            if (model == null) return;

            if (model.IsFaceUp)
            {
                // 显示正面
                if (cardFaceImage != null) cardFaceImage.gameObject.SetActive(true);
                if (cardBackImage != null) cardBackImage.gameObject.SetActive(false);
                if (cardNameText != null)
                {
                    cardNameText.gameObject.SetActive(true);
                    cardNameText.text = model.Data.displayName;
                }

                // 根据卡牌类型设置颜色
                if (cardBackground != null)
                {
                    cardBackground.color = model.IsCategoryCard ? categoryCardColor : itemCardColor;
                }
            }
            else
            {
                // 显示背面
                if (cardFaceImage != null) cardFaceImage.gameObject.SetActive(false);
                if (cardBackImage != null)
                {
                    cardBackImage.gameObject.SetActive(true);
                    cardBackImage.color = cardBackColor;
                }
                if (cardNameText != null) cardNameText.gameObject.SetActive(false);

                if (cardBackground != null)
                {
                    cardBackground.color = cardBackColor;
                }
            }
        }

        /// <summary>
        /// 设置卡牌位置
        /// </summary>
        public void SetPosition(Vector2 position)
        {
            rectTransform.anchoredPosition = position;
        }

        /// <summary>
        /// 设置卡牌大小
        /// </summary>
        public void SetSize(Vector2 size)
        {
            rectTransform.sizeDelta = size;
        }

        /// <summary>
        /// 获取卡牌大小
        /// </summary>
        public Vector2 GetSize()
        {
            return rectTransform.sizeDelta;
        }

        /// <summary>
        /// 设置父级
        /// </summary>
        public void SetParent(Transform parent)
        {
            transform.SetParent(parent);
            rectTransform.localScale = Vector3.one;
        }

        /// <summary>
        /// 播放翻转动画
        /// </summary>
        public void PlayFlipAnimation(bool faceUp)
        {
            // TODO: 实现翻转动画
            UpdateDisplay();
        }

        /// <summary>
        /// 高亮卡牌（用于提示）
        /// </summary>
        public void SetHighlight(bool highlight)
        {
            if (cardBackground != null)
            {
                Color targetColor = highlight ? Color.yellow : (model.IsFaceUp ?
                    (model.IsCategoryCard ? categoryCardColor : itemCardColor) : cardBackColor);
                cardBackground.color = targetColor;
            }
        }

        /// <summary>
        /// 获取模型引用
        /// </summary>
        public CardModel GetModel()
        {
            return model;
        }
    }
}
