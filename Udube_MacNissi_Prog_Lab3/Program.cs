namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {


            int options = 0;
            Boolean goodchoice;                 //Boolean sets the goodchoice value to true or false
            do
            {

                Console.WriteLine("");
                Console.WriteLine("----Main Menu----");
                Console.WriteLine("Which game would you like to play?");
                Console.WriteLine("1. Areas of Rectangles");
                Console.WriteLine("2. Collatz Conjecture");
                Console.WriteLine("3. Dollar Game");
                Console.WriteLine("4. Oldest Person");
                Console.WriteLine("5. Hi Lo Game");
                Console.WriteLine("6. Quit the Menu System");
                Console.WriteLine("----Please select a game!!!----");
                Console.WriteLine("");
                goodchoice = Int32.TryParse(Console.ReadLine(), out options);      //Int32.TryParse checks if the value assigned to goodchoice is true or false and then places it in options which is an interger variable.
                Console.Clear();

                switch (options)
                {
                    case 1:
                        rectanglefunction();
                        break;
                    case 2:
                        collatzconjecture();
                        break;
                    case 3:
                        dollargame();
                        break;
                    case 4:
                        oldestperson();
                        break;
                    case 5:
                        hilogame();
                        break;
                    case 6:
                        quitmenu();
                        break;
                    default:
                        Console.WriteLine("This is an invalid choice. Please try again.");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                }
            }
            while (options != 6);
        }
        static void rectanglefunction()
        {
            bool playagain = true;
            Console.Clear();
            Int32 userlength1, userlength2;
            Int32 userwidth1, userwidth2;
            Int32 areaofrectangle1, areaofrectangle2;

            while (playagain)
            {
                Console.WriteLine("Enter value for the length of rectangle 1");
                userlength1 = validinput();
                Console.WriteLine("Enter value for the width of rectangle 1");
                userwidth1 = validinput();
                areaofrectangle1 = userlength1 * userwidth1;
                Console.WriteLine(" The area of the first rectangle is " + areaofrectangle1);
                Console.WriteLine("Enter the value for length of rectangle 2");
                userlength2 = validinput();
                Console.WriteLine("Enter value for the width of rectangle 2");
                userwidth2 = validinput();
                areaofrectangle2 = userlength2 * userwidth2;

                if (areaofrectangle1 > areaofrectangle2)
                {
                    Console.WriteLine("Rectangle 1 has a bigger area " + areaofrectangle1 + " than rectangle 2" + areaofrectangle2);
                }
                else if (areaofrectangle2 > areaofrectangle1)
                {
                    Console.WriteLine("Rectangle 2 has a bigger area " + areaofrectangle2 + " than rectangle 1" + areaofrectangle1);
                }
                else
                {
                    Console.WriteLine("Both rectangles have thesame area!");
                }
                //Console.ReadKey();

                Console.WriteLine();                        //ask the user to play again//
                //Console.WriteLine("---Do you want to play again?---");
                //string response = Console.ReadLine();

                //if (response != "Yes" && response != "yes")
                //{
                //  playagain = false;
                //}
                playagain = yesorno();
               // Console.ReadKey();
                Console.Clear();

            }
            Console.WriteLine("Thank you for Playing!");
            Console.ReadKey();
            Console.Clear();

        }




        static void collatzconjecture()
        {
            bool playagain = true;
            int originalnumber, choosennumber, iterations, countbetween1and100, countover100;
            while (playagain)
            {
                Console.WriteLine("Choose a number for the collatz game!");
                choosennumber = validinput();
                originalnumber = choosennumber;
                iterations = 0;
                countbetween1and100 = 0;
                countover100 = 0;

                if (choosennumber >= 1 && choosennumber <= 100)
                {
                    countbetween1and100++;
                }
                else if (choosennumber > 100)
                { countover100++; }

                while (choosennumber > 1)
                {
                    if (choosennumber % 2 == 0)
                    {
                        choosennumber /= 2;
                    }
                    else
                    {
                        choosennumber = (3 * choosennumber) + 1;
                    }
                    iterations++;

                    if (choosennumber >= 1 && choosennumber <= 100)
                    {
                        countbetween1and100++;
                    }
                    else if (choosennumber > 100)
                    { countover100++; }

                }

                Console.WriteLine("You entered the number " + originalnumber);
                Console.WriteLine("It took " + iterations + " iterations to get to the number 1");
                Console.WriteLine("During the iterations:");
                Console.WriteLine("The number was between 1 and 100: " + countbetween1and100 + " times");
                Console.WriteLine("The number was over 100: " + countover100 + " times");

                Console.WriteLine();                        //ask the user to play again//
                                                            //Console.WriteLine("---Do you want to play again?---");
                                                            //string response = Console.ReadLine();

                //if (response != "Yes" && response != "yes")
                //{
                // playagain = false;
                // }

                playagain = yesorno();

                //Console.ReadKey();
                Console.Clear();

            }

            Console.WriteLine("Thank you for Playing!");
            Console.ReadKey();
            Console.Clear();
        }
        static void dollargame()
        {
            bool playagain = true;
            double quarter, penny, nickel, dime;
            double numofquarter, numofpenny, numofnickel, numofdime;
            double onedollar, totalvalue, overone, underone;
            while (playagain)
            {
                onedollar = 1.00;
                quarter = 0.25;
                penny = 0.01;
                nickel = 0.05;
                dime = 0.10;
                bool win = false;
                int turns = 0;



                while (!win)

                {
                    turns++;

                    Console.WriteLine("Guess The amount of Pennies, Nickels, Dimes and Quarters needed to make a Dollar($1)");
                    Console.WriteLine("Enter the number of Quarter(s)");
                    numofquarter = validinput();
                    Console.WriteLine("Enter the number of Dime(s)");
                    numofdime = validinput();
                    Console.WriteLine("Enter the number of Nickel(s)");
                    numofnickel = validinput();
                    Console.WriteLine("Enter the number of Pennies");
                    numofpenny = validinput();

                    totalvalue = ((numofquarter * quarter) + (numofpenny * penny) + (numofdime * dime) + (numofnickel * nickel));
                    totalvalue = Math.Round(totalvalue, 2);

                    if (totalvalue == onedollar)

                    {
                        Console.WriteLine("Congratulations!!!! You got it right. It took you " + turns + " to complete the game!");
                        break;
                    }
                    else if (totalvalue > onedollar)
                    {

                        overone = totalvalue - onedollar;
                        Console.WriteLine(+totalvalue + " Damn !!! You were over by " + overone);
                        break;

                    }
                    else
                    {
                        underone = onedollar - totalvalue;
                        Console.WriteLine("Tough Luck!! You were under by " + underone);
                        break;
                    }

                }
                Console.WriteLine();                        //ask the user to play again//
                                                            // Console.WriteLine("---Do you want to play again?---");
                                                            // string response = Console.ReadLine();

                // if (response != "Yes" && response != "yes")
                // {
                //  playagain = false;
                // }
                playagain = yesorno();

                //Console.ReadKey();
                Console.Clear();
            }

            Console.WriteLine("Thank you for Playing!");
            Console.ReadKey();
            Console.Clear();


        }
        static void oldestperson()
        {

            bool playagain = true;
            string inputname, oldestname;
            int inputage, oldestage;
            oldestage = 0;
            inputname = "";
            oldestname = "";

            while (playagain)
            {
                Console.WriteLine("---WELCOME TO THE OLDEST PERSON GAME---");
                Console.WriteLine("To stop the game, input 'End'");

                while (inputname != "End" && inputname != "end")
                {
                    Console.WriteLine("Enter a Name: ");
                    inputname = Console.ReadLine();
                    if (inputname == "End")
                    {
                        break;
                    }

                    Console.WriteLine("Enter " + inputname + "'s age: ");
                    inputage = validinput();
                    Console.WriteLine(inputname + " is " + inputage + " years old!");
                    if (inputage > oldestage)
                    {
                        oldestage = inputage;
                        oldestname = inputname;
                    }
                }
                Console.WriteLine(oldestname + " is the oldest person at the age of " + oldestage);
                Console.WriteLine();
                Console.WriteLine("---Do you want to play again?---");
                string response = Console.ReadLine();

                if (response != "Yes" && response != "yes")
                {
                    playagain = false;
                }

                Console.WriteLine("Press ---ENTER--- to continue");
                Console.ReadKey();
                Console.Clear();
            }

            Console.WriteLine("Thank you for Playing!");
            Console.ReadKey();
            Console.Clear();



        }
        static void hilogame()
        {

            bool playagain = true;

            while (playagain)               //playagain loop
            {
                Console.WriteLine("---WELCOME TO THE Hi Lo GAME---");
                Random rand = new Random();
                int number = rand.Next(1, 100);
                int guess = 0;
                int tries = 0;

                Console.WriteLine("I picked a random number. Try to guess what number it is");

                while (guess != number)
                {
                    Console.WriteLine("Put in your guess: ");
                    guess = validinput();
                    tries++;

                    if (guess > number)
                        Console.WriteLine("The number you guessed was too high!");
                    else if (guess < number)
                        Console.WriteLine("The number you guessed was too low!");
                    else
                        Console.WriteLine("YAYYY!!! You guessed the correct number. You did this in " + tries + " tries.");



                }
                Console.WriteLine();                        //ask the user to play again//
                                                            //Console.WriteLine("---Do you want to play again?---");
                                                            //string response = Console.ReadLine();

                // if (response != "Yes" && response != "yes")
                // {
                //  playagain = false;
                // }
                playagain = yesorno();
                    //Console.ReadKey();
                Console.Clear();

            }
            Console.WriteLine("Thank you for Playing!");
            Console.ReadKey();
            Console.Clear();

        }
        static void quitmenu()
        {
            Console.WriteLine("Thank you for playing our games. See you next time!");
            Console.ReadKey();
            Console.Clear();
        }
        static bool yesorno()
        {
            bool answer = false;
            string userinput; 
            bool stayhere = true;

            do
            {

                Console.WriteLine("Do you want to Play Again (Yes/No)?");
                userinput = Console.ReadLine();
                //userinput = userinput.Substring(0,1).ToLowerInvariant();
                if (userinput == "Yes" || userinput == "yes" || userinput == "Y" || userinput == "y")
                {
                    answer = true;
                    stayhere = false;
                }
                else
                {
                    if ((userinput == "No" || userinput == "no" || userinput == "N" || userinput == "n"))
                    {
                        answer = false;
                        stayhere = false;
                    }
                    else
                    {
                        Console.WriteLine("You typed in something invalid. Please try again");
                        stayhere = true; /// they typed garbage stay here
                    }
                }
            } while (stayhere);

                return answer;
        }
        static Int32 validinput()
        {
            Int32 userinput;
            bool rightvalue = true;

            do
            {
                //Console.WriteLine("Input a valid number");
                rightvalue = Int32.TryParse(Console.ReadLine(), out userinput);

                if (!rightvalue)
                {
                    Console.WriteLine("This is an invalid input/number. Please Try again");
                }
            }
            while (!rightvalue);

            return userinput;
        }
    }
}
    

