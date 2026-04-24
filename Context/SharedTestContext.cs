using System;
using System.Collections.Concurrent;

namespace TestingFramework.Context
{
    public static class SharedTestContext
    {
        private static readonly ConcurrentDictionary<string, object> _sharedData = new();

        public static void Set(string key, object value) => _sharedData[key] = value;
        public static T Get<T>(string key) => (T)_sharedData[key];
        public static bool Contains(string key) => _sharedData.ContainsKey(key);
        public static void Clear() => _sharedData.Clear();
    }
}