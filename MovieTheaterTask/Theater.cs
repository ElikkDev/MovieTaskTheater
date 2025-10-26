using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheaterTask
{
    public class Theater : BaseClass
    {
        private static int _IdCounter = 0;

        private Movie[] _movies = new Movie[0];

        public Theater(string name)
        {
            _IdCounter++;
            Id = _IdCounter;
            Name = name;
        }

        public void AddMovie(Movie movie)
        {
            foreach (var m in _movies)
            {
                if (m.Id == movie.Id)
                {
                    Console.WriteLine("This movie has already added");
                    return;
                }
                Array.Resize(ref _movies, _movies.Length + 1);
                _movies[_movies.Length - 1] = movie;
                Console.WriteLine($"{movie.Name} was successfully added");
            }
        }

        public void RemoveMovie(Movie movie)
        {
            int index = -1;

            for (int i = 0; i < _movies.Length; i++)
            {
                if (_movies[i].Id == movie.Id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Console.WriteLine("Movie hasnt been found");
                return;
            }

            for (int i =0; i < _movies.Length-1; i++)
            {
                _movies[i] = _movies[i + 1];
            }

            Array.Resize(ref _movies, _movies.Length - 1);
            Console.WriteLine($"{movie.Name} was deleted");
        }
        public void ListAllMovies()
        {
            if (_movies.Length == 0)
            {
                Console.WriteLine("Репертуар пуст.");
                return;
            }

            Console.WriteLine($"\n🎬 Фильмы театра {Name}:");
            foreach (var m in _movies)
            {
                m.ShowInfo();
            }
        }


    }

}
