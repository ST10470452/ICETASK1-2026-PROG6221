using System;
using System.Globalization;

namespace StudentScores
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ask for name
            Console.WriteLine("Enter your full name student!");
            var name = Console.ReadLine();

            // Capitalise first letters
            var textInfo = CultureInfo.CurrentCulture.TextInfo;
            name = textInfo.ToTitleCase(name.ToLower());

            Console.WriteLine("Cool your name is " + name);

            // Scores are asked here
            Console.WriteLine("Give me your test scores out of 100, First one?");
            var score1 = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Second one?");
            var score2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Third one?");
            var score3 = Convert.ToInt32(Console.ReadLine());

            //Average calcualtion
            var average = (score1 + score2 + score3) / 3;
            var grade = "";

            //Average situations
            if( average >= 80)
            {
                grade = "A";
            }   
            else if( average >= 70)
            {
                grade = "B";
            }
            else if ( average >= 60)
            {
                grade = "C";
            }
            else if(average >= 50)
            {
                grade = "D";
            }
            else
            {
                grade = "F";
            }

            //final score reporter 
            Console.WriteLine("\nYour scores are:");
            Console.WriteLine(score1 + "%");
            Console.WriteLine(score2 + "%");
            Console.WriteLine(score3 + "%");
            Console.WriteLine("Average: " + average + "%");
            Console.WriteLine("Grade: " + grade);

            Console.ReadLine();

            // END OF FILE -------------------------------------------------------------------------




        }
    }
}






