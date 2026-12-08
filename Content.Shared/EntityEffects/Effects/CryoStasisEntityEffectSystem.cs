// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/impure_reagents.dm @ 6a384bfb58)

using Content.Shared.ActionBlocker;
using Content.Shared.Interaction.Events;
using Content.Shared.Movement.Events;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared.EntityEffects.Effects;

/// <summary>
/// Applied while Cryogelidia is metabolizing in the bloodstream, encasing the entity in cryostasis
/// and preventing movement or physical interactions until the reagent wears off.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class MetabolicCryoStasisComponent : Component
{
    [DataField, AutoNetworkedField]
    public TimeSpan ExpiresAt;
}

/// <summary>
/// Freezes the metabolizing entity in temporary cryostasis, blocking movement and interactions.
/// </summary>
public sealed partial class CryoStasis : EntityEffectBase<CryoStasis>
{
    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(5);

    public override string EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
        => Loc.GetString("entity-effect-guidebook-cryo-stasis",
            ("chance", Probability),
            ("time", Duration.TotalSeconds));
}

public sealed partial class CryoStasisEntityEffectsSystem
    : EntityEffectSystem<MetaDataComponent, CryoStasis>
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly ActionBlockerSystem _actionBlocker = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MetabolicCryoStasisComponent, UpdateCanMoveEvent>(OnUpdateCanMove);
        SubscribeLocalEvent<MetabolicCryoStasisComponent, InteractionAttemptEvent>(OnInteractionAttempt);
        SubscribeLocalEvent<MetabolicCryoStasisComponent, ComponentShutdown>(OnShutdown);
    }

    private static void OnUpdateCanMove(Entity<MetabolicCryoStasisComponent> ent, ref UpdateCanMoveEvent args)
    {
        if (ent.Comp.LifeStage >= ComponentLifeStage.Stopping)
            return;

        args.Cancel();
    }

    private static void OnInteractionAttempt(Entity<MetabolicCryoStasisComponent> ent, ref InteractionAttemptEvent args)
    {
        if (ent.Comp.LifeStage >= ComponentLifeStage.Stopping)
            return;

        args.Cancelled = true;
    }

    private void OnShutdown(Entity<MetabolicCryoStasisComponent> ent, ref ComponentShutdown args)
    {
        _actionBlocker.UpdateCanMove(ent.Owner);
    }

    protected override void Effect(Entity<MetaDataComponent> entity, ref EntityEffectEvent<CryoStasis> args)
    {
        var expiresAt = _timing.CurTime + args.Effect.Duration * args.Scale;
        if (TryComp<MetabolicCryoStasisComponent>(entity, out var existing))
        {
            if (expiresAt > existing.ExpiresAt)
            {
                existing.ExpiresAt = expiresAt;
                Dirty(entity, existing);
            }
            return;
        }

        var comp = AddComp<MetabolicCryoStasisComponent>(entity);
        comp.ExpiresAt = expiresAt;
        Dirty(entity, comp);
        _actionBlocker.UpdateCanMove(entity.Owner);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var curTime = _timing.CurTime;
        var query = EntityQueryEnumerator<MetabolicCryoStasisComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (curTime >= comp.ExpiresAt)
                RemCompDeferred<MetabolicCryoStasisComponent>(uid);
        }
    }
}
