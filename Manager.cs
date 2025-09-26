using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassroomManager2
{
    internal class Manager
    {
        public static void AddStudent(List<Student> students)
        {
            Console.Write("Write student name: ");
            string name = Console.ReadLine();
            Console.Write("What is your programering level: ");
            int level = int.Parse(Console.ReadLine());

            Student studentToAdd = new Student { Name = name, ProgrameringLevel = level, närvaro = false, tools = new List<Tools>()};

            students.Add(studentToAdd);
            Console.WriteLine($"student name:{name} added to the list ");
        }   

        public static void TakeAttendance(List<Student> students)
        {
            if (students.Count==0)
            {
                Console.WriteLine("There is no student in the list");
                return;
            }

            string present = "";
            for (int i = 0; i<students.Count; i++)
            {
                Console.WriteLine($"{i+1}. {students[i].Name}. is present: (yes/no)");
                present= Console.ReadLine();
                if (present == "yes" || present=="Yes" || present == "YES")
                {
                    students[i].närvaro=true;
                }
            }
            Console.WriteLine("The list is update press any key to continue)");
            Console.ReadKey();
        }

        public static void RunLessons(List<Student> students, Tools[] tools )
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No one is in the class pres any key to continue");
                Console.ReadKey();
                return;
            }
            Console.WriteLine("Choose one of the lessons for the day:");
            for (int i = 0; i<tools.Length; i++)
            {
                Console.WriteLine($"[{i+1}]. {tools[i].Name} - Program svårigheter: {tools[i].SvårighetsGrad}");
            }

            int chose = int.Parse(Console.ReadLine());
            Tools ChosenToll = tools[chose - 1];
            int presentcounter = 0;

            foreach (Student s in students)
            {
                if (s.närvaro)
                {
                    presentcounter++;
                    s.ProgrameringLevel += 10;
                    s.AddTool(ChosenToll);
                }
            }

            if (presentcounter>0)
            {
                Console.Write($"Lecture is finied on {ChosenToll.Name}. and All student har updated");
                
            }
            else
            {
                Console.WriteLine("No student attendens");
            }
                Console.WriteLine("press any key to continue");
                Console.ReadKey();

        }

        public static void ShowClassList(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No one is in the List");
                return;
            }
            Console.WriteLine("==Class List==");
            for (int i = 0; i<students.Count; i++)
            {
                Console.WriteLine($"[{i+1}]-{students[i].Name} | Programering Level:{students[i].ProgrameringLevel}/100 | present:{students[i].närvaro}");
            }
            Console.WriteLine("Pres any key to continue");
            Console.ReadKey();
        }

        public static void ShowStudentsDetails(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No student in the lest");
            }

            Console.WriteLine("Chose the student ");
            for (int i=0; i<students.Count; i++)
            {
                Console.WriteLine($"[{i+1}] {students[i].Name}");
            }

            int chose = int.Parse(Console.ReadLine());
            Student s = students[chose - 1];

            Console.WriteLine("Student Details");
            Console.WriteLine($"Name: {s.Name}\nProgrameringleve: {s.ProgrameringLevel}\nTools:");

            if (s.tools.Count==0)
            {
                Console.WriteLine("No tools yet");
            }
            else
            {
                foreach (Tools t in s.tools)
                {
                    Console.WriteLine($"Program Nammn:{t.Name} - Svårighet: {t.SvårighetsGrad}");
                }
            }

            Console.WriteLine("press any key to continue");
            Console.ReadKey();
        }

        public static void ResetAttendencList(List<Student> students)
        {
            if (students.Count==0)
            {
                Console.WriteLine("No student on the list");
                return;
            }
            foreach (Student s in students)
            {
                s.närvaro = false;
            }
            Console.WriteLine("All students Attendens are updatede press any key to continue");
            Console.ReadKey();
        }


    }
}
