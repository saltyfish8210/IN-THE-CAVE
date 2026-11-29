using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using InTheCave.Battle.Core;

namespace BalanceHarness
{
    internal static class Program
    {
        private const int DefaultSeeds = 2000;
        private const int MaxRounds = 100;

        private static void Main(string[] args)
        {
            int seeds = DefaultSeeds;
            string filter = null;
            string enemyFilter = null;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--seeds" && i + 1 < args.Length)
                {
                    seeds = int.Parse(args[++i]);
                }
                else if (args[i] == "--filter" && i + 1 < args.Length)
                {
                    filter = args[++i];
                }
                else if (args[i] == "--enemy" && i + 1 < args.Length)
                {
                    enemyFilter = args[++i];
                }
            }

            foreach (Variant variant in BuildVariants())
            {
                if (!string.IsNullOrEmpty(filter) &&
                    variant.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }
                RunVariant(variant, seeds, enemyFilter);
            }
        }

        private static void RunVariant(Variant variant, int seeds, string enemyFilter)
        {
            Console.WriteLine();
            Console.WriteLine("=== " + variant.Name + " (n=" + seeds + "/enemy) ===");
            Console.WriteLine("enemy            win%   draw%  lose%  avgR  pHope");

            foreach (EnemySpec enemy in Enemies)
            {
                if (!string.IsNullOrEmpty(enemyFilter) &&
                    enemy.Id.IndexOf(enemyFilter, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                int wins = 0, draws = 0, losses = 0, rounds = 0, hopeTotal = 0, timeouts = 0;
                long resolutePlays = 0, resoluteDraws = 0, resoluteLastStrength = 0, resoluteMaxStrength = 0;
                int resoluteMaxObserved = 0;
                Dictionary<int, int> resolutePlayDistribution = new Dictionary<int, int>();
                List<int> resoluteLastStrengths = new List<int>();
                List<int> battleRounds = new List<int>();
                Stopwatch sw = Stopwatch.StartNew();

                for (int seed = 1; seed <= seeds; seed++)
                {
                    BattleResult result = Play(variant, enemy, seed);
                    if (result.Outcome == BattleOutcome.PlayerWin) wins++;
                    else if (result.Outcome == BattleOutcome.Draw) draws++;
                    else if (result.Outcome == BattleOutcome.EnemyWin) losses++;
                    else timeouts++;

                    rounds += result.Rounds;
                    hopeTotal += result.PlayerHope;
                    resolutePlays += result.ResolutePlays;
                    resoluteDraws += result.ResoluteDraws;
                    resoluteLastStrength += result.LastResoluteStrength;
                    resoluteMaxStrength += result.MaxResoluteStrength;
                    if (result.MaxResoluteStrength > resoluteMaxObserved)
                    {
                        resoluteMaxObserved = result.MaxResoluteStrength;
                    }

                    int plays = result.ResolutePlays;
                    int count;
                    resolutePlayDistribution.TryGetValue(plays, out count);
                    resolutePlayDistribution[plays] = count + 1;
                    resoluteLastStrengths.Add(result.LastResoluteStrength);
                    battleRounds.Add(result.Rounds);
                }

                sw.Stop();
                double n = seeds;
                Console.WriteLine(string.Format(
                    "{0,-16} {1,5:0.0}  {2,5:0.0}  {3,5:0.0}  {4,5:0.0}  {5,5:0.00}  ({6} ms{7})",
                    enemy.Id,
                    wins * 100.0 / n,
                    draws * 100.0 / n,
                    losses * 100.0 / n,
                    rounds / n,
                    hopeTotal / n,
                    sw.ElapsedMilliseconds,
                    timeouts > 0 ? ", TIMEOUT " + timeouts : string.Empty));

                if (variant.CollectResoluteStats && enemy.IsLeader)
                {
                    Console.WriteLine(string.Format(
                        "  RESOLUTE: avg draws/battle={0:0.00}, avg plays={1:0.00}, avg last STR={2:0.00}, avg max STR={3:0.00}, max observed={4}",
                        resoluteDraws / n,
                        resolutePlays / n,
                        resoluteLastStrength / n,
                        resoluteMaxStrength / n,
                        resoluteMaxObserved));
                    List<int> keys = new List<int>(resolutePlayDistribution.Keys);
                    keys.Sort();
                    List<string> parts = new List<string>();
                    foreach (int key in keys)
                    {
                        parts.Add(key + "x:" + (resolutePlayDistribution[key] * 100.0 / n).ToString("0.0") + "%");
                    }
                    Console.WriteLine("  plays distribution: " + string.Join(", ", parts.ToArray()));

                    resoluteLastStrengths.Sort();
                    battleRounds.Sort();
                    int playedBattles = 0;
                    long lastStrengthWhenPlayed = 0;
                    foreach (int strength in resoluteLastStrengths)
                    {
                        if (strength <= 0) continue;
                        playedBattles++;
                        lastStrengthWhenPlayed += strength;
                    }
                    Console.WriteLine(string.Format(
                        "  last STR when played: avg={0:0.00}, p50={1}, p90={2}, p99={3}, max={4}; battle rounds p50={5}, p90={6}, max={7}",
                        playedBattles == 0 ? 0 : lastStrengthWhenPlayed / (double)playedBattles,
                        Percentile(resoluteLastStrengths, 0.50),
                        Percentile(resoluteLastStrengths, 0.90),
                        Percentile(resoluteLastStrengths, 0.99),
                        resoluteLastStrengths[resoluteLastStrengths.Count - 1],
                        Percentile(battleRounds, 0.50),
                        Percentile(battleRounds, 0.90),
                        battleRounds[battleRounds.Count - 1]));
                }
            }
        }

        private static int Percentile(List<int> sorted, double p)
        {
            if (sorted == null || sorted.Count == 0) return 0;
            int index = (int)Math.Floor(p * (sorted.Count - 1));
            if (index < 0) index = 0;
            if (index >= sorted.Count) index = sorted.Count - 1;
            return sorted[index];
        }

        private static BattleResult Play(Variant variant, EnemySpec enemy, int seed)
        {
            BattleConfig config = BattleConfig.Default;
            CardCatalog cards = variant.Cards;
            CardEffectRegistry effects = variant.Effects;

            CardKind[] playerDeck = variant.PlayerDeckOverride != null
                ? variant.PlayerDeckOverride
                : (variant.LeaderPlayerDeckOverride != null
                    ? variant.LeaderPlayerDeckOverride
                    : (enemy.IsLeader ? LeaderPlayerDeck : DefaultPlayerDeck));
            CardKind[] enemyDeck;
            if (!variant.DeckOverrides.TryGetValue(enemy.Id, out enemyDeck))
            {
                enemyDeck = enemy.Deck;
            }

            BattleAiOrderStyle enemyStyle;
            if (!variant.StyleOverrides.TryGetValue(enemy.Id, out enemyStyle))
            {
                enemyStyle = enemy.Style;
            }

            BattleRng playerDeckRng = BattleRng.Derive(seed, 1);
            BattleRng enemyDeckRng = BattleRng.Derive(seed, 2);
            // Production player auto-order uses Derive(seed, 3); the local enemy
            // provider uses a raw (uint)seed stream.
            BattleRng playerAiRng = BattleRng.Derive(seed, 3);
            BattleRng enemyAiRng = new BattleRng(unchecked((ulong)(uint)seed));

            int playerHope = config.StartingHope;
            int playerFaith = config.StartingFaith;
            int enemyHope = config.StartingHope;
            int enemyFaith = config.StartingFaith;
            int playerResolute = 0;
            int enemyResolute = 0;
            int resoluteDraws = 0;
            int resolutePlays = 0;
            int lastResoluteStrength = 0;
            int maxResoluteStrength = 0;

            for (int round = 1; round <= MaxRounds; round++)
            {
                List<CardKind> playerHand = Deal(playerDeck, playerDeckRng, variant.DrawSize);
                List<CardKind> enemyHand = Deal(enemyDeck, enemyDeckRng, variant.DrawSize);
                if (playerHand.Contains(CardKind.Resolute)) resoluteDraws++;

                IReadOnlyList<CardKind> playerPlayed;
                IReadOnlyList<CardKind> enemyPlayed;
                IReadOnlyList<int> playerOrder;
                IReadOnlyList<int> enemyOrder;

                if (variant.PlaySize == playerHand.Count)
                {
                    BattleAiView playerView = new BattleAiView(
                        BattleSide.Player, round,
                        playerHand, enemyHand,
                        playerHope, playerFaith, enemyHope, enemyFaith,
                        playerDeck, enemyDeck,
                        playerResolute, enemyResolute);

                    BattleAiView enemyView = new BattleAiView(
                        BattleSide.Enemy, round,
                        enemyHand, playerHand,
                        enemyHope, enemyFaith, playerHope, playerFaith,
                        enemyDeck, playerDeck,
                        enemyResolute, playerResolute);

                    playerOrder = BattleAi.ChooseOrder(
                        playerView, config, cards, effects, playerAiRng,
                        new BattleEnemyAiProfile(variant.PlayerStyle, string.Empty));

                    enemyOrder = BattleAi.ChooseOrder(
                        enemyView, config, cards, effects, enemyAiRng,
                        BuildEnemyProfile(enemy.Id, enemyStyle));

                    playerPlayed = playerHand;
                    enemyPlayed = enemyHand;
                }
                else
                {
                    int[] playerPick = ChooseAdaptivePlay(
                        playerHand, enemyHand,
                        playerHope, playerFaith, enemyHope, enemyFaith,
                        playerResolute, enemyResolute,
                        config, cards, effects, playerAiRng);

                    int[] enemyPick = enemyStyle == BattleAiOrderStyle.StrengthDescending
                        ? ChooseStrengthDescendingPlay(enemyHand, enemyHope, enemyFaith, cards)
                        : ChooseAdaptivePlay(
                            enemyHand, playerHand,
                            enemyHope, enemyFaith, playerHope, playerFaith,
                            enemyResolute, playerResolute,
                            config, cards, effects, enemyAiRng);

                    playerPlayed = SelectPlay(playerHand, playerPick);
                    enemyPlayed = SelectPlay(enemyHand, enemyPick);
                    playerOrder = new[] { 0, 1, 2 };
                    enemyOrder = new[] { 0, 1, 2 };
                }

                SimulationResult roundResult = BattleSimulation.SimulateRound(
                    playerPlayed, enemyPlayed, playerOrder, enemyOrder,
                    playerHope, playerFaith, enemyHope, enemyFaith,
                    playerResolute, enemyResolute,
                    config, cards, effects);

                foreach (PairResolution pair in roundResult.Pairs)
                {
                    if (pair.PlayerCard != CardKind.Resolute) continue;
                    resolutePlays++;
                    lastResoluteStrength = pair.PlayerStrength;
                    if (pair.PlayerStrength > maxResoluteStrength)
                    {
                        maxResoluteStrength = pair.PlayerStrength;
                    }
                }

                playerHope = roundResult.PlayerHope;
                playerFaith = roundResult.PlayerFaith;
                enemyHope = roundResult.EnemyHope;
                enemyFaith = roundResult.EnemyFaith;
                playerResolute = roundResult.PlayerResolutePlays;
                enemyResolute = roundResult.EnemyResolutePlays;

                if (roundResult.Outcome != BattleOutcome.None)
                {
                    return new BattleResult(
                        roundResult.Outcome, round, playerHope,
                        resoluteDraws, resolutePlays, lastResoluteStrength, maxResoluteStrength);
                }
            }

            return new BattleResult(
                BattleOutcome.None, MaxRounds, playerHope,
                resoluteDraws, resolutePlays, lastResoluteStrength, maxResoluteStrength);
        }

        private static BattleEnemyAiProfile BuildEnemyProfile(
            string enemyId,
            BattleAiOrderStyle orderStyle)
        {
            BattleEnemyAiProfile defaults = BattleEnemyAiProfileDefaults.For(enemyId);
            return new BattleEnemyAiProfile(
                orderStyle,
                defaults.PersonalityPrompt,
                defaults.RiskStyle);
        }

        private static List<CardKind> Deal(CardKind[] deck, BattleRng rng, int handSize)
        {
            List<CardKind> pile = new List<CardKind>(deck);
            rng.Shuffle(pile);
            return pile.Take(handSize).ToList();
        }

        /// <summary>Enumerate every ordered selection of playCount distinct indices from handCount.</summary>
        private static List<int[]> EnumeratePlays(int handCount, int playCount)
        {
            List<int[]> result = new List<int[]>();
            BuildPlays(new int[playCount], 0, handCount, result);
            return result;
        }

        private static void BuildPlays(int[] current, int depth, int handCount, List<int[]> result)
        {
            if (depth == current.Length)
            {
                result.Add((int[])current.Clone());
                return;
            }

            for (int i = 0; i < handCount; i++)
            {
                bool used = false;
                for (int j = 0; j < depth; j++)
                {
                    if (current[j] == i)
                    {
                        used = true;
                        break;
                    }
                }
                if (used) continue;

                current[depth] = i;
                BuildPlays(current, depth + 1, handCount, result);
            }
        }

        private static IReadOnlyList<CardKind> SelectPlay(IReadOnlyList<CardKind> hand, int[] pick)
        {
            List<CardKind> result = new List<CardKind>(pick.Length);
            for (int i = 0; i < pick.Length; i++)
            {
                result.Add(hand[pick[i]]);
            }
            return result;
        }

        /// <summary>Adaptive maximin over all 4-choose-3 ordered plays.</summary>
        private static int[] ChooseAdaptivePlay(
            IReadOnlyList<CardKind> ownHand,
            IReadOnlyList<CardKind> opponentHand,
            int ownHope,
            int ownFaith,
            int opponentHope,
            int opponentFaith,
            int ownResolute,
            int opponentResolute,
            BattleConfig config,
            CardCatalog cards,
            CardEffectRegistry effects,
            BattleRng rng)
        {
            List<int[]> ownPlays = EnumeratePlays(ownHand.Count, 3);
            List<int[]> opponentPlays = EnumeratePlays(opponentHand.Count, 3);
            int[] identity = { 0, 1, 2 };

            double bestWorst = double.NegativeInfinity;
            double bestAverage = double.NegativeInfinity;
            List<int[]> best = new List<int[]>();

            foreach (int[] ownPlay in ownPlays)
            {
                IReadOnlyList<CardKind> ownCards = SelectPlay(ownHand, ownPlay);
                double worst = double.PositiveInfinity;
                double total = 0.0;

                foreach (int[] opponentPlay in opponentPlays)
                {
                    IReadOnlyList<CardKind> opponentCards = SelectPlay(opponentHand, opponentPlay);
                    SimulationResult result = BattleSimulation.SimulateRound(
                        ownCards, opponentCards, identity, identity,
                        ownHope, ownFaith, opponentHope, opponentFaith,
                        ownResolute, opponentResolute,
                        config, cards, effects);

                    double score = ScorePlay(result);
                    if (score < worst) worst = score;
                    total += score;
                }

                double average = total / opponentPlays.Count;
                const double epsilon = 0.0001;
                if (worst > bestWorst + epsilon ||
                    (Math.Abs(worst - bestWorst) <= epsilon && average > bestAverage + epsilon))
                {
                    bestWorst = worst;
                    bestAverage = average;
                    best.Clear();
                    best.Add(ownPlay);
                }
                else if (Math.Abs(worst - bestWorst) <= epsilon &&
                         Math.Abs(average - bestAverage) <= epsilon)
                {
                    best.Add(ownPlay);
                }
            }

            int[] chosen = best[0];
            if (rng != null && best.Count > 1)
            {
                chosen = best[rng.NextInt(best.Count)];
            }
            return chosen;
        }

        /// <summary>Stupid profile: play the three strongest cards, highest first; drop the weakest.</summary>
        private static int[] ChooseStrengthDescendingPlay(
            IReadOnlyList<CardKind> hand,
            int hope,
            int faith,
            CardCatalog cards)
        {
            List<int> indices = new List<int>();
            for (int i = 0; i < hand.Count; i++) indices.Add(i);
            indices.Sort((a, b) =>
            {
                int strengthA = CardStrengthEvaluator.Evaluate(cards.Get(hand[a]), hope, faith);
                int strengthB = CardStrengthEvaluator.Evaluate(cards.Get(hand[b]), hope, faith);
                if (strengthA != strengthB) return strengthB.CompareTo(strengthA);
                return a.CompareTo(b);
            });

            List<int> picked = new List<int>();
            for (int i = 0; i < 3 && i < indices.Count; i++) picked.Add(indices[i]);
            return picked.ToArray();
        }

        private static double ScorePlay(SimulationResult result)
        {
            if (result.Outcome == BattleOutcome.PlayerWin) return 1000000.0;
            if (result.Outcome == BattleOutcome.EnemyWin) return -1000000.0;
            if (result.Outcome == BattleOutcome.Draw) return -500000.0;

            double own = result.PlayerHope * 5.0 + result.PlayerFaith;
            double opponent = result.EnemyHope * 5.0 + result.EnemyFaith;
            return own - opponent;
        }

        private static IEnumerable<Variant> BuildVariants()
        {
            yield return Baseline();

            // Current shipped configuration: only the stupid keeps a profile;
            // little / lost / sorrowful / leader all fall back to Adaptive.
            Variant current = new Variant("current-config", CardCatalog.Default, CardEffectRegistry.Default);
            current.CollectResoluteStats = true;
            current.StyleOverrides["the little"] = BattleAiOrderStyle.Adaptive;
            current.StyleOverrides["the lost"] = BattleAiOrderStyle.Adaptive;
            current.StyleOverrides["the sorrowful"] = BattleAiOrderStyle.Adaptive;
            yield return current;

            // Proposed rule: draw 4, choose 3 and their order (drop 1 each round).
            Variant draw4 = new Variant("draw4-choose3", CardCatalog.Default, CardEffectRegistry.Default);
            draw4.DrawSize = 4;
            draw4.PlaySize = 3;
            draw4.CollectResoluteStats = true;
            draw4.StyleOverrides["the little"] = BattleAiOrderStyle.Adaptive;
            draw4.StyleOverrides["the lost"] = BattleAiOrderStyle.Adaptive;
            draw4.StyleOverrides["the sorrowful"] = BattleAiOrderStyle.Adaptive;
            yield return draw4;

            // Sorrowful strength decomposition: swap its specials for vanilla STATUEs.
            yield return SorrowfulVariant("sv-current", null, null);
            yield return SorrowfulVariant("sv-no-peace",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Statue });
            yield return SorrowfulVariant("sv-no-headless",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Silence });
            yield return SorrowfulVariant("sv-vanilla",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Statue });
            yield return SorrowfulVariant("sv-player-no-corpse", null,
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Statue });

            // RESOLUTE evaluation: isolate growth vs. loss reduction, and compare
            // its slot against other fifth cards in the post-Sorrowful player deck.
            yield return ResoluteVariant("resolute-current", startBonus: 2, growthPerPlay: 1, lossReduction: 1);
            yield return ResoluteVariant("resolute-noreduce", startBonus: 2, growthPerPlay: 1, lossReduction: 0);
            yield return ResoluteVariant("resolute-nogrowth", startBonus: 0, growthPerPlay: 0, lossReduction: 1);
            yield return ResoluteVariant("resolute-none", startBonus: 0, growthPerPlay: 0, lossReduction: 0);
            yield return ResoluteVariant("resolute-growth2", startBonus: 2, growthPerPlay: 2, lossReduction: 1);
            yield return ResoluteVariant("resolute-start2", startBonus: 3, growthPerPlay: 1, lossReduction: 1);
            yield return ResoluteVariant("resolute-reduce2", startBonus: 2, growthPerPlay: 1, lossReduction: 2);

            yield return LeaderDeckVariant("leader-replace-statue", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Corpse });
            yield return LeaderDeckVariant("leader-replace-person", new[] { CardKind.Person, CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Corpse });
            yield return LeaderDeckVariant("leader-replace-fool", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Corpse, CardKind.Fool });
            yield return LeaderDeckVariant("leader-replace-cave", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Corpse, CardKind.Cave });
            yield return LeaderDeckVariant("leader-replace-peace", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Corpse, CardKind.Silence });

            // Corpse nerfs, one dimension at a time.
            yield return CorpseVariant("corpse-no-hope", beatsBuddha: true, selfFaithLoss: 1, opponentHopeLoss: false, strength: 2);
            yield return CorpseVariant("corpse-str1", beatsBuddha: true, selfFaithLoss: 1, opponentHopeLoss: true, strength: 1);
            yield return CorpseVariant("corpse-self2", beatsBuddha: true, selfFaithLoss: 2, opponentHopeLoss: true, strength: 2);
            yield return CorpseVariant("corpse-no-buddha", beatsBuddha: false, selfFaithLoss: 1, opponentHopeLoss: true, strength: 2);

            // Deck changes for lost/sorrowful.
            yield return DeckVariant("lost-corpse", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Corpse });
            yield return DeckVariant("lost-2cave", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Cave });
            yield return DeckVariant("lost-giant", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.GiantBuddha });
            yield return DeckVariant("sorrowful-corpse", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Corpse });
            yield return DeckVariant("sorrowful-2head", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.HeadlessBuddha });
            yield return DeckVariant("sorrowful-cave", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Cave });

            // AI-only buffs.
            yield return AiVariant("lost-adaptive", "the lost", BattleAiOrderStyle.Adaptive);
            yield return AiVariant("sorrowful-adaptive", "the sorrowful", BattleAiOrderStyle.Adaptive);

            // Batch 2: focused lost/sorrowful deck search.
            yield return DeckVariant("lost-cave-corpse", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Corpse });
            yield return DeckVariant("lost-2cave-corpse", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Cave, CardKind.Cave, CardKind.Corpse });
            yield return DeckVariant("lost-cave-resolute", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Resolute });
            yield return DeckVariant("lost-cave-headless", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.HeadlessBuddha });
            yield return DeckVariant("lost-cave-fool", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Fool });
            yield return DeckVariant("lost-cave-child", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Child });
            yield return DeckVariant("lost-cave-peace", "the lost",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Silence });

            yield return DeckVariant("sorrowful-corpse-peace", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Corpse, CardKind.HeadlessBuddha, CardKind.Silence });
            yield return DeckVariant("sorrowful-2corpse-head", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Corpse, CardKind.Corpse, CardKind.HeadlessBuddha });
            yield return DeckVariant("sorrowful-corpse-cave", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Corpse, CardKind.HeadlessBuddha, CardKind.Cave });
            yield return DeckVariant("sorrowful-head-resolute", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Resolute });
            yield return DeckVariant("sorrowful-corpse-resolute", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Corpse, CardKind.HeadlessBuddha, CardKind.Resolute });
            yield return DeckVariant("sorrowful-head-giant", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.GiantBuddha });

            yield return AiDeckVariant("lost-2cave-adaptive", "the lost", BattleAiOrderStyle.Adaptive,
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Cave });
            yield return AiDeckVariant("sorrowful-corpse-adaptive", "the sorrowful", BattleAiOrderStyle.Adaptive,
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Corpse });
            yield return AiDeckVariant("sorrowful-head-resolute-adaptive", "the sorrowful", BattleAiOrderStyle.Adaptive,
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Resolute });

            // Batch 3: finalist refinements.
            yield return AiDeckVariant("lost-2cave-ascending", "the lost", BattleAiOrderStyle.StrengthAscending,
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Cave });
            yield return AiDeckVariant("lost-2cave-descending", "the lost", BattleAiOrderStyle.StrengthDescending,
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Cave });
            yield return AiDeckVariant("lost-2cave-childlast", "the lost", BattleAiOrderStyle.ChildLast,
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Cave, CardKind.Cave });
            yield return DeckVariant("sorrowful-statue-corpse-peace", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Corpse, CardKind.Silence });
            yield return DeckVariant("sorrowful-2corpse-peace", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Corpse, CardKind.Corpse, CardKind.Silence });
            yield return DeckVariant("sorrowful-2corpse-statue", "the sorrowful",
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Corpse, CardKind.Corpse });

            // Combined packages.
            yield return Combined("package-a", CorpseVariant("package-a-base", true, 1, false, 2),
                new Dictionary<string, CardKind[]>
                {
                    { "the lost", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Corpse } },
                    { "the sorrowful", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Corpse } },
                },
                new Dictionary<string, BattleAiOrderStyle>
                {
                    { "the lost", BattleAiOrderStyle.Adaptive },
                    { "the sorrowful", BattleAiOrderStyle.Adaptive },
                });

            yield return Combined("package-b", CorpseVariantDef(strength: 1),
                new Dictionary<string, CardKind[]>
                {
                    { "the lost", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Corpse } },
                    { "the sorrowful", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Corpse } },
                },
                new Dictionary<string, BattleAiOrderStyle>
                {
                    { "the lost", BattleAiOrderStyle.Adaptive },
                    { "the sorrowful", BattleAiOrderStyle.Adaptive },
                });
        }

        private static Variant Baseline()
        {
            return new Variant("baseline", CardCatalog.Default, CardEffectRegistry.Default);
        }

        private static Variant CorpseVariant(
            string name, bool beatsBuddha, int selfFaithLoss, bool opponentHopeLoss, int strength)
        {
            Variant variant = new Variant(
                name,
                BuildCards(strength),
                BuildEffects(new CorpseVariantEffect(beatsBuddha, selfFaithLoss, opponentHopeLoss)));
            return variant;
        }

        private static Variant CorpseVariantDef(int strength)
        {
            return new Variant("unused", BuildCards(strength), BuildEffects(
                new CorpseVariantEffect(true, 1, true)));
        }

        private static Variant DeckVariant(string name, string enemyId, CardKind[] deck)
        {
            Variant variant = new Variant(name, CardCatalog.Default, CardEffectRegistry.Default);
            variant.DeckOverrides[enemyId] = deck;
            return variant;
        }

        private static Variant AiVariant(string name, string enemyId, BattleAiOrderStyle style)
        {
            Variant variant = new Variant(name, CardCatalog.Default, CardEffectRegistry.Default);
            variant.StyleOverrides[enemyId] = style;
            return variant;
        }

        private static Variant AiDeckVariant(string name, string enemyId, BattleAiOrderStyle style, CardKind[] deck)
        {
            Variant variant = AiVariant(name, enemyId, style);
            variant.DeckOverrides[enemyId] = deck;
            return variant;
        }

        private static Variant ResoluteVariant(string name, int startBonus, int growthPerPlay, int lossReduction)
        {
            return new Variant(
                name,
                CardCatalog.Default,
                BuildEffects(new CorpseBeatsBuddhaEffect(), new ResoluteVariantEffect(startBonus, growthPerPlay, lossReduction)));
        }

        private static Variant LeaderDeckVariant(string name, CardKind[] playerDeck)
        {
            Variant variant = new Variant(name, CardCatalog.Default, CardEffectRegistry.Default);
            variant.LeaderPlayerDeckOverride = playerDeck;
            return variant;
        }

        private static Variant SorrowfulVariant(string name, CardKind[] enemyDeck, CardKind[] playerDeck = null)
        {
            Variant variant = new Variant(name, CardCatalog.Default, CardEffectRegistry.Default);
            if (enemyDeck != null) variant.DeckOverrides["the sorrowful"] = enemyDeck;
            if (playerDeck != null) variant.PlayerDeckOverride = playerDeck;
            variant.StyleOverrides["the little"] = BattleAiOrderStyle.Adaptive;
            variant.StyleOverrides["the lost"] = BattleAiOrderStyle.Adaptive;
            variant.StyleOverrides["the sorrowful"] = BattleAiOrderStyle.Adaptive;
            return variant;
        }

        private static Variant Combined(
            string name,
            Variant corpseBase,
            Dictionary<string, CardKind[]> decks,
            Dictionary<string, BattleAiOrderStyle> styles)
        {
            Variant variant = new Variant(name, corpseBase.Cards, corpseBase.Effects);
            foreach (KeyValuePair<string, CardKind[]> pair in decks) variant.DeckOverrides[pair.Key] = pair.Value;
            foreach (KeyValuePair<string, BattleAiOrderStyle> pair in styles) variant.StyleOverrides[pair.Key] = pair.Value;
            return variant;
        }

        private static CardCatalog BuildCards(int corpseStrength)
        {
            List<CardDefinition> defs = new List<CardDefinition>();
            foreach (CardDefinition original in CardDefinitionDefaults.CreateAll())
            {
                CardDefinition def = original;
                if (def.Kind == CardKind.Corpse)
                {
                    def = new CardDefinition(
                        def.Kind, def.DisplayName, CardStrengthSource.Constant, corpseStrength,
                        def.Effect, def.EffectMagnitude, def.IsBuddhaClass, def.IsPlaceholder,
                        def.EffectDescription, def.StrengthBonus);
                }
                defs.Add(def);
            }
            return new CardCatalog(defs);
        }

        private static CardEffectRegistry BuildEffects(ICardPairEffect corpse)
        {
            return BuildEffects(corpse, new ResoluteEffect());
        }

        private static CardEffectRegistry BuildEffects(ICardPairEffect corpse, ICardPairEffect resolute)
        {
            return new CardEffectRegistry(new ICardPairEffect[]
            {
                new NoOpCardEffect(),
                corpse,
                new ChildLosesToCorpseEffect(),
                new CaveSwapPairResultEffect(),
                new HeadlessBuddhaOpponentFaithLossEffect(),
                new PeaceReduceBaseFaithLossEffect(),
                new GiantBuddhaFaithBeforeStrengthEffect(),
                resolute
            });
        }

        private static readonly CardKind[] DefaultPlayerDeck =
        {
            CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Corpse
        };

        private static readonly CardKind[] LeaderPlayerDeck =
        {
            CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Corpse, CardKind.Resolute
        };

        private static readonly EnemySpec[] Enemies =
        {
            new EnemySpec("the stupid", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Fool }, BattleAiOrderStyle.StrengthDescending, false),
            new EnemySpec("the little", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Child }, BattleAiOrderStyle.ChildLast, false),
            new EnemySpec("the lost", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Cave }, BattleAiOrderStyle.Random, false),
            new EnemySpec("the sorrowful", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.HeadlessBuddha, CardKind.Silence }, BattleAiOrderStyle.StrengthAscending, false),
            new EnemySpec("leader", new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.GiantBuddha, CardKind.Corpse }, BattleAiOrderStyle.Adaptive, true),
        };

        private sealed class Variant
        {
            public Variant(string name, CardCatalog cards, CardEffectRegistry effects)
            {
                Name = name;
                Cards = cards;
                Effects = effects;
            }

            public string Name { get; }
            public CardCatalog Cards { get; }
            public CardEffectRegistry Effects { get; }
            public BattleAiOrderStyle PlayerStyle { get; set; } = BattleAiOrderStyle.Adaptive;
            public int DrawSize { get; set; } = 3;
            public int PlaySize { get; set; } = 3;
            public bool CollectResoluteStats { get; set; }
            public CardKind[] PlayerDeckOverride { get; set; }
            public CardKind[] LeaderPlayerDeckOverride { get; set; }
            public Dictionary<string, CardKind[]> DeckOverrides { get; } = new Dictionary<string, CardKind[]>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, BattleAiOrderStyle> StyleOverrides { get; } = new Dictionary<string, BattleAiOrderStyle>(StringComparer.OrdinalIgnoreCase);
        }

        private sealed class EnemySpec
        {
            public EnemySpec(string id, CardKind[] deck, BattleAiOrderStyle style, bool isLeader)
            {
                Id = id;
                Deck = deck;
                Style = style;
                IsLeader = isLeader;
            }

            public string Id { get; }
            public CardKind[] Deck { get; }
            public BattleAiOrderStyle Style { get; }
            public bool IsLeader { get; }
        }

        private sealed class BattleResult
        {
            public BattleResult(
                BattleOutcome outcome,
                int rounds,
                int playerHope,
                int resoluteDraws,
                int resolutePlays,
                int lastResoluteStrength,
                int maxResoluteStrength)
            {
                Outcome = outcome;
                Rounds = rounds;
                PlayerHope = playerHope;
                ResoluteDraws = resoluteDraws;
                ResolutePlays = resolutePlays;
                LastResoluteStrength = lastResoluteStrength;
                MaxResoluteStrength = maxResoluteStrength;
            }

            public BattleOutcome Outcome { get; }
            public int Rounds { get; }
            public int PlayerHope { get; }
            public int ResoluteDraws { get; }
            public int ResolutePlays { get; }
            public int LastResoluteStrength { get; }
            public int MaxResoluteStrength { get; }
        }

        private sealed class ResoluteVariantEffect : ICardPairEffect
        {
            private readonly int _startBonus;
            private readonly int _growthPerPlay;
            private readonly int _lossReduction;

            public ResoluteVariantEffect(int startBonus, int growthPerPlay, int lossReduction)
            {
                _startBonus = startBonus;
                _growthPerPlay = growthPerPlay;
                _lossReduction = lossReduction;
            }

            public CardEffectKind Kind { get { return CardEffectKind.Resolute; } }

            public void OnBeforeStrength(CardPairContext context, BattleSide owner)
            {
                if (_startBonus > 0 || _growthPerPlay > 0)
                {
                    // Production RESOLUTE already has constant strength 2.
                    context.AddStrengthBonus(owner, (_startBonus - 2) + _growthPerPlay * context.ResolutePlays(owner));
                }
                else
                {
                    context.AddStrengthBonus(owner, -2);
                }

                if (_lossReduction > 0)
                {
                    context.ReduceFaithLoss(owner, _lossReduction);
                }
            }
        }

        private sealed class CorpseVariantEffect : ICardPairEffect
        {
            private readonly bool _beatsBuddha;
            private readonly int _selfFaithLoss;
            private readonly bool _opponentHopeLoss;

            public CorpseVariantEffect(bool beatsBuddha, int selfFaithLoss, bool opponentHopeLoss)
            {
                _beatsBuddha = beatsBuddha;
                _selfFaithLoss = selfFaithLoss;
                _opponentHopeLoss = opponentHopeLoss;
            }

            public CardEffectKind Kind { get { return CardEffectKind.CorpseBeatsBuddhaClass; } }

            public void OnBeforeStrength(CardPairContext context, BattleSide owner)
            {
                if (_selfFaithLoss > 0)
                {
                    context.AddFaithDelta(owner, -_selfFaithLoss);
                }

                BattleSide opponent = Opponent(owner);
                if (_beatsBuddha && context.IsBuddhaClass(opponent))
                {
                    context.ForceWinner(owner);
                }

                if (_opponentHopeLoss)
                {
                    context.ReplaceDefeatFaithLossWithHope(opponent, 1);
                }
            }

            private static BattleSide Opponent(BattleSide owner)
            {
                return owner == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            }
        }
    }
}
