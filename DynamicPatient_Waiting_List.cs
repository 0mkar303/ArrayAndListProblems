
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVitalSignsAverage
{
   
    internal class DynamicPatient_Waiting_List
    {
        static void Main(string[] args)
        {
            DynamicPatient_Waiting_List waitingList = new DynamicPatient_Waiting_List();
            waitingList.Run();
        }

        List<string> Patientname = new List<string>();

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("Enter 1 to add patient, 2 to treat patient, 3 to display patients, or 4 to exit:");
                string input = Console.ReadLine();
                if (input == "1")
                {
                    Console.WriteLine("Enter the name of the patient  ");
                    string patientName = Console.ReadLine().Trim().ToLower();
                    if (Patientname.Contains(patientName))
                    {
                        Console.WriteLine("Patient already in the waiting list.");
                    }
                    else
                    {
                        Patientname.Add(patientName);
                    }
                }
                else if (input == "2")
                {
                    Console.WriteLine("Enter the name of the patient to treat:");
                    Treat();
                }
                else if (input == "3")
                {
                    DisplayPatients();
                }
                else if (input == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please try again.");
                }
            }
        }

        public void Treat()
        {
            string patientName = Console.ReadLine().ToLower().Trim();
            if (Patientname.Remove(patientName))
            {
                Console.WriteLine("Patient " + patientName + " has been treated and removed from the waiting list.");
            }
            else
            {
                Console.WriteLine("Patient not found in the waiting list.");
            }
        }

        public void DisplayPatients()
        {
            Console.WriteLine("Patients in the waiting list:");
            if (Patientname.Count == 0)
            {
                Console.WriteLine("No patients in the waiting list.");

            }
            else
            {
                Console.WriteLine("Total patients waiting: " + Patientname.Count);

                foreach (var name in Patientname)
                {
                    Console.WriteLine(name);
                }
            }
        }
    }
}