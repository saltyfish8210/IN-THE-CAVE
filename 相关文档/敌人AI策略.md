# 敌人 AI 策略

## 设计

每个敌人有两个 AI 表达层：

1. **本地 AI 顺序风格**：`BattleAiOrderStyle`，由 `BattleAi.ChooseOrder` 直接执行，决定实际顺序。
2. **DeepSeek 人格提示**：`BattleEnemyAiProfile.PersonalityPrompt`，写入 DeepSeek 系统 prompt，让模型倾向于某个风格（不强制）。

数据来源：

- 内置默认：`BattleEnemyAiProfileDefaults`（按 enemyId 回退）。
- 可编辑：`BattleEnemyDefinitionSO` 的 `aiOrderStyle`、`personalityPrompt`、`aiProfileConfigured`。
- 迁移：`Tools/Battle/Migrate Enemy AI Profiles`。

## 当前配置

the stupid 使用固定排序；其他敌人都是 Adaptive，但风险偏好不同：

| 敌人 | 本地风格 | 风险偏好 | 设计意图 |
|---|---|---|---|
| the stupid | `StrengthDescending` | 固定排序，风险偏好不生效 | 可预测、会把强牌过早打光。 |
| the little（child） | `Adaptive` 6×6 | `SlightlyAggressive` | 略激进：更看平均收益，偶尔接受较差的最坏情况。 |
| the lost | `Adaptive` 6×6 | `Aggressive` | 激进：主要追求平均/上限，最坏情况权重很低。 |
| the sorrowful | `Adaptive` 6×6 | `SlightlyConservative` | 略保守：仍然以最坏情况为主，但允许少量平均收益。 |
| leader | `Adaptive` 6×6 | `Perfect` | maximin + 平均破平 + 确定性选序，当前模型下最稳。 |

`ChildLast` / `Random` / `StrengthAscending` 仍保留在代码中，但当前没有敌人使用，供后续设计。

## 风险偏好

`Adaptive` 对每个自己的顺序计算：

- `worst`：对手 6 种顺序里的最差分数；
- `average`：对手 6 种顺序的平均分数；
- 按 `BattleAiRiskStyle` 加权：

| 风格 | 排序分数 |
|---|---|
| `Perfect` | `worst`，平均破平，等价随机 |
| `Conservative` | `worst`，平均破平，等价随机 |
| `SlightlyConservative` | `0.8*worst + 0.2*average` |
| `SlightlyAggressive` | `0.4*worst + 0.6*average` |
| `Aggressive` | `0.1*worst + 0.9*average` |

`profile == null` 时默认 `Conservative`（玩家自动 AI 保持现状）。风险偏好只影响本地 Adaptive；DeepSeek 仍只用于 the stupid。

## 本地风格实现

`BattleAi.ChooseOrder(view, config, cards, effects, rng, profile)`：

- `profile == null` 或 `Adaptive`：6×6 推演后按 `RiskStyle` 选序。
- `StrengthDescending` / `StrengthAscending`：按“当前 HOPE/FAITH/常量 + strengthBonus”算每张牌的强度并排序；平手按手牌索引。
- `ChildLast`：非孩子牌按强度降序，孩子排最后；没有孩子时退化为强度降序。
- `Random`：用 `BattleRng` 洗牌；没有 rng 时用回合数派生一个确定的随机种子。

新增风格：

1. 在 `BattleAiOrderStyle` 枚举尾部加值。
2. 在 `BattleAi.ChooseStyledOrder` 加分支。
3. 在 `BattleEnemyAiProfileDefaults` 给敌人配风格/提示/风险偏好。
4. 跑 `Tools/Battle/Migrate Enemy AI Profiles` 更新资产。
5. 加 `BattleAiTests` 用例。

## DeepSeek

- **只有 the stupid 战使用 DeepSeek**；其他敌人由本地 AI 操作（即使 `useDeepSeekAi=1`）。
- `DeepSeekPromptBuilder.BuildSystemPrompt(cards, config, profile)` 会加入：
  `Your personality/strategy: <personalityPrompt>`
- 双方手牌公开，顺序仍隐藏在 prompt 之外；人格提示只描述倾向，不泄露对手顺序。
- 模型可以自由选择顺序；如果返回非法顺序，回退本地 AI（the stupid 的本地 AI 也使用 StrengthDescending）。

## 测试

- `BattleAiTests`：强度降序/升序、孩子最后、随机合法、默认 profile。
- `BattleContentTests`：内置 enemy definitions 的 order/risk style 一致。
- `DeepSeekTests`：系统 prompt 包含 the stupid 的人格提示。
- Play 模式：the stupid 的敌人顺序实测按当前强度降序（例如强度 4/4/3 → 顺序 `0,2,1`）。

## 后续可调

- 迷窟（CAVE）已经进入 the lost 牌组（2 人 / 2 像 / 1 迷窟）；the lost 目前由本地 Adaptive AI 操作。
- 如果以后想给某个敌人重新加人格，在 `BattleEnemyAiProfileDefaults` 配置并跑 `Tools/Battle/Migrate Enemy AI Profiles`；DeepSeek 的 provider 选择还需要在 `BattleBootstrap` 里放开对应敌人。
