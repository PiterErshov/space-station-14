// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (6a384bfb58)

using Content.Shared.Power.Components;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.Prototypes;

namespace Content.Shared.EntityEffects.Effects.Power;

/// <summary>
/// Recharges a <see cref="BatteryComponent"/> on the target entity when metabolized.
/// </summary>
public sealed partial class RechargeBatteryEntityEffectsSystem : EntityEffectSystem<BatteryComponent, RechargeBattery>
{
    [Dependency] private readonly SharedBatterySystem _battery = default!;

    protected override void Effect(Entity<BatteryComponent> entity, ref EntityEffectEvent<RechargeBattery> args)
    {
        _battery.ChangeCharge((entity.Owner, entity.Comp), args.Effect.Amount * args.Scale);
    }
}

/// <inheritdoc cref="EntityEffect"/>
public sealed partial class RechargeBattery : EntityEffectBase<RechargeBattery>
{
    /// <summary>
    /// Amount of charge in Joules restored per unit of reagent.
    /// </summary>
    [DataField]
    public float Amount = 200f;

    public override string EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
    {
        return Loc.GetString(
            "entity-effect-guidebook-recharge-battery",
            ("chance", Probability),
            ("amount", Amount)
        );
    }
}

