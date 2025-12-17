using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVitalSignsAverage
{
    internal class SymptomsChecker
    {
        
        static void Main()
        {
            List<int> symptomScores = new List<int>();

            const int HIGH_THRESHOLD = 70;

            int sum = 0;
            int highPriorityCount = 0;

            Console.WriteLine("Enter patient symptom scores (-1 to stop):");

      
            while (true)
            {
                int score = int.Parse(Console.ReadLine());

                if (score == -1)
                    break;

                symptomScores.Add(score);
            }

          
          

  
            for (int i = 0; i < symptomScores.Count; i++)
            {
                sum += symptomScores[i];

                if (symptomScores[i] > HIGH_THRESHOLD)
                {
                    highPriorityCount++;
                }
            }

     
            symptomScores.Sort();

           
            double avg = (double)sum / symptomScores.Count;

        
            Console.WriteLine("High priority patients: " + highPriorityCount);

            Console.WriteLine("Average symptom score: " + avg);

            Console.WriteLine("Sorted symptom scores:");
            foreach (int s in symptomScores)
            {
                Console.Write(s + " ");
            }
        }
    }
}

