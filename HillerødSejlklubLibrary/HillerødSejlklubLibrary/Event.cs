using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HillerødSejlklubLibrary
{
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public List<int> AttendeeIds { get; set; } = new List<int>();


        public void AddAttendee(int memberId)
        {
            if (!AttendeeIds.Contains(memberId))
                AttendeeIds.Add(memberId);
        }


        public string GetInfo() => $"Event {EventId}: {Title} ({Start} - {End}), deltagere: {AttendeeIds.Count}";
    }
}

