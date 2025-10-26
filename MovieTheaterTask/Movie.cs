using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheaterTask
{
    public class Movie : BaseClass
    {
        private static int _IdCounter = 0;
        public string Director { get; set; }
        public Genre Genre { get; set; }

        public int AgeLimit{get; set;}

        public Movie(string name,string director, Genre genre, int ageLimit)
        {
            _IdCounter++;
            Id = _IdCounter;
            Name = name;
            Director = director;
            Genre = genre;
            AgeLimit = ageLimit;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Id}){Name} produced by {Director} in {Genre} with agelimit {AgeLimit}");
        }
    }
}
