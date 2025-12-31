# Solitaire Association Journey - 架构文档

## 项目概述

这是一个基于Unity UGUI实现的纸牌消除游戏，结合了蜘蛛纸牌的堆叠逻辑和单词/概念归类玩法。

## 项目结构

```
Assets/_Game/
├── Scripts/                    # 脚本文件
│   ├── Core/                   # 核心管理器
│   │   └── GameManager.cs      # 游戏主控制器
│   ├── Data/                   # 数据定义
│   │   ├── CardData.cs         # 卡牌数据
│   │   ├── CardType.cs         # 卡牌类型枚举
│   │   ├── CategoryData.cs     # 类别数据
│   │   ├── GameConfig.cs       # 游戏配置
│   │   ├── MoveData.cs         # 移动记录数据
│   │   └── ZoneType.cs         # 区域类型枚举
│   ├── Card/                   # 卡牌系统
│   │   ├── CardModel.cs        # 卡牌数据模型
│   │   ├── CardView.cs         # 卡牌视图
│   │   └── CardController.cs   # 卡牌控制器
│   ├── Zones/                  # 区域系统
│   │   ├── BaseZone.cs         # 区域基类
│   │   ├── StockZone.cs        # 牌库区域
│   │   ├── WasteZone.cs        # 展示堆区域
│   │   ├── TargetSlot.cs       # 目标槽位
│   │   └── TableauColumn.cs    # 游戏桌台列
│   ├── DragDrop/               # 拖拽系统
│   │   ├── DraggableCard.cs    # 可拖拽卡牌组件
│   │   ├── DropZone.cs         # 放置区域检测器
│   │   └── DragDropManager.cs  # 拖拽管理器
│   ├── Validation/             # 规则验证
│   │   └── MoveValidator.cs    # 移动规则验证器
│   ├── UI/                     # UI组件
│   │   └── UIManager.cs        # UI管理器
│   └── Utilities/              # 工具类
│       └── ObjectPool.cs       # 对象池
├── Prefabs/                    # 预制体
│   ├── Cards/                  # 卡牌预制体
│   ├── Zones/                  # 区域预制体
│   └── UI/                     # UI预制体
├── Resources/                  # 资源文件
│   ├── Data/                   # 数据文件
│   └── Config/                 # 配置文件
└── Art/                        # 艺术资源
    ├── Sprites/                # 精灵图
    ├── Materials/              # 材质
    └── Fonts/                  # 字体
```

## 核心系统说明

### 1. 卡牌系统 (Card System)

- **CardData**: 定义卡牌的数据结构（ID、类型、类别、名称等）
- **CardModel**: 管理卡牌的数据和状态
- **CardView**: 管理卡牌的UI显示
- **CardController**: 处理卡牌的交互逻辑

### 2. 区域系统 (Zone System)

- **BaseZone**: 所有区域的抽象基类
- **StockZone**: 牌库区域，存放未翻开的牌
- **WasteZone**: 展示堆区域，存放从Stock翻开的牌
- **TargetSlot**: 目标槽位，用于激活类别和收集子牌
- **TableauColumn**: 游戏桌台列，类似蜘蛛纸牌的一列牌

### 3. 拖拽系统 (DragDrop System)

- **DraggableCard**: 卡牌上的可拖拽组件，处理拖拽输入
- **DropZone**: 放置区域检测器，标识可以接受卡牌的区域
- **DragDropManager**: 管理所有拖拽操作和规则验证

### 4. 规则验证系统 (Validation System)

- **MoveValidator**: 根据GDD规则验证所有移动操作
  - 单张卡牌移动规则
  - 堆叠移动规则
  - 拖拽前检查

### 5. 游戏管理器 (GameManager)

- **GameManager**: 游戏主控制器
  - 初始化游戏
  - 管理游戏状态
  - 处理步数系统
  - 检查胜利/失败条件
  - 撤销和提示功能

## 实现的GDD规则

### 放置规则 (Drop Logic)
1. ✅ 空列：允许任何牌放置
2. ✅ 同类子牌：允许堆叠
3. ✅ 异类子牌：禁止放置
4. ✅ 牌底压子牌：允许（会锁住下方牌）
5. ✅ 子牌压牌底：禁止

### 拖拽规则 (Drag Logic)
1. ✅ 单张移动：任何顶层翻开牌都可以拖动
2. ✅ 堆叠移动：只有同类别牌堆叠才能整体拖动

### 游戏流程
1. ✅ 开局发牌
2. ✅ 步数管理
3. ✅ 胜利/失败判定

## 下一步工作

### 必须完成（核心功能）
1. **创建Unity场景和预制体**
   - 创建卡牌预制体（带DraggableCard组件）
   - 创建4个区域预制体（Stock, Waste, Target, Tableau）
   - 搭建游戏主场景UI

2. **完善细节功能**
   - 实现洗牌算法
   - 实现撤销功能
   - 实现提示功能

3. **测试和调试**
   - 测试拖拽系统
   - 验证所有规则判定
   - 修复bug

### 可选功能（增强体验）
1. **视觉效果**
   - 添加卡牌翻转动画
   - 添加拖拽高亮效果
   - 添加放置成功/失败的反馈动画

2. **UI美化**
   - 替换占位符为正式美术资源
   - 设计精美的UI界面
   - 添加音效

3. **游戏扩展**
   - 添加多关卡支持
   - 添加成就系统
   - 添加排行榜

## 如何开始

1. 在Unity中创建新的场景
2. 创建Canvas（UGUI）
3. 创建卡牌预制体：
   - 添加Image组件作为背景
   - 添加TextMeshPro显示卡牌名称
   - 添加CardController和DraggableCard组件
4. 创建4个区域GameObject并添加对应的Zone组件
5. 创建GameManager GameObject并添加GameManager组件
6. 配置GameManager的引用（区域引用、卡牌预制体等）
7. 准备测试数据（CategoryData）
8. 运行游戏测试

## 注意事项

1. **命名空间**：所有代码使用 `SolitaireAssociationJourney` 命名空间
2. **纯UGUI**：所有UI元素使用Unity UI系统
3. **组件依赖**：确保所有组件引用正确配置
4. **调试**：使用Unity Console查看错误日志

## 联系方式

如有问题，请参考GDD文档或查看代码注释。
