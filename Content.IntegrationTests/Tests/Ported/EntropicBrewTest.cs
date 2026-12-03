// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/drinks/alcohol_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.StatusEffectNew;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class EntropicBrewTest : InteractionTest
{
    private readonly EntProtoId _bottle = "DrinkEntropicBrewBottle";
    private readonly EntProtoId _drunk = "StatusEffectDrunk";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task EntropicBrewIntoxicatesDrinker()
    {
        await AddAtmosphere();
        var status = SEntMan.System<StatusEffectsSystem>();

        Assert.That(status.HasStatusEffect(SPlayer, _drunk), Is.False);

        await PlaceInHands(_bottle);
        await UseInHand();
        await UseInHand();

        await RunSeconds(6);

        Assert.That(status.HasStatusEffect(SPlayer, _drunk), Is.True,
            "EntropicBrew did not apply drunkenness status effect after drinking");
    }
}
