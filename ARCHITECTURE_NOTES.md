# 📖 Kitchen Chaos 架构与开发笔记

本文档用于记录项目的整体架构思路、各模块实现细节、用到的设计模式以及个人的思考与可优化方向,方便后续复盘以及面试时进行更深入的讲解。

---

## 1. 项目背景

- **类型**:3D 厨房经营模拟,单人模式
- **学习来源**:Code Monkey《Complete C# Unity Game Developer 3D》
- **目标**:
  1. 掌握 Unity 中**面向接口编程**与**数据驱动设计**(ScriptableObject)
  2. 理解**状态机**与**事件驱动**在游戏逻辑中的应用
  3. 练习 **Shader Graph / HLSL** 自定义视觉效果
  4. 完成一套**可配置的音效系统**与**带按键重绑定的设置菜单**

---

## 2. 整体架构分层

```
┌─────────────────────────────────────────┐
│                UI 层                      │
│  GameMenuUI / GamePauseUI / SettingsUI    │
│  ProgressBarUI / OrderListUI / ...        │
└───────────────▲───────────────────────────┘
                │ 订阅事件 / 读取状态
┌───────────────┴───────────────────────────┐
│              管理器 / 逻辑层                 │
│  GameManager(状态机)                        │
│  OrderManager(订单)                         │
│  SoundManager / MusicManager(音效)          │
│  GameInput(输入与重绑定) / SceneLoader       │
└───────────────▲───────────────────────────┘
                │ 调用 / 交互
┌───────────────┴───────────────────────────┐
│            游戏对象层(场景实体)              │
│  Player / BaseCounter 及其子类               │
│  (均实现 KitchenObjectHolder)                │
│  KitchenObject / PlateKitchenObject          │
└───────────────▲───────────────────────────┘
                │ 引用配置数据
┌───────────────┴───────────────────────────┐
│          数据层(ScriptableObject)           │
│  KitchenObjectSO / RecipeSO / RecipeSOListSO │
│  CuttingRecipeListSO / FryingRecipeListSO    │
│  AudioClipRefsSO                             │
└─────────────────────────────────────────────┘
```

**设计目标**:上层(UI、管理器)不直接操作下层细节,而是通过**事件**和**接口**进行通信;数据层与逻辑层分离,方便策划/自己快速调整数值而不改代码。

---

## 3. 核心模块详解

### 3.1 玩家与输入(Player / GameInput)

- `GameInput` 封装 Unity **Input System**,对外暴露 `OnInteractAction`、`OnInteractAlternateAction`、`OnPauseAction` 等事件,`Player` 只关心"发生了什么动作",不关心具体按键
- 支持运行时按键重绑定:
  - `GameInput.RebindBinding(action, callback)` 调用 Input System 的 `PerformInteractiveRebinding`
  - 重绑定后的按键映射通过 `PlayerPrefs`(JSON 序列化)持久化保存,下次启动时自动加载
- `Player` 实现 `KitchenObjectHolder`,因此玩家本身也是一个"可以持有厨房物品的容器",和各类 `Counter` 在拾取/放置逻辑上完全统一
- 玩家的"表现层"被进一步拆分到独立脚本,符合**单一职责原则**:
  - `PlayerAnimator`:根据移动状态/交互结果驱动 Animator 参数
  - `PlayerSound`:播放脚步声等玩家相关音效
  - `FollowPlayer`:用于跟随玩家的对象(如摄像机或世界空间 UI 的锚点)

**面试可讲点**:为什么用接口而不是直接判断"是 Player 还是 Counter"——因为拾取/放置逻辑只关心"谁能持有物品",符合**单一职责**与**开闭原则**,后续新增"传送带"等新载体也无需修改 `KitchenObject` 的代码。

---

### 3.2 厨房台面体系(Counters)

所有台面继承自抽象类 `BaseCounter`,并实现 `Interact()` / `InteractAlternate()`。`BaseCounter` 与 `Player` 一样都实现了 `KitchenObjectHolder`,因此对外表现一致(都能"持有/交出"一个 `KitchenObject`):

| 类                                             | 职责                                                                                                 |
| --------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| `ClearCounter`                                | 最基础的台面:放置/拿起物品                                                                                     |
| `CuttingCounter` + `CuttingCounterVisual`     | 切菜:多次交互触发切菜动画,达到 `CuttingRecipeListSO` 中配置的次数后转换为成品;`Visual` 脚本负责播放切菜特效                            |
| `StoveCounter` + `StoveCounterVisual`         | 烹饪:内部状态机(Idle → Frying → Fried → Burned),根据 `FryingRecipeListSO` 的时间阈值切换状态;`Visual` 脚本负责火焰/烧焦的视觉表现 |
| `ContainerCounter` + `ContainerCounterVisual` | 食材箱:交互后生成对应 `KitchenObjectSO` 的物品给玩家,`Visual` 负责取出动画                                               |
| `PlatesCounter`                               | 盘子台:按一定间隔生成盘子,数量有上限                                                                                |
| `TrashCounter`                                | 垃圾桶:销毁玩家手中的物品                                                                                      |
| `DeliveryCounter`                             | 传菜台:将玩家手中的盘子交给 `OrderManager` 判定订单                                                                 |

