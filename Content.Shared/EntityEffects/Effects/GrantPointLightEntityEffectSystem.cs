// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/other_reagents.dm @ 6a384bfb58)

using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared.EntityEffects.Effects;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class MetabolicPointLightComponent : Component
{
    [DataField, AutoNetworkedField]
    public TimeSpan ExpiresAt;
}

public sealed partial class GrantPointLightEntityEffectsSystem
    : EntityEffectSystem<MetaDataComponent, GrantPointLight>
{
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly SharedPointLightSystem _lights = default!;

    protected override void Effect(Entity<MetaDataComponent> entity, ref EntityEffectEvent<GrantPointLight> args)
    {
        var expiresAt = _timing.CurTime + args.Effect.Duration * args.Scale;
        if (!TryComp<MetabolicPointLightComponent>(entity, out var comp))
            comp = AddComp<MetabolicPointLightComponent>(entity);

        if (expiresAt > comp.ExpiresAt)
        {
            comp.ExpiresAt = expiresAt;
            Dirty(entity, comp);
        }

        var light = _lights.EnsureLight(entity);
        _lights.SetColor(entity, args.Effect.Color, light);
        _lights.SetRadius(entity, args.Effect.Radius, light);
        _lights.SetEnabled(entity, true, light);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);
        var curTime = _timing.CurTime;
        var query = EntityQueryEnumerator<MetabolicPointLightComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (curTime < comp.ExpiresAt)
                continue;

            _lights.RemoveLightDeferred(uid);
            RemCompDeferred<MetabolicPointLightComponent>(uid);
        }
    }
}

/// <inheritdoc cref="EntityEffect"/>
public sealed partial class GrantPointLight : EntityEffectBase<GrantPointLight>
{
    [DataField]
    public Color Color = Color.LimeGreen;

    [DataField]
    public float Radius = 3.5f;

    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(5);

    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys) =>
        Loc.GetString("entity-effect-guidebook-grant-point-light",
            ("chance", Probability),
            ("time", Duration.TotalSeconds));
}
