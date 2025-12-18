using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HillerødSejlklubLibrary
{
    public class Boat
    {
        public int BoatId { get; set; }
        public string Name { get; set; }
        public string SailNumber { get; set; }
        public string Type { get; set; }
        public Engine Engine { get; set; }
        public List<MaintenanceEntry> MaintenanceLog { get; set; } = new List<MaintenanceEntry>();


        public void AddMaintenance(string description)
        {
            MaintenanceLog.Add(new MaintenanceEntry { Id = MaintenanceLog.Count + 1, Description = description });
        }


        public string GetInfo() => $"{BoatId} - {Name} ({Type}), Sail: {SailNumber}";
    }
}
