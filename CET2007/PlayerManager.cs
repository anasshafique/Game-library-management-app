using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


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
                        Console.Write("Enter the name of the player: ");
                        sName = Console.ReadLine();
                        Console.Write("Enter the ID: ");
                        iID = Convert.ToInt32(Console.ReadLine());
                        listofplayers.Add(new Player(iID, sName));
                        Console.Write("Enter any key to continue or press 0 to exit: ");
                        iExit = Convert.ToInt32(Console.ReadLine());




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

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(listofplayers, options);
            File.WriteAllText("players.json", jsonString);

            string jsonData = File.ReadAllText("players.json");
            List<Player> listofplayers2 = JsonSerializer.Deserialize<List<Player>>(jsonData);
            Console.WriteLine("Deserialized List of Objects: ");
            foreach (Player player in listofplayers2)
                Console.WriteLine(player.sUsername + " " + player.iPlayerID);







        }






    }
}
