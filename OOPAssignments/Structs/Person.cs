using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignments.Structs
{
    internal struct Person
    {
        public Person(int age, string name)
        {
            Age = age;
            Name = name;
        }

        public int Age { get; set; }
        public string Name { get; set; }

        

        public override string ToString()
        {
            return $"Name : {Name} , Age : {Age}";
        }
    }
}
