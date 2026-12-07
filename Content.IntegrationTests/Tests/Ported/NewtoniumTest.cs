// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/impure_reagents/impure_medicine_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Damage.Systems;
using Content.Shared.EntityEffects.Effects;
using Content.Shared.Gravity;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Maths;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class NewtoniumTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task NewtoniumForcesGravityWhileMetabolizing()
    {
        var gravitySys = SEntMan.System<SharedGravitySystem>();
        var mapSys = SEntMan.System<SharedMapSystem>();
        var xformSys = SEntMan.System<SharedTransformSystem>();
        var godmodeSys = SEntMan.System<SharedGodmodeSystem>();

        await Server.WaitPost(() =>
        {
            godmodeSys.EnableGodmode(SPlayer);
            var spaceMap = mapSys.CreateMap(out var spaceMapId);
            SEntMan.RemoveComponent<GravityComponent>(spaceMap);
            var zeroGGrid = mapSys.CreateGridEntity(spaceMapId);
            SEntMan.RemoveComponent<GravityComponent>(zeroGGrid);
            mapSys.SetTile(zeroGGrid, zeroGGrid, Vector2i.Zero, new Tile(1));
            xformSys.SetCoordinates(SPlayer, new EntityCoordinates(zeroGGrid, 0.5f, 0.5f));
            gravitySys.RefreshWeightless(SPlayer);
        });
        await RunTicks(2);

        Assert.That(gravitySys.IsWeightless(SPlayer), Is.True, "Player should initially be weightless on space map.");

        await PlaceInHands("NewtoniumBottle");
        await UseInHand(); // open bottle
        await UseInHand(); // drink sip
        await RunSeconds(3);

        Assert.That(SEntMan.HasComponent<MetabolicGravityComponent>(SPlayer), Is.True,
            "MetabolicGravityComponent should be active after drinking Newtonium.");
        Assert.That(gravitySys.IsWeightless(SPlayer), Is.False,
            "Player should not be weightless while Newtonium is metabolizing.");

        await RunSeconds(190);

        Assert.That(SEntMan.HasComponent<MetabolicGravityComponent>(SPlayer), Is.False,
            "MetabolicGravityComponent should expire after Newtonium finishes metabolizing.");
        Assert.That(gravitySys.IsWeightless(SPlayer), Is.True,
            "Player should return to weightlessness once Newtonium wears off.");
    }
}
