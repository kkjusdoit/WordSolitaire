namespace SolitaireAssociationJourney
{
    /// <summary>
    /// Card模型：管理卡牌的数据和状态
    /// </summary>
    public class CardModel
    {
        /// <summary>
        /// 卡牌数据
        /// </summary>
        public CardData Data { get; private set; }

        /// <summary>
        /// 当前所在区域
        /// </summary>
        public ZoneType CurrentZone { get; set; }

        /// <summary>
        /// 当前所在区域的索引
        /// </summary>
        public int CurrentZoneIndex { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CardModel(CardData data)
        {
            Data = data;
            CurrentZone = ZoneType.Stock; // 默认从牌库开始
            CurrentZoneIndex = -1;
        }

        /// <summary>
        /// 翻开卡牌
        /// </summary>
        public void FlipFaceUp()
        {
            Data.isFaceUp = true;
        }

        /// <summary>
        /// 盖住卡牌
        /// </summary>
        public void FlipFaceDown()
        {
            Data.isFaceUp = false;
        }

        /// <summary>
        /// 是否正面朝上
        /// </summary>
        public bool IsFaceUp
        {
            get { return Data.isFaceUp; }
        }

        /// <summary>
        /// 判断是否与另一张牌属于同一类别
        /// </summary>
        public bool IsSameCategory(CardModel other)
        {
            if (other == null) return false;
            return Data.IsSameCategory(other.Data);
        }

        /// <summary>
        /// 是否是类别牌
        /// </summary>
        public bool IsCategoryCard
        {
            get { return Data.IsCategoryCard; }
        }

        /// <summary>
        /// 是否是子牌
        /// </summary>
        public bool IsItemCard
        {
            get { return Data.IsItemCard; }
        }
    }
}
