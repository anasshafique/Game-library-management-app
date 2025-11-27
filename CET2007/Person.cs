using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007
{
    internal class Person
    {
        private int iPlayerID;
        private string sUsername;

        public int PlayerID
        {
            get { return iPlayerID; }
            private set { iPlayerID = value; }
        }

        public String UserName
        {
            get { return sUsername; }
            private set { sUsername = value; }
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
