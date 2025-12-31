using System.Collections.Generic;
using UnityEngine;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 目标槽位：激活后用于收集特定类别的子牌
    /// </summary>
    public class TargetSlot : BaseZone
    {
        [Header("Target Slot Settings")]
        [SerializeField] private int requiredCount = 4;
        [SerializeField] private float cardStackOffset = 20f; // 卡牌堆叠偏移

        private string activeCategoryId = null;
        private bool isActive = false;

        private void Awake()
        {
            zoneType = ZoneType.Target;
        }

        /// <summary>
        /// 槽位是否已激活
        /// </summary>
        public bool IsActive
        {
            get { return isActive; }
        }

        /// <summary>
        /// 激活的类别ID
        /// </summary>
        public string ActiveCategoryId
        {
            get { return activeCategoryId; }
        }

        /// <summary>
        /// 当前收集的子牌数量（不包括Category Card）
        /// </summary>
        public int CollectedCount
        {
            get
            {
                int count = 0;
                foreach (var card in cards)
                {
                    if (card.GetModel().IsItemCard)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        /// <summary>
        /// 是否已完成
        /// </summary>
        public bool IsCompleted
        {
            get { return isActive && CollectedCount >= requiredCount; }
        }

        #region BaseZone Implementation

        public override bool CanAcceptCard(CardController draggingCard)
        {
            Debug.Log($"TargetSlot.CanAcceptCard - IsActive: {isActive}, DraggingCard: {draggingCard.GetModel().Data.displayName}, Type: {draggingCard.GetModel().Data.cardType}");

            // 如果未激活，只能接受Category Card来激活
            if (!isActive)
            {
                bool canAccept = draggingCard.GetModel().IsCategoryCard;
                Debug.Log($"Slot not active, can accept category card: {canAccept}");
                return canAccept;
            }

            // 如果已激活，只能接受对应类别的Item Card
            if (draggingCard.GetModel().IsItemCard)
            {
                bool isSameCategory = draggingCard.GetModel().Data.categoryId == activeCategoryId;
                bool hasSpace = CollectedCount < requiredCount;
                Debug.Log($"Slot active with category: {activeCategoryId}, Card category: {draggingCard.GetModel().Data.categoryId}, Same: {isSameCategory}, HasSpace: {hasSpace}, CurrentCount: {CollectedCount}/{requiredCount}");
                
                return isSameCategory && hasSpace;
            }

            Debug.Log($"Card type not accepted");
            return false;
        }

        public override bool CanAcceptStack(List<CardController> stackingCards)
        {
            // Target不接受堆叠移动
            return false;
        }

        protected override void OnCardAdded(CardController card)
        {
            card.SetParent(transform);
            
            Debug.Log($"TargetSlot.OnCardAdded - Card: {card.GetModel().Data.displayName}, Type: {card.GetModel().Data.cardType}, IsActive: {isActive}");

            // 如果是Category Card，激活槽位
            if (card.GetModel().IsCategoryCard && !isActive)
            {
                ActivateSlot(card.GetModel().Data.categoryId);
                Debug.Log($"Slot activated with category: {activeCategoryId}");
                // Category Card放在底部
                card.SetPosition(Vector2.zero);
            }
            else if (card.GetModel().IsItemCard)
            {
                Debug.Log($"Item card added. Current count: {CollectedCount}/{requiredCount}");
                // Item Cards堆叠显示
                UpdateCardsPositions();
            }
            else
            {
                card.SetPosition(Vector2.zero);
            }
        }

        /// <summary>
        /// 更新所有卡牌位置（堆叠显示）
        /// </summary>
        private void UpdateCardsPositions()
        {
            int itemCardIndex = 0;
            foreach (var card in cards)
            {
                if (card.GetModel().IsCategoryCard)
                {
                    // Category Card在底部
                    card.SetPosition(Vector2.zero);
                }
                else if (card.GetModel().IsItemCard)
                {
                    // Item Cards堆叠显示
                    Vector2 offset = new Vector2(itemCardIndex * cardStackOffset, -itemCardIndex * cardStackOffset);
                    card.SetPosition(offset);
                    itemCardIndex++;
                }
            }
        }

        protected override void OnCardRemoved(CardController card)
        {
            // 如果移除的是Category Card，取消激活
            if (card.GetModel().IsCategoryCard)
            {
                DeactivateSlot();
            }
        }

        #endregion

        /// <summary>
        /// 激活槽位
        /// </summary>
        private void ActivateSlot(string categoryId)
        {
            activeCategoryId = categoryId;
            isActive = true;
            // TODO: 更新UI显示激活状态
        }

        /// <summary>
        /// 取消激活槽位
        /// </summary>
        private void DeactivateSlot()
        {
            activeCategoryId = null;
            isActive = false;
            // TODO: 更新UI显示非激活状态
        }

        /// <summary>
        /// 获取进度（例如：1/4）
        /// </summary>
        public string GetProgressText()
        {
            if (!isActive) return "0/0";
            return string.Format("{0}/{1}", CollectedCount, requiredCount);
        }
    }
}
