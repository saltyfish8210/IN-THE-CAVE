# DeepSeek 接入说明

## 当前状态

战斗的 DeepSeek 路径已经实现，默认**关闭**：

- 决策入口：`BattleBootstrap`（cardbattle 场景）上的 `useDeepSeekAi` 勾选。
- 请求/解析/prompt：`Assets/Scripts/Battle/DeepSeek/`。
- 传输层：`Assets/Scripts/Battle/Presentation/DeepSeekBattleAiProvider.cs`。
- 失败、超时、畸形响应、没有 Key 时，都会自动回退到本地 `BattleAi`，游戏不会卡死。
- 战斗日志第一行会标明当前 AI 来源：`Enemy AI: DeepSeek (connected).` 或回退时的 `Enemy AI: Local.`。
- `shareHiddenInformation` 已设为 **0（关闭）**：DeepSeek 只看到公开信息，不会看到玩家手牌和双方牌堆顺序。开启后它会看到这些隐藏信息（等于作弊 AI），正式分发建议保持关闭。

## 开启步骤

1. 打开 `Assets/Scenes/cardbattle.unity`。
2. 选中 `BattleBootstrap`。
3. 勾选 `Use DeepSeek Ai`。
4. 按需设置：
   - `Share Hidden Information`：建议正式版关闭。
   - `Deep Seek Model`：默认 `deepseek-chat`。
   - `Deep Seek Endpoint`：默认 `https://api.deepseek.com/chat/completions`；如果使用代理，改成代理的 HTTPS 地址。
   - `Deep Seek Timeout Seconds`：默认 15，代码会 clamp 到最多 25。
5. 提供 API Key，二选一：
   - 环境变量 `DEEPSEEK_API_KEY`；或
   - 在 Unity 的 `Application.persistentDataPath` 下放 `deepseek_key.txt`：
     - Windows：`C:\Users\<用户名>\AppData\LocalLow\DefaultCompany\IN-THE-CAVE\deepseek_key.txt`
     - Android/iOS 等平台路径由 Unity 的 `Application.persistentDataPath` 决定。
6. 没有 Key 时，控制台会打印警告并回退本地 AI；有 Key 时会打印 `[DeepSeek] Enabled...`。

## 分发/发给其他人时的关键结论

**不要把 Key 打进游戏包里，也不要提交到仓库。** 客户端里的任何字符串都能被提取；别人可以拿你的 Key 消耗你的额度。

发给其他人后有三种情况：

1. **不提供 Key（推荐默认）**
   - 游戏能正常玩，但敌人使用本地 AI，不会调用 DeepSeek。
   - `useDeepSeekAi` 即使勾选，没有 Key 也会自动回退。

2. **每个玩家自己提供 Key**
   - 玩家在 `persistentDataPath` 放 `deepseek_key.txt`，或设置 `DEEPSEEK_API_KEY`。
   - DeepSeek 能正常工作，但需要玩家自己有账号/额度；对普通玩家门槛较高。
   - 适合开发者/测试版本。

3. **你自己提供一个后端代理（推荐正式分发）**
   - 客户端把 `deepSeekEndpoint` 指向你的 HTTPS 代理，例如 `https://your-server.example.com/chat/completions`。
   - 代理在服务端持有 DeepSeek Key、做鉴权/限流/计费，再把请求转发给 DeepSeek。
   - 客户端不需要放 Key；所有人开箱即用，但你需要承担 API 成本和滥用风险。
   - 这是唯一既能“发给其他人就能用”，又不会泄露 Key 的方案。

其他注意事项：
- **WebGL**：浏览器有 CORS 限制，直接调 DeepSeek 通常不可行，建议用代理。
- **网络/地区**：玩家需要能访问 `api.deepseek.com` 或你的代理；某些地区可能被限制。
- **成本**：每回合一次请求；玩家长时间对战会持续消耗 Key 的额度。代理端一定要做限流。
- **超时/失败**：请求失败、超时、返回格式错误都会回退本地 AI；游戏仍可继续。
- **隐藏信息**：当前 `shareHiddenInformation=false`，模型只看公开信息；如果打开，会把玩家手牌/牌堆发给模型（作弊 AI）。

## 安全约定

- Key 不会出现在 `DeepSeekSettings.ToString()` 或日志里。
- `.gitignore` 已加入 `deepseek_key.txt` 和 `.env`，避免误提交。
- 不要把 Key 写进场景、ScriptableObject、代码常量或构建资源。

## 真实验证

已在 Play 模式用真实 Key 验证：

- `[DeepSeek] Enabled. ... includeHidden=False`
- `[DeepSeek] card index=1 response={"card_index": 1}`
- 没有隐藏信息警告，控制台 0 error。

## 本地联调（可选）

可以将 `DeepSeekEndpoint` 指向本地 mock（代码允许 `http://127.0.0.1`）：

- 返回合法：`{"choices":[{"message":{"content":"{\"card_index\":0}"}}]}`
- 返回畸形：`{"choices":[{"message":{"content":"not-json"}}]}`

预期：
- 合法响应会打印 `[DeepSeek] card index=...`；
- 畸形响应会打印 `[DeepSeek] invalid decision ... -> local AI fallback`，并继续本地 AI。

## 相关测试

- `Assets/Tests/EditMode/DeepSeekTests.cs` 覆盖设置校验、endpoint 白名单、超时 clamp、解析器、prompt 中的最终卡牌/规则。
- 跑测试：assembly `InTheCave.Battle.Tests.EditMode`。
