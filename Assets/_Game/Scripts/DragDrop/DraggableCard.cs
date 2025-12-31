using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 可拖拽卡牌组件：处理卡牌的拖拽输入
    /// </summary>
    public class DraggableCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        [Header("Drag Settings")]
        [SerializeField] private bool dragOnSurfaces = true;

        private CardController cardController;
        private Canvas canvas;
        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;

        private Vector2 originalPosition;
        private Transform originalParent;
        private bool isDragging = false;

        // 拖拽的卡牌列表（可能包含堆叠的多张牌）
        private List<CardController> draggingCards = new List<CardController>();

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            cardController = GetComponent<CardController>();

            // 如果没有CanvasGroup，添加一个
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        private void Start()
        {
            canvas = GetComponentInParent<Canvas>();
        }

        /// <summary>
        /// 点击事件处理：用于翻开盖住的牌
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            // 只有在Tableau中且盖住的牌才能通过点击翻开
            if (cardController == null) return;

            // 如果牌已经翻开，不处理
            if (cardController.IsFaceUp()) return;

            // 检查是否在Tableau中
            if (cardController.GetModel().CurrentZone != ZoneType.Tableau) return;

            // 翻开牌
            cardController.FlipFaceUp();
        }

        #region IDragHandlers

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!CanStartDrag())
            {
                return;
            }

            isDragging = true;

            // 获取要拖拽的卡牌列表（可能包含堆叠）
            draggingCards = GetDraggingCards();
            if (draggingCards == null || draggingCards.Count == 0)
            {
                isDragging = false;
                return;
            }

            // 保存原始状态
            originalPosition = rectTransform.anchoredPosition;
            originalParent = transform.parent;

            // 设置拖拽时的视觉效果
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0.8f;
                canvasGroup.blocksRaycasts = false;
            }

            // 通知DragDropManager开始拖拽
            DragDropManager.Instance.BeginDrag(draggingCards, this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

            // 移动卡牌
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;

            // 移动堆叠的其他卡牌（如果有）
            for (int i = 1; i < draggingCards.Count; i++)
            {
                CardController card = draggingCards[i];
                Vector2 offset = new Vector2(0, -i * 30f); // 堆叠偏移
                card.SetPosition(rectTransform.anchoredPosition + offset);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

            isDragging = false;

            // 恢复视觉效果
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
            }

            // 通知DragDropManager结束拖拽
            DragDropManager.Instance.EndDrag(eventData);
        }

        #endregion

        /// <summary>
        /// 是否可以开始拖拽
        /// </summary>
        private bool CanStartDrag()
        {
            if (cardController == null) return false;
            return cardController.CanDrag();
        }

        /// <summary>
        /// 获取要拖拽的卡牌列表（单张或堆叠）
        /// </summary>
        private List<CardController> GetDraggingCards()
        {
            List<CardController> cardsToDrag = new List<CardController>();
            cardsToDrag.Add(cardController);

            // 如果卡牌在Tableau中，检查是否可以拖动堆叠
            if (cardController.GetModel().CurrentZone == ZoneType.Tableau)
            {
                // 找到所在的TableauColumn
                TableauColumn column = GetComponentInParent<TableauColumn>();
                if (column != null)
                {
                    int cardIndex = column.GetCardIndex(cardController);

                    // 如果不是顶部牌，检查是否可以拖动堆叠
                    if (cardIndex >= 0 && cardIndex < column.CardCount - 1)
                    {
                        if (column.CanDragFromIndex(cardIndex))
                        {
                            // 获取所有要拖动的牌
                            cardsToDrag = column.GetDraggableCards(cardIndex);
                        }
                        else
                        {
                            // 不能拖动堆叠，只能拖动单张
                            cardsToDrag = new List<CardController> { cardController };
                        }
                    }
                }
            }

            return cardsToDrag;
        }

        /// <summary>
        /// 获取原始位置
        /// </summary>
        public Vector2 GetOriginalPosition()
        {
            return originalPosition;
        }

        /// <summary>
        /// 获取原始父级
        /// </summary>
        public Transform GetOriginalParent()
        {
            return originalParent;
        }

        /// <summary>
        /// 重置到原始位置
        /// </summary>
        public void ResetToOriginalPosition()
        {
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = originalPosition;
        }
    }
}
