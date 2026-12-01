using System;
using System.Collections.Generic;

namespace TeamGitLab
{
    class Program
    {
        static List<string> students = new List<string>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("=== СИСТЕМА УЧЕТА СТУДЕНТОВ ===");
                Console.WriteLine("1. Добавить студента");
                Console.WriteLine("2. Показать список студентов");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;

                    case "2":
                        ShowStudents();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void AddStudent()
        {
            Console.Write("Введите ФИО студента: ");
            string name = Console.ReadLine();

            students.Add(name);

            Console.WriteLine($"Студент {name} успешно добавлен!");
        }

        static void ShowStudents()
        {
            Console.WriteLine("Функция еще не реализована.");
        }
    }
}