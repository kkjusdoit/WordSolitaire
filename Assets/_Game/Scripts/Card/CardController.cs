using UnityEngine;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// Card控制器：处理卡牌的交互逻辑和状态管理
    /// </summary>
    public class CardController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private CardView view;

        private CardModel model;

        private void Awake()
        {
            // 如果没有手动设置view，自动获取同一GameObject上的CardView组件
            if (view == null)
            {
                view = GetComponent<CardView>();
            }
        }

        /// <summary>
        /// 初始化卡牌
        /// </summary>
        public void Initialize(CardData data)
        {
            model = new CardModel(data);
            if (view != null)
            {
                view.Initialize(model);
            }
        }

        /// <summary>
        /// 获取模型
        /// </summary>
        public CardModel GetModel()
        {
            return model;
        }

        /// <summary>
        /// 获取视图
        /// </summary>
        public CardView GetView()
        {
            return view;
        }

        /// <summary>
        /// 设置当前区域信息
        /// </summary>
        public void SetZoneInfo(ZoneType zone, int zoneIndex)
        {
            if (model != null)
            {
                model.CurrentZone = zone;
                model.CurrentZoneIndex = zoneIndex;
            }
        }

        /// <summary>
        /// 翻开卡牌
        /// </summary>
        public void FlipFaceUp()
        {
            if (model != null)
            {
                model.FlipFaceUp();
                if (view != null)
                {
                    view.UpdateDisplay();
                }
            }
        }

        /// <summary>
        /// 盖住卡牌
        /// </summary>
        public void FlipFaceDown()
        {
            if (model != null)
            {
                model.FlipFaceDown();
                if (view != null)
                {
                    view.UpdateDisplay();
                }
            }
        }

        /// <summary>
        /// 是否正面朝上
        /// </summary>
        public bool IsFaceUp()
        {
            return model != null && model.IsFaceUp;
        }

        /// <summary>
        /// 是否可以被拖动
        /// </summary>
        public bool CanDrag()
        {
            // 只有正面朝上的牌可以被拖动
            if (!IsFaceUp()) return false;

            // Target区域的牌不能被拖动
            if (model != null && model.CurrentZone == ZoneType.Target)
            {
                Debug.Log($"Card {model.Data.displayName} in Target zone cannot be dragged");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 是否与另一张牌属于同一类别
        /// </summary>
        public bool IsSameCategory(CardController other)
        {
            if (other == null) return false;
            return model != null && model.IsSameCategory(other.GetModel());
        }

        /// <summary>
        /// 设置高亮状态
        /// </summary>
        public void SetHighlight(bool highlight)
        {
            if (view != null)
            {
                view.SetHighlight(highlight);
            }
        }

        /// <summary>
        /// 设置卡牌位置
        /// </summary>
        public void SetPosition(Vector2 position)
        {
            if (view != null)
            {
                view.SetPosition(position);
            }
        }

        /// <summary>
        /// 设置父级
        /// </summary>
        public void SetParent(Transform parent)
        {
            if (view != null)
            {
                view.SetParent(parent);
            }
        }
    }
}
