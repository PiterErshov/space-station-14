// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/drinks/drink_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Electrocution;
using Content.Shared.Inventory;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class GreyBullTest : InteractionTest
{
    private readonly EntProtoId _drink = "DrinkGreyBullCan";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task GreyBullGrantsShockImmunityOnDrink()
    {
        await AddAtmosphere();

        var beforeEv = new ElectrocutionAttemptEvent(SPlayer, null, 1f, SlotFlags.NONE);
        SEntMan.EventBus.RaiseLocalEvent(SPlayer, beforeEv);
        Assert.That(beforeEv.SiemensCoefficient, Is.EqualTo(1f),
            "Player should not be shock immune before drinking Grey Bull");

        await PlaceInHands(_drink);
        await UseInHand();
        await UseInHand();

        await RunSeconds(3);

        var duringEv = new ElectrocutionAttemptEvent(SPlayer, null, 1f, SlotFlags.NONE);
        SEntMan.EventBus.RaiseLocalEvent(SPlayer, duringEv);
        Assert.That(duringEv.SiemensCoefficient, Is.EqualTo(0f),
            "Player was not granted shock immunity after drinking Grey Bull");
    }
}
