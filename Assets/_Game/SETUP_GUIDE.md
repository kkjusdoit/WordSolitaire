# 游戏配置指南

## 1. 创建测试数据（CategoryDatabase）

### 步骤1：创建CategoryDatabase资源
1. 在Unity Project窗口中，右键点击 `Assets/_Game/Resources/Data/` 文件夹
2. 选择 `Create → Solitaire → Category Database`
3. 重命名为 `TestCategoryDatabase`

### 步骤2：配置测试类别数据
在Inspector中配置以下测试数据：

#### 类别1：Coffee（咖啡）
- **Category Id**: `CAT_001_COFFEE`
- **Category Name**: `Coffee`
- **Item Names** (4个):
  - `Latte`
  - `Mocha`
  - `Espresso`
  - `Cappuccino`

#### 类别2：Fuel（燃料）
- **Category Id**: `CAT_002_FUEL`
- **Category Name**: `Fuel`
- **Item Names** (4个):
  - `Gasoline`
  - `Diesel`
  - `Kerosene`
  - `Ethanol`

#### 类别3：Fruit（水果）
- **Category Id**: `CAT_003_FRUIT`
- **Category Name**: `Fruit`
- **Item Names** (4个):
  - `Apple`
  - `Banana`
  - `Orange`
  - `Grape`

#### 类别4：Color（颜色）
- **Category Id**: `CAT_004_COLOR`
- **Category Name**: `Color`
- **Item Names** (4个):
  - `Red`
  - `Blue`
  - `Green`
  - `Yellow`

---

## 2. 配置GameManager

### 步骤1：创建GameManager GameObject
1. 在Hierarchy中创建空GameObject
2. 重命名为 `GameManager`
3. 添加 `GameManager` 脚本组件

### 步骤2：配置GameManager引用

在Inspector中配置以下字段：

#### Game Config
- **Total Moves**: `30` (总步数)
- **Tableau Column Count**: `7` (桌台列数)
- **Target Slot Count**: `4` (目标槽位数)
- **Items Per Category**: `4` (每个类别的子牌数)
- **Enable Undo**: ✅ (启用撤销)
- **Enable Hint**: ✅ (启用提示)

#### Zone References
- **Stock Zone**: 拖拽场景中的 `StockZone` GameObject
- **Waste Zone**: 拖拽场景中的 `WasteZone` GameObject
- **Target Slots**:
  - Size: `4`
  - 拖拽4个 `TargetSlot` GameObject
- **Tableau Columns**:
  - Size: `7`
  - 拖拽7个 `TableauColumn` GameObject

#### Card Prefab
- **Card Prefab**: 拖拽 `Assets/_Game/Art/Prefab/Card.prefab`

#### Category Data
- **Category Database**: 拖拽刚才创建的 `TestCategoryDatabase`

---

## 3. 场景布局建议

### Canvas设置
- **Render Mode**: Screen Space - Overlay
- **Canvas Scaler**: Scale With Screen Size
- **Reference Resolution**: 1920 x 1080

### 区域位置参考

```
┌─────────────────────────────────────────────────────┐
│                                                       │
│  [Stock] [Waste]                                     │
│  (右上)                                               │
│                                                       │
│         [Target1] [Target2] [Target3] [Target4]      │
│                    (中间横条)                         │
│                                                       │
│  [Col1] [Col2] [Col3] [Col4] [Col5] [Col6] [Col7]   │
│    |      |      |      |      |      |      |       │
│    牌     牌     牌     牌     牌     牌     牌      │
│    牌     牌     牌     牌     牌     牌     牌      │
│    牌     牌     牌     牌     牌     牌     牌      │
│                  (下方桌台)                           │
└─────────────────────────────────────────────────────┘
```

### 推荐尺寸
- **卡牌**: 120 x 160
- **Target Slot**: 140 x 180
- **Tableau Column**: 140 x 600 (高度足够容纳堆叠的牌)

---

## 4. 测试游戏

### 运行前检查清单
- ✅ CategoryDatabase已创建并配置
- ✅ GameManager所有引用已配置
- ✅ Card预制体包含所有必要组件
- ✅ 所有Zone都添加了对应的脚本和DropZone组件
- ✅ Canvas和EventSystem存在于场景中

### 运行游戏
1. 点击Unity的Play按钮
2. 观察Console是否有错误，没有。
3. 检查卡牌是否正确生成和分发
4. 测试拖拽功能

---

## 5. 常见问题

### Q: 卡牌没有生成？
A: 检查GameManager的CategoryDatabase引用是否正确配置

### Q: 拖拽不工作？
A: 确保：
- Card预制体有DraggableCard组件
- 所有Zone有DropZone组件
- Zone有Image组件（即使是透明的）
- 场景中有EventSystem

### Q: 卡牌显示不正确？
A: 检查CardView的UI引用是否正确配置

---

## 下一步

配置完成后，你可以：
1. 测试基本的拖拽功能
2. 验证规则判定是否正确
3. 调整UI布局和视觉效果
4. 添加更多类别数据
5. 实现撤销和提示功能
