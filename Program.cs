using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{

    //polymorpishms : Many form
    internal class Program
    {
        static void Main(string[] args)
        {

            //Create object of the class
            Animal myanimal = new Animal();
            Animal myPig = new Pig();
            Animal mydog = new Dog();

            myanimal.animalSound();  // call animalSound method
            myPig.animalSound();
            mydog.animalSound();
        }
    }

    class Animal // base class Animal
    {
        public virtual void animalSound()
        {
            Console.WriteLine("The animal make a sound");
        }
    }

    class Pig : Animal // pig derived from base class
    {
        public override void animalSound()
        {
            Console.WriteLine("The pig sound, wee wee");
        }
    }


    class Dog  : Animal// dog derives from base class aimal
    {
        public override void animalSound()
        {
            Console.WriteLine("The dog sound , bow bow");
        }
    }
}

//NOTES
//The base class method overrides the derived class method, when they share the same name.
//USE of virtual and override 
//When base class overided the child class then we use virtual keyword for base class and override keyword for the derived class