// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/other_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Chemistry.EntitySystems;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class LoveTest : InteractionTest
{
    private readonly EntProtoId _bottle = "LovePotionBottle";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task LovePotionCanBeIngestedAndMetabolized()
    {
        await AddAtmosphere();
        var solSys = SEntMan.System<SharedSolutionContainerSystem>();

        var netBottle = await PlaceInHands(_bottle);
        var sBottle = SEntMan.GetEntity(netBottle);
        Assert.That(solSys.TryGetSolution(sBottle, "drink", out _, out var bottleSol), Is.True);
        var initialVol = bottleSol!.Volume;

        await UseInHand(); // open bottle
        await UseInHand(); // start drinking DoAfter
        await RunSeconds(3); // complete drinking DoAfter & metabolize

        Assert.That(bottleSol.Volume, Is.LessThan(initialVol),
            "LovePotionBottle volume did not decrease after drinking");
    }
}
