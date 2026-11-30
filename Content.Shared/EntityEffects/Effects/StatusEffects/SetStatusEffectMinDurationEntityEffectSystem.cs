// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/drinks/drink_reagents.dm)

using Content.Shared.StatusEffectNew;
using Content.Shared.StatusEffectNew.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared.EntityEffects.Effects.StatusEffects;

public sealed partial class SetStatusEffectMinDurationEntityEffectsSystem
    : EntityEffectSystem<MetaDataComponent, SetStatusEffectMinDuration>
{
    [Dependency] private StatusEffectsSystem _status = default!;
    [Dependency] private IGameTiming _timing = default!;

    protected override void Effect(Entity<MetaDataComponent> entity, ref EntityEffectEvent<SetStatusEffectMinDuration> args)
    {
        var minDuration = args.Effect.MinDuration;
        if (HasComp<StatusEffectContainerComponent>(entity)
            && _status.TryGetTime(entity, args.Effect.EffectProto, out var timeInfo)
            && (timeInfo.EndEffectTime == null || timeInfo.EndEffectTime.Value - _timing.CurTime >= minDuration))
        {
            return;
        }

        _status.TrySetStatusEffectDuration(entity, args.Effect.EffectProto, minDuration, args.Effect.Delay);
    }
}


/// <inheritdoc cref="EntityEffect"/>
public sealed partial class SetStatusEffectMinDuration : BaseStatusEntityEffect<SetStatusEffectMinDuration>
{
    [DataField(required: true)]
    public EntProtoId EffectProto;

    [DataField]
    public TimeSpan MinDuration = TimeSpan.FromSeconds(60);

    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys) =>
        Loc.GetString(
            "entity-effect-guidebook-status-effect",
            ("chance", Probability),
            ("type", StatusEffectMetabolismType.Set),
            ("time", MinDuration.TotalSeconds),
            ("key", prototype.Index(EffectProto).Name),
            ("delay", Delay.TotalSeconds));
}
