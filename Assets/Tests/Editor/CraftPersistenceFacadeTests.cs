using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using CraftSystem.Core;
using CraftSystem.Patterns.Structural;

[TestFixture]
public class CraftPersistenceFacadeTests
{
    private sealed class FakeCraftRepository : ICraftRepository
    {
        public int SaveCallCount { get; private set; }
        public CraftResult LastResult { get; private set; }
        public long LastInferenceMs { get; private set; }
        public float LastFps { get; private set; }

        public Task SaveCraftAsync(List<ItemData> ingredients, CraftResult result, long inferenceMs, float currentFps)
        {
            SaveCallCount++;
            LastResult = result;
            LastInferenceMs = inferenceMs;
            LastFps = currentFps;
            return Task.CompletedTask;
        }

        public Task<List<CraftResult>> GetRecentCraftsAsync(int count)
        {
            return Task.FromResult(new List<CraftResult>());
        }
    }

    [Test]
    public async Task SaveCraftSessionAsync_DelegatesToRepositoryOnce()
    {
        // Arrange
        var repoFake = new FakeCraftRepository();
        var facade = new CraftPersistenceFacade(repoFake);
        var ingredients = new List<ItemData> { new ItemData("1", "Камень", 1, new List<string>()) };
        var craftResult = new CraftResult("Булыжник", 1, "Тест", new List<string>(), false);

        // Act
        await facade.SaveCraftSessionAsync(ingredients, craftResult, 120, 60f);

        // Assert
        Assert.That(repoFake.SaveCallCount, Is.EqualTo(1));
        Assert.That(repoFake.LastResult.ItemName, Is.EqualTo("Булыжник"));
        Assert.That(repoFake.LastInferenceMs, Is.EqualTo(120));
        Assert.That(repoFake.LastFps, Is.EqualTo(60f));
    }
}