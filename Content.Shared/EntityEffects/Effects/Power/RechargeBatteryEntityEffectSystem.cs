Header for ported files. Fill every {placeholder}; keep the SPDX line first so the
licence is machine-readable.

C# / .cs
--------
// SPDX-License-Identifier: AGPL-3.0-only
// Ported from tgstation/tgstation: {upstream_path}
// Copyright (c) /tg/station contributors (AGPL-3.0)
// Ported by {author}, {date}. Distributed under the GNU Affero General Public License
// v3.0; see LICENSE and NOTICE at the repository root.

YAML / .yml / .json (prototypes, resources)
-------------------------------------------
# SPDX-License-Identifier: AGPL-3.0-only
# Ported from tgstation/tgstation: {upstream_path}
# Copyright (c) /tg/station contributors (AGPL-3.0)
# Distributed under the GNU Affero General Public License v3.0; see LICENSE and NOTICE.

Rules
-----
- A file that merges ported and original logic is AGPL-3.0 as a whole: mark it AGPL and drop
  the MIT header. Splitting is preferred over merging.
- {upstream_path} is the path in tgstation at the commit the port was taken from; put that
  commit in the port commit message.
- Never ship a ported file without the header, even if the body is heavily rewritten.
// Source: tgstation@6a384bfb581a01287f139ceafb207509aaaf3791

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

