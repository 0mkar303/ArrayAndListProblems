using System;
namespace PatientVitalSignsAverage
{
    class FixedDoctorScheduleWithAvailabilityCheck
    {
        static void Main()
        {
           
            string[] doctors =
            {
            "Dr. Smith",
            "Dr. Johnson",
            "Dr. Lee",
            "Dr. Garcia",
            "Dr. Patel"
        };

        
            const string AVAILABLE = "Doctor is available";
            const string NOT_AVAILABLE = "Doctor not on shift";

    
            Console.WriteLine("Enter doctor name:");
            string inputDoctor = Console.ReadLine();

            bool isFound = false;

    
            for (int i = 0; i < doctors.Length; i++)
            {
                if (doctors[i] == inputDoctor)
                {
                    isFound = true;
                    break;
                }
            }

    
            if (isFound)
            {
                Console.WriteLine(AVAILABLE);
            }
            else
            {
                Console.WriteLine(NOT_AVAILABLE);
            }
        }
    }
}