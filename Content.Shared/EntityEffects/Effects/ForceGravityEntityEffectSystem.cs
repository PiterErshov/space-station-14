// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/impure_reagents/impure_medicine_reagents.dm @ 6a384bfb58)

using Content.Shared.Gravity;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared.EntityEffects.Effects;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class MetabolicGravityComponent : Component
{
    [DataField, AutoNetworkedField]
    public TimeSpan ExpiresAt;
}

public sealed partial class ForceGravity : EntityEffectBase<ForceGravity>
{
    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(5);

    public override string EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
        => Loc.GetString("entity-effect-guidebook-force-gravity",
            ("chance", Probability),
            ("time", Duration.TotalSeconds));
}

public sealed partial class ForceGravityEntityEffectsSystem
    : EntityEffectSystem<MetaDataComponent, ForceGravity>
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly SharedGravitySystem _gravity = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MetabolicGravityComponent, IsWeightlessEvent>(OnIsWeightless);
        SubscribeLocalEvent<MetabolicGravityComponent, ComponentShutdown>(OnShutdown);
    }

    private static void OnIsWeightless(Entity<MetabolicGravityComponent> ent, ref IsWeightlessEvent args)
    {
        if (ent.Comp.LifeStage >= ComponentLifeStage.Stopping)
            return;

        args.IsWeightless = false;
        args.Handled = true;
    }

    private void OnShutdown(Entity<MetabolicGravityComponent> ent, ref ComponentShutdown args)
    {
        _gravity.RefreshWeightless(ent.Owner);
    }

    protected override void Effect(Entity<MetaDataComponent> entity, ref EntityEffectEvent<ForceGravity> args)
    {
        var expiresAt = _timing.CurTime + args.Effect.Duration * args.Scale;
        if (TryComp<MetabolicGravityComponent>(entity, out var existing))
        {
            if (expiresAt > existing.ExpiresAt)
            {
                existing.ExpiresAt = expiresAt;
                Dirty(entity, existing);
            }
            return;
        }

        var comp = AddComp<MetabolicGravityComponent>(entity);
        comp.ExpiresAt = expiresAt;
        Dirty(entity, comp);
        _gravity.RefreshWeightless(entity.Owner);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var curTime = _timing.CurTime;
        var query = EntityQueryEnumerator<MetabolicGravityComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (curTime >= comp.ExpiresAt)
                RemCompDeferred<MetabolicGravityComponent>(uid);
        }
    }
}
