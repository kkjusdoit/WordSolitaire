using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 拖拽管理器：管理所有拖拽操作和规则验证
    /// </summary>
    public class DragDropManager : MonoBehaviour
    {
        private static DragDropManager instance;
        public static DragDropManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("DragDropManager");
                    instance = go.AddComponent<DragDropManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        private List<CardController> draggingCards = new List<CardController>();
        private DraggableCard draggableComponent;
        private BaseZone currentHoverZone = null;
        private BaseZone sourceZone = null;

        [Header("References")]
        [SerializeField] private MoveValidator moveValidator;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }

            // 如果没有手动设置MoveValidator，尝试自动获取
            if (moveValidator == null)
            {
                moveValidator = GetComponent<MoveValidator>();
            }
        }

        /// <summary>
        /// 开始拖拽
        /// </summary>
        public void BeginDrag(List<CardController> cards, DraggableCard draggable)
        {
            draggingCards = new List<CardController>(cards);
            draggableComponent = draggable;

            // 记录源区域
            if (cards.Count > 0)
            {
                sourceZone = GetZoneByCard(cards[0]);
            }
        }

        /// <summary>
        /// 悬停在区域上
        /// </summary>
        public void HoverZone(BaseZone zone)
        {
            currentHoverZone = zone;

            // 可以在这里添加高亮效果
            if (zone != null && CanDropInZone(zone))
            {
                // TODO: 显示可以放置的高亮效果
            }
        }

        /// <summary>
        /// 离开区域
        /// </summary>
        public void ExitZone(BaseZone zone)
        {
            if (currentHoverZone == zone)
            {
                currentHoverZone = null;
            }
        }

        /// <summary>
        /// 结束拖拽
        /// </summary>
        public void EndDrag(PointerEventData eventData)
        {
            // 尝试放置
            if (currentHoverZone != null && CanDropInZone(currentHoverZone))
            {
                DropCards(currentHoverZone);
            }
            else
            {
                // 不能放置，返回原位置
                ReturnCards();
            }

            // 清理状态
            draggingCards.Clear();
            draggableComponent = null;
            currentHoverZone = null;
            sourceZone = null;
        }

        /// <summary>
        /// 检查是否可以在指定区域放置
        /// </summary>
        private bool CanDropInZone(BaseZone targetZone)
        {
            if (targetZone == null || draggingCards.Count == 0) return false;

            // 不能拖到自己所在的区域
            if (targetZone == sourceZone) return false;

            // 使用MoveValidator验证
            if (moveValidator != null)
            {
                return moveValidator.ValidateMove(draggingCards, sourceZone, targetZone);
            }

            // 默认验证
            if (draggingCards.Count == 1)
            {
                return targetZone.CanAcceptCard(draggingCards[0]);
            }
            else
            {
                return targetZone.CanAcceptStack(draggingCards);
            }
        }

        /// <summary>
        /// 放置卡牌
        /// </summary>
        private void DropCards(BaseZone targetZone)
        {
            Debug.Log($"DropCards: Moving {draggingCards.Count} cards from {sourceZone?.ZoneType} to {targetZone.ZoneType}");

            // 从源区域移除卡牌
            if (sourceZone != null)
            {
                if (draggingCards.Count == 1)
                {
                    sourceZone.RemoveCard(draggingCards[0], true); // 传true以触发OnCardRemoved
                }
                else
                {
                    // 找到第一张牌的索引
                    int startIndex = sourceZone.GetCardIndex(draggingCards[0]);
                    sourceZone.RemoveCards(startIndex, true); // 传true以触发OnCardsRemoved
                }
            }

            // 添加到目标区域（目标区域会自动处理位置和父级）
            foreach (var card in draggingCards)
            {
                targetZone.AddCard(card);
            }

            // 通知GameManager步数+1
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnMoveCompleted();
            }
        }

        /// <summary>
        /// 返回卡牌到原位置
        /// </summary>
        private void ReturnCards()
        {
            if (draggableComponent != null)
            {
                draggableComponent.ResetToOriginalPosition();
            }

            // 如果是堆叠拖拽，需要重置所有卡牌的位置
            if (sourceZone != null && draggingCards.Count > 1)
            {
                // 让源区域重新布局所有卡牌
                foreach (var card in draggingCards)
                {
                    card.SetParent(sourceZone.transform);
                }
                
                // 如果是TableauColumn，触发位置更新
                TableauColumn tableau = sourceZone as TableauColumn;
                if (tableau != null)
                {
                    tableau.ForceUpdatePositions();
                }
            }
        }

        /// <summary>
        /// 通过卡牌查找所在的区域
        /// </summary>
        private BaseZone GetZoneByCard(CardController card)
        {
            if (card == null) return null;

            Transform parent = card.transform.parent;
            if (parent == null) return null;

            return parent.GetComponent<BaseZone>();
        }

        /// <summary>
        /// 设置MoveValidator
        /// </summary>
        public void SetMoveValidator(MoveValidator validator)
        {
            moveValidator = validator;
        }
    }
}
