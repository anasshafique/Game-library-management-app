using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007
{
    internal class Person
    {
        public int iPlayerID;
        public string sUsername;

       // Public READ-ONLY properties
        public int PlayerID
        {
            get { return iPlayerID; }
        }

        public string Username
        {
            get { return sUsername; }
        }

        // Constructor
        public Person(int id, string name) 
        {
            iPlayerID = id;
            sUsername = name;

        }


    }
}
