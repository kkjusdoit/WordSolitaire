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
            if (stackingCards == null || stackingCards.Count == 0) return false;

            Debug.Log($"TargetSlot.CanAcceptStack - Count: {stackingCards.Count}, IsActive: {isActive}");

            // 如果未激活，检查堆叠是否以Category Card开头
            if (!isActive)
            {
                // 堆叠的第一张必须是Category Card
                if (!stackingCards[0].GetModel().IsCategoryCard)
                {
                    Debug.Log("Stack rejected: First card is not category card when slot inactive");
                    return false;
                }

                // 如果只有Category Card，可以接受
                if (stackingCards.Count == 1)
                {
                    Debug.Log("Stack accepted: Single category card");
                    return true;
                }

                // 如果有多张牌，后续的牌必须都是同类别的Item Card
                string categoryId = stackingCards[0].GetModel().Data.categoryId;
                for (int i = 1; i < stackingCards.Count; i++)
                {
                    CardModel model = stackingCards[i].GetModel();
                    if (!model.IsItemCard || model.Data.categoryId != categoryId)
                    {
                        Debug.Log($"Stack rejected: Card {i} is not matching item card");
                        return false;
                    }
                }

                // 检查数量是否超过限制
                int itemCount = stackingCards.Count - 1; // 减去Category Card
                if (itemCount > requiredCount)
                {
                    Debug.Log($"Stack rejected: Too many items ({itemCount} > {requiredCount})");
                    return false;
                }

                Debug.Log("Stack accepted: Category card with matching items");
                return true;
            }

            // 如果已激活，所有牌必须是对应类别的Item Card
            foreach (var card in stackingCards)
            {
                CardModel model = card.GetModel();
                if (!model.IsItemCard || model.Data.categoryId != activeCategoryId)
                {
                    Debug.Log($"Stack rejected: Card {model.Data.displayName} doesn't match active category {activeCategoryId}");
                    return false;
                }
            }

            // 检查是否有足够空间
            int spaceNeeded = stackingCards.Count;
            int spaceAvailable = requiredCount - CollectedCount;
            if (spaceNeeded > spaceAvailable)
            {
                Debug.Log($"Stack rejected: Not enough space ({spaceNeeded} needed, {spaceAvailable} available)");
                return false;
            }

            Debug.Log("Stack accepted: All items match active category and fit");
            return true;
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
