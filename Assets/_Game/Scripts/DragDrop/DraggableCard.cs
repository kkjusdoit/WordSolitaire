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
        private int[] originalSiblingIndices; // 保存所有拖拽卡牌的原始层级索引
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
        /// 点击事件处理：用于翻开盖住的牌或从Stock抽牌
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (cardController == null) return;

            CardModel model = cardController.GetModel();
            if (model == null) return;

            // 处理Stock中的牌点击
            if (model.CurrentZone == ZoneType.Stock)
            {
                HandleStockCardClick();
                return;
            }

            // 处理Tableau中的牌点击
            if (model.CurrentZone == ZoneType.Tableau)
            {
                HandleTableauCardClick();
                return;
            }
        }

        /// <summary>
        /// 处理Stock中的牌点击：抽牌到Waste
        /// </summary>
        private void HandleStockCardClick()
        {
            // 找到所在的StockZone
            StockZone stockZone = GetComponentInParent<StockZone>();
            if (stockZone == null) return;

            // 检查是否是顶部的牌
            CardController topCard = stockZone.GetTopCard();
            if (topCard != cardController)
            {
                Debug.Log("Only the top card in Stock can be clicked");
                return;
            }

            // 抽牌
            Debug.Log($"Drawing card from Stock: {cardController.GetModel().Data.displayName}");
            if (stockZone.DrawCard())
            {
                // 通知GameManager步数+1
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnMoveCompleted();
                }
            }
        }

        /// <summary>
        /// 处理Tableau中的牌点击：翻开盖住的牌
        /// </summary>
        private void HandleTableauCardClick()
        {
            // 如果牌已经翻开，不处理
            if (cardController.IsFaceUp()) return;

            // 找到所在的TableauColumn
            TableauColumn column = GetComponentInParent<TableauColumn>();
            if (column == null) return;

            // 检查是否是顶部的牌
            CardController topCard = column.GetTopCard();
            if (topCard != cardController)
            {
                Debug.Log("Only the top card in Tableau can be flipped");
                return;
            }

            // 翻开牌
            Debug.Log($"Flipping card in Tableau: {cardController.GetModel().Data.displayName}");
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
            originalSiblingIndices = new int[draggingCards.Count];
            
            // 保存所有卡牌的原始层级索引
            for (int i = 0; i < draggingCards.Count; i++)
            {
                originalSiblingIndices[i] = draggingCards[i].transform.GetSiblingIndex();
            }

            // 设置拖拽时的视觉效果 - 不改变父级，只改变层级顺序
            // 将所有拖拽的卡牌移到最上层
            foreach (var card in draggingCards)
            {
                card.transform.SetAsLastSibling();
            }
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0.8f;
                canvasGroup.blocksRaycasts = false;
            }

            // 为堆叠的其他卡牌也设置视觉效果
            for (int i = 1; i < draggingCards.Count; i++)
            {
                CanvasGroup cg = draggingCards[i].GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.alpha = 0.8f;
                    cg.blocksRaycasts = false;
                }
            }

            // 通知DragDropManager开始拖拽
            DragDropManager.Instance.BeginDrag(draggingCards, this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

            // 移动第一张卡牌
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;

            // 移动堆叠的其他卡牌（如果有），保持相对位置
            for (int i = 1; i < draggingCards.Count; i++)
            {
                CardController card = draggingCards[i];
                RectTransform cardRect = card.GetComponent<RectTransform>();
                if (cardRect != null)
                {
                    // 同步移动，保持堆叠偏移
                    cardRect.anchoredPosition += eventData.delta / canvas.scaleFactor;
                }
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

            // 恢复堆叠卡牌的视觉效果
            for (int i = 1; i < draggingCards.Count; i++)
            {
                CanvasGroup cg = draggingCards[i].GetComponent<CanvasGroup>();
                if (cg != null)
                {
                    cg.alpha = 1f;
                    cg.blocksRaycasts = true;
                }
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
            // 重置第一张卡牌
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = originalPosition;
            
            // 重置堆叠的其他卡牌
            for (int i = 1; i < draggingCards.Count; i++)
            {
                CardController card = draggingCards[i];
                card.SetParent(originalParent);
            }
            
            // 恢复原始的层级索引
            if (originalSiblingIndices != null)
            {
                for (int i = 0; i < draggingCards.Count && i < originalSiblingIndices.Length; i++)
                {
                    draggingCards[i].transform.SetSiblingIndex(originalSiblingIndices[i]);
                }
            }
            
            // 如果原始父级是TableauColumn，触发位置更新
            TableauColumn tableau = originalParent.GetComponent<TableauColumn>();
            if (tableau != null)
            {
                tableau.ForceUpdatePositions();
            }
        }
    }
}
