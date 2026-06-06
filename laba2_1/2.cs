using System;
using System.Threading;
using System.Diagnostics;
using System.Collections.Generic;

namespace MultiThreading_Lab1{
    class LogEntry{
        public int SetIndex { get; set; }
        public int Sum { get; set; }
        public int ThreadId { get; set; }
    }

    public static class Task2{
        static List<List<int>> NumberSets = new List<List<int>>();
        static List<LogEntry> generalLog = new List<LogEntry>();

        static object monitorLock = new object();
        static Mutex mutexLock = new Mutex();
        static Semaphore semaphoreLock = new Semaphore(3, 3);

        static int grandTotalSum = 0;

        public static void Start(){
            NumberSets.Clear();
            generalLog.Clear();
            grandTotalSum = 0;

            GenerateSets();

            List<Thread> threads = new List<Thread>();
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < NumberSets.Count; i++){
                int setIndex = i;
                Thread t = new Thread(() => ProcessSet(setIndex));
                threads.Add(t);
                t.Start();
            }

            foreach (var t in threads) t.Join();
            sw.Stop();

            foreach (var log in generalLog){
                Console.WriteLine($"Набор {log.SetIndex + 1}: Сумма = {log.Sum} (Поток {log.ThreadId})");
            }

            Console.WriteLine($"\nОбщий итог: {grandTotalSum}");
            Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
        }

        static void GenerateSets(){
            Random rand = new Random(42);

            for (int i = 0; i < 15; i++)
            {
                List<int> currentSet = new List<int>();
                for (int j = 0; j < 100; j++)
                {
                    currentSet.Add(rand.Next(1, 101));
                }
                NumberSets.Add(currentSet);
            }
        }

        static void ProcessSet(int setIndex) {
            semaphoreLock.WaitOne();

            int currentThreadId = Thread.CurrentThread.ManagedThreadId;
            int currentSetSum = 0;

            foreach (int num in NumberSets[setIndex]){
                currentSetSum += num;
            }

            lock (monitorLock){
                generalLog.Add(new LogEntry{
                    SetIndex = setIndex,
                    Sum = currentSetSum,
                    ThreadId = currentThreadId
                });
            }

            mutexLock.WaitOne();
            grandTotalSum += currentSetSum;
            mutexLock.ReleaseMutex();

            semaphoreLock.Release();
        }
    }
}