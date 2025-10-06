using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_OOP
{
    internal struct Person
    {
        private int Age;
        private string Name;

        

        public int age
        {
            get { return Age ; }
            set { Age = value; }
        }
        public string name
        {
            get { return Name; }
            set { Name = value; }
        }

        public void ToString()
        {
            Console.WriteLine("Name: " + Name + " Age: " + Age);
        }
    }
}
