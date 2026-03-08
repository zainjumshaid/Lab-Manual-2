using System;

class Transaction
{
    public int TransactionId;
    public string ProductName;
    public double Amount;
    public DateTime DateTimeValue;

    public Transaction(int id, string name, double amount, DateTime dt)
    {
        TransactionId = id;
        ProductName = name;
        Amount = amount;
        DateTimeValue = dt;
    }

    public Transaction(Transaction t)
    {
        TransactionId = t.TransactionId;
        ProductName = t.ProductName;
        Amount = t.Amount;
        DateTimeValue = t.DateTimeValue;
    }

    public void Show()
    {
        Console.WriteLine(TransactionId + " " + ProductName + " " + Amount + " " + DateTimeValue);
    }
}

class Program
{
    static void Main()
    {
        Transaction t1 = new Transaction(1, "Laptop", 1200, DateTime.Now);
        Transaction t2 = new Transaction(t1);

        t1.Show();
        t2.Show();
    }
}