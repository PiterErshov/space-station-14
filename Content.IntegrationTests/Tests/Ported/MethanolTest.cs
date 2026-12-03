// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Eye.Blinding.Components;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class MethanolTest : InteractionTest
{
    private readonly EntProtoId _bottle = "DrinkMethanolBottle";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task MethanolDamagesEyesOnDrink()
    {
        await AddAtmosphere();

        var blindable = Comp<BlindableComponent>(Player);
        Assert.That(blindable.EyeDamage, Is.EqualTo(0));

        // Берём бутылку метанола в руки (бутылки/мензурки без крышки пьются с первого UseInHand, но проверим при запуске)
        await PlaceInHands(_bottle);
        await UseInHand();
        await UseInHand();

        // Ждём 10 секунд метаболизма
        await RunSeconds(10);


        Assert.That(blindable.EyeDamage, Is.GreaterThan(0), "Eyes did not take damage after drinking Methanol");
    }
}
