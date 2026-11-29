using System;
using UnityEngine;

namespace InTheCave.Battle.Content
{
    /// <summary>敌人牌组目录：按 enemyId 查找 BattleEnemyDefinitionSO。</summary>
    [CreateAssetMenu(fileName = "BattleEnemyCatalog", menuName = "Battle/Enemy Catalog")]
    public sealed class BattleEnemyCatalogSO : ScriptableObject
    {
        public BattleEnemyDefinitionSO[] enemies = new BattleEnemyDefinitionSO[0];

        public bool TryGet(string enemyId, out BattleEnemyDefinitionSO definition)
        {
            definition = null;
            if (string.IsNullOrEmpty(enemyId) || enemies == null)
            {
                return false;
            }

            for (int i = 0; i < enemies.Length; i++)
            {
                BattleEnemyDefinitionSO candidate = enemies[i];
                if (candidate == null) continue;
                if (string.Equals(candidate.enemyId, enemyId, StringComparison.OrdinalIgnoreCase))
                {
                    definition = candidate;
                    return true;
                }
            }
            return false;
        }
    }
}
