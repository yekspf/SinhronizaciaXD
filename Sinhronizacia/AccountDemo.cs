using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Sinhronizacia;

public class AccountDemo
{
    public static void RunDemo()
    {
        Console.WriteLine("=== ДЕМОНСТРАЦИЯ БЕЗОПАСНОГО БАНКОВСКОГО СЧЕТА ===\n");


        var account = new Accaunt(1000m);
        Console.WriteLine($"Создан счет #{account.AccountId} с начальным балансом: {account.Balance:C}\n");


        const int creditThreads = 5;
        const int debitThreads = 7;

        Thread[] creditThreadsArray = new Thread[creditThreads];
        for (int i = 0; i < creditThreads; i++)
        {
            int threadId = i;
            creditThreadsArray[i] = new Thread(() =>
            {
                Random rand = new Random(threadId); 

                for (int j = 0; j < 3; j++)
                {
                    decimal amount = rand.Next(50, 200);
                    account.Credit(amount);
                    Thread.Sleep(rand.Next(50, 150)); 
                }
            });
        }


        Thread[] debitThreadsArray = new Thread[debitThreads];
        for (int i = 0; i < debitThreads; i++)
        {
            int threadId = i;
            debitThreadsArray[i] = new Thread(() =>
            {
                Random rand = new Random(threadId + 100); 
                for (int j = 0; j < 4; j++)
                {
                    decimal amount = rand.Next(100, 400);
                    bool success = account.Debit(amount);

                    if (!success)
                    {
                        Console.WriteLine($"  → Недостаточно средств для списания {amount:C}");
                    }

                    Thread.Sleep(rand.Next(30, 100));
                }
            });
        }


        Console.WriteLine("Запуск параллельных операций...\n");

        foreach (var thread in creditThreadsArray)
            thread.Start();

        foreach (var thread in debitThreadsArray)
            thread.Start();

        foreach (var thread in creditThreadsArray)
            thread.Join();

        foreach (var thread in debitThreadsArray)
            thread.Join();

        Console.WriteLine($"\n=== ИТОГОВЫЙ БАЛАНС: {account.Balance:C} ===");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}

