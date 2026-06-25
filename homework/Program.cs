using System;
using System.Collections.Generic;

public delegate void MonthStartHandler(DateTime monthDate);
public delegate void InterestAccrualHandler(Client client, decimal accruedAmount);
public delegate void ClientInfoUpdateHandler(List<Client> clients);

public class Client
{
    public string FullName { get; set; }
    public string AccountNumber { get; set; }
    public decimal Balance { get; private set; }
    public DateTime AccountOpeningDate { get; set; }
    public decimal InterestRate { get; set; }
    public bool IsVip => Balance > 10000;

    public bool IsSubscribed { get; set; } = false;

    public Client(string fullName, string accountNumber, decimal balance, DateTime openingDate, decimal interestRate)
    {
        FullName = fullName;
        AccountNumber = accountNumber;
        Balance = balance;
        AccountOpeningDate = openingDate;
        InterestRate = interestRate;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Deposit amount must 0");
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Withdrawal amount must 0");
        if (amount > Balance) throw new InvalidOperationException("Not money");
        Balance -= amount;
    }

    public decimal CalculateMonthlyInterest()
    {
        return Balance * (InterestRate / 12);
    }

    public void ApplyInterest(Client client, decimal accruedAmount)
    {

        if (client == this)
        {
            Balance += accruedAmount;
        }
    }

    public string GetClientInfo()
    {
        return $"  Client   : {FullName}\n" +
               $"  Account  : {AccountNumber}\n" +
               $"  Balance  : {Balance:F2} UAH\n" +
               $"  Rate     : {InterestRate * 100:F1}%\n" +
               $"  Opened   : {AccountOpeningDate:dd.MM.yyyy}\n" +
               $"  VIP      : {(IsVip ? "Yes" : "No")}";
    }
}


public class Bank
{
    private List<Client> clients = new List<Client>();

    public Client[] Clients => clients.ToArray();

    public event MonthStartHandler OnMonthStart;
    public event InterestAccrualHandler OnInterestAccrual;
    public event ClientInfoUpdateHandler OnClientInfoUpdate;

    public void AddClient(Client client)
    {
        clients.Add(client);
        Console.WriteLine($"Client {client.FullName} added");
    }

    public void RemoveClient(string accountNumber)
    {
        var client = clients.Find(c => c.AccountNumber == accountNumber);
        if (client != null)
        {
            clients.Remove(client);
            Console.WriteLine($"Client {client.FullName} removed");
        }
        else
        {
            Console.WriteLine($"Client with account {accountNumber} not found");
        }
    }

    public void SimulateYear()
    {
        DateTime startDate = new DateTime(DateTime.Now.Year, 1, 1);

        for (int month = 0; month < 12; month++)
        {
            DateTime currentDate = startDate.AddMonths(month);

            OnMonthStart?.Invoke(currentDate);

            foreach (var client in clients)
            {
                bool accountTooOld = (currentDate - client.AccountOpeningDate).TotalDays > 3 * 365;
                bool eligible = client.Balance > 1000 && !accountTooOld;

                if (eligible && !client.IsSubscribed)
                {
                    OnInterestAccrual += client.ApplyInterest;
                    client.IsSubscribed = true;
                    Console.WriteLine($"  [Subscribed] {client.FullName} subscribed to interest accrual");
                }
                else if (!eligible && client.IsSubscribed)
                {
                    OnInterestAccrual -= client.ApplyInterest;
                    client.IsSubscribed = false;
                    Console.WriteLine($"  [Unsubscribed] {client.FullName} unsubscribed from interest accrual");
                }

                if (client.IsSubscribed)
                {
                    decimal interest = client.CalculateMonthlyInterest();
                    OnInterestAccrual?.Invoke(client, interest);
                }
            }

            OnClientInfoUpdate?.Invoke(clients);
        }
    }
}

class Program
{
    static void DisplayMonthInfo(DateTime monthDate)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 55));
        Console.WriteLine($"  MONTH: {monthDate:MMMM yyyy}");
        Console.WriteLine(new string('=', 55));
    }

    static void LogClientInterest(Client client, decimal accruedAmount)
    {
        Console.WriteLine($"  [Interest] {client.FullName}: accrued {accruedAmount:F2} UAH");
    }

    static void DisplayAllClientInfo(List<Client> clients)
    {
        Console.WriteLine("\nAccount Status");
        foreach (var client in clients)
        {
            Console.WriteLine(client.GetClientInfo());
            Console.WriteLine();
        }
    }

    static void Main(string[] args)
    {
        var bank = new Bank();

        bank.AddClient(new Client(
            "Ivanenko Ivan Ivanovich",
            "UA01",
            15000m,
            new DateTime(2022, 3, 10),
            0.08m
        ));

        bank.AddClient(new Client(
            "Kovalenko Koval Kovalenovich",
            "UA02",
            800m,
            new DateTime(2023, 7, 1),
            0.05m
        ));

        bank.AddClient(new Client(
            "Olegov Oleg Olegovich",
            "UA03",
            5000m,
            new DateTime(2020, 1, 15),
            0.06m
        ));

        Console.WriteLine();

        bank.OnMonthStart += DisplayMonthInfo;
        bank.OnInterestAccrual += LogClientInterest;
        bank.OnClientInfoUpdate += DisplayAllClientInfo;

        bank.SimulateYear();

        Console.WriteLine("\nSimulation complete ...");
        Console.ReadKey();
    }
}