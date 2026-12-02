// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/drinks/drink_reagents.dm @ 6a384bfb58)

using Content.Shared.Electrocution;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared.EntityEffects.Effects;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class MetabolicShockImmunityComponent : Component
{
    [DataField, AutoNetworkedField]
    public TimeSpan ExpiresAt;
}

public sealed partial class GrantShockImmunityEntityEffectsSystem
    : EntityEffectSystem<MetaDataComponent, GrantShockImmunity>
{
    [Dependency] private readonly IGameTiming _timing = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MetabolicShockImmunityComponent, ElectrocutionAttemptEvent>(OnElectrocutionAttempt);
    }

    protected override void Effect(Entity<MetaDataComponent> entity, ref EntityEffectEvent<GrantShockImmunity> args)
    {
        var expiresAt = _timing.CurTime + args.Effect.Duration * args.Scale;
        if (TryComp<MetabolicShockImmunityComponent>(entity, out var existing))
        {
            if (expiresAt > existing.ExpiresAt)
            {
                existing.ExpiresAt = expiresAt;
                Dirty(entity, existing);
            }
            return;
        }

        var immunity = AddComp<MetabolicShockImmunityComponent>(entity);
        immunity.ExpiresAt = expiresAt;
        Dirty(entity, immunity);
    }

    private void OnElectrocutionAttempt(Entity<MetabolicShockImmunityComponent> entity, ref ElectrocutionAttemptEvent args)
    {
        if (_timing.CurTime >= entity.Comp.ExpiresAt)
        {
            RemCompDeferred<MetabolicShockImmunityComponent>(entity);
            return;
        }

        args.SiemensCoefficient = 0f;
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var curTime = _timing.CurTime;
        var query = EntityQueryEnumerator<MetabolicShockImmunityComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (curTime >= comp.ExpiresAt)
                RemCompDeferred<MetabolicShockImmunityComponent>(uid);
        }
    }
}

/// <inheritdoc cref="EntityEffect"/>
public sealed partial class GrantShockImmunity : EntityEffectBase<GrantShockImmunity>
{
    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(5);

    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys) =>
        Loc.GetString(
            "entity-effect-guidebook-grant-shock-immunity",
            ("chance", Probability),
            ("time", Duration.TotalSeconds));
}
