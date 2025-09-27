using System;
using CreandoTipo;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("----Creando nuestro primer persona-----");
        //Creando un objeto (una instancia) de la clase Heroe
        //La palabra 'new' es la que construye  el objeto en memoria usando el plano 'Heroe'
        Heroe myHeroe = new Heroe();

        //Asignmaos valores a las propiedades del objeto 'myHeroe'
        myHeroe.Name = "Joseidy";
        myHeroe.Health = 100;
        myHeroe.Class = CharacterClass.Warriror; // Seleccionamos el valor del tema
        myHeroe.DisplayInfo();

        //LLmado al metodo del objeto para que realice mas accion 
        //El onjeto 'myhero' ahora ejecuta su propio metodo DisplayInfo()
        Console.WriteLine("\n--- Creando un segundo personaje ----");


        //Podemos reutilizar la clase heroe para crear tantos objetos como queremos
        Heroe anotherHero= new Heroe();
        anotherHero.Name = "Shayla";
        anotherHero.Health = 85;
        anotherHero.Class = CharacterClass.Archer;
        anotherHero.DisplayInfo();

       

    }
}