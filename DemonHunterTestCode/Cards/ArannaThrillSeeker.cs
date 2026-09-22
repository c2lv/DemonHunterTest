using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using DemonHunterTest.DemonHunterTestCode.Character;
using DemonHunterTest.DemonHunterTestCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace DemonHunterTestCode.Cards;

[Pool(typeof(DemonHunterTestCardPool))]
public sealed class ArannaThrillSeeker : DemonHunterTestCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[1]
    {
        new HpLossVar(15m),
    };

    public ArannaThrillSeeker()
        : base(6, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card != this || Owner == null || !CombatManager.Instance.IsInProgress)
        {
            return false;
        }

        decimal lostHp = Owner.Creature.MaxHp - Owner.Creature.CurrentHp;
        decimal costReduction = decimal.Floor(lostHp / DynamicVars["HpLoss"].BaseValue);
        modifiedCost = Math.Max(0m, originalCost - costReduction);
        return true;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<ArannaThrillSeekerPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["HpLoss"].UpgradeValueBy(-5m);
    }
}
