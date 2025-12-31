using UnityEngine;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 类别数据库：存储所有类别数据的ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "CategoryDatabase", menuName = "Solitaire/Category Database")]
    public class CategoryDatabase : ScriptableObject
    {
        [Header("Game Categories")]
        [SerializeField] private CategoryData[] categories;

        /// <summary>
        /// 获取所有类别
        /// </summary>
        public CategoryData[] GetCategories()
        {
            return categories;
        }

        /// <summary>
        /// 获取类别数量
        /// </summary>
        public int CategoryCount
        {
            get { return categories != null ? categories.Length : 0; }
        }

        /// <summary>
        /// 根据ID获取类别
        /// </summary>
        public CategoryData GetCategoryById(string categoryId)
        {
            if (categories == null) return null;

            foreach (var category in categories)
            {
                if (category.categoryId == categoryId)
                {
                    return category;
                }
            }

            return null;
        }
    }
}
