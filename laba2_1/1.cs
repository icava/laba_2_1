using System;
using System.Threading;
using System.Diagnostics;
using System.Collections.Generic;

namespace MultiThreading_Lab1
{
    public static class Task1
    {
        static int totalPrimeCount = 0;
        static object monitorLock = new object();
        static Mutex MutLock = new Mutex();
        static Semaphore semaphoreLock = new Semaphore(1, 1);

        static int threadCount = 4;
        static int mNum = 10000;

        public static void Start()
        {
            Run("Monitor", RunMonitor);
            Run("Mut", RunMut);
            Run("Semaphore", RunSemaphore);
        }

        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        static void Run(string title, Action versionMethod)
        {
            totalPrimeCount = 0;
            Console.WriteLine("Запуск:");

            Stopwatch sw = Stopwatch.StartNew();
            versionMethod();
            sw.Stop();

            Console.WriteLine($"Всего простых чисел: {totalPrimeCount}");
            Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс\n");
        }

        static void RunMonitor()
        {
            List<Thread> threads = new List<Thread>();
            int range = mNum / threadCount;

            for (int i = 0; i < threadCount; i++)
            {
                int threadId = i + 1;
                int start = i * range + 1;
                int end = (i + 1) * range;

                Thread t = new Thread(() => CheckPrimesMonitor(threadId, start, end));
                threads.Add(t);
                t.Start();
            }

            foreach (var t in threads) t.Join();
        }

        static void CheckPrimesMonitor(int threadId, int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine($"Поток {threadId} проверяет число {i}");
                if (IsPrime(i))
                {
                    lock (monitorLock)
                    {
                        totalPrimeCount++;
                    }
                }
            }
        }

        static void RunMut()
        {
            List<Thread> threads = new List<Thread>();
            int range = mNum / threadCount;

            for (int i = 0; i < threadCount; i++)
            {
                int threadId = i + 1;
                int start = i * range + 1;
                int end = (i + 1) * range;

                Thread t = new Thread(() => CheckPrimesMut(threadId, start, end));
                threads.Add(t);
                t.Start();
            }

            foreach (var t in threads) t.Join();
        }

        static void CheckPrimesMut(int threadId, int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine($"Поток {threadId} проверяет число {i}");
                if (IsPrime(i))
                {
                    MutLock.WaitOne();
                    totalPrimeCount++;
                    MutLock.ReleaseMutex();
                }
            }
        }

        static void RunSemaphore()
        {
            List<Thread> threads = new List<Thread>();
            int range = mNum / threadCount;

            for (int i = 0; i < threadCount; i++)
            {
                int threadId = i + 1;
                int start = i * range + 1;
                int end = (i + 1) * range;

                Thread t = new Thread(() => CheckPrimesSemaphore(threadId, start, end));
                threads.Add(t);
                t.Start();
            }

            foreach (var t in threads) t.Join();
        }

        static void CheckPrimesSemaphore(int threadId, int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine($"Поток {threadId} проверяет число {i}");
                if (IsPrime(i))
                {
                    semaphoreLock.WaitOne();
                    totalPrimeCount++;
                    semaphoreLock.Release();
                }
            }
        }
    }
}