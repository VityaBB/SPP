using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using TestingFramework.Attributes;
using TestingFramework.Exceptions;
using TestingFramework.Context;

namespace TestingFramework.Runner
{
    public class TestResult
    {
        public string TestName { get; set; } = "";
        public bool Passed { get; set; }
        public string? ErrorMessage { get; set; }
        public double DurationMs { get; set; }
    }

    public class TestRunner
    {
        public List<TestResult> RunTests(Assembly assembly)
        {
            var results = new List<TestResult>();
            var testClasses = assembly.GetTypes()
                .Where(t => t.GetCustomAttribute<TestClassAttribute>() != null);

            foreach (var testClass in testClasses)
            {
                var isShared = testClass.GetCustomAttribute<SharedContextAttribute>() != null;
                object? instance = null;
                if (isShared)
                    instance = Activator.CreateInstance(testClass);

                var methods = testClass.GetMethods()
                    .Where(m => m.GetCustomAttribute<TestMethodAttribute>() != null);

                foreach (var method in methods)
                {
                    if (!isShared)
                        instance = Activator.CreateInstance(testClass);

                    var beforeEach = testClass.GetMethods()
                        .FirstOrDefault(m => m.GetCustomAttribute<BeforeEachAttribute>() != null);
                    var afterEach = testClass.GetMethods()
                        .FirstOrDefault(m => m.GetCustomAttribute<AfterEachAttribute>() != null);

                    var result = new TestResult { TestName = $"{testClass.Name}.{method.Name}" };
                    var start = DateTime.Now;

                    try
                    {
                        beforeEach?.Invoke(instance, null);

                        if (method.ReturnType == typeof(Task))
                            ((Task)method.Invoke(instance, null)!).GetAwaiter().GetResult();
                        else
                            method.Invoke(instance, null);

                        afterEach?.Invoke(instance, null);
                        result.Passed = true;
                    }
                    catch (Exception ex)
                    {
                        var inner = ex.InnerException ?? ex;
                        result.Passed = false;
                        result.ErrorMessage = inner.Message;
                    }
                    finally
                    {
                        result.DurationMs = (DateTime.Now - start).TotalMilliseconds;
                        results.Add(result);
                    }
                }

                if (isShared && instance is IDisposable disposable)
                    disposable.Dispose();
                else if (!isShared)
                    SharedTestContext.Clear();
            }
            return results;
        }
    }
}