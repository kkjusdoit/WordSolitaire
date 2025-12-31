using System.Collections.Generic;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 移动数据：记录一次移动操作的所有信息，用于撤销和重做
    /// </summary>
    [System.Serializable]
    public class MoveData
    {
        /// <summary>
        /// 移动的卡牌列表（可能是一次堆叠移动，包含多张牌）
        /// </summary>
        public List<string> movedCardIds;

        /// <summary>
        /// 源区域类型
        /// </summary>
        public ZoneType sourceZoneType;

        /// <summary>
        /// 源区域索引（例如：Tableau的第几列）
        /// </summary>
        public int sourceZoneIndex;

        /// <summary>
        /// 目标区域类型
        /// </summary>
        public ZoneType targetZoneType;

        /// <summary>
        /// 目标区域索引
        /// </summary>
        public int targetZoneIndex;

        /// <summary>
        /// 移动前的卡牌状态（是否正面朝上）
        /// </summary>
        public Dictionary<string, bool> cardFaceStates;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MoveData(
            List<string> cardIds,
            ZoneType sourceType,
            int sourceIdx,
            ZoneType targetType,
            int targetIdx)
        {
            movedCardIds = cardIds;
            sourceZoneType = sourceType;
            sourceZoneIndex = sourceIdx;
            targetZoneType = targetType;
            targetZoneIndex = targetIdx;
            cardFaceStates = new Dictionary<string, bool>();
        }

        /// <summary>
        /// 是否是单张卡牌移动
        /// </summary>
        public bool IsSingleCardMove
        {
            get { return movedCardIds != null && movedCardIds.Count == 1; }
        }
    }
}
