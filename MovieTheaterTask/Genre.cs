using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheaterTask
{
    public class Genre : BaseClass
    {
        private static int _IdCounter = 0;
        public Genre(string name)
        {
            _IdCounter++;
            Id = _IdCounter;
            Name = name;
        }
    }
}
