namespace PatientVitalSignsAverage
{
    internal class PatientVitalSignsAverage
    {
        static void Main(string[] args)
        {
const int highThreehold = 80;
            int[] heartrates = { 72, 85, 90, 78, 88, 95, 60, 82 };

            int sum = 0;

            double average = 0;


            for(int i=0; i < heartrates.Length; i++)
            {                 sum += heartrates[i];
            }

            average = (double)sum / heartrates.Length;

            if(average > highThreehold)
            {
                Console.WriteLine("Warning: Average heart rate is too high!");
            }
            else
            {
                Console.WriteLine("Average heart rate is normal.");
            }


        }
    }
}
