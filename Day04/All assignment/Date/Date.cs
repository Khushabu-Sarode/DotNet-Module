using System;
using System.Collections.Generic;
using System.Text;

namespace Dotnet
{
    public class Date
    {
        public int DD { get; set; }
        public int MM { get; set; }
        public int YYYY { get; set; }

        public String Display()
        {
            return $"{DD}/{MM}/{YYYY}";
        }
    }
}
