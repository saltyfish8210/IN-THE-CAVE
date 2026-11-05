using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>v1 内置内容表。后续按敌人扩展或改成 ScriptableObject 读取。</summary>
    public static class BattleContent
    {
        public const string DefaultEnemyId = "the stupid";

        private static readonly ReadOnlyCollection<CardKind> PlayerDeckCards =
            new List<CardKind>
            {
                CardKind.Person, CardKind.Person,
                CardKind.Statue, CardKind.Statue,
                CardKind.Corpse
            }.AsReadOnly();

        private static readonly Dictionary<string, BattleEnemyDefinition> Enemies = BuildEnemies();

        public static IReadOnlyList<CardKind> PlayerDeck { get { return PlayerDeckCards; } }

        public static BattleEnemyDefinition GetEnemyDefinition(string enemyId)
        {
            BattleEnemyDefinition definition;
            if (TryGetEnemyDefinition(enemyId, out definition))
            {
                return definition;
            }
            return Enemies[DefaultEnemyId];
        }

        public static bool TryGetEnemyDefinition(string enemyId, out BattleEnemyDefinition definition)
        {
            definition = null;
            if (string.IsNullOrEmpty(enemyId))
            {
                return false;
            }

            foreach (KeyValuePair<string, BattleEnemyDefinition> pair in Enemies)
            {
                if (string.Equals(pair.Key, enemyId, StringComparison.OrdinalIgnoreCase))
                {
                    definition = pair.Value;
                    return true;
                }
            }
            return false;
        }

        private static Dictionary<string, BattleEnemyDefinition> BuildEnemies()
        {
            Dictionary<string, BattleEnemyDefinition> enemies =
                new Dictionary<string, BattleEnemyDefinition>(StringComparer.OrdinalIgnoreCase);

            enemies[DefaultEnemyId] = new BattleEnemyDefinition(
                DefaultEnemyId,
                "The Stupid",
                new[]
                {
                    CardKind.Person, CardKind.Person,
                    CardKind.Statue, CardKind.Statue,
                    CardKind.Fool
                });

            enemies["the little"] = new BattleEnemyDefinition(
                "the little",
                "The Little",
                new[]
                {
                    CardKind.Person, CardKind.Person,
                    CardKind.Statue, CardKind.Statue,
                    CardKind.Child
                });

            enemies["the lost"] = new BattleEnemyDefinition(
                "the lost",
                "The Lost",
                new[]
                {
                    CardKind.Person, CardKind.Person,
                    CardKind.Statue, CardKind.Statue,
                    CardKind.Darkness
                });

            enemies["the sorrowful"] = new BattleEnemyDefinition(
                "the sorrowful",
                "The Sorrowful",
                new[]
                {
                    CardKind.Person, CardKind.Person, CardKind.Statue,
                    CardKind.HeadlessBuddha,
                    CardKind.Silence
                });

            enemies["leader"] = new BattleEnemyDefinition(
                "leader",
                "The Leader",
                new[]
                {
                    CardKind.Person, CardKind.Person, CardKind.Statue,
                    CardKind.GiantBuddha,
                    CardKind.Corpse
                },
                new[]
                {
                    CardKind.Person, CardKind.Person,
                    CardKind.Statue,
                    CardKind.Corpse,
                    CardKind.Resolute
                });

            return enemies;
        }
    }
}
