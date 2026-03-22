using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;

class Card
{
    public string CardNumber { get; set; }
    public string FullName { get; set; }
    public double Balance { get; set; }
}

class Program
{
    static string filePath = "cards.json";

 
    static Mutex transferMutex = new Mutex(false, "Global\\ATM_TRANSFER");

    static void Main()
    {
  
        using (Mutex appMutex = new Mutex(true, "Global\\ATM_APP", out bool isNewInstance))
        {
            if (!isNewInstance)
            {
                Console.WriteLine("This application is already running in another place!");
                Console.ReadKey();
                return;
            }

            RunApp();
        }
    }

    static void RunApp()
    {
        Console.Clear();
        Console.WriteLine("===== ATM SYSTEM =====");
        Console.WriteLine("1 - Insert Card");
        Console.Write("Choose: ");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            InsertCard();
        }
    }

    static void InsertCard()
    {
        Console.Write("Enter card number: ");
        string input = Console.ReadLine();

        var cards = LoadCards();

        foreach (var card in cards)
        {
            if (card.CardNumber == input)
            {
                Console.WriteLine($"\nWelcome {card.FullName}");
                Console.WriteLine($"Balance: {card.Balance} AZN");

                Transfer(card, cards);
                return;
            }
        }

        Console.WriteLine("Card not found!");
    }

    static void Transfer(Card sender, List<Card> cards)
    {
        Console.Write("\nEnter receiver card number: ");
        string? receiverNumber = Console.ReadLine();

        Card receiver = null;

        foreach (var c in cards)
        {
            if (c.CardNumber == receiverNumber)
            {
                receiver = c;
                break;
            }
        }

        if (receiver == null)
        {
            Console.WriteLine("Receiver card not found!");
            return;
        }

        Console.Write("Enter amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        transferMutex.WaitOne();  

        try
        {
            if (sender.Balance >= amount)
            {
                Console.WriteLine("Processing...");
                Thread.Sleep(2000);

              
                sender.Balance -= amount;
                receiver.Balance += amount;

                SaveCards(cards);

                Console.WriteLine("\nTransfer successful!");
                Console.WriteLine($"Your new balance: {sender.Balance}");
            }
            else
            {
                Console.WriteLine("Not enough balance!");
            }
        }
        finally
        {
            transferMutex.ReleaseMutex();  
        }
    }

    static List<Card> LoadCards()
    {
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<Card>>(json);
    }

    static void SaveCards(List<Card> cards)
    {
        string newJson = JsonSerializer.Serialize(cards, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, newJson);
    }
}