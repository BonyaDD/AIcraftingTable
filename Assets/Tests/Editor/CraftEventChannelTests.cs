using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using CraftSystem.Core;
using CraftSystem.Patterns.Behavioral;

[TestFixture]
public class CraftEventChannelTests
{
    [Test]
    public void RaiseEvent_NotifiesSubscribedListenerWithPayload()
    {
        // Arrange
        var channel = ScriptableObject.CreateInstance<CraftEventChannelSO>();
        CraftCompletedEventArgs receivedArgs = default;
        int callCount = 0;

        channel.OnEventRaised += args =>
        {
            callCount++;
            receivedArgs = args;
        };

        var expectedResult = new CraftResult("Клинок", 2, "Острый", new List<string>(), false);

        // Act
        channel.RaiseEvent(new CraftCompletedEventArgs
        {
            Result = expectedResult,
            InferenceMs = 50,
            CurrentFps = 60f
        });

        // Assert
        Assert.That(callCount, Is.EqualTo(1));
        Assert.That(receivedArgs.Result.ItemName, Is.EqualTo("Клинок"));
        Assert.That(receivedArgs.InferenceMs, Is.EqualTo(50));

        Object.DestroyImmediate(channel);
    }
}