using HillerødSejlklubLibrary;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Opret medlemmer
        Member member1 = new Member
        {
            MemberId = 1,
            Name = "Christian Petersen",
            Email = "chp011@edu.zealand.dk",
            Phone = "42274327"
        };

        Member member2 = new Member
        {
            MemberId = 2,
            Name = "Anna Jensen",
            Email = "anna@mail.dk",
            Phone = "12121212"
        };

        Console.WriteLine("Medlemmer:");
        Console.WriteLine(member1.GetInfo());
        Console.WriteLine(member2.GetInfo());

        // Opret både
        Boat boat1 = new Boat
        {
            BoatId = 1,
            Name = "Sørøverskibet",
            Type = "Motorbåd",
            SailNumber = "123123",
            Engine = new Engine
            {
                Manufacturer = "Yamaha",
                Model = "X100",
                PowerKw = 10
            }
        };

        Boat boat2 = new Boat
        {
            BoatId = 2,
            Name = "Kim",
            Type = "Giga Yacht",
            SailNumber = "123456"
        };

        boat1.AddMaintenance("Bundmaling");
        boat2.AddMaintenance("Ror reparation");

        Console.WriteLine("\nBåde og vedligeholdelse:");

        List<Boat> boats = new List<Boat> { boat1, boat2 };
        foreach (Boat boat in boats)
        {
            Console.WriteLine(boat.GetInfo());

            foreach (MaintenanceEntry m in boat.MaintenanceLog)
            {
                Console.WriteLine("  Vedligeholdelse: " + m.GetInfo());
            }

            if (boat.Engine != null)
            {
                Console.WriteLine("  Motor: " + boat.Engine.GetInfo());
            }
        }

        // Opret bookinger
        Booking booking1 = new Booking
        {
            BookingId = 1,
            BoatId = boat1.BoatId,
            MemberId = member1.MemberId,
            From = DateTime.Now,
            To = DateTime.Now.AddHours(3),
            Destination = "Hillerød Sø"
        };

        Booking booking2 = new Booking
        {
            BookingId = 2,
            BoatId = boat2.BoatId,
            MemberId = member2.MemberId,
            From = DateTime.Now,
            To = DateTime.Now.AddHours(2),
            Destination = "Garda søen"
        };

        Console.WriteLine("\nBookinger:");
        Console.WriteLine(booking1.GetInfo());
        Console.WriteLine(booking2.GetInfo());

        // Opret event
        Event event1 = new Event
        {
            EventId = 1,
            Title = "VinterSejlads",
            Start = DateTime.Now,
            End = DateTime.Now.AddHours(5)
        };

        event1.AddAttendee(member1.MemberId);
        event1.AddAttendee(member2.MemberId);

        Console.WriteLine("\nEvents:");
        Console.WriteLine(event1.GetInfo());

        // Demonstration af metoder
        Console.WriteLine("\nTilføj ny vedligeholdelse til Sørøverskibet:");
        boat1.AddMaintenance("Motorservice");

        foreach (MaintenanceEntry m in boat1.MaintenanceLog)
        {
            Console.WriteLine("  Vedligeholdelse: " + m.GetInfo());
        }

        Console.WriteLine("\nTilføj ny deltager til event:");
        Member member3 = new Member
        {
            MemberId = 3,
            Name = "Peter Nielsen",
            Email = "peter@mail.dk",
            Phone = "55555555"
        };

        event1.AddAttendee(member3.MemberId);
        Console.WriteLine(event1.GetInfo());
    }
}
