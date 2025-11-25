using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007
{
    internal class Person
    {
        public int iPlayerID { get; set; }
        public string sUsername { get; set; }

        // Public READ-ONLY properties
        public int PlayerID
        {
            get { return iPlayerID; }
        }

        public string Username
        {
            get { return sUsername; }
        }

        // For JSON file because it cannot work with parameterized constructors
        public Person() { }

        // Constructor
        public Person(int id, string name) 
        {
            iPlayerID = id;
            sUsername = name;

        }


    }
}
