namespace ClassroomManager2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Student> students = new List<Student>();

            Tools[] tools = new Tools[]
            {
                new Tools {Name="C#", SvårighetsGrad=10},
                new Tools {Name="Java", SvårighetsGrad=5},
                new Tools {Name="SQl", SvårighetsGrad=15}
            };
            



            bool menu = true;
            while (menu)
            {
                Console.WriteLine("===CLassroomMenu===");
                Console.WriteLine("[1]Add student");
                Console.WriteLine("[2]Take attendance");
                Console.WriteLine("[3]Run lessons");
                Console.WriteLine("[4]Show klasslist");
                Console.WriteLine("[5]Show student details");
                Console.WriteLine("[6]Reset attendance list");
                Console.WriteLine("[7]exit");


                Console.Write(">");
               
                int choise = int.Parse(Console.ReadLine());
                switch (choise)
                {
                    case 1:
                        Manager.AddStudent(students);
                        break;
                    case 2:
                        Manager.TakeAttendance(students);
                        break;
                    case 3:
                        Manager.RunLessons(students, tools);
                        break;
                    case 4:
                        Manager.ShowClassList(students);
                        break;
                    case 5:
                        Manager.ShowStudentsDetails(students);
                        break;
                    case 6:
                        Manager.ResetAttendencList(students);
                        break;
                    case 7:
                        Console.WriteLine("Thank you for to days lecture see your tomorow");
                        menu = false;
                        break;
                    default:
                        Console.WriteLine("invalid option");
                        break;
                }

            }
        }
    }
}
