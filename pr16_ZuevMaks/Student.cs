using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr16_ZuevMaks
{
    public class Student
    {
        string name;
        string group;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Group
        {
            get { return group; }
            set { group = value; }
        }

        public Student(string name, string group)
        {
            this.name = name;
            this.group = group;
        }
        public string ToString()
        {
            return $"{name} {group}";
        }
    }
}
