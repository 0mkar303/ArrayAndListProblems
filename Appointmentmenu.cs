using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVitalSignsAverage

{
    internal class Appointmentmenu
    {
        static void Main(string[] args)
        {
            Appointmentmenu appointmentMenu = new Appointmentmenu();
            appointmentMenu.Run();
        }

        public void Run()
        {
            string[] fixedAppontment = new string[8];



            Console.WriteLine("Appointment Menu:");
            Console.WriteLine("1. View Appointments");
            Console.WriteLine("2. Book Appointment");
            Console.WriteLine("3. Cancel Appointment");
            Console.WriteLine("4. Exit");
            while (true)
            {
                Console.WriteLine("Enter your choice:");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {

                    case 1:
                        Console.WriteLine("View Appointments selected.");
                        for (int i = 0; i < fixedAppontment.Length; i++)
                        {
                            if (string.IsNullOrEmpty(fixedAppontment[i]))
                            {
                                Console.WriteLine($"Slot {i + 1}: Available");
                            }
                            else
                            {
                                Console.WriteLine($"Slot {i + 1}: {fixedAppontment[i]}");
                            }
                        }
                        break;
                    case 2:
                        Console.WriteLine("Book Appointment selected.");
                        Console.WriteLine("Enter your name:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Enter slot number (1-8):");
                        int slot = Convert.ToInt32(Console.ReadLine()) - 1;
                        if (slot >= 0 && slot < fixedAppontment.Length)
                        {
                            if (string.IsNullOrEmpty(fixedAppontment[slot]))
                            {
                                fixedAppontment[slot] = name;
                                Console.WriteLine("Appointment booked successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Slot already booked.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid slot number.");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Cancel Appointment selected.");
                        Console.WriteLine("Enter slot number (1-8) to cancel:");
                        int cancelSlot = Convert.ToInt32(Console.ReadLine()) - 1;
                        if (cancelSlot >= 0 && cancelSlot < fixedAppontment.Length)
                        {
                            if (!string.IsNullOrEmpty(fixedAppontment[cancelSlot]))
                            {
                                fixedAppontment[cancelSlot] = null;
                                Console.WriteLine("Appointment cancelled successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Slot is already available.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid slot number.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Exiting Appointment Menu.");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}
