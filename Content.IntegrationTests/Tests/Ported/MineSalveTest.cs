// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/medicine_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class MineSalveTest : InteractionTest
{
    private readonly EntProtoId _bottle = "MineSalveBottle";
    private static readonly ProtoId<DamageTypePrototype> Blunt = "Blunt";
    private static readonly ProtoId<DamageTypePrototype> Heat = "Heat";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task MineSalveHealsBruteAndBurnDamage()
    {
        await AddAtmosphere();
        var damageable = SEntMan.System<DamageableSystem>();

        var damage = new DamageSpecifier(ProtoMan.Index(Blunt), 15)
                   + new DamageSpecifier(ProtoMan.Index(Heat), 15);
        damageable.TryChangeDamage(SPlayer, damage, ignoreResistances: true);

        var initialTotal = damageable.GetTotalDamage(SPlayer);
        Assert.That(initialTotal, Is.GreaterThanOrEqualTo(FixedPoint2.New(30)));

        await PlaceInHands(_bottle);
        await UseInHand();
        await UseInHand();

        await RunSeconds(8);

        var afterTotal = damageable.GetTotalDamage(SPlayer);
        Assert.That(afterTotal, Is.LessThan(initialTotal),
            "MineSalve did not reduce brute and burn damage after ingestion");
    }
}
