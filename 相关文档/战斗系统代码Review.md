# 战斗系统代码 Review 导览

这份文档的目的不是罗列文件，而是回答一个问题：

> **一条设计规则，是怎样一步步变成可运行、可测试、可调参的代码的？**

建议按“设计 → 数据 → 规则 → 引擎 → AI → 表现 → 测试”的顺序走读。

---

## 1. 审查标准

这次 review 用以下标准看代码：

1. **单一事实来源**：规则、数值、文案、牌组不能有第二份手写副本。
2. **依赖方向**：Core 不依赖 Unity；Content 依赖 Core；表现层依赖 Core/Content；Core 不反向依赖表现层。
3. **状态所有权**：谁能改 HOPE/FAITH/顺序/阶段，必须清晰；效果不能直接改 `BattleSideState`。
4. **确定性**：同一 seed、同一操作序列必须复现；随机数只能从 `BattleRng` 来。
5. **可测试性**：核心规则能在 EditMode/离线工具里跑；AI 和引擎共用同一套结算。
6. **可调参**：常用数值走 `CardDefinition`/SO，不写死在效果代码里。
7. **失败可降级**：内容缺失、DeepSeek 失败、非法顺序都能回退，不阻断战斗。
8. **可读性**：命名表达意图；时序（强度前/后）必须显式。

---

## 2. 分层与依赖方向

```
Assets/Battle/Data (SO)
        │  转换
        ▼
InTheCave.Battle.Content ──依赖──▶ InTheCave.Battle.Core
                                        ▲
InTheCave.Battle.DeepSeek ─────────────┘（只依赖 Core）
Presentation / Story / map（Assembly-CSharp）──▶ Core/Content/DeepSeek
Tools/BalanceHarness（独立 .NET）──引用──▶ Core 源码
```

- **Core**：`noEngineReferences=true`，不引用 UnityEngine。
- **Content**：ScriptableObject 内容层，启动时转成 Core 数据。
- **DeepSeek**：纯 C# prompt/parser/settings，不依赖 Unity。
- **Presentation**：Unity UI/流程；`BattleBootstrap` 是组合根。
- **Story/map**：剧情状态、NPC、对话、场景切换。

> 已知边界：Presentation/Story 仍在 Assembly-CSharp/全局命名空间，独立 asmdef 需要先迁移 Story 依赖，暂缓。

---

## 3. 设计 → 代码映射

| 设计文档 | 代码 |
|---|---|
| 卡牌表、强度、效果、佛像类标记 | `CardDefinitionDefaults` + `Card_*.asset` + `CardCatalogSO` |
| 效果类型 | `CardEffectKind` |
| 效果行为 | `CardEffects.cs` + `CardEffectRegistry` |
| 逐对结算顺序 | `PairResolutionRules` + `CardPairContext` |
| 失败 -2 / 平局 -1 / FAITH 耗尽 | `BattleResourceRules` + `BattleConfig` |
| HOPE 归零判负、双方同时归零平局 | `BattleOutcomeRules` |
| 每局发牌/锁序/逐对/回合 | `BattleEngine` + `BattleDealer` + `BattleSideState` |
| AI 选序 | `BattleAi` + `BattleAiView` + `BattleSimulation` |
| 敌人人格/风险 | `BattleEnemyAiProfile` + `BattleEnemyAiProfileDefaults` |
| DeepSeek | `DeepSeekPromptBuilder` / Parser / Provider |
| UI/日志/卡面 | `BattleView` / `BattleFlowController` / `CardFaceView` / `PairResolutionFormatter` |
| 剧情放行 | `BattleStoryResultPolicy` + `NPCInteract` + `BattleReturnDialogRouter` |

---

## 4. 走读顺序

### Step 1：一张牌从设计到数据

文件：

- `相关文档/玩法设计.md`
- `Assets/Scripts/Battle/Core/CardDefinition.cs`
- `Assets/Scripts/Battle/Core/CardDefinitionDefaults.cs`
- `Assets/Scripts/Battle/Content/CardDefinitionSO.cs`
- `Assets/Battle/Data/Cards/Card_Corpse.asset`

看什么：

- `StrengthSource` / `ConstantStrength` / `StrengthBonus` 如何表达“当前 HOPE / 当前 FAITH / 固定值”。
- `EffectMagnitude` / `EffectMagnitude2` 如何把效果数值数据化。
- `CardDefinitionSO.ToDefinition()` 如何把 Inspector 数据转成 Core 数据。
- `CardCatalogSOTests.ShippedCardAssets_MatchCoreDefaults` 如何防止 SO 落后于代码。

### Step 2：效果如何挂到结算管线

文件：

- `Assets/Scripts/Battle/Core/ICardPairEffect.cs`
- `Assets/Scripts/Battle/Core/Effects/CardEffects.cs`
- `Assets/Scripts/Battle/Core/CardPairContext.cs`
- `Assets/Scripts/Battle/Core/PairResolutionRules.cs`

