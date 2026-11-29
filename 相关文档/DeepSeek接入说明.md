# DeepSeek 接入说明（新顺序规则）

## 当前状态

- `cardbattle` 场景当前 `useDeepSeekAi=0`（统一关闭 DeepSeek）；设为 1 且配置 Key 时才启用，没有 Key 自动回退本地 AI。
- 战斗改为每局一次请求，返回 **出牌顺序**，而不是单个 `card_index`。
- 双方手牌公开，顺序永远隐藏；不再有隐藏手牌/隐藏牌堆开关。

## 代码路径

- `BattleBootstrap` 字段：`useDeepSeekAi`、`deepSeekModel`、`deepSeekEndpoint`、`deepSeekTimeoutSeconds`。
- `DeepSeekSettings`：endpoint 必须 https（http 只允许 localhost）；timeout 默认 15、最大 25；`ToString` 不含 Key。
- `DeepSeekPromptBuilder`：系统 prompt 从 `CardCatalog`/`BattleConfig` 生成新规则；用户 prompt 给双方公开手牌、资源、牌组。
- `DeepSeekDecisionParser.TryParseOrder`：解析 `{"order":[a,b,c]}`，严格校验长度、范围、无重复。
- `DeepSeekBattleAiProvider`：UnityWebRequest transport；缺 Key、请求失败、超时、解析失败都回退本地 `BattleAi.ChooseOrder`；`Notice` 每场一次。
- `LocalBattleAiProvider`：同步 `BattleAi.ChooseOrder`。

## Key 来源

- 环境变量 `DEEPSEEK_API_KEY`；或
- `Application.persistentDataPath/deepseek_key.txt`（Windows：`C:\Users\<user>\AppData\LocalLow\DefaultCompany\IN-THE-CAVE\deepseek_key.txt`）。
- `.gitignore` 已包含 `deepseek_key.txt` / `.env`；Key 不进入日志。

## 请求格式

系统 prompt 说明：

- HOPE/FAITH 初始/上限 5；HOPE 归 0 即败，双方同时归 0 平局。
- 每局双方洗 5 张抽 3 张，手牌公开；各自秘密锁定 3 张顺序；双方锁定后公开顺序，逐对结算。
- 强度：人=当前 HOPE，孩子=当前 HOPE + 1，像=当前 FAITH，尸体=1，蠢货=3，佛首=当前 FAITH，迷窟=当前 HOPE，安宁=1，巨佛=当前 FAITH，坚定=2（本场此前每打出一次 +1）；**所有效果在计算强度前发动**：尸体自损 1 FAITH、对佛像类（像/佛首/巨佛/迷窟）无条件获胜，佛像类对手失败时 HOPE-1 代替 FAITH-2；孩子面对尸体无条件失败；佛首使对手 FAITH-1（会影响对手本对强度）；迷窟交换本对胜负（平局不变）；安宁使**本对双方**的基础 FAITH 损失各 -1；巨佛在算强度前 FAITH+2；坚定失败/平局时自己 FAITH 损失 -1。
- **只有 the stupid 有 `personalityPrompt`**（倾向从最高当前强度到最低出牌）；其他敌人不发送人格提示，由本地 Adaptive AI 操作。
- 失败者 -2 FAITH，平局双方 -1；FAITH 增加封顶 5、无溢出；无局末 FAITH-1。
- JSON only：`{"order": [a, b, c]}`，数组是手牌索引的排列（每个索引恰好一次）。

## 回退与超时

- 每局一次请求；请求失败/超时/非法响应 → 本地 AI 选择顺序，战斗继续。
- `BattleFlowController` 另有 30 秒决策 gate；DeepSeek 没返回时使用本地 AI。
- 战斗日志第一行显示 `Enemy AI: DeepSeek (connected).` 或 `Enemy AI: Local.`。

## 分发建议

- 不带 Key：游戏正常，敌人用本地 AI。
- 每个玩家自带 Key：门槛高，适合开发者/测试。
- 正式分发推荐后端 HTTPS 代理：客户端 `deepSeekEndpoint` 指向代理，服务端持 Key、鉴权/限流；不要把 Key 打进客户端。
- WebGL 通常需要代理处理 CORS；部分地区/网络可能访问不了 DeepSeek；每局一次请求会消耗额度。
