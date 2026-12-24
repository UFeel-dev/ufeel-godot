#nullable enable

#if UFEEL_TESTS
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Godot;

namespace UFeel.Tests
{
    public sealed partial class TestRunner : Node
    {
        public static TestRunner Current { get; private set; } = null!;

        public override async void _Ready()
        {
            Current = this;
            string suite = OS.GetCmdlineUserArgs().Single(argument => !argument.StartsWith('-'));
            Type type = typeof(TestRunner).Assembly.GetType($"UFeel.Tests.{suite}", throwOnError: true)!;
            int failed = 0;
            MethodInfo[] tests = type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
            foreach (MethodInfo test in tests)
            {
                Stopwatch watch = Stopwatch.StartNew();
                try
                {
                    if (test.Invoke(null, null) is Task running)
                        await running.WaitAsync(TimeSpan.FromSeconds(60));

                    Console.WriteLine($"[pass] {suite}.{test.Name} ({watch.ElapsedMilliseconds} ms)");
                }
                catch (Exception exception)
                {
                    failed++;
                    Exception cause = (exception as TargetInvocationException)?.InnerException ?? exception;
                    Console.WriteLine($"[FAIL] {suite}.{test.Name}: {cause}");
                }
            }

            Console.WriteLine($"{suite}: {tests.Length - failed} passed, {failed} failed");
            GetTree().Quit(failed == 0 && tests.Length > 0 ? 0 : 1);
        }
    }
}
#endif