看什么：

- 所有效果只在 `OnBeforeStrength` 发动/登记。
- 依赖胜负的后果通过 `CardPairContext` 登记：
  - `ForceWinner`
  - `RequestResultSwap`
  - `ReduceFaithLoss`
  - `ReplaceDefeatFaithLossWithHope`
- `PairResolutionRules` 在强度/胜负/交换之后统一应用这些 intent。

这是整个系统最重要的时序约定。

### Step 3：引擎状态机

文件：

- `Assets/Scripts/Battle/Core/BattleEngine.cs`
- `Assets/Scripts/Battle/Core/BattleSideState.cs`
- `Assets/Scripts/Battle/Core/BattlePhase.cs`
- `Assets/Scripts/Battle/Core/BattleEvent.cs`

看什么：

- 阶段：`OrderChoose → OrdersRevealed → PairResolved → RoundEnd → BattleEnded`。
- `ResolveNextPair` 如何取 `HandList[OrderIndices[pairIndex]]`，保证左→右顺序。
- 资源变更如何通过 `BattleResourceRules` 归一化。
- 事件日志如何只追加、不反向驱动状态。

### Step 4：AI 与模拟

文件：

- `Assets/Scripts/Battle/Core/BattleAi.cs`
- `Assets/Scripts/Battle/Core/BattleSimulation.cs`
- `Assets/Scripts/Battle/Core/BattleAiView.cs`
- `Assets/Scripts/Battle/Core/BattleEnemyAiProfile.cs`
- `Assets/Scripts/Battle/Core/BattleEnemyAiProfileDefaults.cs`

看什么：

- 6×6 枚举：自己 6 种顺序 × 对手 6 种顺序。
- `SimulationResult` 与生产 `PairResolutionRules` 共用。
- `RiskStyle` 如何把 “worst / average” 加权：
  - Perfect / Conservative：worst 优先，average 破平。
  - SlightlyConservative：0.8/0.2。
  - SlightlyAggressive：0.4/0.6。
  - Aggressive：0.1/0.9。
- `BattleEnemyAiProfileDefaults` 的敌人映射。
- `BattleAiTests.RiskStyles_CanChooseDifferentOrders` 用固定局面证明风格真的会改变选序。

### Step 5：表现层如何不重新实现规则

文件：

- `Assets/Scripts/Battle/BattleBootstrap.cs`
- `Assets/Scripts/Battle/Presentation/BattleFlowController.cs`
- `Assets/Scripts/Battle/Presentation/BattleView.cs`
- `Assets/Scripts/Battle/Presentation/CardFaceView.cs`
- `Assets/Scripts/Battle/Core/PairResolutionFormatter.cs`

看什么：

- `BattleBootstrap` 只做组合：解析请求、创建 Engine/View/Flow/Provider。
- `BattleFlowController` 推进阶段、锁序、超时、逐对协程、左键等待。
- `BattleView` 只渲染，不计算胜负；成对结果文本统一走 `PairResolutionFormatter`。
- `CardFaceView` 的 STR 数字走 `CardStrengthPreview`，不复制强度公式。
- 点击等待：`WaitForLeftClick` 先跳一帧，避免同一帧连消两对。

### Step 6：内容与资产一致性

文件：

- `Assets/Scripts/Battle/Content/BattleEnemyDefinitionSO.cs`
- `Assets/Scripts/Battle/Content/BattleEnemyCatalogSO.cs`
- `Assets/Tests/EditMode/BattleEnemyDefinitionSOTests.cs`
- `Assets/Tests/EditMode/CardCatalogSOTests.cs`

看什么：

- `aiProfileConfigured=false` 时回退 `BattleEnemyAiProfileDefaults`。
- 测试同时校验：
  - 敌人牌组 vs Core 内置内容；
  - order/risk style；
  - 卡牌 SO vs Core 默认值 / 效果参数。

### Step 7：测试地图

- `PairResolutionTests`：单对规则/时序/资源/日志。
- `BattleEngineTests`：回合、锁序、3 对左→右、坚定跨回合。
- `BattleIntegrationTests`：真实 SO + 5 敌人完整战斗、资源不变量、确定性。
- `BattleAiTests`：风格、合法性、风险偏好。
- `DeepSeekTests`：prompt/parser/回退。
- `CardDefinitionTests` / `CardStrengthPreview`：强度与公式预览。
- `BattleStoryResultPolicyTests`：剧情放行。

---

## 5. 一条完整的例子：尸体 vs 佛像

设计：

- 尸体强度 1，自损 1 FAITH；
- 对佛像类强制赢；
- 佛像类对手失败时 HOPE-1 代替 FAITH-2。

代码路径：

