using Flight_Management_System.MODELS;
using Microsoft.Win32;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace Flight_Management_System
{
    internal class Program
    {
        //system storage 
        //5 empty lists exist in memory under context 
        public static FlightContext context = new FlightContext()
        {
            Passengers = new List<Passenger>(),
            Pilots = new List<Pilot>(),
            Flights = new List<Flight>(),
            Bookings = new List<Booking>(),
            Aircrafts = new List<Aircraft>()
        };

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //1  - Register a Passenger
      public static void RegisterPassenger()
        {
            Console.WriteLine("\n=== Register Passenger ===");

            // Inputs
            Console.WriteLine("ENTER YOUR NAME:");
            string name = Console.ReadLine();
            Console.WriteLine("ENTER YOUR EMAIL:");
            string email = Console.ReadLine();
            Console.WriteLine("ENTER YOUR PHONE NUMBER:");
            string phone = Console.ReadLine();
            Console.WriteLine("ENTER YOUR PASSPORT NUMBER:");
            string passNumber = Console.ReadLine();
            Console.WriteLine("ENTER YOUR NATIONALITY:");
            string nationality = Console.ReadLine();

            // 1. CHECK THE PASSPORT NUMBER => MUST BE UNIQUE
            bool passportExists = context.Passengers.Any(pass => pass.passportNumber == passNumber);

            if (passportExists)
            {
                Console.WriteLine("ERROR: Passenger with this passport number already exists!");
                return;
            }

            // 2. GENERATE UNIQUE ID:
            int passengerId = (context.Passengers.Count) + 1;

            // 3. Add to context
            context.Passengers.Add(new Passenger
            {
                passengerId = passengerId,
                passengerName = name,
                passengerEmail = email,
                passengerPhone = phone,
                passportNumber = passNumber,
                nationality = nationality
            });

            // Output
            Console.WriteLine($"THE PASSENGER ADDED SUCCESSFULLY. ASSIGNED ID: {passengerId}");
        }

         
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
       
        //2  - Add an Aircraft
        public static void AddAircraft()
        {
            Console.WriteLine("\n=== Add Aircraft  ===");

            //inputs
            Console.WriteLine("ENTER AIRCRAFT MODEL:");
            string model = Console.ReadLine();
            Console.WriteLine("ENTER TOTAL NUMBER OF SEATS:");
            int totalSeats =int.Parse(Console.ReadLine());

            //GENERATE UNIQUE ID:
            int aircraftId = (context.Aircrafts.Count) + 1;
           
            context.Aircrafts.Add(new Aircraft
            {
                aircraftId = aircraftId,
                model = model,
                totalSeats = totalSeats,
                isOperational = true
            });

            //output
            Console.WriteLine($"THE AIRCRAFT ADDED SUCCESSFULY .ASSIGNED ID:{aircraftId}");

        }
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //3  - Register a Pilot
        public static void RegisterPilot() 
        {
            Console.WriteLine("\n=== Register Pilot  ===");
            //inputs
            Console.WriteLine("ENTER YOUR NAME:");
            string name = Console.ReadLine();
            Console.WriteLine("ENTER YOUR PHONE NUMBER:");
            string phone = Console.ReadLine();
            Console.WriteLine("ENTER YOUR LICENSE NUMBER:");
            string licenseNumber = Console.ReadLine();
            Console.WriteLine("ENTER Flight HOURS:");
            int hours = Convert.ToInt32(Console.ReadLine());
            //GENERATE UNIQUE ID:
            int pilotId = (context.Pilots.Count) + 1;

            context.Pilots.Add(new Pilot
            {
                pilotId = pilotId,
                pilotName = name,
                pilotPhone = phone,
                licenseNumber = licenseNumber,
                flightHours=hours,
                isAvailable=true
            });

            //output
            Console.WriteLine($"THE PILOT ADDED SUCCESSFULY .ASSIGNED ID:{pilotId}");
        }
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //4  - View All Flights
        public static void ViewAllFlights()
        {
            Console.WriteLine("\n=== View All Flights ===");
            if (context.Flights.Count == 0)
            {
                Console.WriteLine("NO FLIGHTS FOUND");
                return;
            }

            foreach (Flight F in context.Flights)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"FLIGHT CODE:      {F.flightCode}");
                Console.WriteLine($"ROUTE:            {F.origin} ---> {F.destination}"); 
                Console.WriteLine($"DEPARTURE DATE:   {F.departureDate} AT {F.departureTime}");
                Console.WriteLine($"AIRCRAFT ID:      {F.aircraftId}");
                Console.WriteLine($"PILOT ID:         {F.pilotId}");
                Console.WriteLine($"AVAILABLE SEATS:  {F.availableSeats}"); 
                Console.WriteLine($"TICKET PRICE:     {F.ticketPrice} OMR"); 
                Console.WriteLine($"FLIGHT DURATION:  {F.flightDuration}");
                Console.WriteLine($"STATUS:           {F.status}");
            }
            Console.WriteLine("--------------------------------------------------");
        }
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //5  - Schedule a Flight
        public static void ScheduleFlight()
        {
            Console.WriteLine("\n=== Schedule Flight ===");

        // Read aircraft ID from user

        Console.Write("Enter Aircraft ID: ");
            int aircraftId = int.Parse(Console.ReadLine());

            // LINQ: Find the selected aircraft
            //check the aircraft id , if it is there or not in Aircrafts lists:

            Aircraft chosenAircraft = context.Aircrafts.FirstOrDefault(a => a.aircraftId == aircraftId);

            // Ensure aircraft exists 
            if (chosenAircraft == null)
            {
                Console.WriteLine("Aircraft not found.");
                return;
            }
            // Aircraft must be operational
            if (chosenAircraft.isOperational == false)
            {
                Console.WriteLine("Aircraft is not operational.");
                return;
            }

            ////////////////////////////////////////////////////////////////
            // Read pilot ID
            Console.Write("Enter Pilot ID: ");
            int pilotId = int.Parse(Console.ReadLine());


            // LINQ: Find the selected pilot 

            Pilot pilotLists =context.Pilots.FirstOrDefault(p => p.pilotId == pilotId);

            // Ensure pilot exists 
            if (pilotLists == null)
            {
                Console.WriteLine("Pilot not found.");
                return;
            }

            // Pilot must be available for assignment
            if (pilotLists.isAvailable == false)
            {
                Console.WriteLine("Pilot is not available.");
                return;
            }

            ///////////////////////////////////////////////////////////
            // Read flight details
            Console.Write("Enter Origin: ");
            string origin = Console.ReadLine();

            Console.Write("Enter Destination: ");
            string destination = Console.ReadLine();

            Console.Write("Enter Departure Date: ");
            string departureDate = Console.ReadLine();

            Console.Write("Enter Departure Time: ");
            string departureTime = Console.ReadLine();

            Console.Write("Enter Ticket Price: ");
            decimal ticketPrice = decimal.Parse(Console.ReadLine());

            Console.Write("Enter Flight Duration ");
            int duration = int.Parse(Console.ReadLine());

            //////////////////////////////////////////////////////////////

            //GENERATE UNIQUE ID AND UNIQE CODE:
            int flightId = (context.Flights.Count) + 1;
          
            // Automatically generate flight code
            string flightCode = $"OA-{100 + flightId}";

            //////////////////////////////////////////////////////////

            context.Flights.Add(new Flight
            {
                flightId = flightId,
                flightCode = flightCode,
                aircraftId = aircraftId,
                pilotId = pilotId,
                origin = origin,
                destination = destination,
                departureDate = departureDate,
                departureTime = departureTime,
                ticketPrice = ticketPrice,
                flightDuration= duration,

                // Available seats come from the selected aircraft
                availableSeats = chosenAircraft.totalSeats,

                // New flights start as Scheduled
                status = "Scheduled"
            });
            // Display confirmation
            Console.WriteLine("\nFlight Scheduled Successfully.");
            Console.WriteLine($"Flight ID: {flightId} , Flight Code: {flightCode}");

        }
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //6  - Book a Flight
        public static void BookFlight() 
        {
            Console.WriteLine("\n=== Book A Flight ===");

            Console.WriteLine("Enter Passenger ID");
            int passengerId= int.Parse(Console.ReadLine());

            bool choosenPassenger = context.Passengers.Any(p => p.passengerId == passengerId);
            if (choosenPassenger == false)
            {
                Console.WriteLine("Passenger Not Found");
                return;
            }
            //////////////////////////////////////////////////////////////////
            Console.WriteLine("Enter Destination :");
            string destination = Console.ReadLine();

            Flight choosenFLight = context.Flights.FirstOrDefault(f => f.destination.ToLower() == destination);
            if (choosenFLight == null)
            {
                Console.WriteLine("Flight Not Found");
                return;
            }
            
            if( choosenFLight.availableSeats <= 0) 
            {
                Console.WriteLine("Sorry, No Available Seats on this flight!");
                return;
            }

            if(choosenFLight.status != "Scheduled")
            {
                Console.WriteLine($"Cannot book. Flight status is: {choosenFLight.status}");
                return;
            }


            //////////////////////////////////////////////////////////////////////

            //generate ID:
            int bookingId = (context.Bookings.Count) + 1;

            //the flight's available seat count decreases by one
            choosenFLight.availableSeats--;

            context.Bookings.Add(new Booking
            {
                bookingId = bookingId,
                passengerId = passengerId,
                flightId = choosenFLight.flightId,
                seatNumber = $"A-{bookingId}",  // النتيجة ستكون: A-1, A-2, A-3...
                bookingDate = DateTime.Now.ToString("yyyy-MM-dd"),
                totalPrice = choosenFLight.ticketPrice,
                status = "Confirmed"
            });
            Console.WriteLine($"Booking Successful! Assigned Booking ID: {bookingId}");

        }
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //7  - Cancel a Booking
        public static void CancelBooking()
        {
            Console.WriteLine("\n=== Cancel Booking ===");

            Console.WriteLine("Enter Booking Id:");
            int bookingId = int.Parse(Console.ReadLine());


            // search for the first booking that has same id:
            Booking booking = context.Bookings.FirstOrDefault(b => b.bookingId == bookingId);

            if (booking == null)
            {
                Console.WriteLine("Error: Booking ID not found.");
                return;
            }

            if (booking.status == "Cancelled")
            {
                Console.WriteLine("Error: This Booking is already cancelled.");
                return;
            }

            //change current state to cancelled
            booking.status = "Cancelled";

            //check id:
            Flight flight = context.Flights.FirstOrDefault(f => f.flightId == booking.flightId);

            //الرحلة موجودة بالفعل وليست فارغة
            if (flight != null)
            {
                flight.availableSeats++;
                Console.WriteLine($"Booking {bookingId} successfully cancelled.");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //8  - Depart a Flight
        public static void DepartFlight() 
        { 
          
           Console.WriteLine("\n=== Depart Flight ===");
           Console.WriteLine("Enter Flight Id:");
           int flightId = int.Parse(Console.ReadLine());

           Flight flight = context.Flights.FirstOrDefault(f => f.flightId == flightId);
            if (flight == null)
            {
               Console.WriteLine("Flight Not Found");
               return ;
            }
            if (flight.status != "Scheduled")
            {
                Console.WriteLine("Only Scheduled Flight Can Be Depart");
                return;
            }

            //update the status:
            flight.status = "Departed";

            ///////////////////////////////////////////////////////////////////////

            Pilot pilot = context.Pilots.FirstOrDefault(p => p.pilotId == flight.pilotId);

       
            if (pilot != null)
            {
                pilot.flightHours += flight.flightDuration;
                pilot.isAvailable = true;
            }

            Console.WriteLine($"Flight {flightId} has departed successfully. Pilot hours updated.");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        // 9  - Cancel a Flight
        public static void CancelFlight() 
        {
            Console.WriteLine("\n=== Cancel Flight ===");
            //------------------
            //1-Cancel Flight:
            //------------------
            Console.WriteLine("Enter Flight Id:");
            int flightId = int.Parse(Console.ReadLine());

            // search for the first Flight that has same id:
            Flight flight = context.Flights.FirstOrDefault(f => f.flightId == flightId);

            if (flight == null)
            {
                Console.WriteLine("Error: Flight ID not found.");
                return;
            }

            if (flight.status == "Cancelled")
            {
                Console.WriteLine("Error: This Flight is already cancelled.");
                return;
            }

            //change current state to cancelled
            flight.status = "Cancelled";

            ////////////////////////////////////////////////////////////////////////////

            //------------------
            //2-Cancel Booking:
            //------------------
            List<Booking> bookingsLists = context.Bookings.Where(b => b.flightId == flightId).ToList();

            if (bookingsLists.Count == 0)
            {
                Console.WriteLine("Error: Flight ID not found.");
                return;
            }

            foreach (Booking b in bookingsLists)
            {
                b.status = "Cancelled";

                //-----------------------
                //3-Inform Passenger:
                //-----------------------
                Passenger passenger = context.Passengers.FirstOrDefault(P => P.passengerId == b.passengerId);

                Console.WriteLine($"[NOTIFICATION]: Passenger '{passenger.passengerName}' has been notified about the cancellation.");
            }

            ////////////////////////////////////////////////////////////////////////////

            //-------------------------------
            //4-Make Seat Available Again:
            //-------------------------------
            Aircraft aircraft = context.Aircrafts.FirstOrDefault(a => a.aircraftId == flight.aircraftId);
            if (aircraft != null)
            {
                flight.availableSeats = aircraft.totalSeats;
            }
            ///////////////////////////////////////////////////////////////////////////
            
            //-------------------------------
            //5-Make Pilot Available Again:
            //-------------------------------
            Pilot pilot = context.Pilots.FirstOrDefault(p => p.pilotId == flight.pilotId);
            if(pilot != null) 
            {
             pilot.isAvailable = true;
            }

            ///////////////////////////////////////////////////////////////////////////

            //----------------------------------------------------------------
            //6-system reports system reports how many bookings were affected:
            //-----------------------------------------------------------------
            Console.WriteLine($"\n[REPORT]: Flight {flightId} successfully cancelled.");
            Console.WriteLine($"[REPORT]: Total Bookings Affected: {bookingsLists.Count}");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //10 - Passenger Booking History
        public static void PassengerBookingHistory() 
        {
            Console.WriteLine("\n=== Passenger Booking History ===");
            
            // Enter Passenger Id To check:
            Console.WriteLine("Enter Passenger Id:");
            int passengerId = int.Parse(Console.ReadLine());

            Passenger passenger = context.Passengers.FirstOrDefault(P => P.passengerId == passengerId);

            if (passenger == null)
            {
                Console.WriteLine("NO PASSENGERS FOUND ...");
                return;
            }

            //Bring All Booking That Has Same Passenger ID:
           List<Booking> bookingHistory= context.Bookings.Where(b => b.passengerId == passenger.passengerId).ToList();
           if(bookingHistory.Count == 0) 
           {
                Console.WriteLine($"Passenger '{passenger.passengerName}' has no booking history.");
                return;
           }

            Console.WriteLine($"\nBooking History for Passenger: {passenger.passengerName}");

            //Read Details for That Bookings:
            foreach (Booking b in context.Bookings)
            {
                Console.WriteLine($"Booking ID: {b.bookingId} | Flight ID: {b.flightId} | Date: {b.bookingDate} | Price: {b.totalPrice} OMR | Status: {b.status}");
            }

            //Find Total Price For Passenger --Only Confirmed Booking. 
           decimal findTotalPrice=context.Bookings.Where(b => b.passengerId==passenger.passengerId && b.status== "Confirmed")
                                         .Sum(b => b.totalPrice);

            Console.WriteLine($"Total Amount Spent on Confirmed Flights: {findTotalPrice} OMR\n");
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        // 11 - Flight Revenue & Load Factor Report
        public static void FlightRevenueReport() 
        {
            Console.WriteLine("\n=== Financial & Operational Performance Report ===");

            if (context.Flights.Count == 0)
            {
                Console.WriteLine("No flights available to generate report.");
                return;
            }

            var sortedFlights = context.Flights.OrderByDescending(f => context.Bookings.Where(b => b.flightId == f.flightId && b.status == "Confirmed").Sum(b => b.totalPrice));
           
            foreach (Flight f in sortedFlights)
            {
                //**Calculate Revenue for each flight that confirmed only:
                decimal flightRevenue = context.Bookings
                                   .Where(b => b.flightId == f.flightId && b.status == "Confirmed")
                                   .Sum(b => b.totalPrice);

                //**Calculate Load Factor:

                 //1-count the total number of booked seat:
                int bookedSeats = context.Bookings.Count(b => b.flightId == f.flightId && b.status == "Confirmed");

                //2-default value for load Factor Percentage
                double loadFactorPercentage = 0;

                //3-bring total Seats price from Aircraft:

                Aircraft aircraft = context.Aircrafts.FirstOrDefault(a => a.aircraftId == f.aircraftId);

                if (aircraft != null && aircraft.totalSeats > 0)
                {
                   
                    loadFactorPercentage = ((double)bookedSeats / aircraft.totalSeats) * 100;
                }

                //-Print the operational and financial details directly
                Console.WriteLine($"Flight: {f.flightCode} | Route: {f.origin} -> {f.destination} | Profit: {flightRevenue} OMR | Load Factor: {loadFactorPercentage:F1}%");


            }
            //-Calculate and print the grand total revenue for the entire airport at the end
            decimal grandTotal = context.Bookings
                .Where(b => b.status == "Confirmed")
                .Sum(b => b.totalPrice);

            Console.WriteLine($"\n GRAND TOTAL REVENUE FOR ALL FLIGHTS: {grandTotal} OMR\n");
        }

        static void Main(string[] args)
         {
            bool exit = false;

            while (exit == false)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("   Flight Management System");
                Console.WriteLine("========================================");
                Console.WriteLine(" 1  - Register a Passenger"); //add , List (Passengers)
                Console.WriteLine(" 2  - Add an Aircraft"); //add , List(Aircrafts)
                Console.WriteLine(" 3  - Register a Pilot"); //add , List(Pilots)
                Console.WriteLine(" 4  - View All Flights"); //read , List(Flights)
                Console.WriteLine(" 5  - Schedule a Flight"); //add , List(Flights) & read , List(Aircrafts/Pilots)
                Console.WriteLine(" 6  - Book a Flight"); //add , List(Bookings) & update , List(Flights)
                Console.WriteLine(" 7  - Cancel a Booking"); //update , List(Bookings) & update , List(Flights)
                Console.WriteLine(" 8  - Depart a Flight"); //update , List(Flights)
                Console.WriteLine(" 9  - Cancel a Flight"); //update , List(Flights) & update , List(Bookings)
                Console.WriteLine(" 10 - Passenger Booking History"); //read , List(Bookings)
                Console.WriteLine(" 11 - Flight Revenue & Load Factor Report"); //read , List(Flights/Bookings/Aircrafts)
                Console.WriteLine(" 0  - Exit");
                Console.WriteLine("========================================");
                Console.Write("Select option: ");

                int option = int.Parse(Console.ReadLine());

                switch (option)  
                {
                    case 1:RegisterPassenger();break;
                    case 2:AddAircraft(); break;
                    case 3:RegisterPilot();break;
                    case 4:ViewAllFlights();break;
                    case 5:ScheduleFlight();break;
                    case 6:BookFlight();break;
                    case 7:CancelBooking();break;
                    case 8:DepartFlight();break;
                    case 9:CancelFlight();break;
                    case 10:PassengerBookingHistory();break;
                    case 11:FlightRevenueReport();break;
                    case 0: exit = true; break;
                    default:
                        Console.WriteLine("Invalid choice! Please enter a number between 1 and 11.");
                        break;             
                }
                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine("Goodbye!");
        }
    }
}
