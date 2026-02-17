namespace Climbing_A_Staircase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int nStep = 1;
            int nSteps = 2;
            Console.WriteLine("Enter the number of steps: ");
            int stairs = int.Parse(Console.ReadLine());

            if (stairs == 1)
            {
                Console.Write("There is ");
                Console.Write(nStep);
                Console.Write($" way you can climb the stair ");
            }
            else if (stairs == 2)
            {
                Console.Write("There are ");
                Console.Write(nSteps);
                Console.Write($" ways you can climb the stairs ");
            }
            else
            {
                int currentStep = 3;
                while (currentStep <= stairs)
                {
                    int next = nStep + nSteps;
                    nStep = nSteps;
                    nSteps = next;
                    currentStep++;
                }
                Console.Write("There are ");
                Console.Write(nSteps);
                Console.Write(" ways you can climb the stairs ");

            }

        }
    }
}
