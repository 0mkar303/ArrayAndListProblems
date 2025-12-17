using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVitalSignsAverage
{


    class ClinicManagementSystem
    {
        static void Main()
        {

            int[] roomCapacities = { 2, 2, 2, 2 };


            List<string> waitingPatients = new List<string>();
            List<DateTime> appointments = new List<DateTime>();

            const int TOTAL_ROOMS = 4;

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- HCA Clinic Management Menu ---");
                Console.WriteLine("1. Add patient to waiting list");
                Console.WriteLine("2. Book appointment");
                Console.WriteLine("3. Display waiting patients");
                Console.WriteLine("4. Search appointment");
                Console.WriteLine("5. Remove treated patient");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter patient name: ");
                        string name = Console.ReadLine();

                        if (!waitingPatients.Contains(name))
                        {
                            waitingPatients.Add(name);
                            Console.WriteLine("Patient added to waiting list.");
                        }
                        else
                        {
                            Console.WriteLine("Patient already exists.");
                        }
                        break;

                    case 2:
                        Console.Write("Enter room number (1-4): ");
                        int room = int.Parse(Console.ReadLine());

                        if (room < 1 || room > TOTAL_ROOMS)
                        {
                            Console.WriteLine("Invalid room number.");
                        }
                        else if (roomCapacities[room - 1] > 0)
                        {
                            Console.Write("Enter appointment date (yyyy-mm-dd): ");
                            DateTime date = DateTime.Parse(Console.ReadLine());

                            appointments.Add(date);
                            roomCapacities[room - 1]--;

                            Console.WriteLine("Appointment booked.");
                        }
                        else
                        {
                            Console.WriteLine("Room capacity exceeded.");
                        }
                        break;

                    case 3:
                        if (waitingPatients.Count == 0)
                        {
                            Console.WriteLine("No patients waiting.");
                        }
                        else
                        {
                            Console.WriteLine("Waiting Patients:");
                            foreach (string p in waitingPatients)
                            {
                                Console.WriteLine(p);
                            }
                        }
                        break;

                    case 4:
                        Console.Write("Enter appointment date to search (yyyy-mm-dd): ");
                        DateTime searchDate = DateTime.Parse(Console.ReadLine());

                        bool found = false;

                        for (int i = 0; i < appointments.Count; i++)
                        {
                            if (appointments[i].Date == searchDate.Date)
                            {
                                found = true;
                                break;
                            }
                        }

                        if (found)
                            Console.WriteLine("Appointment found.");
                        else
                            Console.WriteLine("No appointment on this date.");
                        break;

                    case 5:
                        if (waitingPatients.Count > 0)
                        {
                            string removed = waitingPatients[0];
                            waitingPatients.RemoveAt(0);
                            Console.WriteLine($"Patient {removed} treated and removed.");
                        }
                        else
                        {
                            Console.WriteLine("No patients to remove.");
                        }
                        break;

                    case 6:
                        exit = true;
                        Console.WriteLine("Exiting system...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}

              