> 逻辑脚本(如 `CuttingCounter`)只负责状态/数据,具体的动画、特效、UI 反馈都拆到对应的 `XxxVisual` 脚本中订阅事件后处理——这也是**逻辑与表现分离**的体现。

**StoveCounter 状态机示意**:

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Frying : 放入可烹饪食材
    Frying --> Fried : 烹饪计时达到 FryingRecipeListSO 中的烹饪时长
    Fried --> Burned : 计时达到对应的烧焦时长
    Frying --> Idle : 食材被取走
    Fried --> Idle : 成品被取走
    Burned --> Idle : 烧焦物被取走
```

> `StoveCounterVisual` 订阅 `StoveCounter` 的状态变化事件,切换火焰/烧焦特效的显示。

---

### 3.3 厨房物品体系(KitchenObject)

- `KitchenObjectSO`:定义一种食材/物品的数据(名称、Prefab、贴图等)
- `KitchenObject`:挂载在场景实例上的运行时对象,记录自身所属的 `KitchenObjectHolder`
- `PlateKitchenObject`:特殊的 `KitchenObject`,内部维护一个 `List<KitchenObjectSO>`,记录盘子上已添加的食材,并通过 `OnIngredientAdded` 事件通知 `PlateCompleteVisual` 更新盘子上的食材模型显示

---

### 3.4 订单与游戏流程管理

- `GameManager`:整体游戏状态机

```mermaid
stateDiagram-v2
    [*] --> WaitingToStart
    WaitingToStart --> CountdownToStart : 玩家按下交互键
    CountdownToStart --> GamePlaying : 倒计时结束
    GamePlaying --> GameOver : 游戏时间结束
