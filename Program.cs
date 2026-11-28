using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace PARP_LR4_CSharp
{
    internal static class Program
    {
        private const double PI = 3.141592653589793;

        // https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch.gettimestamp
        private static double GetMinTime(Action f, int repeat = 20)
        {
            double best = 1.0e9;

            for (int i = 0; i < repeat; i++)
            {
                long start = Stopwatch.GetTimestamp();
                f();
                long finish = Stopwatch.GetTimestamp();
                double t = (finish - start) / (double)Stopwatch.Frequency;

                if (t < best)
                {
                    best = t;
                }
            }

            return best;
        }

        private static int CorrectDigits(double pi)
        {
            double err = Math.Abs(pi - PI);

            if (err == 0)
            {
                return 15;
            }

            int digits = (int)Math.Floor(-Math.Log10(err));

            return digits < 0 ? 0 : digits;
        }

        // https://learn.microsoft.com/en-us/dotnet/standard/base-types/custom-numeric-format-strings
        private static void PrintPi(string name, double pi, double t)
        {
            Console.WriteLine(
                $"{name}pi = {pi:F15}" +
                $"   error = {Math.Abs(pi - PI):0.000e+00}" +
                $"   digits = {CorrectDigits(pi)}" +
                $"   time = {t * 1000000:F3} mcs");
        }

        // Task 1
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        private static void TestTask1()
        {
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.for
            // https://learn.microsoft.com/en-us/dotnet/api/system.environment.currentmanagedthreadid
            var ids = new ConcurrentDictionary<int, bool>();

            Parallel.For(0, 1000, i =>
            {
                ids[Environment.CurrentManagedThreadId] = true;
                Thread.SpinWait(10000);
            });

            Console.WriteLine($"Parallel.For used threads = {ids.Count}");

            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getminthreads
            // https://learn.microsoft.com/en-us/dotnet/api/system.threading.threadpool.getmaxthreads
            ThreadPool.GetMinThreads(out int minWorker, out _);
            ThreadPool.GetMaxThreads(out int maxWorker, out _);

            Console.WriteLine($"ThreadPool worker threads: min = {minWorker}, max = {maxWorker}");
        }

        // Task 2
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        private static void TestTask2()
        {
            // https://learn.microsoft.com/en-us/dotnet/api/system.environment.getenvironmentvariable
            int countOs = int.Parse(Environment.GetEnvironmentVariable("NUMBER_OF_PROCESSORS"));
            Console.WriteLine($"NUMBER_OF_PROCESSORS = {countOs}");

            // https://learn.microsoft.com/en-us/dotnet/api/system.environment.processorcount
            int count = Environment.ProcessorCount;
            Console.WriteLine($"Environment.ProcessorCount = {count}");

            Console.WriteLine(countOs == count ? "values are equal" : "values are different");
        }

        // Task 3
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        // https://en.wikipedia.org/wiki/Pi#Infinite_series
        private static double CalcPiNilakantha(int n)
        {
            double s = 0;

            for (int k = 1; k <= n; k++)
            {
                double d = 2.0 * k;
                double t = 4.0 / (d * (d + 1) * (d + 2));

                s += (k % 2 == 1) ? t : -t;
            }

            return 3 + s;
        }

        // https://en.wikipedia.org/wiki/Wallis_product
        private static double CalcPiWallis(int n)
        {
            double p = 1;

            for (int k = 1; k <= n; k++)
            {
                double d = 4.0 * k * k;
                p *= d / (d - 1);
            }

            return 2 * p;
        }

        // https://en.wikipedia.org/wiki/Basel_problem
        private static double CalcPiEuler(int n)
        {
            double s = 0;

            for (int k = 1; k <= n; k++)
            {
                s += 1.0 / ((double)k * k);
            }

            return Math.Sqrt(6 * s);
        }

        private static int FindIterations(Func<int, double> f, double eps)
        {
            int hi = 1;

            while (Math.Abs(f(hi) - PI) >= eps)
            {
                hi *= 2;
            }

            int lo = hi / 2;
            while (hi - lo > 1)
            {
                int mid = lo + (hi - lo) / 2;
                if (Math.Abs(f(mid) - PI) < eps)
                {
                    hi = mid;
                }
                else
                {
                    lo = mid;
                }
            }

            return hi;
        }

        private static double GetCallTime(Func<int, double> f, int n)
        {
            int calls = 1 + 1000000 / n;
            double r = 0;

            double t = GetMinTime(() =>
            {
                for (int i = 0; i < calls; i++)
                {
                    r += f(n);
                }
            }, 5);

            return t / calls;
        }

        private const int nMethods = 3;
        private static readonly string[] methodNames = { "Nilakantha: ", "Wallis:     ", "Euler:      " };
        private static readonly string[] shortNames = { "Nilakantha", "Wallis", "Euler" };
        private static readonly Func<int, double>[] methods = { CalcPiNilakantha, CalcPiWallis, CalcPiEuler };
        private static readonly int[] opsPerIter = { 7, 5, 3 };

        private const int nEps = 3;
        private static readonly double[] epsList = { 1e-3, 1e-5, 1e-7 };
        private static readonly int[,] iters = new int[nMethods, nEps];
        private static readonly double[,] times = new double[nMethods, nEps];

        private static void TestTask3()
        {
            for (int e = 0; e < nEps; e++)
            {
                Console.WriteLine($"eps = {epsList[e]:0e+00}");
                for (int m = 0; m < nMethods; m++)
                {
                    int n = FindIterations(methods[m], epsList[e]);
                    double t = GetCallTime(methods[m], n);
                    iters[m, e] = n;
                    times[m, e] = t;

                    Console.Write($"  {methodNames[m]}n = {n,8}");
                    PrintPi("   ", methods[m](n), t);
                }
            }
        }

        // Task 4
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        private static void TestTask4()
        {
            const int e = nEps - 1;
            int best = 0;
            double bestOps = 1.0e18;

            Console.WriteLine($"eps = {epsList[e]:0e+00}");
            for (int m = 0; m < nMethods; m++)
            {
                double ops = (double)iters[m, e] * opsPerIter[m];
                double growth = (double)iters[m, e] / iters[m, e - 1];

                Console.WriteLine(
                    $"  {methodNames[m]}n = {iters[m, e],8}" +
                    $"   ops = {ops,10:F0}" +
                    $"   n growth (eps / 100) = {growth,6:F1}" +
                    $"   time = {times[m, e] * 1000000:F3} mcs");

                if (ops < bestOps)
                {
                    bestOps = ops;
                    best = m;
                }
            }
            Console.WriteLine($"best: {shortNames[best]}");
        }

        // Task 5
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        // https://learn.microsoft.com/en-us/dotnet/api/system.double
        private static void TestTask5()
        {
            const int maxN = 10000000;
            double s = 0;
            double prev = 3;
            int lastChange = 0;
            int nextPrint = 10;

            for (int k = 1; k <= maxN; k++)
            {
                double d = 2.0 * k;
                double t = 4.0 / (d * (d + 1) * (d + 2));
                s += (k % 2 == 1) ? t : -t;

                if (3 + s != prev)
                {
                    lastChange = k;
                }

                prev = 3 + s;

                if (k == nextPrint)
                {
                    Console.WriteLine(
                        $"n = {k,9}" +
                        $"   pi = {3 + s:F15}" +
                        $"   error = {Math.Abs(3 + s - PI):0.000e+00}" +
                        $"   digits = {CorrectDigits(3 + s)}");
                    nextPrint *= 10;
                }
            }

            Console.WriteLine($"value does not change after n = {lastChange}");
            maxPrecN = lastChange;
        }

        // Task 6
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        private static int maxPrecN = 0;
        private static int nCores = Environment.ProcessorCount;

        private static double NilakanthaPart(int from, int to)
        {
            double s = 0;

            for (int k = from; k < to; k++)
            {
                double d = 2.0 * k;
                double t = 4.0 / (d * (d + 1) * (d + 2));

                s += (k % 2 == 1) ? t : -t;
            }

            return s;
        }

        // https://learn.microsoft.com/en-us/dotnet/api/system.threading.thread
        private static double CalcPiThreads(int n, int nThreads)
        {
            var sums = new double[nThreads];
            var threads = new Thread[nThreads];
            int chunk = n / nThreads;

            for (int i = 0; i < nThreads; i++)
            {
                int id = i;
                int from = 1 + i * chunk;
                int to = (i == nThreads - 1) ? n + 1 : from + chunk;

                threads[i] = new Thread(() => sums[id] = NilakanthaPart(from, to));
                threads[i].Start();
            }

            double s = 0;
            for (int i = 0; i < nThreads; i++)
            {
                threads[i].Join();
                s += sums[i];
            }

            return 3 + s;
        }

        private struct Result
        {
            public double Pi;
            public double Time;
        }

        private static double sink;

        private static Result Measure(Func<int, double> calcPi, int n)
        {
            double pi = 0;
            int repeat = n >= 10000000 ? 3 : 20;

            double time = GetMinTime(() => pi = calcPi(n), repeat);
            sink += pi;

            return new Result { Pi = pi, Time = time };
        }

        private static Result RunSequential(int n)
        {
            return Measure(CalcPiNilakantha, n);
        }

        private static Result RunThreads(int n)
        {
            return Measure(m => CalcPiThreads(m, nCores), n);
        }

        private static void TestTask6()
        {
            Result seq = RunSequential(maxPrecN);
            Result thr = RunThreads(maxPrecN);

            Console.WriteLine($"threads = {nCores}   n = {maxPrecN}");
            PrintPi("sequential: ", seq.Pi, seq.Time);
            PrintPi("threads:    ", thr.Pi, thr.Time);
        }

        // Task 8
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        // https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.for
        private static double CalcPiTpl(int n, int nThreads)
        {
            var sums = new double[nThreads];
            int chunk = n / nThreads;
            var options = new ParallelOptions { MaxDegreeOfParallelism = nThreads };

            Parallel.For(0, nThreads, options, i =>
            {
                int from = 1 + i * chunk;
                int to = (i == nThreads - 1) ? n + 1 : from + chunk;
                sums[i] = NilakanthaPart(from, to);
            });

            double s = 0;
            for (int i = 0; i < nThreads; i++)
            {
                s += sums[i];
            }

            return 3 + s;
        }

        private static Result RunTpl(int n)
        {
            return Measure(m => CalcPiTpl(m, nCores), n);
        }

        private static void TestTask8()
        {
            Result seq = RunSequential(maxPrecN);
            Result tpl = RunTpl(maxPrecN);

            Console.WriteLine($"threads = {nCores}   n = {maxPrecN}");
            PrintPi("sequential: ", seq.Pi, seq.Time);
            PrintPi("tpl:        ", tpl.Pi, tpl.Time);
        }

        // Task 9
        //-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
        private static void TestTask9()
        {
            int[] sizes = { maxPrecN, 1000000, 10000000, 100000000 };

            Console.WriteLine("        n   speedup threads   speedup tpl");
            foreach (int n in sizes)
            {
                double seqTime = RunSequential(n).Time;
                double thrTime = RunThreads(n).Time;
                double tplTime = RunTpl(n).Time;

                Console.WriteLine($"{n,9}{seqTime / thrTime,18:F2}{seqTime / tplTime,14:F2}");
            }
        }

        private static void Main()
        {
            Console.WriteLine("Task 1 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask1();

            Console.WriteLine("\nTask 2 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask2();

            Console.WriteLine("\nTask 3 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask3();

            Console.WriteLine("\nTask 4 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask4();

            Console.WriteLine("\nTask 5 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask5();

            Console.WriteLine("\nTask 6 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask6();

            Console.WriteLine("\nTask 8 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask8();

            Console.WriteLine("\nTask 9 -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            TestTask9();

            Console.WriteLine();
            if (!Console.IsInputRedirected)
            {
                Console.ReadKey();
            }
        }
    }
}