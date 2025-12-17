using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVitalSignsAverage
{
    internal class DoctorAvailabilityTracker
    {
        static void Main(string[] args)
        {
            DoctorAvailabilityTracker tracker = new DoctorAvailabilityTracker();
            tracker.Run();
        }
        public void Run()
        {


            string[] doctor = { "Dr. Smith ", "Dr. Johnson ", "Dr. Lee " };

            List<string> Smith = new List<string>();
            List<string> Johnson = new List<string>();
            List<string> Lee = new List<string>();

            while (true)
            {
                Console.WriteLine("Doctor Availability Tracker Menu:");
                Console.WriteLine("1.Asssigning Patient");

                Console.WriteLine("2.Viewing Assigned Patients");
                Console.WriteLine("3 Clearing Assigned Patients");
                Console.WriteLine("4.Exiting");
                Console.WriteLine("Enter your choice:");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Patient Name:");
                        string patientName = Console.ReadLine();
                        Console.WriteLine("Select Doctor: 1. Dr. Smith 2. Dr. Johnson 3. Dr. Lee");
                        int doctorChoice = Convert.ToInt32(Console.ReadLine());
                        switch (doctorChoice)
                        {
                            case 1:
                                if (Smith.Count > 5)
                                {
                                    Console.WriteLine("Dr. Smith is fully booked. Please choose another doctor.");
                                    return;
                                }
                                Smith.Add(patientName);
                                break;
                            case 2:
                                if (Johnson.Count > 5)
                                {
                                    Console.WriteLine("Dr. Johnson is fully booked. Please choose another doctor.");
                                    return;
                                }
                                Johnson.Add(patientName);
                                break;
                            case 3:
                                if (Lee.Count > 5)
                                {
                                    Console.WriteLine("Dr. Lee is fully booked. Please choose another doctor.");
                                    return;
                                }
                                Lee.Add(patientName);
                                break;
                            default:
                                Console.WriteLine("Invalid Doctor Selection");
                                break;
                        }
                        break;
                    case 2:
                        Console.WriteLine("2. Viewing Assign Patient");
                        Console.WriteLine("Select Doctor: 1. Dr. Smith 2. Dr. Johnson 3. Dr. Lee");
                        int viewChoice = Convert.ToInt32(Console.ReadLine());
                        switch (viewChoice)
                        {
                            case 1:
                                Console.WriteLine("Patients assigned to Dr. Smith:");
                                foreach (var patient in Smith)
                                {
                                    Console.WriteLine(patient);
                                }
                                break;
                            case 2:
                                Console.WriteLine("Patients assigned to Dr. Johnson:");
                                foreach (var patient in Johnson)
                                {
                                    Console.WriteLine(patient);
                                }
                                break;
                            case 3:
                                Console.WriteLine("Patients assigned to Dr. Lee:");
                                foreach (var patient in Lee)
                                {
                                    Console.WriteLine(patient);
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid Doctor Selection");
                                break;
                        }
                        break;
                    case 3:
                        Console.WriteLine("3. Clearing Assigned Patients If it's Treat Enter the patient Name");
                        string treat = Console.ReadLine()?.Trim().ToLower();
                        if (Smith.Contains(treat)) { Smith.Remove(treat); }
                        else if (Johnson.Contains(treat)) { Johnson.Remove(treat); }
                        else if (Lee.Contains(treat)) { Lee.Remove(treat); }
                        else { Console.WriteLine("Patient not found."); }
                        break;
                    case 4:
                        Console.WriteLine("Exiting the program.");
                        return;
                        break;
                    default:
                        Console.WriteLine("Invalid Selection");
                        break;





                }
            }
        }
    }
}
