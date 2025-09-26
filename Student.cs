using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassroomManager2
{
    internal class Student
    {
        private string name;
        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    name = "Unknown";
            }
        }
        private int programeringLevel = 0;
        public int ProgrameringLevel
        {
            get { return programeringLevel; }
            set
            {
                if (value < 0)
                {
                    programeringLevel = 0;
                }
                else if(value > 100)
                {
                    programeringLevel = 100;
                }
                else
                {
                    programeringLevel = value;
                }
            }
        }

        public bool närvaro = false;

        public List<Tools> tools;


        public void AddTool(Tools tool)
        {
            bool alreadyCan = true;
            foreach (Tools t in tools)
            {
               
                if (t.Name == tool.Name)
                {
                    alreadyCan = false;
                    break;
                }
            }
            tools.Add(tool);

        }

    }

}
