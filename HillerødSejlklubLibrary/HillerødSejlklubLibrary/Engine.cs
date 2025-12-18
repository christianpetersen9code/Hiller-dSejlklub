using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HillerødSejlklubLibrary
{
    public class Engine
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public double PowerKw { get; set; }


        public string GetInfo() => $"{Manufacturer} {Model}, {PowerKw} kW";
    }
}
