using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007
{
    internal class Player : Person
    {
        
        private double dHoursPlayed = 0;
        private int iHighScore = 0;


        public double HoursPlayed
        {
            get { return dHoursPlayed; }
        }

        public int HighScore
        {
            get { return iHighScore; }
        }

        // For JSON file because it cannot work with parameterized constructors
        public Player() { }
        // Constructor
        public Player(int id, string name) : base(id, name) 
        { 
            
        }

        // Methods to update stats
        public void AddHours(double hours)
        {
            if (hours > 0)
            {
                dHoursPlayed = dHoursPlayed + hours;
            }
            else
            {
                throw new ArgumentException("Hours must be positive.");
            }
        }

        public void UpdateHighScore(int score)
        {
            if (score > iHighScore)
            {
                iHighScore = score;
            }
        }
    }



}

