using Flight_Management_System.MODELS;
using Microsoft.Win32;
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
            Console.WriteLine("\n=== Register Passenger  ===");

            //inputs
            Console.WriteLine("ENTER YOUR NAME:");
            string name=Console.ReadLine();
            Console.WriteLine("ENTER YOUR EMAIL:");
            string email = Console.ReadLine();
            Console.WriteLine("ENTER YOUR PHONE NUMBER:");
            string phone = Console.ReadLine();
            Console.WriteLine("ENTER YOUR PASSPORT NUMBER:");
            string passNumber = Console.ReadLine();
            Console.WriteLine("ENTER YOUR NATIONALITY:");
            string nationality = Console.ReadLine();

            //GENERATE UNIQUE ID:
            int passengerId = (context.Aircrafts.Count) + 1;

            //CHECK THE PASSENGER NUMBER => MUST BE UNIQUE
            bool passportCheck = context.Passengers.Any(pass => pass.passportNumber == passNumber);
            if (passportCheck == false)
            {
                Console.WriteLine("NO PASSENGERS FOUND ...");
                return;
            }

            context.Passengers.Add(new Passenger
            {
                passengerId=passengerId,
                passengerName= name,
                passengerEmail=email,
                passengerPhone=phone,
                passportNumber=passNumber,
                nationality=nationality
            });

            //output
            Console.WriteLine($"THE PASSENGER ADDED SUCCESSFULY .ASSIGNED ID:{passengerId}");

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
           
            //GENERATE UNIQUE ID:
            int pilotId = (context.Pilots.Count) + 1;

            context.Pilots.Add(new Pilot
            {
                pilotId = pilotId,
                pilotName = name,
                pilotPhone = phone,
                licenseNumber = licenseNumber,
                flightHours=0,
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
            if( context.Flights.Count == 0)
            {
                Console.WriteLine("NO FLIGHTS FOUND");
                return;
            }

            foreach (Flight F in context.Flights)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"FLIGHT CODE:      {F.flightCode}");
                Console.WriteLine($"ROUTE:            {F.Origin} ---> {F.Destination}");
                Console.WriteLine($"DEPARTURE DATE:   {F.DepartureDate} AT {F.DepartureTime}");
                Console.WriteLine($"AIRCRAFT ID:      {F.aircraftId}");
                Console.WriteLine($"PILOT ID:         {F.PilotId}");
                Console.WriteLine($"AVAILABLE SEATS:  {F.AvailableSeats}");
                Console.WriteLine($"TICKET PRICE:     {F.TicketPrice} OMR");
                Console.WriteLine($"FLIGHT DURATION:     {F.flightDuration}");
                Console.WriteLine($"STATUS:           {F.Status}");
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
            Console.WriteLine("Enter Flight Code:");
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

            //Enter date
            Console.WriteLine("Enter Booking Date:");
            string date = Console.ReadLine();

            ////////////////////////////
            //generate ID:
            int bookingId = (context.Bookings.Count) + 1;

            //the flight's available seat count decreases by one
            choosenFLight.availableSeats--;

            context.Bookings.Add(new Booking
            {
                bookingId = bookingId,
                passengerId = passengerId,
                flightId = choosenFLight.flightId,
                seatNumber =$"A-{bookingId}",  // النتيجة ستكون: A-1, A-2, A-3...
                bookingDate = date,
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
            }

            Console.WriteLine($"Flight {flightId} has departed successfully. Pilot hours updated.");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        // 9  - Cancel a Flight
        public static void CancelFlight() { }




























        //10 - Passenger Booking History
        public static void PassengerBookingHistory() { }

        // 11 - Flight Revenue & Load Factor Report
        public static void FlightRevenueReport() { }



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
