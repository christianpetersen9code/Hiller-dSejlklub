using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HillerødSejlklubLibrary
{
    public class MaintenanceEntry
    {
        public int Id { get; set; }
        public string Description { get; set; }


        public string GetInfo() => $"{Id}: {Description}";
    }
}
