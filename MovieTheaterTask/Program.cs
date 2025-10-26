using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieTheaterTask;

namespace MovieTheaterTask
{
    internal class Program
    {
        static void Main()
        {
            Genre[] genres = new Genre[0];
            Movie[] movies = new Movie[0];
            Theater[] theaters = new Theater[0];


            while (true)
            {
                Console.WriteLine("\n --Menu--");
                Console.WriteLine("1.Create new Theater:");
                Console.WriteLine("2.Create new Genre:");
                Console.WriteLine("3.Create new Movie:");
                Console.WriteLine("4.Sign in Theater:");
                Console.WriteLine("5.Exit");
                Console.Write("Choose any variant:");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Input theater name:");
                        string theaterName = Console.ReadLine();
                        Array.Resize(ref theaters, theaters.Length + 1);
                        theaters[theaters.Length - 1] = new Theater(theaterName);
                        Console.WriteLine($"{theaterName} is created");
                        break;

                    case "2":
                        Console.WriteLine("Input Genre name:");
                        string genreName = Console.ReadLine();
                        Array.Resize(ref genres, genres.Length + 1);
                        genres[genres.Length - 1] = new Genre(genreName);
                        Console.WriteLine($"{genreName} genre is created");
                        break;

                    case "3":
                        if (genres.Length == 0)
                        {
                            Console.WriteLine("Create genre");
                            break;
                        }

                        Console.Write("Input movie name: ");
                        string movieName = Console.ReadLine();

                        Console.Write("Input name of director: ");
                        string director = Console.ReadLine();

                        Console.WriteLine("Input genre: ");
                        for (int i = 0; i < genres.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {genres[i].Name}");
                        }
                        int genreIndex = int.Parse(Console.ReadLine()) - 1;
                        Genre selectedGenre = genres[genreIndex];

                        Console.Write("Age Limit (13,16,18): ");
                        int ageLimit = int.Parse(Console.ReadLine());

                        Array.Resize(ref movies, movies.Length + 1);
                        movies[movies.Length - 1] = new Movie(movieName, director, selectedGenre, ageLimit);
                        Console.WriteLine($"Film '{movieName}' yaradıldı!");
                        break;

                    case "4":

                        if (theaters.Length == 0)
                        {
                            Console.WriteLine("U should create theater before this");
                            break;
                        }

                        Console.WriteLine("Currently theatres:");
                        for (int i = 0; i < theaters.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {theaters[i].Name}");
                        }
                        int theaterIndex = int.Parse(Console.ReadLine()) - 1;
                        Theater selectedTheater = theaters[theaterIndex];

                        while (true)
                        {
                            Console.WriteLine($"\n--- {selectedTheater.Name} Menyu ---");
                            Console.WriteLine("1. Add movie");
                            Console.WriteLine("2. show movies");
                            Console.WriteLine("3. remove movie");
                            Console.WriteLine("4. exit");
                            Console.Write("Seçim ");
                            string tChoice = Console.ReadLine();

                            if (tChoice == "4") break;

                            switch (tChoice)
                            {
                                case "1":
                                    if (movies.Length == 0)
                                    {
                                        Console.WriteLine(" Create movie:");
                                        break;
                                    }
                                    Console.WriteLine("Currently movies:");
                                    for (int i = 0; i < movies.Length; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {movies[i].Name}");
                                    }
                                    int movieIndex = int.Parse(Console.ReadLine()) - 1;
                                    selectedTheater.AddMovie(movies[movieIndex]);
                                    break;

                                case "2":
                                    selectedTheater.ListAllMovies();
                                    break;
                                
                                case "3": 
                                    if (selectedTheater == null)
                                    {
                                        Console.WriteLine("Choose theater before this");
                                        break;
                                    }
                                    selectedTheater.ListAllMovies();
                                    Console.Write("Input which movie:");
                                    int removeIndex = int.Parse(Console.ReadLine()) - 1;
                                    if (removeIndex >= 0 && removeIndex < movies.Length)
                                        selectedTheater.RemoveMovie(movies[removeIndex]);
                                    break;

                                default:
                                    Console.WriteLine("Wrong pick");
                                    break;
                            }   
                        }
                        break;

                    case "5":
                        Console.WriteLine("stop");
                        return;

                    default:
                        Console.WriteLine("wrong pick");
                        break;
                }
            }
        }
    }
}

