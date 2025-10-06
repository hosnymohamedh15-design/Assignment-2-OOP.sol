using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_OOP
{
    internal struct Person2
    {
        private int Age;
        private string Name;
        public int age
        {
            get { return Age; }
            set { Age = value; }
        }
        public string name
        {
            get { return Name; }
            set { Name = value; }
        }
    }
}
