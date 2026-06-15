# 🍳 Kitchen Chaos

一个基于 Unity 开发的 3D 厨房经营模拟小游戏,玩法参考《胡闹厨房》(Overcooked!)。玩家需要在限定时间内完成切菜、烹饪、装盘、传菜等一系列操作,尽可能多地完成订单获得高分。

---

## 📸 游戏截图

> B站视频演示：[类似胡闹厨房学习项目展示](https://www.bilibili.com/video/BV1BqJw6sEC5/?spm_id_from=333.1387.homepage.video_card.click&vd_source=870b2e21a7b6b996d5c9503a6a1e0196)

![](./README.assets/MainMenu.png)

![](./README.assets/Playing.png)

![](./README.assets/Setting.png)

---

## ✨ 功能特性

- **核心循环**:移动、拿取/放置物品、切菜、烹饪、装盘、传菜、计分
- **多种厨房台面**:基础台面、切菜台、灶台、食材箱、盘子台、垃圾桶、传菜台,均基于统一的 `BaseCounter` 基类扩展
- **数据驱动的配方系统**:使用 `ScriptableObject` 配置切菜配方、烹饪配方、烧焦配方与订单菜谱,新增菜品无需改代码
- **进度可视化**:切菜进度条、烹饪/烧焦进度条,通过 `UGUI`  + 事件驱动 UI 更新
- **音效系统**:基于 `ScriptableObject` 的音效引用表,`SoundManager`统一管理脚步声、切菜声、烹饪/烧焦提示音、上菜成功/失败音效等,并支持音量调节
- **完整菜单流程**:主菜单、游戏内倒计时、暂停菜单、选项菜单(音量调节 + 按键重绑定)、游戏结束结算
- **新输入系统(Input System)**:支持键盘/手柄输入与按键重绑定,并将自定义键位数据通过`PlayerPrefs`保存到本地

---

## 🛠 技术栈

| 类别    | 技术                                    |
| ----- | ------------------------------------- |
| 引擎    | Unity (URP)                           |
| 编程语言  | C#                                    |
| 渲染/特效 | Shader Graph                          |
| UI    | UGUI + TextMeshPro                    |
| 输入    | Unity Input System(支持按键重绑定)           |
| 数据架构  | ScriptableObject(配方、音效引用、键位配置等数据驱动设计) |
| 动画    | Animator / Animation Clip             |
| 版本管理  | Git / GitHub                          |

---

## 📁 项目结构

```
Assets/
└── Scripts/
    ├── KitchenObject/                  # 可拾取/放置的厨房物品
    │   ├── KitchenObject.cs
    │   ├── PlateCompleteVisual.cs
    │   └── PlateKitchenObject.cs
    │
    ├── KitchenObjectHolder/             # 可持有厨房物品的类
    │   ├── KitchenObjectHolder.cs       # 持有者基类
    │   ├── Player.cs                    # 玩家:移动、交互、持有物品
    │   └── Counter/                     # 各类厨房台面(均为 KitchenObjectHolder)
    │       ├── BaseCounter.cs
    │       ├── ClearCounter.cs
    │       ├── ContainerCounter.cs
    │       ├── ContainerCounterVisual.cs
    │       ├── CuttingCounter.cs
    │       ├── CuttingCounterVisual.cs
    │       ├── DeliveryCounter.cs
    │       ├── PlatesCounter.cs
    │       ├── StoveCounter.cs
    │       ├── StoveCounterVisual.cs
    │       └── TrashCounter.cs
    │
    ├── Manager/                          # 全局管理器
    │   ├── GameManager.cs                # 游戏状态机
    │   ├── OrderManager.cs               # 订单管理
    │   ├── SoundManager.cs               # 音效管理
    │   └── MusicManager.cs               # 背景音乐/音量
    │
    ├── Player/                           # 玩家表现层(动画/音效/跟随)
    │   ├── FollowPlayer.cs
    │   ├── PlayerAnimator.cs
    │   └── PlayerSound.cs
    │
    ├── SO/                               # ScriptableObject 数据资产
    │   ├── AudioClipRefsSO.cs
    │   ├── CuttingRecipeListSO.cs
    │   ├── FryingRecipeListSO.cs
    │   ├── KitchenObjectSO.cs
    │   ├── RecipeSO.cs
    │   └── RecipeSOListSO.cs
    │
    ├── UI/                               # 按场景 + 渲染空间划分的 UI
    │   ├── 0-GameMenuSceneUI/            # 主菜单场景
    │   │   ├── GameMenuUI.cs
    │   │   └── LoadingUI.cs
    │   ├── 1-LoadingSceneUI/             # 场景加载过渡
    │   │   └── LoadBack.cs
    │   └── 2-GameSceneUI/                # 游戏场景
    │       ├── ScreenSpaceUI/            # 屏幕空间 UI
    │       │   ├── OrderListUI/
    │       │   │   ├── OrderListUI.cs
    │       │   │   └── RecipeUI.cs
    │       │   ├── CountDownUI.cs
    │       │   ├── GameClockUI.cs
    │       │   ├── GameOverUI.cs
    │       │   ├── GamePauseUI.cs
    │       │   └── SettingsUI.cs
    │       └── WorldSpaceUI/             # 世界空间 UI
    │           ├── DeliveryResultUI.cs
    │           ├── KitchenObjectGridUI.cs
    │           ├── KitchenObjectIconUI.cs
    │           ├── LookAtCamera.cs
    │           ├── ProgressBarUI.cs
    │           └── WarningControl.cs
    │
    ├── ClearStaticData.cs                # 重置静态事件,避免场景重载后残留订阅
    ├── GameInput.cs                      # 输入封装 + 按键重绑定
    └── SceneLoader.cs                    # 多场景加载流程控制
```

---

## 🏗 核心架构

整体采用**面向接口 + 数据驱动(ScriptableObject)+ 事件驱动(C# Event)**的设计思路,核心类关系如下:

```mermaid
classDiagram
    class KitchenObjectHolder {
        +TransferKitchenObject(KitchenObjectHolder, KitchenObjectHolder)
        +SetOwnKitchenObject(KitchenObject)
        +GetOwnKitchenObject() KitchenObject
        +ClearKitchenObject()
        +IsHaveKitchenObject() bool
    }

    class BaseCounter {
        +Interact(Player)
        +Operate(Player)
        +SelectCounter()
        +CancelSelect()
    }

    class ClearCounter
    class CuttingCounter
    class CuttingCounterVisual
    class StoveCounter
    class StoveCounterVisual
    class ContainerCounter
    class ContainerCounterVisual
    class PlatesCounter
    class TrashCounter
    class DeliveryCounter

    class KitchenObject {
        +GetKitchenObjectSo()
    }
    class PlateKitchenObject {
        +AddKitchenObjectSo(KitchenObjectSo)
        +GetKitchenObjectSoList()
    }
    class PlateCompleteVisual

    class Player {
        +HandleInteraction()
        +HandleMovement()
        +SetSelectCounter(BaseCounter)
    }
    class PlayerAnimator
    class PlayerSound
    class FollowPlayer

    class GameManager {
        +State : enum
        +OnStateChange event
    }
    class OrderManager
    class SoundManager
    class MusicManager
    class GameInput
    class SceneLoader

    KitchenObjectHolder <|-- BaseCounter
    KitchenObjectHolder <|-- Player
    BaseCounter <|-- ClearCounter
    BaseCounter <|-- CuttingCounter
    BaseCounter <|-- StoveCounter
    BaseCounter <|-- ContainerCounter
    BaseCounter <|-- PlatesCounter
    BaseCounter <|-- TrashCounter
    BaseCounter <|-- DeliveryCounter

    CuttingCounter --> CuttingCounterVisual : 驱动表现
    StoveCounter --> StoveCounterVisual : 驱动表现
    ContainerCounter --> ContainerCounterVisual : 驱动表现

    KitchenObject <|-- PlateKitchenObject
    PlateKitchenObject --> PlateCompleteVisual : 驱动表现
    KitchenObjectHolder --> KitchenObject : 持有

    Player --> PlayerAnimator
    Player --> PlayerSound
    Player --> FollowPlayer

    DeliveryCounter --> OrderManager : 提交订单
    Player --> GameInput : 读取输入
    GameManager --> Player : 控制游戏流程
    SceneLoader --> GameManager : 场景切换
```

更详细的状态机、事件流转、Shader 与音效实现说明见 [ARCHITECTURE_NOTES.md](./ARCHITECTURE_NOTES.md)。

---

## 🎯 设计模式与工程实践

- **状态机(State Machine)**:`GameManager` 管理游戏整体状态(等待开始 → 倒计时 → 游戏中 → 结束);`StoveCounter` 管理灶台的烹饪状态(空闲 → 烹饪中 → 已完成 → 烧焦)
- **观察者模式(C# Event)**:进度条、UI、音效均通过事件订阅状态变化,而非互相直接引用,降低耦合
- **策略模式 / 数据驱动**:切菜、烹饪的配方均为 `ScriptableObject`(`CuttingRecipeListSO`、`FryingRecipeListSO`、`RecipeSOListSO`),新增食材或菜品只需新建/编辑资产,无需修改逻辑代码
- **接口隔离**:`KitchenObjectHolder` 让玩家(`Player`)与各类台面(`BaseCounter` 及其子类)通过统一方式持有/交换厨房物品
- **单例模式**:`GameManager`、`SoundManager`、`MusicManager`、`OrderManager` 等全局管理器
- **场景化架构**:通过 `SceneLoader` + `ClearStaticData` 管理多场景加载(菜单场景 / Loading场景 / 游戏场景),并在切换场景时清理静态事件订阅,避免内存泄漏与重复触发

---

## 🎮 操作说明

| 操作            | 键盘            |
| ------------- | ------------- |
| 移动            | W / A / S / D |
| 交互            | E             |
| 备用交互(放下/快速操作) | F             |
| 暂停            | ESC           |

按键支持在 **选项菜单** 中自定义重绑定。

---

## 🚀 如何运行

1. 安装 Unity Hub 及对应版本的 Unity 编辑器(具体版本见 `ProjectSettings/ProjectVersion.txt`)

2. 克隆本仓库
   
   ```bash
   git clone https://github.com/di-mao/KitchenChaos.git
   ```

3. 使用 Unity Hub 打开项目根目录

4. 打开 `Assets/Scenes` 下的主场景,点击 Play 即可运行

---

## 📚 致谢与参考

- 项目框架与美术资源来自 [Code Monkey](https://www.youtube.com/c/CodeMonkeyUnity) 的 *Complete C# Unity Game Developer 3D* 课程
- 在课程基础上独立完成了音效系统、Shader 视觉特效、暂停/选项菜单与按键重绑定等功能的实现与调试

---

## 📝 License

本项目仅用于个人学习与作品展示。
