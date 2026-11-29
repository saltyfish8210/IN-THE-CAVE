# Battle Balance Harness

Offline simulator for `InTheCave.Battle.Core`. It references the production Core
sources directly, so it uses exactly the same pair resolution, AI, deck dealing and
resource rules as the game.

## Run

```powershell
cd Tools/BalanceHarness
dotnet run -- --seeds 10000 --filter current-config
```

Options:

- `--seeds N`: battles per enemy (default 2000).
- `--filter PREFIX`: only run variants whose name contains the prefix.
- `--enemy TEXT`: only run enemies whose id contains the text.

Useful filters:

- `current-config`: shipped configuration (only the stupid uses an AI profile).
- `resolute-`: Resolute growth/reduction decomposition vs leader.
- `leader-replace-`: compare the fifth player card vs leader.
- `sv-`: sorrowful deck decomposition (Peaces/Headless replaced by Statues).
- `draw4-choose3`: experimental draw-4/choose-3 rule (not shipped).

## Current baseline (2026-11-29)

Player = Adaptive; only the stupid uses `StrengthDescending`; all other enemies
fall back to Adaptive.

| Enemy | Player win |
|---|---|
| the stupid | 82.7% |
| the little | 63.1% |
| the lost | 59.6% |
| the sorrowful | 42.4% |
| leader | 46.1% |

This is a development tool and is not part of the Unity build. Keep it outside
`Assets/`.
