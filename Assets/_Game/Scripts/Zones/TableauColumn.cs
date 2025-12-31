using System.Collections.Generic;
using UnityEngine;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 游戏桌台列：类似蜘蛛纸牌的一列牌
    /// </summary>
    public class TableauColumn : BaseZone
    {
        [Header("Tableau Settings")]
        [SerializeField] private float faceUpOffset = 30f; // 翻开牌的垂直间距
        [SerializeField] private float faceDownOffset = 10f; // 盖住牌的垂直间距

        private void Awake()
        {
            zoneType = ZoneType.Tableau;
        }

        #region BaseZone Implementation

        public override bool CanAcceptCard(CardController draggingCard)
        {
            // 空列可以接受任何牌
            if (cards.Count == 0)
            {
                return true;
            }

            CardController topCard = GetTopCard();
            if (topCard == null) return false;

            CardModel draggingModel = draggingCard.GetModel();
            CardModel topModel = topCard.GetModel();

            // 场景2：目标是同类子牌 -> 允许
            if (draggingModel.IsItemCard && topModel.IsItemCard)
            {
                return draggingModel.IsSameCategory(topModel);
            }

            // 场景4：牌底压子牌 -> 允许
            if (draggingModel.IsCategoryCard && topModel.IsItemCard)
            {
                return true;
            }

            // 场景3：异类子牌 -> 禁止
            // 场景5：子牌压牌底 -> 禁止
            return false;
        }

        public override bool CanAcceptStack(List<CardController> stackingCards)
        {
            Debug.Log($"TableauColumn.CanAcceptStack - Checking {stackingCards.Count} cards");
            
            // 空列可以接受任何堆叠
            if (cards.Count == 0)
            {
                Debug.Log("Empty column, accepting stack");
                return true;
            }

            CardController topCard = GetTopCard();
            if (topCard == null || stackingCards.Count == 0) return false;

            CardModel bottomDragModel = stackingCards[0].GetModel();
            CardModel topModel = topCard.GetModel();

            Debug.Log($"Bottom drag card: {bottomDragModel.Data.displayName} (Category: {bottomDragModel.Data.categoryId}, IsItem: {bottomDragModel.IsItemCard})");
            Debug.Log($"Top target card: {topModel.Data.displayName} (Category: {topModel.Data.categoryId}, IsItem: {topModel.IsItemCard})");

            // 检查堆叠的最底下一张牌是否可以放在顶部牌上
            if (bottomDragModel.IsItemCard && topModel.IsItemCard)
            {
                bool sameCategory = bottomDragModel.IsSameCategory(topModel);
                Debug.Log($"Both are items, same category: {sameCategory}");
                return sameCategory;
            }

            if (bottomDragModel.IsCategoryCard && topModel.IsItemCard)
            {
                Debug.Log("Category card on item card - allowed");
                return true;
            }

            Debug.Log("Stack rejected - no matching rule");
            return false;
        }

        protected override void OnCardAdded(CardController card)
        {
            card.SetParent(transform);
            card.transform.SetAsLastSibling(); // 确保新添加的卡牌在最上层
            UpdateCardsPositions();
        }

        protected override void OnCardRemoved(CardController card)
        {
            UpdateCardsPositions();

            // 只有在游戏进行中才自动翻开新的顶部牌
            // 初始化时不应该自动翻开
            if (GameManager.Instance != null && GameManager.Instance.IsGameActive)
            {
                // 如果移除的是顶部翻开牌，翻开下面的一张牌
                if (cards.Count > 0)
                {
                    CardController newTop = GetTopCard();
                    if (newTop != null && !newTop.IsFaceUp())
                    {
                        newTop.FlipFaceUp();
                        Debug.Log($"Auto-flipped new top card in Tableau: {newTop.GetModel().Data.displayName}");
                    }
                }
            }
        }

        protected override void OnCardsRemoved(List<CardController> removedCards)
        {
            UpdateCardsPositions();

            // 只有在游戏进行中才自动翻开新的顶部牌
            if (GameManager.Instance != null && GameManager.Instance.IsGameActive)
            {
                // 翻开新的顶部牌
                if (cards.Count > 0)
                {
                    CardController newTop = GetTopCard();
                    if (newTop != null && !newTop.IsFaceUp())
                    {
                        newTop.FlipFaceUp();
                        Debug.Log($"Auto-flipped new top card in Tableau: {newTop.GetModel().Data.displayName}");
                    }
                }
            }
        }

        #endregion

        /// <summary>
        /// 更新所有卡牌位置
        /// </summary>
        private void UpdateCardsPositions()
        {
            float yPos = 0;
            for (int i = 0; i < cards.Count; i++)
            {
                Vector2 position = new Vector2(0, yPos);
                cards[i].SetPosition(position);
                
                // 确保卡牌的层级顺序正确
                cards[i].transform.SetSiblingIndex(i);

                // 计算下一张牌的位置
                if (cards[i].IsFaceUp())
                {
                    yPos -= faceUpOffset;
                }
                else
                {
                    yPos -= faceDownOffset;
                }
            }
        }

        /// <summary>
        /// 公共方法：强制更新卡牌位置（用于拖放返回时）
        /// </summary>
        public void ForceUpdatePositions()
        {
            UpdateCardsPositions();
        }

        /// <summary>
        /// 检查从指定索引开始的卡牌是否可以整体拖动
        /// </summary>
        public bool CanDragFromIndex(int startIndex)
        {
            if (startIndex < 0 || startIndex >= cards.Count)
            {
                Debug.Log($"CanDragFromIndex: Invalid index {startIndex}");
                return false;
            }

            // 单张牌总是可以拖动
            if (startIndex == cards.Count - 1)
            {
                Debug.Log($"CanDragFromIndex: Single card at index {startIndex} - allowed");
                return true;
            }

            // 检查从startIndex到顶部的所有牌是否属于同一类别
            string categoryId = cards[startIndex].GetModel().Data.categoryId;
            Debug.Log($"CanDragFromIndex: Checking stack from index {startIndex}, base category: {categoryId}");

            for (int i = startIndex + 1; i < cards.Count; i++)
            {
                string cardCategory = cards[i].GetModel().Data.categoryId;
                Debug.Log($"  Card {i}: {cards[i].GetModel().Data.displayName}, category: {cardCategory}");
                
                if (cardCategory != categoryId)
                {
                    Debug.Log($"CanDragFromIndex: Category mismatch at index {i} - rejected");
                    return false;
                }
            }

            Debug.Log($"CanDragFromIndex: All cards match category {categoryId} - allowed");
            return true;
        }

        /// <summary>
        /// 获取可以拖动的卡牌列表（从startIndex到顶部）
        /// </summary>
        public List<CardController> GetDraggableCards(int startIndex)
        {
            if (!CanDragFromIndex(startIndex)) return null;

            List<CardController> draggableCards = new List<CardController>();
            for (int i = startIndex; i < cards.Count; i++)
            {
                draggableCards.Add(cards[i]);
            }

            return draggableCards;
        }
    }
}
