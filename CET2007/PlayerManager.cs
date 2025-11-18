using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;


namespace CET2007
{
    internal class PlayerManager
    {

       public void AddPlayer()
        {
            String sChoice;
            String sName;
            int iID;
            int iExit = 1;

            List<Player> listofplayers = new List<Player>();

            while (iExit != 0 )
            {
                try
                {
                    Console.Write("Do you want to add a player? yes/no: ");
                    sChoice = Console.ReadLine();

                    // compare in lowercase )
                    if (sChoice.ToLower() == "yes")
                    {
                        Console.Write("Enter the name of the player: press 0 to exit");
                        sName = Console.ReadLine();
                        Console.Write("Enter the ID: press 0 to exit");
                        iID = Convert.ToInt32(Console.ReadLine());
                        listofplayers.Add(new Player(iID, sName));



                    }
                    else
                    {
                        break;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Type alphabets only, no empty spaces.");
                }

               // listofplayers.Add(new Player(1, "Ali"));


            }


            foreach (Player item in listofplayers)
                Console.WriteLine(item.sUsername + " " + item.iPlayerID);




        }






    }
}
