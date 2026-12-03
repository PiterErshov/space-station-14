// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/toxin_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.StatusEffectNew;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class ZombiePowderTest : InteractionTest
{
    private readonly EntProtoId _bottle = "ZombiePowderBottle";
    private readonly EntProtoId _drowsiness = "StatusEffectDrowsiness";
    private readonly EntProtoId _knockdown = "StatusEffectKnockdown";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task ZombiePowderInducesDrowsinessAndKnockdown()
    {
        await AddAtmosphere();
        var status = SEntMan.System<StatusEffectsSystem>();

        Assert.That(status.HasStatusEffect(SPlayer, _drowsiness), Is.False);
        Assert.That(status.HasStatusEffect(SPlayer, _knockdown), Is.False);

        await PlaceInHands(_bottle);
        await UseInHand();
        await UseInHand();

        await RunSeconds(8);

        Assert.That(status.HasStatusEffect(SPlayer, _drowsiness), Is.True,
            "ZombiePowder did not induce drowsiness after ingestion");
        Assert.That(status.HasStatusEffect(SPlayer, _knockdown), Is.True,
            "ZombiePowder did not induce fake-death knockdown after accumulation");
    }
}
