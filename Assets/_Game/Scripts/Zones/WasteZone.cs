using System.Collections.Generic;
using UnityEngine;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 展示堆区域：存放从Stock翻开的牌
    /// </summary>
    public class WasteZone : BaseZone
    {
        [Header("Waste Settings")]
        [SerializeField] private float cardSpacing = 20f;

        private void Awake()
        {
            zoneType = ZoneType.Waste;
        }

        #region BaseZone Implementation

        protected override void OnCardAdded(CardController card)
        {
            card.SetParent(transform);
            UpdateCardsPositions();
        }

        protected override void OnCardRemoved(CardController card)
        {
            UpdateCardsPositions();
        }

        public override bool CanAcceptCard(CardController draggingCard)
        {
            // Waste不应该接受拖入的牌（只能从Stock抽牌）
            return false;
        }

        #endregion

        /// <summary>
        /// 更新所有卡牌位置
        /// </summary>
        private void UpdateCardsPositions()
        {
            for (int i = 0; i < cards.Count; i++)
            {
                Vector2 position = new Vector2(i * cardSpacing, 0);
                cards[i].SetPosition(position);
            }
        }

        /// <summary>
        /// 获取所有卡牌（用于重置Stock）
        /// </summary>
        public List<CardController> GetAllCards()
        {
            return new List<CardController>(cards);
        }
    }
}
