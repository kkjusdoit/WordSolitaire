using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 放置区域检测器：标识一个区域可以接受卡牌放置
    /// </summary>
    public class DropZone : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Zone Reference")]
        [SerializeField] private BaseZone zone;

        private bool isHovered = false;

        private void Awake()
        {
            // 如果没有手动设置zone，尝试自动获取
            if (zone == null)
            {
                zone = GetComponent<BaseZone>();
            }
        }

        #region IPointerHandlers

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;

            // 通知DragDropManager
            if (DragDropManager.Instance != null)
            {
                DragDropManager.Instance.HoverZone(zone);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;

            // 通知DragDropManager
            if (DragDropManager.Instance != null)
            {
                DragDropManager.Instance.ExitZone(zone);
            }
        }

        #endregion

        /// <summary>
        /// 是否正在悬停
        /// </summary>
        public bool IsHovered
        {
            get { return isHovered; }
        }

        /// <summary>
        /// 获取关联的Zone
        /// </summary>
        public BaseZone GetZone()
        {
            return zone;
        }
    }
}
