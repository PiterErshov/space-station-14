// SPDX-License-Identifier: MIT
// ЧТО:  выгрузка авторитетных фактов о прототипах SS14 в JSON.
// ЗАЧЕМ: GameDataScrounger сам резолвит parent/abstract; заменяет самописный YAML-граф.
// ЗАПУСК: только вручную, [Explicit]; в полный прогон не входит.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Content.IntegrationTests.Utility;
using NUnit.Framework;


namespace Content.IntegrationTests.Tests.Tools;

public sealed class PrototypeFactsDump
{
    private sealed record Row(string Status, int Count, string[] Ids);

    // Подтверждено: вывод 2.3 (Chemistry) + использования в тестах апстрима.
    private static readonly string[] Components =
    [
        "Item",                // канарейка: ScroungeByComponent доказал непустоту
        "MaterialReclaimer",   // канарейка: 4 сущности на пине 2d793c19
        "Solution",
        "SolutionManager",     // НЕ SolutionContainerManager — подтверждено обоими списками
        "ReagentGrinder",
        "ReagentDispenser",
        "ChemMaster",
        "HandheldGrinder",
        "Injector",
        "ReagentTank",
        "FitsInDispenser",
        "ReactionMixer",
        "PhysicalComposition",
        "Lathe",
    ];

    // ЗАПОЛНИТЬ из YAML `type:` (команда §3). KeyNotFound = absent, это данные.
    // Проверено по выводу якорного грепа (177 видов). KeyNotFound = absent, это данные.
    private static readonly string[] Kinds =
    [
        "entity",              // якорь: подтверждён исходником (Value: "entity")
        "reagent",
        "reaction",
        "material",
        "stack",
        "statusEffect",
        "flavor",
        "edible",
        "metamorphRecipe",
        "satiation",
        "satiationType",
        "metabolismStage",
        "metabolizerType",
        "mixingCategory",
        "reactiveGroup",
        "latheRecipe",
        "microwaveMealRecipe",
        "gas",
        "gasReaction",
        "job",
        "startingGear",
    ];

    [Test]
    [Explicit("Служебная выгрузка фактов, не проверка поведения")]
    [Description("Dumps prototype facts into kb/data/prototype-facts.json")]
    public void Dump()
    {
        Assert.That(GameDataScrounger.NoScrounging, Is.False,
            "NoScrounging=true → все выборки пустые, выгрузка бессмысленна");

        var comp  = Collect(Components, GameDataScrounger.EntitiesWithComponent);
        var kinds = Collect(Kinds,      GameDataScrounger.PrototypesOfKind);

        Assert.That(comp.Values.Sum(r => r.Count), Is.GreaterThan(0), "Все компоненты пусты");
        Assert.That(comp["Item"].Count, Is.GreaterThan(0),
            "Канарейка Item пуста — противоречит ScroungerTests.ScroungeByComponent");
        Assert.That(comp["MaterialReclaimer"].Count, Is.GreaterThan(0),
            "Канарейка MaterialReclaimer пуста");

        TestContext.Out.WriteLine(
            $"MaterialReclaimer = {comp["MaterialReclaimer"].Count} (на пине 2d793c19 ожидалось 4)");

        var root = Environment.GetEnvironmentVariable("KB_ROOT") ?? @"H:\AI";
        var dir  = Path.Combine(root, "kb", "data");
        Directory.CreateDirectory(dir);
        var outPath = Path.Combine(dir, "prototype-facts.json");
        var tmp     = outPath + ".tmp";

        var payload = new
        {
            generated_at = DateTimeOffset.UtcNow.ToString("o"),
            extractor    = "upstream-scrounger-v1",
            note         = "concrete prototypes only; abstract and IgnoredPrototypes excluded; parent inheritance resolved",
            components   = comp,
            kinds,
        };

        File.WriteAllText(tmp, JsonSerializer.Serialize(payload,
            new JsonSerializerOptions { WriteIndented = true }));
        File.Move(tmp, outPath, overwrite: true);

        TestContext.Out.WriteLine($"written: {outPath}");
        Assert.That(new FileInfo(outPath).Length, Is.GreaterThan(0));
    }

    private static Dictionary<string, Row> Collect(string[] names, Func<string, string[]> fetch)
    {
        var d = new Dictionary<string, Row>();
        foreach (var n in names)
        {
            try
            {
                var ids = fetch(n);
                d[n] = new Row("present", ids.Length, ids);
            }
            catch (KeyNotFoundException)
            {
                // Индекс содержит только компоненты конкретных прототипов.
                // Отсутствие ключа = «ни один конкретный прототип не несёт».
                d[n] = new Row("absent", 0, []);
            }
        }
        return d;
    }
}