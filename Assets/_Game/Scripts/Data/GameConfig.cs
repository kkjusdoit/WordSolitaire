namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 游戏配置：全局游戏参数
    /// </summary>
    [System.Serializable]
    public class GameConfig
    {
        /// <summary>
        /// 当前关卡
        /// </summary>
        public int currentLevel = 1;

        /// <summary>
        /// 游戏总步数
        /// </summary>
        public int totalMoves = 30;

        /// <summary>
        /// Tableau列数
        /// </summary>
        public int tableauColumnCount = 7;

        /// <summary>
        /// Target槽位数
        /// </summary>
        public int targetSlotCount = 4;

        /// <summary>
        /// 每个类别需要的子牌数量
        /// </summary>
        public int itemsPerCategory = 4;

        /// <summary>
        /// 每次从Stock抽牌数量
        /// </summary>
        public int drawCount = 1;

        /// <summary>
        /// 是否启用撤销功能
        /// </summary>
        public bool enableUndo = true;

        /// <summary>
        /// 是否启用提示功能
        /// </summary>
        public bool enableHint = true;

        /// <summary>
        /// 提示扣除的步数
        /// </summary>
        public int hintMovePenalty = 1;

        /// <summary>
        /// 撤销是否扣除步数
        /// </summary>
        public bool undoCostsMove = false;
    }
}
