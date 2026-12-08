// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/impure_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.ActionBlocker;
using Content.Shared.Body.Components;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.EntityEffects.Effects;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class CryogelidiaTest : InteractionTest
{
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task CryogelidiaFreezesOnInjectionAndNotIngestion()
    {
        await AddAtmosphere();

        var actionBlocker = SEntMan.System<ActionBlockerSystem>();
        var solSys = SEntMan.System<SharedSolutionContainerSystem>();

        Assert.That(actionBlocker.CanMove(SPlayer), Is.True, "Player should initially be able to move.");

        // 1. Drinking Cryogelidia should NOT trigger cryostasis ("Won't work if you drink it")
        await PlaceInHands("CryogelidiaBottle");
        await UseInHand(); // open bottle
        await UseInHand(); // drink sip
        await RunSeconds(3);

        Assert.That(SEntMan.HasComponent<MetabolicCryoStasisComponent>(SPlayer), Is.False,
            "Cryogelidia must not trigger cryostasis when ingested.");
        Assert.That(actionBlocker.CanMove(SPlayer), Is.True,
            "Player should still be able to move after drinking Cryogelidia.");

        // 2. Injecting 2u into bloodstream MUST trigger cryostasis and block movement
        await Server.WaitPost(() =>
        {
            var bloodstream = SEntMan.GetComponent<BloodstreamComponent>(SPlayer);
            Assert.That(solSys.ResolveSolution(SPlayer, bloodstream.BloodSolutionName, ref bloodstream.BloodSolution, out _), Is.True);
            Assert.That(solSys.TryAddReagent(bloodstream.BloodSolution!.Value, "Cryogelidia", 2, out _), Is.True);
        });
        await RunSeconds(2);

        Assert.That(SEntMan.HasComponent<MetabolicCryoStasisComponent>(SPlayer), Is.True,
            "MetabolicCryoStasisComponent should be active when Cryogelidia is in the bloodstream.");
        Assert.That(actionBlocker.CanMove(SPlayer), Is.False,
            "Player should not be able to move while frozen in cryostasis.");

        // 3. After 2u finishes metabolizing at 0.5u/s (4s) + 5s duration -> wears off by 15s
        await RunSeconds(15);

        Assert.That(SEntMan.HasComponent<MetabolicCryoStasisComponent>(SPlayer), Is.False,
            "MetabolicCryoStasisComponent should expire after Cryogelidia finishes metabolizing.");
        Assert.That(actionBlocker.CanMove(SPlayer), Is.True,
            "Player should regain movement once cryostasis wears off.");
    }
}
