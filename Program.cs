
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FavouriteGameArray
{
    internal class Program
    {
        //Global Arrays
        static string[] favoriteGame = { "DESTINY2", "FIFA", "WATERMELON", "VALORANT ", "ROBLOX", "MINECRAFT", "FORTNITE", "COUNTERSTRIKE2" };
        //Global Variables
        static string searchInput;
        static bool itemFound = false;
        static int rnd, myRandomNo, menuOption;
        static void Main()
        {
            while (menuOption != 4) //loop to repeat until the user choose menu nr 4
            {
                Menu(); //Call Menu method
            }
        }
        static void Menu()
        {
            //local variables for counter to limit the user to enter a valid menu number with 3 chances, boolean to be true if valid menu nr is entered.
            int counter = 1;
            bool correctMenuNr = false;
            //Print Main Menu
            Console.Clear();
            Console.WriteLine("=================================================");
            Console.WriteLine(" Search Favorite Game or List Random Game ");
            Console.WriteLine();
            Console.WriteLine(" MAIN MENU ");
            Console.WriteLine();
            Console.WriteLine("1. Search for a Game ");
            Console.WriteLine("2. Print a random Game Name ");
            Console.WriteLine("3. Print complete list sorted A - Z ");
            Console.WriteLine("4. Exit Program ");
            Console.WriteLine();
            Console.WriteLine("=================================================");
            Console.WriteLine();
            //Get menu number from the user
            Console.Write("Please enter menu number 1, 2, 3 or 4 to access: ");
            menuOption = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine();
            Console.WriteLine();

            //check if menu number is in range and make the boolean true and put counter on 3 which will skip the while below.
            if (menuOption >= 1 && menuOption <= 4) //if statement to check if menu number was entered correctly and if true loop below will be skipped.
            {
                counter = 3;
                correctMenuNr = true;
            }
            //Loop if menu number was incorrect to provide the user two more chances
            while ((menuOption < 1 && menuOption > 4) || (counter < 3)) // LEARN NEW BRACKETS STRUCTURE!! LAP TEST2! //loop to ask the user to reprompt Menu Nr and allow only 3 chances
            {
                //Read Menu number again
                Console.WriteLine("The Menu number provided was not correct! Please try again...");
                Console.Write("Please enter menu number 1, 2, 3 or 4 to access: ");
                menuOption = Convert.ToInt16(Console.ReadLine());
                Console.WriteLine();
                Console.WriteLine();
                counter++; //Increment counter for chance.
                           // check if menu number is in range and make the boolean true and counter 3 to stop the loop
                if (menuOption >= 1 && menuOption <= 4) //if statement to check if menu number was entered correctly and if true loop below will be skipped.
                {
                    counter = 3;
                    correctMenuNr = true;
                }
            }
            if (correctMenuNr == true) //if boolean is true (menu number was entered correctly), call correct menu number method
            {
                switch (menuOption)
                {
                    case 1:
                        SearchFavoriteGame(); //call method
                        break;
                    case 2:
                        PrintRandomGameName(); //call method
                        break;
                    case 3:
                        SortAndPrintArray(); //call method
                        break;
                    case 4:
                        ExitProgram(); //call method
                        break;
                    default:
                        Console.WriteLine("A fatal error has occurred. Press any key to close...");
                        Console.ReadKey();
                        menuOption = 4;
                        break;
                }
            }
            else
            {
                //this else will run only if the user entered the menu number incorrectly 3 times
                Console.WriteLine("The menu number was entered incorrectly 3 times.");
                Console.WriteLine("The Program will now close. Press any key...");
                Console.ReadKey();
                menuOption = 4;
            }
        }
        static void SearchFavoriteGame()
        {
            Console.Clear();
            Console.WriteLine("Please enter the name of your Favourite game:");
            searchInput = Console.ReadLine();
            searchInput = searchInput.ToUpper(); //convert user input to upper case to match the array values

            SearchArray();
        }
        static void SearchArray()
        {
            int counter = 0;
            itemFound = false; //reset boolean to false for new search

            while (counter < favoriteGame.Length && itemFound == false)
            {
                if (searchInput == favoriteGame[counter])
                {
                    itemFound = true;
                }
                counter++;
            }
            if (itemFound == true)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("The game {0} name was found in the list", searchInput);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Gray;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("The game was NOT Found in the list.");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Gray;
            }
        }
        static void PrintRandomGameName()
        {
            Random rnd = new Random();
            myRandomNo = rnd.Next(0, 7);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("The random game name chosen is {0} ", favoriteGame[myRandomNo]);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;

            Console.WriteLine();
            Console.WriteLine("Press any key to return to main menu.");
            Console.ReadKey();
        }
        static void SortAndPrintArray()
        {
            Console.Clear();
            Console.WriteLine("UNSORTED ARRAY:");
            Console.WriteLine();

            for (int counter = 0; counter < favoriteGame.Length; counter++)
            {
                Console.WriteLine("{0}, {1}", counter + 1, favoriteGame[counter]);
            }
            Console.WriteLine();
            Console.WriteLine("SORTED ARRAY A-Z");
            Console.WriteLine();
            Array.Sort(favoriteGame);

            for (int counter = 0; counter < favoriteGame.Length; counter++)
            {
                Console.WriteLine("{0}, {1}", counter + 1, favoriteGame[counter]);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to return to Main Menu.");
            Console.ReadKey();
        }
        static void ExitProgram()
        {
            //Print Exit of the program and wait for a key press.
            Console.Clear();
            Console.WriteLine("=========================");
            Console.WriteLine(" EXIT PROGRAM ");
            Console.WriteLine();
            Console.WriteLine(" Press any key to close..");
            Console.WriteLine(" Have a nice day ");
            Console.WriteLine("=========================");
            Console.ReadKey();
        }
    }
}