```

- `OrderManager`:
  
  - 维护当前等待中的订单列表(从 `RecipeSOListSO` 随机抽取 `RecipeSO`)
  - `DeliverRecipe(PlateKitchenObject)`:遍历盘子上的食材列表,与每个候选 `RecipeSO` 的食材列表逐一比对(数量与种类都需一致),判断是否成功交付
  - 成功 / 失败均通过事件通知 UI(`DeliveryResultUI` / `OrderListUI`)与 `SoundManager`

- `SceneLoader` + `ClearStaticData`:
  
  - 项目按场景拆分为 `0-GameMenuScene`、`1-LoadingScene`、`2-GameScene`(对应 `UI/` 下的三个文件夹)
  - `SceneLoader` 负责场景间跳转与异步加载
  - `ClearStaticData` 在场景切换时重置所有静态事件订阅,避免 Unity 域重载/场景重复加载导致的事件重复绑定问题

---

### 3.5 音效系统(SoundManager / AudioClipRefsSO)

- `AudioClipRefsSO`:一个 `ScriptableObject`,集中存放所有音效片段引用(脚步声、切菜声、烹饪提示音、上菜成功/失败音效、按钮点击音等),按"用途"而非"文件名"分类
- `SoundManager`:
  - 提供 `PlaySound(AudioClip[], position, volume)` 等通用接口,内部随机选取数组中的一个音效播放,增加听感变化
  - 订阅各个游戏对象抛出的事件(如切菜成功、订单交付成功/失败)来播放对应音效,**音效播放逻辑与游戏逻辑解耦**
- `MusicManager`:负责背景音乐播放与音量调节,音量值通过 `PlayerPrefs` 持久化

**面试可讲点**:为什么用 `ScriptableObject` 而不是在每个脚本里拖音效——集中管理便于统一替换/本地化,也避免每个 Counter 脚本都暴露大量 `AudioClip` 字段。

---

### 3.6 可视化与 Shader 效果

- **进度条(ProgressBarUI)**:`CuttingCounter`、`StoveCounter` 在进度变化时抛出事件,世界空间的 `ProgressBarUI`(挂在台面上方,配合 `LookAtCamera` 始终朝向摄像机)订阅事件并更新 `Image.fillAmount`,进度条本身对游戏逻辑一无所知
- **切菜/烹饪特效**:`CuttingCounterVisual`、`StoveCounterVisual`、`ContainerCounterVisual` 分别负责各自台面的动画/特效播放,使用 Shader Graph 制作切割痕迹、火焰/烧焦渐变、递菜柜台动态箭头等效果,部分关键效果通过自定义 HLSL 编写以获得更精细的控制(对应仓库中 ShaderLab + HLSL 占比)
- **WarningControl**:推测用于在订单即将超时等场景下给出警示效果(具体触发条件可结合实际代码补充说明)

---

### 3.7 UI 与菜单流程

- `GameMenuUI`(`0-GameMenuSceneUI`):游戏主菜单,开始游戏 / 退出,通过 `SceneLoader` 跳转到游戏场景
- `LoadingUI` / `LoadBack`(`1-LoadingSceneUI`):场景加载过渡动画
- `2-GameSceneUI/ScreenSpaceUI`:
  - `CountDownUI` / `GameClockUI`:倒计时与剩余时间显示
  - `GamePauseUI`:暂停菜单(继续 / 回到主菜单 / 打开设置)
  - `SettingsUI`:音量调节(主音量 / 音效音量)+ 按键重绑定列表,完成重绑定后即时生效并保存
  - `GameOverUI`:游戏结束统计
  - `OrderListUI` / `RecipeUI`:当前订单列表展示
- `2-GameSceneUI/WorldSpaceUI`:
  - `DeliveryResultUI`:单次订单交付结果提示(挂在传菜台上方)
  - `ProgressBarUI`:切菜/烹饪进度条
  - `KitchenObjectGridUI` / `KitchenObjectIconUI`:盘子上已添加食材的图标展示
  - `LookAtCamera`:让世界空间 UI 始终面向摄像机
  - `WarningControl`:警示效果控制

> UI 文本全部使用 **TextMeshPro**,以获得更好的字体渲染效果与排版控制(描边、阴影、富文本等)。

---

## 4. 设计模式小结

| 模式       | 应用位置                                                                                                         | 解决的问题                                                 |
| -------- | ------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------- |
| 状态机      | `GameManager`、`StoveCounter`                                                                                 | 用枚举 + 状态切换条件清晰表达"游戏流程"和"烹饪进度",避免大量 `if/else` 嵌套       |
| 观察者(事件)  | `ProgressBarUI`、`XxxVisual`、`SoundManager`、`OrderListUI`                                                     | 逻辑层与表现层解耦,新增一个"听众"(如新增音效)不需要改动逻辑代码                    |
| 数据驱动(SO) | `RecipeSO` / `RecipeSOListSO`、`KitchenObjectSO`、`CuttingRecipeListSO`、`FryingRecipeListSO`、`AudioClipRefsSO` | 数值/配置与代码分离,新增菜品、食材、音效只需新建/编辑资产                        |
| 接口隔离     | `KitchenObjectHolder`                                                                                        | 让 `Player` 与各类 `Counter` 在"持有物品"这一行为上保持一致,便于复用拾取/放置逻辑 |
| 单例       | `GameManager`、`OrderManager`、`SoundManager`、`MusicManager`                                                   | 提供全局唯一的访问入口,简化跨脚本调用                                   |
| 场景化架构    | `SceneLoader`、`ClearStaticData`、`UI/0-2-*SceneUI`                                                            | 多场景加载流程清晰,场景切换时正确清理静态事件,避免内存泄漏                        |

---

## 5. 遇到的问题与解决思路(可按实际情况补充)

> 建议每完成一个系统后,简单记录"踩过的坑",面试时可以举例说明排查过程,体现解决问题的能力。例如:

- **问题**:切菜进度条在多个 `CuttingCounter` 之间切换时显示错乱
  **原因**:`ProgressBarUI` 复用同一个事件订阅,未在切换台面时取消旧的订阅
  **解决**:在 `OnDisable` / 切换前显式 `-=` 取消订阅,避免重复绑定

- **问题**:按键重绑定后部分快捷键冲突
  **原因**:未对新绑定的按键与已有绑定做唯一性校验
  **解决**:重绑定完成回调中检查是否与其他 Action 冲突,冲突则提示并恢复原绑定

---

## 6. 可优化 / 可扩展方向

- 引入存档系统,记录历史最高分与玩家自定义设置
- 增加多种地图/关卡配置(通过 `ScriptableObject` 描述每关的订单刷新速度、时间限制)
- 接入本地化(Localization Package),结合 TextMeshPro 支持多语言
- 若扩展为联机版本,可在现有接口设计基础上接入 Netcode for GameObjects,`IKitchenObjectParent` 等接口的抽象程度已经为后续网络同步留出了空间

---

## 7. 简历/面试一句话总结

> 基于 Unity 独立实现了一款 3D 厨房经营游戏,采用接口 + ScriptableObject 的数据驱动架构与事件驱动的状态机设计,涵盖切菜/烹饪/传菜核心循环、Shader Graph 自定义特效、ScriptableObject 音效系统以及带按键重绑定的设置菜单,代码具备良好的可扩展性与解耦性。
