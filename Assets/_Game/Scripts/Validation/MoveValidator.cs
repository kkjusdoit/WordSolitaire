using UnityEngine;
using System.Collections.Generic;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 移动规则验证器：根据GDD中的规则验证所有移动操作
    /// </summary>
    public class MoveValidator : MonoBehaviour
    {
        /// <summary>
        /// 验证移动是否合法
        /// </summary>
        /// <param name="draggingCards">正在拖拽的卡牌列表</param>
        /// <param name="sourceZone">源区域</param>
        /// <param name="targetZone">目标区域</param>
        /// <returns>是否合法</returns>
        public bool ValidateMove(List<CardController> draggingCards, BaseZone sourceZone, BaseZone targetZone)
        {
            if (draggingCards == null || draggingCards.Count == 0) return false;
            if (targetZone == null) return false;

            // 不能拖到自己所在的区域
            if (targetZone == sourceZone) return false;

            // 单张卡牌移动
            if (draggingCards.Count == 1)
            {
                return ValidateSingleCardMove(draggingCards[0], sourceZone, targetZone);
            }

            // 堆叠移动
            return ValidateStackMove(draggingCards, sourceZone, targetZone);
        }

        /// <summary>
        /// 验证单张卡牌移动（GDD中的放置规则）
        /// </summary>
        private bool ValidateSingleCardMove(CardController card, BaseZone sourceZone, BaseZone targetZone)
        {
            CardModel cardModel = card.GetModel();

            // 根据目标区域类型和目标区域状态进行判断
            switch (targetZone.ZoneType)
            {
                case ZoneType.Tableau:
                    return ValidateTableauMove(cardModel, targetZone);

                case ZoneType.Target:
                    return ValidateTargetMove(cardModel, targetZone);

                case ZoneType.Stock:
                case ZoneType.Waste:
                    // Stock和Waste不接受拖入
                    return false;

                default:
                    return false;
            }
        }

        /// <summary>
        /// 验证Tableau区域的移动规则
        /// </summary>
        private bool ValidateTableauMove(CardModel cardModel, BaseZone targetZone)
        {
            // 规则1：目标是"空列" -> 允许任何牌
            if (targetZone.CardCount == 0)
            {
                return true;
            }

            // 获取目标区域顶部的牌
            CardController targetCard = targetZone.GetTopCard();
            if (targetCard == null) return false;

            CardModel targetModel = targetCard.GetModel();

            // 规则2：目标是"同类子牌" (Item on Same-Item) -> 允许
            if (cardModel.IsItemCard && targetModel.IsItemCard)
            {
                return cardModel.IsSameCategory(targetModel);
            }

            // 规则3：目标是"异类子牌" (Item on Diff-Item) -> 禁止
            if (cardModel.IsItemCard && targetModel.IsItemCard)
            {
                if (!cardModel.IsSameCategory(targetModel))
                {
                    return false;
                }
            }

            // 规则4：牌底压子牌 (Category on Item) -> 允许
            if (cardModel.IsCategoryCard && targetModel.IsItemCard)
            {
                return true;
            }

            // 规则5：子牌压牌底 (Item on Category) -> 禁止
            if (cardModel.IsItemCard && targetModel.IsCategoryCard)
            {
                return false;
            }

            // 其他情况默认禁止
            return false;
        }

        /// <summary>
        /// 验证Target区域的移动规则
        /// </summary>
        private bool ValidateTargetMove(CardModel cardModel, BaseZone targetZone)
        {
            TargetSlot targetSlot = targetZone as TargetSlot;
            if (targetSlot == null) return false;

            // 如果槽位未激活，只能接受Category Card来激活
            if (!targetSlot.IsActive)
            {
                return cardModel.IsCategoryCard;
            }

            // 如果槽位已激活，只能接受对应类别的Item Card
            if (cardModel.IsItemCard && cardModel.Data.categoryId == targetSlot.ActiveCategoryId)
            {
                // 检查是否还有空间
                return targetSlot.CollectedCount < 4; // 假设需要收集4张
            }

            return false;
        }

        /// <summary>
        /// 验证堆叠移动（GDD中的拖拽规则）
        /// </summary>
        private bool ValidateStackMove(List<CardController> stackingCards, BaseZone sourceZone, BaseZone targetZone)
        {
            if (stackingCards == null || stackingCards.Count == 0) return false;

            // 堆叠移动规则：只有当选中的牌及其上方的所有牌都属于同一类别时，才能整体拖动
            if (!IsStackSameCategory(stackingCards))
            {
                return false;
            }

            // 检查目标区域是否可以接受这个堆叠
            CardModel bottomCardModel = stackingCards[0].GetModel();

            switch (targetZone.ZoneType)
            {
                case ZoneType.Tableau:
                    // Tableau的堆叠移动验证与单张类似，检查最底下一张牌
                    return ValidateTableauMove(bottomCardModel, targetZone);

                case ZoneType.Target:
                    // Target不接受堆叠移动
                    return false;

                case ZoneType.Stock:
                case ZoneType.Waste:
                    return false;

                default:
                    return false;
            }
        }

        /// <summary>
        /// 检查堆叠中的所有牌是否属于同一类别
        /// </summary>
        private bool IsStackSameCategory(List<CardController> stackingCards)
        {
            if (stackingCards == null || stackingCards.Count == 0) return false;

            string firstCategoryId = stackingCards[0].GetModel().Data.categoryId;

            for (int i = 1; i < stackingCards.Count; i++)
            {
                if (stackingCards[i].GetModel().Data.categoryId != firstCategoryId)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 检查卡牌是否可以被拖动（拖拽前检查）
        /// </summary>
        public bool CanDragCard(CardController card, BaseZone currentZone)
        {
            if (card == null) return false;

            // 只有正面朝上的牌可以被拖动
            if (!card.IsFaceUp()) return false;

            // Stock和Waste的卡牌不能被拖动（只能从Stock抽到Waste）
            if (currentZone != null)
            {
                if (currentZone.ZoneType == ZoneType.Stock ||
                    currentZone.ZoneType == ZoneType.Waste)
                {
                    return false;
                }

                // Target中的Category Card不能被拖动（已固定）
                if (currentZone.ZoneType == ZoneType.Target)
                {
                    if (card.GetModel().IsCategoryCard)
                    {
                        return false;
                    }
                }
            }

            // 如果在Tableau中，需要检查是否可以拖动堆叠
            if (currentZone != null && currentZone.ZoneType == ZoneType.Tableau)
            {
                TableauColumn column = currentZone as TableauColumn;
                if (column != null)
                {
                    int cardIndex = currentZone.GetCardIndex(card);

                    // 如果不是顶部牌，检查是否可以拖动堆叠
                    if (cardIndex >= 0 && cardIndex < currentZone.CardCount - 1)
                    {
                        return column.CanDragFromIndex(cardIndex);
                    }
                }
            }

            return true;
        }
    }
}
