using System;
using System.Threading;

namespace ProjectWatch
{
    class MainWatch
    {
        static void Main(string[] args)
        {
            Console.Clear();

            Console.WriteLine("Digite em quantas HORAS o cronômetro deve parar:");
            int hours = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite em quantos MINUTOS o cronômetro deve parar:");
            int minutes = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Digite em quantos SEGUNDOS o cronômetro deve parar:");
            int seconds = int.Parse(Console.ReadLine());

            
            StartCronometer(hours, minutes, seconds);

            Console.WriteLine("\nCronômetro finalizado!");
        }

        static void StartCronometer(int targetHours, int targetMinutes, int targetSeconds)
        { 
            int currentSeconds = 0;
            int currentMinutes = 0;
            int currentHours = 0;

            int totalTargetInSeconds = (targetHours * 3600) + (targetMinutes * 60) + targetSeconds;
            int currentTimeInSeconds = 0;

            while (currentTimeInSeconds <= totalTargetInSeconds)
            {
                Console.Clear(); 
                Console.WriteLine($"Tempo: {currentHours:00}:{currentMinutes:00}:{currentSeconds:00}");
                
                if (currentTimeInSeconds == totalTargetInSeconds)
                {
                    break;
                }

                Thread.Sleep(1000); 

              
                currentSeconds++;
                currentTimeInSeconds++;

                
                if(currentSeconds == 60)
                {
                    currentMinutes++;
                    currentSeconds = 0;
                }
                
                if(currentMinutes == 60)
                {
                    currentHours++;
                    currentMinutes = 0;
                }
            }
        }
    }
}