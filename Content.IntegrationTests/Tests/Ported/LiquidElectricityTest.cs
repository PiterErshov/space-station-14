// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/food_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class LiquidElectricityTest : InteractionTest
{
    private readonly EntProtoId _bottle = "DrinkLiquidElectricityBottle";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task LiquidElectricityElectrocutesNonEtherealDrinker()
    {
        await AddAtmosphere();
        var damageable = SEntMan.System<DamageableSystem>();

        Assert.That(damageable.GetTotalDamage(SPlayer), Is.EqualTo(FixedPoint2.Zero));

        await PlaceInHands(_bottle);
        await UseInHand(); // open bottle
        await UseInHand(); // sip 1
        await UseInHand(); // close bottle
        await UseInHand(); // open bottle
        await UseInHand(); // sip 2
        await UseInHand(); // close bottle
        await UseInHand(); // open bottle
        await UseInHand(); // sip 3

        await RunSeconds(30);

        Assert.That(damageable.GetTotalDamage(SPlayer), Is.GreaterThan(FixedPoint2.Zero),
            "LiquidElectricity did not electrocute human drinker after ingestion");
    }
}
