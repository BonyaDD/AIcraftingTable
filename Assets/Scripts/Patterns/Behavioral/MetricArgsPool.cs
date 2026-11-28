using System.Collections.Generic;
using CraftSystem.Data;

namespace CraftSystem.Patterns.Optimization
{
    public static class MetricEntityPool
    {
        private static readonly Stack<InferenceMetricEntity> _pool = new();

        public static InferenceMetricEntity Get()
        {
            return _pool.Count > 0 ? _pool.Pop() : new InferenceMetricEntity();
        }

        public static void Return(InferenceMetricEntity entity)
        {
            entity.Id = 0;
            entity.InferenceMs = 0;
            entity.CurrentFps = 0;
            _pool.Push(entity);
        }
    }
}