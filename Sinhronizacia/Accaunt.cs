using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Sinhronizacia;

public class Accaunt
{
    private  decimal _balance;
    private readonly object _balanceLock = new object();
    private int _operationCounter;
    public int AccountId { get; set; }
    private static int _nextAccountId = 1;
    public Accaunt(decimal initialBalance)
    {
        if (initialBalance < 0)
            throw new ArgumentException("Начальный баланс не может быть отрицательным");

        _balance = initialBalance;
        AccountId = Interlocked.Increment(ref _nextAccountId);
    }
    public decimal Balance
    {
        get
        {
            lock (_balanceLock)
            {
                return _balance;
            }
        }
    }
    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть положительной");

        lock (_balanceLock)
        {
            decimal oldBalance = _balance;
            _balance += amount;

            LogOperation("Credit", oldBalance, amount, _balance);
        }
    }
    public bool Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма списания должна быть положительной");

        // Блокировка на всю операцию проверки и списания
        lock (_balanceLock)
        {
            if (_balance >= amount)
            {
                decimal oldBalance = _balance;
                _balance -= amount;

                LogOperation("Debit", oldBalance, amount, _balance);
                return true; // Успешное списание
            }
            else
            {
                LogOperation("Debit (Failed)", _balance, amount, _balance);
                return false; // Недостаточно средств
            }
        }
    }
    public bool TryDebit(decimal amount, out decimal newBalance)
    {
        newBalance = _balance;

        lock (_balanceLock)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                newBalance = _balance;
                LogOperation("TryDebit", _balance + amount, amount, _balance);
                return true;
            }

            return false;
        }
    }
    public void CreditInterlocked(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть положительной");

        // Interlocked работает только с int/long, поэтому для decimal используем lock
        // Этот метод показан для демонстрации альтернативы
        decimal initialBalance, computedBalance;

        do
        {
            initialBalance = _balance;
            computedBalance = initialBalance + amount;

            // Пытаемся атомарно заменить значение
            // Для decimal нет Interlocked.CompareExchange, поэтому используем lock
        } while (Interlocked.CompareExchange(ref Unsafe.As<decimal, long>(ref _balance),
                 Unsafe.As<decimal, long>(ref computedBalance),
                 Unsafe.As<decimal, long>(ref initialBalance)) != Unsafe.As<decimal, long>(ref initialBalance));
    }
    private void LogOperation(string operation, decimal oldBalance, decimal amount, decimal newBalance)
    {
        int operationNum = Interlocked.Increment(ref _operationCounter);

        string threadInfo = $"Поток {Thread.CurrentThread.ManagedThreadId}";
        string timeStamp = DateTime.Now.ToString("HH:mm:ss.fff");

        Console.WriteLine($"[{timeStamp}] {threadInfo} | Счет {AccountId} | " +
                         $"Операция #{operationNum}: {operation,-15} | " +
                         $"Было: {oldBalance,10:C} | Сумма: {amount,10:C} | Стало: {newBalance,10:C}");
    }
}

