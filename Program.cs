using System;
namespace Lottdragning;

public static class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Hur många lotter ska dras?");
            int antalGånger = Int32.Parse(Console.ReadLine());
            List<int> taggnaNum = new List<int>();

            Random rng = new Random();

            for (int i = 0; i < antalGånger; i++)
            {

                int tal = rng.Next(1, 1001);

                if (!taggnaNum.Contains(tal)) taggnaNum.Add(tal);
                else
                {
                    i--;
                }
            }
            foreach (int i in taggnaNum)
            {
                Console.Write(i + ", ");
                
            }
            Console.WriteLine();
        }
    }
}