using System.Collections.Generic;
using UnityEngine;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 区域基类：定义所有区域的通用行为
    /// </summary>
    public abstract class BaseZone : MonoBehaviour
    {
        [Header("Zone Settings")]
        [SerializeField] protected ZoneType zoneType;
        [SerializeField] protected int zoneIndex;

        protected List<CardController> cards = new List<CardController>();

        /// <summary>
        /// 区域类型
        /// </summary>
        public ZoneType ZoneType { get { return zoneType; } }

        /// <summary>
        /// 区域索引
        /// </summary>
        public int ZoneIndex { get { return zoneIndex; } set { zoneIndex = value; } }

        /// <summary>
        /// 区域中的卡牌数量
        /// </summary>
        public int CardCount { get { return cards.Count; } }

        /// <summary>
        /// 获取所有卡牌
        /// </summary>
        public List<CardController> GetAllCards()
        {
            return new List<CardController>(cards);
        }

        /// <summary>
        /// 获取所有卡牌（只读）
        /// </summary>
        public List<CardController> GetCards()
        {
            return new List<CardController>(cards);
        }

        /// <summary>
        /// 获取顶部的卡牌
        /// </summary>
        public virtual CardController GetTopCard()
        {
            if (cards.Count == 0) return null;
            return cards[cards.Count - 1];
        }

        /// <summary>
        /// 添加卡牌到区域
        /// </summary>
        public virtual void AddCard(CardController card, bool updateView = true)
        {
            if (card == null) return;

            cards.Add(card);
            card.SetZoneInfo(zoneType, zoneIndex);

            if (updateView)
            {
                OnCardAdded(card);
            }
        }

        /// <summary>
        /// 从区域移除卡牌
        /// </summary>
        public virtual void RemoveCard(CardController card, bool updateView = true)
        {
            if (card == null || !cards.Contains(card)) return;

            cards.Remove(card);

            if (updateView)
            {
                OnCardRemoved(card);
            }
        }

        /// <summary>
        /// 移除多张卡牌（用于堆叠移动）
        /// </summary>
        public virtual List<CardController> RemoveCards(int startIndex, bool updateView = true)
        {
            if (startIndex < 0 || startIndex >= cards.Count) return null;

            List<CardController> removedCards = new List<CardController>();
            int count = cards.Count - startIndex;

            for (int i = 0; i < count; i++)
            {
                removedCards.Add(cards[startIndex]);
                cards.RemoveAt(startIndex);
            }

            if (updateView)
            {
                OnCardsRemoved(removedCards);
            }

            return removedCards;
        }

        /// <summary>
        /// 是否包含指定卡牌
        /// </summary>
        public bool ContainsCard(CardController card)
        {
            return cards.Contains(card);
        }

        /// <summary>
        /// 获取卡牌在区域中的索引
        /// </summary>
        public int GetCardIndex(CardController card)
        {
            return cards.IndexOf(card);
        }

        /// <summary>
        /// 清空区域
        /// </summary>
        public virtual void Clear()
        {
            cards.Clear();
        }

        /// <summary>
        /// 卡牌添加后的回调（子类实现）
        /// </summary>
        protected virtual void OnCardAdded(CardController card)
        {
            // 子类可以重写此方法来更新卡牌位置
        }

        /// <summary>
        /// 卡牌移除后的回调（子类实现）
        /// </summary>
        protected virtual void OnCardRemoved(CardController card)
        {
            // 子类可以重写此方法来更新显示
        }

        /// <summary>
        /// 多张卡牌移除后的回调（子类实现）
        /// </summary>
        protected virtual void OnCardsRemoved(List<CardController> removedCards)
        {
            // 子类可以重写此方法来更新显示
        }

        /// <summary>
        /// 是否可以接受卡牌拖入（子类实现）
        /// </summary>
        public abstract bool CanAcceptCard(CardController draggingCard);

        /// <summary>
        /// 是否可以接受堆叠拖入（子类实现）
        /// </summary>
        public virtual bool CanAcceptStack(List<CardController> stackingCards)
        {
            // 默认实现：只接受单张
            return false;
        }
    }
}
