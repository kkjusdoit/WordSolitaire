namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 类别数据：定义一个类别及其包含的子牌
    /// </summary>
    [System.Serializable]
    public class CategoryData
    {
        /// <summary>
        /// 类别唯一ID（例如："CAT_001_COFFEE"）
        /// </summary>
        public string categoryId;

        /// <summary>
        /// 类别名称（例如："Coffee"）
        /// </summary>
        public string categoryName;

        /// <summary>
        /// 该类别下所有子牌的名称列表（例如：["Latte", "Mocha", "Espresso", "Cappuccino"]）
        /// </summary>
        public string[] itemNames;

        /// <summary>
        /// 该类别需要收集的子牌数量
        /// </summary>
        public int requiredItemCount
        {
            get { return itemNames != null ? itemNames.Length : 0; }
        }
    }
}
