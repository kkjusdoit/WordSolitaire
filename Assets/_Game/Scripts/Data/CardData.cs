namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 卡牌数据：定义单张卡牌的所有信息
    /// </summary>
    [System.Serializable]
    public class CardData
    {
        /// <summary>
        /// 卡牌唯一ID
        /// </summary>
        public string cardId;

        /// <summary>
        /// 卡牌类型（子牌或类别牌）
        /// </summary>
        public CardType cardType;

        /// <summary>
        /// 所属类别ID（例如："CAT_001_COFFEE"）
        /// </summary>
        public string categoryId;

        /// <summary>
        /// 卡牌显示名称（子牌："Latte"，类别牌："Coffee"）
        /// </summary>
        public string displayName;

        /// <summary>
        /// 是否正面朝上
        /// </summary>
        public bool isFaceUp;

        /// <summary>
        /// 构造函数
        /// </summary>
        public CardData(string id, CardType type, string catId, string name)
        {
            cardId = id;
            cardType = type;
            categoryId = catId;
            displayName = name;
            isFaceUp = false;
        }

        /// <summary>
        /// 判断两张卡是否属于同一类别
        /// </summary>
        public bool IsSameCategory(CardData other)
        {
            if (other == null) return false;
            return categoryId == other.categoryId;
        }

        /// <summary>
        /// 是否是类别牌
        /// </summary>
        public bool IsCategoryCard
        {
            get { return cardType == CardType.Category; }
        }

        /// <summary>
        /// 是否是子牌
        /// </summary>
        public bool IsItemCard
        {
            get { return cardType == CardType.Item; }
        }
    }
}
