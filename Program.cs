using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DDS1_Demon_Helper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Demon> Demons = new List<Demon>();
            using (StreamReader sr = new StreamReader("Demons.txt"))
            {
                int i = 1;
                while (!sr.EndOfStream) 
                {
                    Demons.Add(TextParser(sr.ReadLine()));
                }
            }

            List<Demon> SortedDemons = Demons;
            while (true)
            {
                Console.WriteLine("Sort By?");
                Console.WriteLine("STR - WIS - ATK - AGI - DEF - FUSION LEVEL");
                switch (Console.ReadLine().ToUpper())
                {
                    case "STR":
                        Console.WriteLine("Selected STR");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    case "WIS":
                        Console.WriteLine("Selected WIS");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    case "ATK":
                        Console.WriteLine("Selected ATK");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    case "AGI":
                        Console.WriteLine("Selected AGI");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    case "DEF":
                        Console.WriteLine("Selected DEF");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    case "HP":
                        Console.WriteLine("Selected HP");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    case "MP":
                        Console.WriteLine("Selected MP");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    case "LEVEL":
                    case "FUSION LEVEL":
                    case "FUSION":
                    case "FUSE":
                        Console.WriteLine("Selected FUSE");
                        SortedDemons = Demons.OrderByDescending(x => x.STR).ToList();
                        break;
                    default:
                        Console.WriteLine("Invalid command");
                        continue;
                }
                break;
            }

            Console.WriteLine("Name - Location - STR - WIS - ATK - AGI - DEF - HP - MP - Spells - FUSION LEVEL");
            foreach (Demon d in SortedDemons)
            {
                d.Display();
            }








        }
        public static Demon TextParser(string Text)
        {
            string TextA = "BUG";
            foreach (Char c in Text)
            {
                if (!isAlphaNumeric(c))
                {
                    Text = Text.Replace(c.ToString(), string.Empty);
                }
            }
            string[] outText = Text.Split('\t');
            return new Demon(outText);
        }

        public static bool isAlphaNumeric(char charToCheck)
        {
            Regex rg = new Regex(@"^[a-zA-Z0-9\s,]*$");
            return rg.IsMatch(charToCheck.ToString());
        }

    }
}
