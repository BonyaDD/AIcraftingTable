using System;
using System.Collections.Generic;
using CraftSystem.Core;
using UnityEngine;

namespace CraftSystem.Patterns.Behavioral
{
    public struct CraftCompletedEventArgs
    {
        public List<ItemData> Ingredients;
        public CraftResult Result;
        public long InferenceMs;
        public float CurrentFps;
    }

    [CreateAssetMenu(fileName = "OnCraftCompletedChannel", menuName = "CraftSystem/Events/Craft Completed Channel")]
    public class CraftEventChannelSO : ScriptableObject
    {
        public event Action<CraftCompletedEventArgs> OnEventRaised;

        public void RaiseEvent(CraftCompletedEventArgs args)
        {
            OnEventRaised?.Invoke(args);
        }
    }
}