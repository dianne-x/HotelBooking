using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace HotelBooking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "hotelbookings.csv";

            CsvHotelBookingReader reader = new CsvHotelBookingReader();
            List<HotelBooking> bookings = reader.ReadBookings(filePath);

            if (bookings.Count > 0)
            {
                BookingReportService reportService = new BookingReportService(bookings);
                reportService.GenerateReport();

                // Output for the optional extra task
                reportService.PrintAverageNightsPerRoomType();
            }

            Console.ReadLine();
        }


        public class HotelBooking
        {
            public int BookingId { get; set; }
            public string GuestName { get; set; }
            public string RoomType { get; set; }
            public int Nights { get; set; }
            public double PricePerNight { get; set; }
            public double BreakfastFee { get; set; }
            public double Discount { get; set; }

            public double GetTotalPrice()
            {
                return (Nights * PricePerNight) + BreakfastFee - Discount;
            }
        }

        public class CsvHotelBookingReader
        {
            public List<HotelBooking> ReadBookings(string filePath)
            {
                var bookings = new List<HotelBooking>();

                // Handle the case when the CSV file cannot be found
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Error: The file '{filePath}' cannot be found.");
                    return bookings;
                }

                string[] lines = File.ReadAllLines(filePath);

                // Start loop from 1 to skip the header row
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    string[] data = lines[i].Split(',');

                    // Create a HotelBooking object from every data row
                    HotelBooking booking = new HotelBooking
                    {
                        BookingId = int.Parse(data[0], CultureInfo.InvariantCulture),
                        GuestName = data[1],
                        RoomType = data[2],
                        Nights = int.Parse(data[3], CultureInfo.InvariantCulture),
                        PricePerNight = double.Parse(data[4], CultureInfo.InvariantCulture),
                        BreakfastFee = double.Parse(data[5], CultureInfo.InvariantCulture),
                        Discount = double.Parse(data[6], CultureInfo.InvariantCulture)
                    };

                    bookings.Add(booking);
                }

                return bookings;
            }
        }

        public class RoomTypeSummary
        {
            public string RoomType { get; set; }
            public int BookingsCount { get; set; }
            public int TotalNights { get; set; }
            public double TotalRevenue { get; set; }
        }


        public class BookingReportService
        {
            private readonly List<HotelBooking> _bookings;

            public BookingReportService(List<HotelBooking> bookings)
            {
                _bookings = bookings;
            }

            public void GenerateReport()
            {
                if (_bookings == null || _bookings.Count == 0) return;

                Console.WriteLine("HOTEL BOOKING REPORT");
                Console.WriteLine("------------------------------------------------------------");

                // Calculate total revenue and average booking price
                double totalRevenue = 0;
                foreach (var b in _bookings)
                {
                    totalRevenue += b.GetTotalPrice();
                }
                double averagePrice = totalRevenue / _bookings.Count;

                Console.WriteLine($"Total revenue: ${totalRevenue:F2}");
                Console.WriteLine($"Average booking price: ${averagePrice:F2}");

                // Find the longest stay and highest revenue booking
                HotelBooking longestStay = _bookings[0];
                HotelBooking highestRevenue = _bookings[0];

                foreach (var b in _bookings)
                {
                    if (b.Nights > longestStay.Nights)
                    {
                        longestStay = b;
                    }
                    if (b.GetTotalPrice() > highestRevenue.GetTotalPrice())
                    {
                        highestRevenue = b;
                    }
                }

                Console.WriteLine("Longest stay:");
                Console.WriteLine($"{longestStay.GuestName} - {longestStay.RoomType} - {longestStay.Nights} nights");

                Console.WriteLine("Highest revenue booking:");
                Console.WriteLine($"{highestRevenue.GuestName} - {highestRevenue.RoomType} - ${highestRevenue.GetTotalPrice():F2}");

                // Summary by room type using a Dictionary
                Dictionary<string, RoomTypeSummary> roomSummaries = new Dictionary<string, RoomTypeSummary>();

                foreach (var b in _bookings)
                {
                    if (!roomSummaries.ContainsKey(b.RoomType))
                    {
                        roomSummaries[b.RoomType] = new RoomTypeSummary
                        {
                            RoomType = b.RoomType,
                            BookingsCount = 0,
                            TotalNights = 0,
                            TotalRevenue = 0
                        };
                    }

                    roomSummaries[b.RoomType].BookingsCount++;
                    roomSummaries[b.RoomType].TotalNights += b.Nights;
                    roomSummaries[b.RoomType].TotalRevenue += b.GetTotalPrice();
                }

                // Sort the summary in descending order by total revenue
                var sortedSummaries = roomSummaries.Values.OrderByDescending(s => s.TotalRevenue).ToList();

                Console.WriteLine("Revenue by room type:");
                foreach (var s in sortedSummaries)
                {
                    Console.WriteLine($"{s.RoomType,-12} Bookings: {s.BookingsCount,-3} Nights: {s.TotalNights,-4} Revenue: ${s.TotalRevenue:F2}");
                }

                // Bookings above 500 USD
                Console.WriteLine("Bookings above $500:");
                var highValueBookings = new List<HotelBooking>();

                foreach (var b in _bookings)
                {
                    if (b.GetTotalPrice() > 500)
                    {
                        highValueBookings.Add(b);
                    }
                }

                // Display these bookings in descending order by total price
                highValueBookings = highValueBookings.OrderByDescending(b => b.GetTotalPrice()).ToList();

                foreach (var b in highValueBookings)
                {
                    Console.WriteLine($"{b.GuestName} ({b.RoomType}) - {b.Nights} nights - ${b.GetTotalPrice():F2}");
                }
            }

            // Optional extra task: average number of nights for each room type
            public void PrintAverageNightsPerRoomType()
            {
                if (_bookings == null || _bookings.Count == 0) return;

                Console.WriteLine();
                Dictionary<string, int> roomCounts = new Dictionary<string, int>();
                Dictionary<string, int> roomNights = new Dictionary<string, int>();

                foreach (var b in _bookings)
                {
                    if (!roomCounts.ContainsKey(b.RoomType))
                    {
                        roomCounts[b.RoomType] = 0;
                        roomNights[b.RoomType] = 0;
                    }
                    roomCounts[b.RoomType]++;
                    roomNights[b.RoomType] += b.Nights;
                }

                // Displaying in descending order matching the assignment's suggested output
                var orderedKeys = roomCounts.Keys.OrderByDescending(k => (double)roomNights[k] / roomCounts[k]).ToList();

                foreach (var key in orderedKeys)
                {
                    double avgNights = (double)roomNights[key] / roomCounts[key];
                    Console.WriteLine($"{key} - Average nights: {avgNights:F2}");
                }
            }
        }

    }
}
