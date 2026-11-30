using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.StatusEffectNew;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class TLetterTest : InteractionTest
{
    private readonly EntProtoId _drink = "DrinkTLetterCan";
    private readonly EntProtoId _muted = "StatusEffectMuted"; // проверьте точный ID из misc.yml!
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task TLetterSilencesDrinkerOnDrink()
    {
        await AddAtmosphere();
        var status = SEntMan.System<StatusEffectsSystem>();

        Assert.That(status.HasStatusEffect(SPlayer, _muted), Is.False);

        await PlaceInHands(_drink);
        await UseInHand();
        await UseInHand();

        await RunSeconds(10);

        Assert.That(status.HasStatusEffect(SPlayer, _muted), Is.True,
            "Drinker was not silenced after drinking T-Letter");
    }
}
