using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007
{
    internal class Program
    {
        static void ShowTitle()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("  Game Library & Player Stats Manager");
            Console.WriteLine("========================================");
            Console.WriteLine();
        }

        static void ShowMenu()
        {
            Console.WriteLine("1. Add New Player");
            Console.WriteLine("2. View All Players");
            Console.WriteLine("3. Search Player");
            Console.WriteLine("4. Update Player Stats");
            Console.WriteLine("5. Reports");
            Console.WriteLine("6. Save Data");
            Console.WriteLine("7. Exit");
        }


        static void Main(string[] args)
        {
            PlayerManager add = new PlayerManager();
            ShowTitle();
            ShowMenu();

            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    add.AddPlayer();
                    break;

                case "2":
                   // ViewAllPlayers();
                    break;

                case "3":
                  //  SearchPlayer();
                    break;

                case "4":
                   // UpdatePlayerStats();
                    break;

                case "5":
                   //ShowReports();
                    break;

                case "6":
                   // SaveData();
                    break;

                case "7":
                    Console.WriteLine("Exiting application...");
                    return; // exits Main()

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }


            Console.ReadKey();  
           


        }
    }
}
