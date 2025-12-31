namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 游戏区域类型枚举
    /// </summary>
    public enum ZoneType
    {
        /// <summary>
        /// 牌库：闭合的抽牌堆
        /// </summary>
        Stock,

        /// <summary>
        /// 展示堆：翻开牌的展示区域
        /// </summary>
        Waste,

        /// <summary>
        /// 目标区：用于激活类别槽位和收集子牌
        /// </summary>
        Target,

        /// <summary>
        /// 游戏桌台：多列纸牌堆叠区域
        /// </summary>
        Tableau
    }
}
