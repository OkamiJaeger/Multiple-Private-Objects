using System;

namespace PrivateMultipleObjects
{
    //Base Class
    class Guild
    {
        // Fields: At least 3 private
        private string Name;
        private int Members;
        private char Rank;
        private double Gold;

        // Default Constructor
        public Guild()
        {
            Name = "";
            Members = 0;
            Rank = 'a';
            Gold = 0;
        }

        // Parameterized Constructor
        public Guild(string name, int members, char rank, double gold)
        {
            Name = name;
            Members = members;
            Rank = rank;
            Gold = gold;
        }

        // Get and Set Methods
        public void setName(string name)
        {
            this.Name = name;
        }
        public void setMembers(int members)
        {
            this.Members = members;
        }
        public void setRank(char rank)
        {
            this.Rank = rank;
        }
        public void setGold(double gold)
        {
            this.Gold = gold;
        }


        public string getName()
        {
            return Name;
        }
        public int getMembers()
        {
            return Members;
        }
        public char getRank()
        {
            return Rank;
        }
        public double getGold()
        {
            return Gold;
        }

        // Virtual Methods
        public virtual void addChange()
        {
            Console.Write("Enter Name: ");
            setName(Console.ReadLine());
            Console.Write("Enter Number in Party: ");
            setMembers(int.Parse(Console.ReadLine()));
            Console.Write("Enter Rank: ");
            setRank(char.Parse(Console.ReadLine()));
            Console.Write("Enter Gold: ");
            setGold(double.Parse(Console.ReadLine()));
        }

        public virtual void display()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Name: {getName()} \nMembers: {getMembers()} \nRank: {getRank()} \nGold: {getGold()}");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    // Derived Class
    class Adventurers : Guild
    {
        // Fields: At least 2 private
        private string Roll;
        private bool Magic;

        // Default Constructor
        public Adventurers() : base()
        {
            Roll = "";
            Magic = false;
        }

        // Parameterized Constructor
        public Adventurers(string name, int members, char rank, double gold, string roll, bool magic)
            : base(name, members, rank, gold)
        {
            Roll = roll;
            Magic = magic;
        }

        // Get and Set Methods
        public void setRoll(string roll)
        {
            this.Roll = roll;
        }
        public void setMagic(bool magic)
        {
            this.Magic = magic;
        }

        public string getRoll()
        {
            return Roll;
        }
        public string getMagic()
        {
            if (Magic == true)
            {
                return "Yes";
            }
            else
            {
                return "No";
            }
        }

        // Overriding Methods
        public override void addChange()
        {
            base.addChange();
            Console.Write("Enter Your Class: ");
            setRoll(Console.ReadLine());
            Console.Write("Do you use magic? Y/N: ");
            string tempAns = Console.ReadLine();
            tempAns = tempAns.ToLower();
            if (tempAns == "y")
            {
                setMagic(true);
            }
            else
            {
                setMagic(false);
            }

        }

        public override void display()
        {

            base.display();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Class: {getRoll()} \nMagic User: {getMagic()}");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    // Main
    class Program
    {
        static void Main(string[] args)
        {
            // Setup Arrays
            Console.WriteLine("How many guild entries?");
            int maxGld = int.Parse(Console.ReadLine());
            Guild[] gld = new Guild[maxGld];

            Console.WriteLine("How many adventurer guild enteries?");
            int maxAdv = int.Parse(Console.ReadLine());
            Adventurers[] adv = new Adventurers[maxAdv];

            // Menu Loop
            int choice, rec, type;
            int gldCounter = 0, advCounter = 0;
            choice = Menu();
            while (choice != 4)
            {
                Console.WriteLine("Enter 1 for Adventurers Guild or 2 for standard guild");
                while (!int.TryParse(Console.ReadLine(), out type))
                    Console.WriteLine("1 for Adventurers Guild or 2 for standard guild");
                try
                {
                    switch (choice)
                    {
                        case 1: // Add
                            if (type == 1) // Adventurer
                            {
                                if (advCounter <= maxAdv)
                                {
                                    adv[advCounter] = new Adventurers();
                                    adv[advCounter].addChange();
                                    advCounter++;
                                }
                                else
                                    Console.WriteLine("The maximum number of guilds has been added");

                            }
                            else // Guild
                            {
                                if (gldCounter <= maxGld)
                                {
                                    gld[gldCounter] = new Guild();
                                    gld[gldCounter].addChange();
                                    gldCounter++;
                                }
                                else
                                    Console.WriteLine("The maximum number of guilds has been added");
                            }

                            break;
                        case 2: // Change
                            Console.Write("Enter the record number you want to change: ");
                            while (!int.TryParse(Console.ReadLine(), out rec))
                                Console.Write("Enter the record number you want to change: ");
                            rec--;
                            if (type == 1) // Adventurer
                            {
                                while (rec > advCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number you entered was out of range, try again");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                        Console.Write("Enter the record number you want to change: ");
                                    rec--;
                                }
                                adv[rec].addChange();
                            }
                            else // Guild
                            {
                                while (rec > gldCounter - 1 || rec < 0)
                                {
                                    Console.Write("The number you entered was out of range, try again");
                                    while (!int.TryParse(Console.ReadLine(), out rec))
                                        Console.Write("Enter the record number you want to change: ");
                                    rec--;
                                }
                                gld[rec].addChange();
                            }
                            break;
                        case 3: // Print All
                            if (type == 1) // Advnturer
                            {
                                for (int i = 0; i < advCounter; i++)
                                    adv[i].display();
                            }
                            else // Guild
                            {
                                for (int i = 0; i < gldCounter; i++)
                                    gld[i].display();
                            }
                            break;
                        default:
                            Console.WriteLine("You made an invalid selection, please try again");
                            break;
                    }
                }


                catch (IndexOutOfRangeException e)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(e.Message);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (FormatException e)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(e.Message);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch (Exception e)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(e.Message);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                choice = Menu();
            }
        }
        private static int Menu()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Please make a selection from the menu");
            Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
            int selection = 0;
            while (selection < 1 || selection > 4)
                while (!int.TryParse(Console.ReadLine(), out selection))
                    Console.WriteLine("1-Add  2-Change  3-Print  4-Quit");
            Console.ForegroundColor = ConsoleColor.White;
            return selection;
        }
    }
}
