using Content.IntegrationTests.Tests.Interaction;
using Content.Shared.Power.Components;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests.Ported;

public sealed class VoltEnergyTest : InteractionTest
{
    private readonly EntProtoId _drink = "DrinkVoltEnergyCan";
    protected override string PlayerPrototype => "MobHuman";

    [Test]
    public async Task VoltEnergyRechargesBatteryOnDrink()
    {
        await AddAtmosphere();

        var batterySys = SEntMan.System<SharedBatterySystem>();

        // Добавляем персонажу батарею (имитируем зарядку эфириала/киборга из tgstation)
        BatteryComponent battery = null!;
        await Server.WaitPost(() =>
        {
            battery = SEntMan.AddComponent<BatteryComponent>(SPlayer);
            batterySys.SetMaxCharge((SPlayer, battery), 10000f);
            batterySys.SetCharge((SPlayer, battery), 0f);
        });

        // Берём банку 24-Volt Energy в руки и делаем глоток (в SS14 глоток = 5u или 10u)
        // Берём банку 24-Volt Energy в руки: первый Use открывает банку, второй — делает глоток
        await PlaceInHands(_drink);
        await UseInHand();
        await UseInHand();

        // Ждём 10 секунд метаболизма
        await RunSeconds(10);


        // Проверяем, что батарея зарядилась (200 Дж за 1u, за 10 сек при скорости 0.5u/с усвоится до 5u -> 1000 Дж)
        var currentCharge = batterySys.GetCharge((SPlayer, battery));
        Assert.That(currentCharge, Is.GreaterThan(0f), "Battery did not recharge after drinking Volt Energy");
    }
}
