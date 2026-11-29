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

目前**只有 the stupid / the fool 保留特殊人格**：

| 敌人 | 本地风格 | 人格提示 | 设计意图 |
|---|---|---|---|
| the stupid / the fool | `StrengthDescending`：按当前强度从高到低 | “You are The Stupid (the fool). You tend to play your cards from highest current strength to lowest; you are predictable.” | 可预测、会把强牌过早打光；玩家能通过排序针对。 |
| 其他敌人 | `Adaptive`：本地 AI 6×6 maximin | 无 | 不发送人格 prompt；DeepSeek 也只用于 the stupid。 |

`ChildLast` / `Random` / `StrengthAscending` 仍保留在代码中，但当前没有敌人使用，供后续设计。

## 本地风格实现

`BattleAi.ChooseOrder(view, config, cards, effects, rng, profile)`：

- `profile == null` 或 `Adaptive`：现有 6×6 maximin。
- `StrengthDescending` / `StrengthAscending`：按“当前 HOPE/FAITH/常量 + strengthBonus”算每张牌的强度并排序；平手按手牌索引。
- `ChildLast`：非孩子牌按强度降序，孩子排最后；没有孩子时退化为强度降序。
- `Random`：用 `BattleRng` 洗牌；没有 rng 时用回合数派生一个确定的随机种子。

新增风格：

1. 在 `BattleAiOrderStyle` 枚举尾部加值。
2. 在 `BattleAi.ChooseStyledOrder` 加分支。
3. 在 `BattleEnemyAiProfileDefaults` 给敌人配风格/提示。
4. 跑 `Tools/Battle/Migrate Enemy AI Profiles` 更新资产。
5. 加 `BattleAiTests` 用例。

## DeepSeek

- **只有 the stupid 战使用 DeepSeek**；其他敌人由本地 AI 操作（即使 `useDeepSeekAi=1`）。
- `DeepSeekPromptBuilder.BuildSystemPrompt(cards, config, profile)` 会加入：
  `Your personality/strategy: <personalityPrompt>`
- 双方手牌公开，顺序仍隐藏在 prompt 之外；人格提示只描述倾向，不泄露对手顺序。
- 模型可以自由选择顺序；如果返回非法顺序，回退本地 AI（the stupid 的本地 AI 也使用 StrengthDescending）。

## 测试

- `BattleAiTests`：强度降序/升序、孩子最后、随机合法、默认 profile（只有 stupid 特殊）。
- `BattleContentTests`：内置 enemy definitions 的 profile 一致（其他敌人 Adaptive）。
- `DeepSeekTests`：系统 prompt 包含 the stupid 的人格提示。
- Play 模式：the stupid 的敌人顺序实测按当前强度降序（例如强度 4/4/3 → 顺序 `0,2,1`）。

## 后续可调

- 迷窟（CAVE）已经进入 the lost 牌组（2 人 / 2 像 / 1 迷窟）；the lost 目前由本地 Adaptive AI 操作。
- 如果以后想给某个敌人重新加人格，在 `BattleEnemyAiProfileDefaults` 配置并跑 `Tools/Battle/Migrate Enemy AI Profiles`；DeepSeek 的 provider 选择还需要在 `BattleBootstrap` 里放开对应敌人。
