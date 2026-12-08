// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/other_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Robust.Shared.GameObjects;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class LuminescentFluidTest : InteractionTest
{
    private readonly EntProtoId _bottle = "LuminescentFluidBottle";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task LuminescentFluidMakesDrinkerGlowAboveThreshold()
    {
        await AddAtmosphere();
        var lights = SEntMan.System<SharedPointLightSystem>();

        Assert.That(lights.TryGetLight(SPlayer, out _), Is.False);

        await PlaceInHands(_bottle);
        await UseInHand(); // open
        await UseInHand(); // sip 1 (5u -> below 20u threshold)
        await RunSeconds(2);
        Assert.That(lights.TryGetLight(SPlayer, out _), Is.False,
            "LuminescentFluid should not glow below 20u threshold");

        // Drink 6 more sips (~30u) to exceed 20u threshold
        for (var i = 0; i < 6; i++)
        {
            await UseInHand(); // close
            await UseInHand(); // open
            await UseInHand(); // sip
            await RunSeconds(2.2f);
        }

        await RunSeconds(2);

        Assert.That(lights.TryGetLight(SPlayer, out var light), Is.True,
            "LuminescentFluid did not create PointLight above 20u threshold");
        Assert.That(light!.Enabled, Is.True);
        Assert.That(light.Color, Is.EqualTo(Color.FromHex("#00FF00")));
    }
}
