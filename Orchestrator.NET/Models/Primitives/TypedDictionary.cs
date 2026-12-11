using System;
using System.Collections.Generic;

namespace Orchestrator.NET.Models.Primitives
{
    public class TypedDictionary<TBase>
        : Dictionary<Type, TBase> where TBase : class
    {
        public void Add<T>(T value) where T : TBase
            => Add(value.GetType(), value);

        public T? Get<T>() where T : TBase
            => TryGetValue(typeof(T), out var value)
                ? (T)value
                : default;

        public bool Has<T>() where T : TBase
            => ContainsKey(typeof(T));
    }
}