using System;
using System.IO;
using System.Linq;
using System.Reflection;
using TestingFramework.Runner;

namespace TestLoader
{
    class Program
    {
        static void Main(string[] args)
        {
            string testAssemblyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UnitTests.dll");
            if (!File.Exists(testAssemblyPath))
            {
                Console.WriteLine("UnitTests.dll not found. Make sure UnitTests project is built.");
                return;
            }

            var assembly = Assembly.LoadFrom(testAssemblyPath);
            var runner = new TestRunner();
            var results = runner.RunTests(assembly);

            Console.WriteLine("\n===== TEST RESULTS =====");
            int passed = 0;
            foreach (var res in results)
            {
                Console.WriteLine($"{res.TestName}: {(res.Passed ? "✓ PASS" : "✗ FAIL")} - {res.DurationMs:F2} ms");
                if (!res.Passed)
                    Console.WriteLine($"    Error: {res.ErrorMessage}");
                else
                    passed++;
            }
            Console.WriteLine($"\nTotal: {passed}/{results.Count} passed");

            File.WriteAllLines("test_results.txt", results.Select(r =>
                $"{r.TestName}: {(r.Passed ? "PASS" : "FAIL")} - {r.ErrorMessage ?? ""}"));
        }
    }
}