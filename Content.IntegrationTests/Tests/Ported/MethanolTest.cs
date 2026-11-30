/*Header for ported files. Fill every {placeholder}; keep the SPDX line first so the
licence is machine-readable.

C# / .cs
--------
// SPDX-License-Identifier: AGPL-3.0-only
// Ported from tgstation/tgstation: {upstream_path}
// Copyright (c) /tg/station contributors (AGPL-3.0)
// Ported by {author}, {date}. Distributed under the GNU Affero General Public License
// v3.0; see LICENSE and NOTICE at the repository root.

YAML / .yml / .json (prototypes, resources)
-------------------------------------------
# SPDX-License-Identifier: AGPL-3.0-only
# Ported from tgstation/tgstation: {upstream_path}
# Copyright (c) /tg/station contributors (AGPL-3.0)
# Distributed under the GNU Affero General Public License v3.0; see LICENSE and NOTICE.

Rules
-----
- A file that merges ported and original logic is AGPL-3.0 as a whole: mark it AGPL and drop
  the MIT header. Splitting is preferred over merging.
- {upstream_path} is the path in tgstation at the commit the port was taken from; put that
  commit in the port commit message.
- Never ship a ported file without the header, even if the body is heavily rewritten.
*/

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
