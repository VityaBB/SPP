using System;

namespace TestingFramework.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class TestMethodAttribute : Attribute
    {
        public string? Description { get; set; }
        public TestMethodAttribute() { }
        public TestMethodAttribute(string description) => Description = description;
    }
}