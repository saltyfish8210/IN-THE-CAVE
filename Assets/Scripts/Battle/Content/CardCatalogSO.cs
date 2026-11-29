using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;
using UnityEngine;

namespace InTheCave.Battle.Content
{
    /// <summary>SO 目录 → Core 目录的结果，带可读的校验信息。</summary>
    public sealed class CardCatalogBuildResult
    {
        public CardCatalogBuildResult(
            CardCatalog catalog,
            IReadOnlyList<string> errors,
            IReadOnlyList<string> warnings)
        {
            Catalog = catalog;
            Errors = errors;
            Warnings = warnings;
        }

        public CardCatalog Catalog { get; }
        public IReadOnlyList<string> Errors { get; }
        public IReadOnlyList<string> Warnings { get; }
        public bool HasErrors { get { return Errors.Count > 0; } }
    }

    /// <summary>
    /// 策划可编辑的卡牌目录。启动时转换成 Core 的 CardCatalog；
    /// Core 不依赖 UnityEngine，也不直接引用这个资产。
    /// </summary>
    [CreateAssetMenu(fileName = "CardCatalog", menuName = "Battle/Card Catalog")]
    public sealed class CardCatalogSO : ScriptableObject
    {
        public CardDefinitionSO[] cards = new CardDefinitionSO[0];

        public CardCatalogBuildResult Build()
        {
            List<string> errors = new List<string>();
            List<string> warnings = new List<string>();
            List<CardDefinition> definitions = new List<CardDefinition>();
            HashSet<CardKind> seen = new HashSet<CardKind>();

            if (cards == null || cards.Length == 0)
            {
                errors.Add("Card catalog is empty.");
            }
            else
            {
                for (int i = 0; i < cards.Length; i++)
                {
                    CardDefinitionSO card = cards[i];
                    if (card == null)
                    {
                        errors.Add("Card entry " + i + " is null.");
                        continue;
                    }
                    if (!seen.Add(card.kind))
                    {
                        errors.Add("Duplicate CardKind: " + card.kind + ".");
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(card.displayName))
                    {
                        errors.Add("Card " + card.kind + " has an empty display name.");
                        continue;
                    }

                    if (!card.behaviorConfigured)
                    {
                        warnings.Add("Card " + card.kind + " is not migrated to the new rule fields; using defaults.");
                    }

                    CardDefinition definition = card.ToDefinition();
                    if (definition.IsPlaceholder)
                    {
                        warnings.Add("Card " + card.kind + " is a placeholder (effect TBD).");
                    }

                    definitions.Add(definition);
                }
            }

            // 部分配置缺失时用代码默认值补齐，避免名字/卡面/牌组行为不一致。
            // 空目录不补齐：那通常意味着资产没配好，应该直接走 Default 并报错。
            if (cards != null && cards.Length > 0)
            {
                foreach (CardKind kind in Enum.GetValues(typeof(CardKind)))
                {
                    if (seen.Contains(kind)) continue;
                    warnings.Add("No CardDefinitionSO for " + kind + "; using code default.");
                    definitions.Add(CardCatalog.Default.Get(kind));
                }
            }

            CardCatalog catalog;
            try
            {
                catalog = definitions.Count > 0
                    ? new CardCatalog(definitions)
                    : CardCatalog.Default;
            }
            catch (Exception exception)
            {
                errors.Add("Failed to build card catalog: " + exception.Message);
                catalog = CardCatalog.Default;
            }

            return new CardCatalogBuildResult(catalog, errors, warnings);
        }
    }
}
