public class Account
{
    public decimal balance = 100;
     public decimal Add(decimal amount)
    {
        return balance += amount;
    }

    public decimal Kam(decimal amount)
    {
        return balance -= amount;
    }
    
    
}