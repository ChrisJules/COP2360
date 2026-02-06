using System;

namespace COP2360
{
    public class Bunny
    {
        // private field (cannot be accessed directly outside this class)
        private int age;

        // public property controls access to the private field
        public int Age
        {
            get { return age; }
            private set
            {
                if (value >= 0)
                    age = value;
            }
        }

        // public fields
        public string Name { get; set; }
        public bool LikesCarrots { get; set; }

        // constructor
        public Bunny(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // public method to display bunny info
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Likes Carrots: {LikesCarrots}");
        }
    }

    class Program
    {
        static void Main()
        {
            // Creating an instance of Bunny
            Bunny bunny = new Bunny("Bo", 3)
            {
                LikesCarrots = true
            };

            bunny.DisplayInfo();

            // The following line would NOT compile because Age has a private setter
            // bunny.Age = 10;
        }
    }
}
