using UnityEngine;
using System.Collections.Generic;
using TMPro;

namespace SolitaireAssociationJourney
{
    /// <summary>
    /// 游戏管理器：管理游戏流程、状态和资源
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager instance;
        public static GameManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    instance = go.AddComponent<GameManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }


        [SerializeField] private TextMeshProUGUI movesText;
        [SerializeField] private TextMeshProUGUI levelText;


        [Header("Game Config")]
        [SerializeField] private GameConfig gameConfig;

        [Header("Zone References")]
        [SerializeField] private StockZone stockZone;
        [SerializeField] private WasteZone wasteZone;
        [SerializeField] private List<TargetSlot> targetSlots = new List<TargetSlot>();
        [SerializeField] private List<TableauColumn> tableauColumns = new List<TableauColumn>();

        [Header("Card Prefab")]
        [SerializeField] private GameObject cardPrefab;

        [Header("Category Data")]
        [SerializeField] private CategoryDatabase categoryDatabase;

        // 游戏状态
        private int remainingMoves;
        private List<MoveData> moveHistory = new List<MoveData>();
        private bool isGameActive = false;

        #region Properties

        public int RemainingMoves
        {
            get { return remainingMoves; }
        }

        public bool IsGameActive
        {
            get { return isGameActive; }
        }

        public GameConfig Config
        {
            get { return gameConfig; }
        }

        #endregion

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

            // 如果没有配置，创建默认配置
            if (gameConfig == null)
            {
                gameConfig = new GameConfig();
            }
        }

        private void Start()
        {
            // 初始化游戏
            InitializeGame();
        }

        /// <summary>
        /// 初始化游戏
        /// </summary>
        public void InitializeGame()
        {
            // 重置状态
            remainingMoves = gameConfig.totalMoves;
            moveHistory.Clear();
            isGameActive = true;

            // 初始化区域引用
            InitializeZoneReferences();

            // 初始化Stock和Waste的关联
            if (stockZone != null && wasteZone != null)
            {
                stockZone.SetWasteZone(wasteZone);
            }

            // 生成卡牌并分发
            GenerateAndDealCards();

            // 更新UI显示
            UpdateUI();
        }

        /// <summary>
        /// 初始化区域引用
        /// </summary>
        private void InitializeZoneReferences()
        {
            // 如果没有手动设置，尝试自动查找
            if (stockZone == null)
            {
                stockZone = FindObjectOfType<StockZone>();
            }

            if (wasteZone == null)
            {
                wasteZone = FindObjectOfType<WasteZone>();
            }

            if (targetSlots == null || targetSlots.Count == 0)
            {
                targetSlots = new List<TargetSlot>(FindObjectsOfType<TargetSlot>());
            }

            if (tableauColumns == null || tableauColumns.Count == 0)
            {
                tableauColumns = new List<TableauColumn>(FindObjectsOfType<TableauColumn>());
            }
        }

        /// <summary>
        /// 生成并分发卡牌
        /// </summary>
        private void GenerateAndDealCards()
        {
            if (categoryDatabase == null || categoryDatabase.CategoryCount == 0)
            {
                Debug.LogError("No category data found!");
                return;
            }

            // 生成所有卡牌
            List<CardData> allCards = new List<CardData>();

            int cardIdCounter = 0;
            foreach (var category in categoryDatabase.GetCategories())
            {
                // 生成Category Card
                CardData categoryCard = new CardData(
                    "CARD_" + cardIdCounter++,
                    CardType.Category,
                    category.categoryId,
                    category.categoryName
                );
                allCards.Add(categoryCard);

                // 生成Item Cards
                foreach (string itemName in category.itemNames)
                {
                    CardData itemCard = new CardData(
                        "CARD_" + cardIdCounter++,
                        CardType.Item,
                        category.categoryId,
                        itemName
                    );
                    allCards.Add(itemCard);
                }
            }

            Debug.Log($"Generated {allCards.Count} total cards from {categoryDatabase.CategoryCount} categories");

            // 洗牌
            ShuffleCards(allCards);

            // 分发卡牌到Tableau
            DealCardsToTableau(allCards);

            // 剩余卡牌放入Stock
            AddRemainingCardsToStock(allCards);
        }

        /// <summary>
        /// 洗牌
        /// </summary>
        private void ShuffleCards(List<CardData> cards)
        {
            // Fisher-Yates洗牌算法
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                CardData temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;
            }
        }

        /// <summary>
        /// 分发卡牌到Tableau
        /// </summary>
        private void DealCardsToTableau(List<CardData> allCards)
        {
            if (tableauColumns == null || tableauColumns.Count == 0) return;

            int cardIndex = 0;

            // 将所有卡牌均分到 n 列 + stock（共 n+1 份）
            int n = tableauColumns.Count;
            int totalParts = n + 1; // tableau列数 + stock
            int cardsPerPart = allCards.Count / totalParts;
            int remainderCards = allCards.Count % totalParts;

            // 分发卡牌到每一列
            for (int col = 0; col < tableauColumns.Count; col++)
            {
                // 每列基础卡牌数 + 可能的余数（前几列多分配一张）
                int cardsInColumn = cardsPerPart + (col < remainderCards ? 1 : 0);

                for (int i = 0; i < cardsInColumn; i++)
                {
                    if (cardIndex >= allCards.Count) break;

                    // 只有每列的最后一张牌（顶部）翻开
                    bool isFaceUp = false;//(i == cardsInColumn - 1);
                    CreateAndAddCardToZone(allCards[cardIndex], tableauColumns[col], isFaceUp);
                    cardIndex++;
                }
            }

            // 从列表中移除已分发的牌
            if (cardIndex > 0)
            {
                allCards.RemoveRange(0, cardIndex);
                Debug.Log($"Dealt {cardIndex} cards to tableau ({cardsPerPart} per column), {allCards.Count} cards remaining for stock");
            }
        }

        /// <summary>
        /// 将剩余卡牌添加到Stock
        /// </summary>
        private void AddRemainingCardsToStock(List<CardData> remainingCards)
        {
            if (stockZone == null) return;

            // 确保有剩余的牌
            if (remainingCards.Count == 0)
            {
                Debug.LogWarning("No remaining cards to add to stock!");
                return;
            }

            foreach (var cardData in remainingCards)
            {
                CreateAndAddCardToZone(cardData, stockZone, false); // Stock的牌都是盖住的
            }

            Debug.Log($"Added {remainingCards.Count} cards to stock zone");
        }

        /// <summary>
        /// 创建卡牌并添加到区域
        /// </summary>
        private void CreateAndAddCardToZone(CardData cardData, BaseZone zone, bool faceUp)
        {
            if (cardPrefab == null || zone == null) return;

            // 实例化卡牌
            GameObject cardObj = Instantiate(cardPrefab, zone.transform);

            // 获取CardController并初始化
            CardController cardController = cardObj.GetComponent<CardController>();
            if (cardController != null)
            {
                cardController.Initialize(cardData);

                // 先设置翻开状态
                if (faceUp)
                {
                    cardController.FlipFaceUp();
                }
                else
                {
                    cardController.FlipFaceDown();
                }

                // 然后添加到区域
                zone.AddCard(cardController);

                Debug.Log($"Created card {cardData.displayName} in {zone.ZoneType}, FaceUp: {faceUp}, ActualFaceUp: {cardController.IsFaceUp()}");
            }
        }

        /// <summary>
        /// 移动完成时的回调
        /// </summary>
        public void OnMoveCompleted()
        {
            if (!isGameActive) return;

            // 扣除步数
            remainingMoves--;

            // 更新UI
            UpdateUI();

            // 检查游戏结束条件
            CheckGameEndConditions();
        }

        /// <summary>
        /// 检查游戏结束条件
        /// </summary>
        private void CheckGameEndConditions()
        {
            // 检查胜利条件：所有Category Card归位，所有Item Card收集完成
            if (CheckVictoryCondition())
            {
                OnVictory();
                return;
            }

            // 检查失败条件：步数归零且无法达成通关条件
            if (remainingMoves <= 0 && !CheckVictoryCondition())
            {
                OnDefeat();
                return;
            }
        }

        /// <summary>
        /// 检查胜利条件
        /// </summary>
        private bool CheckVictoryCondition()
        {
            // 检查所有Target槽位是否都已完成
            foreach (var slot in targetSlots)
            {
                if (!slot.IsCompleted)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 胜利回调
        /// </summary>
        private void OnVictory()
        {
            isGameActive = false;
            Debug.Log("Victory! Game completed successfully!");
            // TODO: 显示胜利UI
        }

        /// <summary>
        /// 失败回调
        /// </summary>
        private void OnDefeat()
        {
            isGameActive = false;
            Debug.Log("Game Over! No moves remaining.");
            // TODO: 显示失败UI
        }

        /// <summary>
        /// 更新UI显示
        /// </summary>
        private void UpdateUI()
        {
            // 更新步数显示
            if (movesText != null)
            {
                movesText.text = remainingMoves.ToString();
            }

            // 更新关卡显示
            if (levelText != null)
            {
                levelText.text = "Level " + gameConfig.currentLevel.ToString();
            }
        }

        /// <summary>
        /// 撤销操作
        /// </summary>
        public void UndoMove()
        {
            if (!gameConfig.enableUndo) return;
            if (moveHistory.Count == 0) return;

            // TODO: 实现撤销逻辑
            // 1. 获取最后一次移动记录
            // 2. 将卡牌移回原位置
            // 3. 恢复卡牌状态
            // 4. 如果配置了扣除步数，则扣除步数
        }

        /// <summary>
        /// 提示功能
        /// </summary>
        public void ShowHint()
        {
            if (!gameConfig.enableHint) return;

            // TODO: 实现提示逻辑
            // 1. 查找当前可行的移动
            // 2. 评估最优移动
            // 3. 高亮显示提示的卡牌和目标位置
            // 4. 扣除提示步数惩罚
        }

        /// <summary>
        /// 重新开始游戏
        /// </summary>
        public void RestartGame()
        {
            // 清空所有区域
            if (stockZone != null) stockZone.Clear();
            if (wasteZone != null) wasteZone.Clear();
            foreach (var slot in targetSlots)
            {
                if (slot != null) slot.Clear();
            }
            foreach (var column in tableauColumns)
            {
                if (column != null) column.Clear();
            }

            // 重新初始化
            InitializeGame();
        }
    }
}
