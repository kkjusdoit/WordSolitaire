using UnityEngine;
using UnityEngine.EventSystems;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 牌库区域：存放未翻开的牌堆
    /// </summary>
    public class StockZone : BaseZone, IPointerClickHandler
    {
        [Header("Stock Settings")]
        [SerializeField] private int drawCount = 1;

        private WasteZone wasteZone;

        private void Awake()
        {
            zoneType = ZoneType.Stock;
        }

        /// <summary>
        /// 点击事件处理
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            OnStockClicked();
        }

        /// <summary>
        /// Stock被点击时的处理
        /// </summary>
        private void OnStockClicked()
        {
            if (CanDraw())
            {
                // 抽牌
                if (DrawCard())
                {
                    // 通知GameManager步数+1
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.OnMoveCompleted();
                    }
                }
            }
            else
            {
                // Stock空了，从Waste重置
                ResetFromWaste();
            }
        }

        /// <summary>
        /// 设置关联的Waste区域
        /// </summary>
        public void SetWasteZone(WasteZone waste)
        {
            wasteZone = waste;
        }

        /// <summary>
        /// 抽牌：将牌从Stock移到Waste
        /// </summary>
        public bool DrawCard()
        {
            if (cards.Count == 0)
            {
                // Stock空了，可能需要重置
                return false;
            }

            CardController card = GetTopCard();
            if (card != null && wasteZone != null)
            {
                RemoveCard(card);
                card.FlipFaceUp();
                wasteZone.AddCard(card);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 是否可以抽牌
        /// </summary>
        public bool CanDraw()
        {
            return cards.Count > 0;
        }

        /// <summary>
        /// 重置Stock：从Waste回收所有牌并洗牌
        /// </summary>
        public void ResetFromWaste()
        {
            if (wasteZone == null) return;

            // 将所有Waste的牌移回Stock
            var wasteCards = wasteZone.GetAllCards();
            foreach (var card in wasteCards)
            {
                card.FlipFaceDown();
                AddCard(card, false);
            }
            wasteZone.Clear();

            // 洗牌
            ShuffleCards();

            // 更新显示
            UpdateCardsDisplay();
        }

        /// <summary>
        /// 洗牌
        /// </summary>
        private void ShuffleCards()
        {
            // TODO: 实现洗牌算法
            // 简单实现：可以后续用Fisher-Yates洗牌
        }

        /// <summary>
        /// 更新所有卡牌显示
        /// </summary>
        private void UpdateCardsDisplay()
        {
            foreach (var card in cards)
            {
                card.SetParent(transform);
                card.SetPosition(Vector2.zero);
            }
        }

        #region BaseZone Implementation

        protected override void OnCardAdded(CardController card)
        {
            card.SetParent(transform);
            card.SetPosition(Vector2.zero);
            // 不要在这里强制翻面，让调用者决定
            // card.FlipFaceDown();
        }

        protected override void OnCardRemoved(CardController card)
        {
            // Stock移除卡牌时的处理
        }

        public override bool CanAcceptCard(CardController draggingCard)
        {
            // Stock不应该接受拖入的牌
            return false;
        }

        #endregion
    }
}
