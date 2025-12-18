using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HillerødSejlklubLibrary
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int BoatId { get; set; }
        public int MemberId { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string Destination { get; set; }


        public string GetInfo() => $"Booking {BookingId}: Boat {BoatId} for Member {MemberId} from {From} to {To} at {Destination}";
    }
}
