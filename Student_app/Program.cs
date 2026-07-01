using System;
using System.Collections.Generic;

class Program
{
    static List<string> students = new List<string>();
    static List<int> grades = new List<int>();

    static string username = "admin";
    static string password = "1234";

    static void Main()
    {
        Login();

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(" STUDENT MANAGER APP");

            Console.ResetColor();

            Console.WriteLine("1. Shto Student");
            Console.WriteLine("2. Fshi Student");
            Console.WriteLine("3. Kerko Student");
            Console.WriteLine("4. Shfaq Studentet");
            Console.WriteLine("5. Dil");

            Console.Write("\nZgjidh opsionin: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddStudent();
                    break;

                case 2:
                    DeleteStudent();
                    break;

                case 3:
                    SearchStudent();
                    break;

                case 4:
                    ShowStudents();
                    break;

                case 5:
                    running = false;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nProgrami u mbyll!");
                    Console.ResetColor();

                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opsion i pavlefshem!");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nShtyp ENTER...");
                 Console.ReadLine();
        }
    }

    static void Login()
    {
        bool loggedIn = false;

        while (!loggedIn)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("          LOGIN          ");

            Console.ResetColor();

            Console.Write("Username: ");
            string user = Console.ReadLine();

            Console.Write("Password: ");
            string pass = Console.ReadLine();

            if (user == username && pass == password)
            {
                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("\nLogin i suksesshem!");

                Console.ResetColor();

                loggedIn = true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("\nUsername ose password gabim!");

                Console.ResetColor();
            }

            Console.WriteLine("\nShtyp ENTER...");
            Console.ReadLine();
        }
    }

    static void AddStudent()
    {
        Console.Clear();

        Console.Write("Shkruaj emrin e studentit: ");
        string name = Console.ReadLine();

        Console.Write("Shkruaj noten: ");
        int grade = int.Parse(Console.ReadLine());

        students.Add(name);
        grades.Add(grade);

        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine("\nStudenti u shtua me sukses!");

        Console.ResetColor();
    }

    static void DeleteStudent()
    {
        Console.Clear();

        Console.Write("Shkruaj emrin per ta fshire: ");
        string name = Console.ReadLine();

        int index = students.IndexOf(name);

        if (index != -1)
        {
            students.RemoveAt(index);
            grades.RemoveAt(index);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\nStudenti u fshi!");

            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("\nStudenti nuk ekziston!");

            Console.ResetColor();
        }
    }

    static void SearchStudent()
    {
        Console.Clear();

        Console.Write("Kerko studentin: ");
        string name = Console.ReadLine();

        int index = students.IndexOf(name);

        if (index != -1)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\nStudenti u gjet!");
            Console.WriteLine("Nota: " + grades[index]);

            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("\nStudenti nuk u gjet!");

               
        }
    }

    static void ShowStudents()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("   LISTA E STUDENTEVE    ");

        Console.ResetColor();

        if (students.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Nuk ka studente!");

            Console.ResetColor();
        }
        else
        {
            for (int i = 0; i < students.Count; i++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine(
                    (i + 1) + ". " +
                    students[i] +
                    " - Nota: " +
                    grades[i]);

                Console.ResetColor();
            }
        }
    }
}