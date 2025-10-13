using System;
using System.Collections.Generic;

class Program
{
     static void Main()
    {

        Queue<int> economyQueue = new Queue<int>();
        Queue<int> businessQueue = new Queue<int>();

        for (int i = 0; i < 100; i++) economyQueue.Enqueue(1); 
        for (int i = 0; i< 20; i++) businessQueue.Enqueue(1);

        int economyPassengers = 100;
        int businessPassengers = 20;

        int economyCounters = 5;
        int businessCounters = 5;

        int economyTime = 10; 
        int businessTime = 7;

        for (int i = 0; i < economyPassengers; i++) economyQueue.Enqueue(1);
        for (int i = 0; i < businessPassengers; i++) businessQueue.Enqueue(1);

        
        int[] economyCounterTime = new int[economyCounters];
        int[] businessCounterTime = new int[businessCounters];

        int totalTime = 0;

        while (economyQueue.Count > 0 || businessQueue.Count > 0)
        {
            // Assign economy passengers to economy counters
            for (int i = 0; i < economyCounters; i++)
            {
                if (economyCounterTime[i] == 0 && economyQueue.Count > 0)
                    economyCounterTime[i] = economyTime;
            }

            // Assign business passengers to business counters
            for (int i = 0; i < businessCounters; i++)
            {
                if (businessCounterTime[i] == 0)
                {
                    if (businessQueue.Count > 0)
                        businessCounterTime[i] = businessTime;
                    else if (economyQueue.Count > 0)
                        businessCounterTime[i] = economyTime; // Help economy
                }
            }

            // Process 1 minute
            for (int i = 0; i < economyCounters; i++)
            {
                if (economyCounterTime[i] > 0)
                {
                    economyCounterTime[i]--;
                    if (economyCounterTime[i] == 0 && economyQueue.Count > 0) economyQueue.Dequeue();
                }
            }

            for (int i = 0; i < businessCounters; i++)
            {
                if (businessCounterTime[i] > 0)
                {
                    businessCounterTime[i]--;
                    if (businessCounterTime[i] == 0)
                    {
                        if (businessQueue.Count > 0) businessQueue.Dequeue();
                        else if (economyQueue.Count > 0) economyQueue.Dequeue();
                    }
                }
            }

            totalTime++;
        }

        Console.WriteLine($"Total check-in time (Level 2): {totalTime} minutes");





    }
}


