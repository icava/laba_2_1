using System;

namespace MultiThreading_Lab1{
    class Program{
        static void Main(string[] args){
            Console.WriteLine("1 - Задание 2.1.1");
            Console.WriteLine("2 - Задание 2.1.2");
            Console.Write("Впишите 1 или 2: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1"){
                Task1.Start();
            }
            else if (choice == "2"){
                Task2.Start();
            }
            else{
                Console.WriteLine("Неверный ввод.");
            }

            Console.ReadLine();
        }
    }
}