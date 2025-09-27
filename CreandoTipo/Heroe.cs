using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreandoTipo
{
   public class Heroe
   {
        public string Name { get; set; }
        public int Health { get; set; }
        public CharacterClass Class { get; set; } //Aca usamos el Enum


        public void DisplayInfo()
        {
            //Concatenar es combinar datos...
            Console.WriteLine($"Heroe:   {Name}, Vida:  {Health}, Class: {Class} ");
        }



    }
}
