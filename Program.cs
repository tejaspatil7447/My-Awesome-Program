// See https://aka.ms/new-console-template for more information

// Console.WriteLine("What is your Name?");
// String userName = Console.ReadLine();
// Console.WriteLine("Hello " + userName + ", Nice to meet you!");



// double num01;  //declaring a variable
// double num02;
// double num03;

// Console.Write("Input a number: ");
// num01 = Convert.ToDouble(Console.ReadLine());
// Console.Write("Input a 2nd number: ");
// num02 = Convert.ToDouble(Console.ReadLine());
// Console.Write("Input a 3nd number: ");
// num03 = Convert.ToDouble (Console.ReadLine());

// double result = (num01 + num02 + num03)/3;
// Console.WriteLine("The result of average is: " + result);


// Console.WriteLine("Welcome to Cinema, Please insert Cash!");
// int cash = Convert.ToInt32(Console.ReadLine());

// if (cash < 5)
// {
//     Console.WriteLine("Not much money :(");
// }
// else if (cash==5)
// {
//     Console.WriteLine("Here is your ticket!!!");

// }
// else if (cash>5)
// {
//     int change = cash - 5;
//     Console.WriteLine("Here is your ticket!!! and remaining change of rs "+change);

// }


// Console.Write("Enter a number between 1 to 5 ");
// int num = Convert.ToInt32(Console.ReadLine());

// switch (num)
// {
//     case 1:
//         Console.WriteLine("One");
//         break;
//     case 2:
//         Console.WriteLine("Two");
//         break;
//     case 3:
//         Console.WriteLine("Three");
//         break;
//     case 4:
//         Console.WriteLine("Four");
//         break;
//     case 5:
//         Console.WriteLine("Five");
//         break;
//     default:
//         Console.WriteLine("Default");
//         break;
// }


//for loop

// Console.WriteLine("How many cool numbers do you want: ");
// int count = Convert.ToInt32(Console.ReadLine());

// for (int i = 0; i < count; i++)
// {
//     // Console.WriteLine(i);
//     double result = Math.Pow(2, i);
//     Console.WriteLine(result);
// }

//while loop

// Random numberGen = new Random();
// int roll1 = 0;
// int roll2 = 1;
// int attempts = 0;

// Console.WriteLine("Press Enter to start rolling");
// while (roll1 != roll2)
// {
//     Console.ReadKey();
//     roll1 = numberGen.Next(1, 7);
//     Console.WriteLine("\nYou Rolled roll 1: " + roll1);
//     roll2 = numberGen.Next(1, 7);
//     Console.WriteLine("You Rolled roll 2: " + roll2);
//     attempts++;

// }
// Console.WriteLine("Yu Won!!! you Rolled a double and it took you "+attempts+" Attempts!!!");


//Arrays
// string[] movies = { "LOTR", "Fight Club", "Interstellar", "Gladiator" };
// for (int i = 0; i < movies.Length ; i++)
// {
//     int rank = i + 1;
//     Console.WriteLine(rank+" : "+movies[i]);
// }



// //Lists

// //GenerateList
// List<string> shoppingList = new List<string>();
// shoppingList.Add("thing 1");
// shoppingList.Add("thing 2");
// shoppingList.Add("thing 3");
// shoppingList.Add("thing 4");
// shoppingList.Add("thing 5");

// for (int i = 0; i < shoppingList.Count; i++)
// {
//     Console.WriteLine(shoppingList[i]);
// }

// //Manipulatelist
// shoppingList.Remove("thing 2");
// shoppingList.RemoveAt(3);
// Console.WriteLine("-----------------");
// for (int i = 0; i < shoppingList.Count; i++)
// {
//     Console.WriteLine(shoppingList[i]);
// }


// //Array question
// Console.WriteLine("Input the number of students you have: ");
// int count = Convert.ToInt32(Console.ReadLine());
// string[] students = new string[count];

// Console.WriteLine("Enter the students names one after another with enter: ");
// for (int i = 0; i < count; i++)
// {
//     students[i] = Console.ReadLine();
// }
// //array built
// Console.WriteLine("-----------------------------------");
// Console.WriteLine("Here are all students in ascneding order: ");
// Array.Sort(students);
// //pronting sorted array
// for (int i = 0; i < count; i++)
// {
//     Console.WriteLine(students[i]);
// }
// MeetAlien();

//Methods
//1. define
// 2. call
// static void MeetAlien()
// {
//     Random numberGen = new Random();
//     string name = "X-" + numberGen.Next(10, 9999);
//     int age = numberGen.Next(20, 500);

//     Console.WriteLine("Hi I am " + name);
//     Console.WriteLine("My age is " + age);
//     Console.WriteLine("Also, I am an alien!!!");
// }
// MeetAlien();

// Multiply(3, 9);
// Multiply(33, 4);
// Multiply(11, 7);
// Multiply(52, 4);


// static void Multiply(int num01, int num02)
// {
//     int result = num01 * num02;
//     Console.WriteLine("Multiplication is "+result);
// }
// ;


// int answer = Multiply(3, 14);
// Console.WriteLine("the answer comes up as " + answer);
// if (answer % 2 == 0)
// {
//     Console.WriteLine("answer is even");
// }
// else
// {
//     Console.WriteLine("answer is odd number");
// }

// static int Multiply(int num01, int num02)
// {
//     int result = num01 * num02;
//     return result;
// }
// ;

//challenge count number of words in sentence
//take input sentence
// Console.WriteLine("ENter your sentence to count words: ");
// string sentence = Console.ReadLine();

// int wordCount = sentence.Split(' ').Length;

// Console.WriteLine("there are " + wordCount + " words is given sentence");


//CClass/methods
class Wizard
{
    public string name;
    public string favouriteSpell;
    public int spellSlots;
    public float experience;

    public static int Count;

    public Wizard(string _name, string _favouriteSpell) //assigning cnstructor using underscore like this in java
    {
        name = _name;
        favouriteSpell = _favouriteSpell;
        spellSlots = 2;
        experience = 0f;
        Count++;
    }




    public void CastSpell()
    {
        if (spellSlots > 0)
        {
            Console.WriteLine(name + " Casts " + favouriteSpell);
            spellSlots--;
            experience += 0.3f;
        }
        else
        {
            Console.WriteLine(name + " is out of spells");
        }
    }
    public void Meditate()
    {
        Console.WriteLine(name + " meditates again to regain spells");
        spellSlots = 2;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Wizard wizard01 = new Wizard("Harry Potter","Expecto Patronum!!!!");
        wizard01.CastSpell();

        // wizard01.spellSlots = 2;
        // wizard01.experience = 0f;

        Wizard wizard02 = new Wizard("Gandalf the grey", "You Shall Not Pass!!");
        wizard02.CastSpell();
        Console.WriteLine(Wizard.Count);


        //Console.WriteLine("Experience: " + wizard01.experience);


        //close the console
        Console.ReadKey();
    }
}