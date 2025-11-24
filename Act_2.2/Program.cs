using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Act_2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Activity 2.1
             * Created by: Serquiña, Serven Ernest
             * Program Description: The program shall allow the user to enter 6 random words
             * (3 nouns and 3 adjextives). These word shall replace nouns and 
             * adjectives of a poem or song lyric. Display the original and new result.
             */
            try
            {
                string noun1 = "", noun2 = "", noun3 = "";
                string adj1 = "", adj2 = "", adj3 = "";

                Console.WriteLine("Enter first noun: ");
                noun1 = Console.ReadLine();
                Console.WriteLine("Enter second noun: ");
                noun2 = Console.ReadLine();
                Console.WriteLine("Enter third noun; ");
                noun3 = Console.ReadLine();

                Console.WriteLine("Enter first adjective: ");
                adj1 = Console.ReadLine();
                Console.WriteLine("Enter second adjective; ");
                adj2 = Console.ReadLine();
                Console.WriteLine("Enter third adjective; ");
                adj3 = Console.ReadLine();

                Console.WriteLine("\n********** RESULT **********");
                Console.WriteLine("{0} aking puso", noun1);
                Console.WriteLine("Ay nasa iyo, pwede mo {0}", adj1);
                Console.WriteLine("Dina ikaw ang nakilala");
                Console.WriteLine("Talaga bang minahal mo {0}", adj2);
                Console.WriteLine("{0} ko ang aking buong puso,", noun2);
                Console.WriteLine("Ang lahat ng oras na inalay ko {0}", adj3);
                Console.WriteLine("Oh, may halaga paba ito?");
                Console.WriteLine("May halaga pa ba ako sayo??");


                Console.WriteLine("\n********** RESULT **********");
                Console.WriteLine("{0} aking puso", noun1);
                Console.WriteLine("Ay nasa iyo, pwede mo {0}", adj1);
                Console.WriteLine("Dina ikaw ang nakilala");
                Console.WriteLine("Talaga bang minahal mo {0}", adj2);
                Console.WriteLine("{0} ko ang aking buong puso,", noun2);
                Console.WriteLine("Ang lahat ng oras na inalay ko {0}", adj3);
                Console.WriteLine("Oh, may halaga paba ito?");
                Console.WriteLine("May halaga pa ba ako sayo??", noun3);

            }
            catch (Exception e)
            {
                Console.WriteLine("Error encountered. " + e.ToString());
            }
            finally
            {  Console.ReadKey(); 
            }
        }
    }
}
