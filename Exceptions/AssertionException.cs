using System;

namespace TestingFramework.Exceptions
{
    public class AssertionException : Exception
    {
        public AssertionException(string message) : base(message) { }
    }
}