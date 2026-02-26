using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Sinhronizacia;

public class AccauntTests
{
    public static void RunAllTests()
    {
        Console.WriteLine("=== ЗАПУСК ТЕСТОВ ===\n");

        TestInitialBalance();
        TestCredit();
        TestDebit();
        TestConcurrentAccess();
        TestEdgeCases();

        Console.WriteLine("\n=== ВСЕ ТЕСТЫ ПРОЙДЕНЫ ===\n");
    }

    private static void TestInitialBalance()
    {
        var account = new Accaunt(500m);
        Assert(account.Balance == 500m, "Начальный баланс должен быть 500");

        try
        {
            var invalidAccount = new Accaunt(-100m);
            Assert(false, "Должно быть исключение при отрицательном балансе");
        }
        catch (ArgumentException)
        {
        }

        Console.WriteLine("✓ Тест начального баланса пройден");
    }

    private static void TestCredit()
    {
        var account = new Accaunt(100m);
        account.Credit(50m);
        Assert(account.Balance == 150m, "Баланс должен быть 150 после пополнения");

        try
        {
            account.Credit(-30m);
            Assert(false, "Должно быть исключение при отрицательной сумме");
        }
        catch (ArgumentException)
        { 
        }

        Console.WriteLine("✓ Тест пополнения пройден");
    }

    private static void TestDebit()
    {
        var account = new Accaunt(200m);

        bool result1 = account.Debit(150m);
        Assert(result1 == true, "Списание должно быть успешным");
        Assert(account.Balance == 50m, "Баланс должен быть 50 после списания");


        bool result2 = account.Debit(100m);
        Assert(result2 == false, "Списание должно быть отклонено");
        Assert(account.Balance == 50m, "Баланс не должен измениться");

        Console.WriteLine("✓ Тест списания пройден");
    }

    private static void TestConcurrentAccess()
    {
        var account = new Accaunt(0m);
        const int threadCount = 10;
        const int operationsPerThread = 100;

        Thread[] threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            threads[i] = new Thread(() =>
            {
                for (int j = 0; j < operationsPerThread; j++)
                {
                    account.Credit(10m);
                }
            });
        }

        foreach (var thread in threads)
            thread.Start();

        foreach (var thread in threads)
            thread.Join();

        decimal expectedBalance = threadCount * operationsPerThread * 10m;
        Assert(account.Balance == expectedBalance,
               $"Баланс должен быть {expectedBalance}, но равен {account.Balance}");

        Console.WriteLine("✓ Тест конкурентного доступа пройден");
    }

    private static void TestEdgeCases()
    {
        var account = new Accaunt(0.01m);

        bool result = account.Debit(0.01m);
        Assert(result == true, "Списание копейки должно работать");
        Assert(account.Balance == 0m, "Баланс должен стать 0");

        var bigAccount = new Accaunt(decimal.MaxValue - 1000m);
        bigAccount.Credit(1000m);
        Assert(bigAccount.Balance == decimal.MaxValue, "Баланс должен быть MaxValue");

        Console.WriteLine("✓ Тест граничных случаев пройден");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new Exception($"Assertion failed: {message}");
    }
}

