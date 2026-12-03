// SPDX-License-Identifier: AGPL-3.0-or-later
// Ported from tgstation (code/modules/reagents/chemistry/reagents/cat2_medicine_reagents.dm @ 6a384bfb58)

using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.FixedPoint;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class PenthriteTest : InteractionTest
{
    private readonly EntProtoId _bottle = "PenthriteBottle";
    private static readonly ProtoId<DamageTypePrototype> Blunt = "Blunt";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task PenthriteHealsPatientInCriticalState()
    {
        await AddAtmosphere();
        var damageable = SEntMan.System<DamageableSystem>();

        await PlaceInHands(_bottle);
        await UseInHand(); // open bottle
        await UseInHand(); // drink sip
        await RunSeconds(3); // complete drinking DoAfter

        // Put player into critical state (>= 100 damage) on the server simulation thread
        await Server.WaitPost(() =>
        {
            var critDamage = new DamageSpecifier(ProtoMan.Index(Blunt), 110);
            damageable.TryChangeDamage(SPlayer, critDamage, ignoreResistances: true);
        });

        var initialCritTotal = damageable.GetTotalDamage(SPlayer);
        Assert.That(initialCritTotal, Is.GreaterThanOrEqualTo(FixedPoint2.New(110)));

        await RunSeconds(6);

        var afterTotal = damageable.GetTotalDamage(SPlayer);
        Assert.That(afterTotal, Is.LessThan(initialCritTotal),
            "Penthrite did not heal damage while patient was in critical state");
    }
}
