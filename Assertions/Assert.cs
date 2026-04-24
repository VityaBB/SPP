using System;
using TestingFramework.Exceptions;

namespace TestingFramework.Assertions
{
    public static class Assert
    {
        public static void IsTrue(bool condition, string message = "")
        {
            if (!condition)
                throw new AssertionException($"Expected true, but was false. {message}");
        }

        public static void IsFalse(bool condition, string message = "")
        {
            if (condition)
                throw new AssertionException($"Expected false, but was true. {message}");
        }

        public static void AreEqual<T>(T expected, T actual, string message = "")
        {
            if (!Equals(expected, actual))
                throw new AssertionException($"Expected: {expected}, but was: {actual}. {message}");
        }

        public static void AreNotEqual<T>(T expected, T actual, string message = "")
        {
            if (Equals(expected, actual))
                throw new AssertionException($"Expected not equal, but both are {actual}. {message}");
        }

        public static void IsNull(object? obj, string message = "")
        {
            if (obj != null)
                throw new AssertionException($"Expected null, but was {obj}. {message}");
        }

        public static void IsNotNull(object? obj, string message = "")
        {
            if (obj == null)
                throw new AssertionException($"Expected not null, but was null. {message}");
        }

        public static void Throws<TException>(Action action, string message = "") where TException : Exception
        {
            try
            {
                action();
                throw new AssertionException($"Expected {typeof(TException).Name}, but no exception thrown. {message}");
            }
            catch (TException) { }
            catch (Exception ex)
            {
                throw new AssertionException($"Expected {typeof(TException).Name}, but got {ex.GetType().Name}. {message}");
            }
        }

        public static void GreaterThan(int a, int b, string message = "")
        {
            if (a <= b)
                throw new AssertionException($"Expected {a} > {b}. {message}");
        }

        public static void LessThan(int a, int b, string message = "")
        {
            if (a >= b)
                throw new AssertionException($"Expected {a} < {b}. {message}");
        }

        public static void IsType<T>(object obj, string message = "")
        {
            if (!(obj is T))
                throw new AssertionException($"Expected type {typeof(T).Name}, but was {obj.GetType().Name}. {message}");
        }
    }
}