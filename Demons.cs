using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDS1_Demon_Helper
{
    public class Demon
    {
        public string Name { get; set; }
        public string Location {  get; set; }
        public int STR {  get; set; }
        public int WIS { get; set; }
        public int ATK { get; set; }
        public int AGI { get; set; }
        public int DEF { get; set; }
        public int HP { get; set; }
        public int MP { get; set; }
        public string Spells { get; set; }
        public int Fusion_Level { get; set; }

        public Demon(string[] Input)
        {
            Name = Input[0];
            Location = Input[2];
            STR = Convert.ToInt32(Input[3]);
            WIS = Convert.ToInt32(Input[4]);
            ATK = Convert.ToInt32(Input[5]);
            AGI = Convert.ToInt32(Input[6]);
            DEF = Convert.ToInt32(Input[7]);
            HP = Convert.ToInt32(Input[8]);
            MP = Convert.ToInt32(Input[9]);
            Spells = Input[10];
            if (Input[11] == "NA")
            {
                Fusion_Level = 0;
            } else
            {
                Fusion_Level = Convert.ToInt32(Input[11]);
            }
            
        }

        public void Display()
        {
            Console.WriteLine($"{Name} - {Location} - {STR} - {WIS} - {ATK} - {AGI} - {DEF} - {HP} - {MP} - {Spells} - {Fusion_Level}");
        }

    }


}
