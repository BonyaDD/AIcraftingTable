using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using CraftSystem.Core;
using CraftSystem.Patterns.Behavioral;

[TestFixture]
public class CraftStrategyTests
{
    [Test]
    public async Task StandardStrategy_CalculatesHigherTierThanAverage()
    {
        // Arrange
        var strategy = ScriptableObject.CreateInstance<StandardCraftStrategySO>();
        var ingredients = new List<ItemData>
        {
            new ItemData("1", "Меч", 2, new List<string>()),
            new ItemData("2", "Клык", 4, new List<string>())
        };

        // Act
        CraftResult result = await strategy.GenerateCraftAsync(ingredients, CancellationToken.None);

        // Assert
        Assert.That(result.Tier, Is.EqualTo(4)); // средний тир 3 + 1
        Assert.That(result.ItemName, Is.EqualTo("Ледяной Клинок"));

        Object.DestroyImmediate(strategy);
    }

    [Test]
    public async Task HardcoreStrategy_CombinesIngredientNames_AndSetsTier5()
    {
        // Arrange
        var strategy = ScriptableObject.CreateInstance<HardcoreCraftStrategySO>();
        var ingredients = new List<ItemData>
        {
            new ItemData("1", "Руда", 1, new List<string>()),
            new ItemData("2", "Руна", 3, new List<string>())
        };

        // Act
        CraftResult result = await strategy.GenerateCraftAsync(ingredients, CancellationToken.None);

        // Assert
        Assert.That(result.Tier, Is.EqualTo(5));
        Assert.That(result.ItemName, Does.Contain("Руда").And.Contain("Руна"));

        Object.DestroyImmediate(strategy);
    }
}