1. `Card_Corpse.asset` / `CardDefinitionDefaults`：
   - Constant 1，Effect `CorpseBeatsBuddhaClass`，Magnitude 1/1。
2. `CorpseBeatsBuddhaEffect.OnBeforeStrength`：
   - `AddFaithDelta(owner, -1)`；
   - 对手是佛像类 → `ForceWinner(owner)` + `ReplaceDefeatFaithLossWithHope(opponent, 1)`。
3. `PairResolutionRules`：
   - 强度前应用 delta；算强度；
   - 比较时用 forced winner；
   - 交换后确定最终输家；
   - 输家若登记了替换 → 基础 FAITH 损失设 0，扣 HOPE-1。
4. `PairResolution` 返回最终强度/胜负/FAITH/HOPE 变化。
5. `PairResolutionFormatter` 生成日志/中心提示：
   `ROUND 7 · PAIR 1 — You CORPSE vs ... STATUE — STR 1 : 5 [effect override] — You win. ... loses 1 HOPE.`
6. `PairResolutionTests` / `BattleEngineTests` 覆盖。

这条链路展示了本项目的核心方法：**设计规则 → 数据字段 → 效果登记 → 统一结算 → 统一文本 → 测试**。

---

## 6. 本次 review 顺手做的改进

1. **战斗文本单一来源**
   - `BattleView` 不再自己拼 `FormatPairMessage`，改为调用 `PairResolutionFormatter`。
   - 修掉了中心提示在“尸体对佛像 HOPE-1”时显示 `loses 0 FAITH` 的问题。
2. **强度预览复用**
   - `CardStrengthPreview` 复用 `CardStrengthEvaluator`，只额外处理巨佛/坚定，减少重复。
3. **AI 风险风格测试**
   - `BattleAiTests.RiskStyles_CanChooseDifferentOrders`：固定局面下 Conservative 与 Aggressive 选序不同，Perfect 与 Conservative 一致。
4. **敌人牌组同步测试**
   - `BattleEnemyDefinitionSOTests.ShippedEnemyDeck_MatchesBuiltInContent`：SO 牌组与 Core 内置内容逐张一致。
5. **View 使用真实 Config**
   - `BattleViewContext.Config` 传入 `BattleConfig`，中心提示不再假设默认 5/5 上限。
6. **测试命名**
   - 从“只有 stupid 特殊”改为“order/risk/prompt 符合预期”，避免名字和实际配置脱节。

---

## 7. 已知 trade-off / 下一轮可做

1. **`BattleFlowController` 仍偏大**
   - 目前承担流程、协程、provider、输入、日志、结算面板。
   - 下一步可按职责拆成 `DecisionCoordinator` / `RoundFlow` / `Presenter`，或先 partial 文件降低走读成本。
2. **Presentation/Story 仍在全局 Assembly-CSharp**
   - 独立 asmdef 需要先迁移 Story/GameState 依赖，改动面大。
3. **引擎/AI 各自推进状态**
   - 规则已经共用 `PairResolutionRules`，但“把结果写回资源”仍有两处 plumbing；可提取 `BattleDuelState`，但收益/风险要评估。
4. **效果描述文本仍可能和 Magnitude 漂移**
   - `EffectDescription` 是内容文本，validator 只能校验数值参数；后续可考虑从 Magnitude 生成描述或加文本一致性测试。
5. **Perfect 仍是“当前回合的 maximin”**
   - 不是多回合全局最优；要更强需要未来抽牌/下一回合的搜索或采样。
6. **没有自动化 PlayMode 测试**
   - 目前靠 EditMode 全量 + 手动 Play smoke；可加 slow/explicit 的 PlayMode 自动战斗。

---

## 8. Review 时可以直接问的问题

1. 这个效果是在强度前还是强度后？为什么？
2. 这个数值为什么在代码里，而不是 `CardDefinition.EffectMagnitude`？
3. 这个状态由谁拥有？有没有绕过 `BattleSideState` 直接改？
4. 这段 UI 文本是否和日志共用同一个 formatter？
5. 这个 AI 决策用了生产规则还是自己实现了一套？
6. 同 seed 能否复现？随机数是否都来自 `BattleRng`？
7. SO 和 Core 默认值是否有一致性测试？
8. 这个内容缺失/请求失败时，战斗还能不能继续？

---

## 9. 运行验证

```powershell
# EditMode（172 个测试）
# Unity Test Runner 或 MCP run_tests

# 平衡/行为抽样
cd Tools/BalanceHarness
dotnet run -- --seeds 10000 --filter current-config
```

当前基线（DeepSeek 关闭、5 个敌人风险风格）：

| 敌人 | 玩家胜 |
|---|---|
| the stupid | 82.7% |
| the little | 66.0% |
| the lost | 69.3% |
| the sorrowful | 43.0% |
| leader | 46.1% |
