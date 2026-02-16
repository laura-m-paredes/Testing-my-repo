Stock myStock = new Stock { Name = "MSFT", CurrentPrice = 50, SharesOwned = 100 };
House myHouse = new House { Name = "My House", Mortgage = 250000 };

Console.WriteLine(myStock.Name + " is worth: " + myStock.Value);    // MSFT is worth: 5000
Console.WriteLine(myHouse.Name + " is worth: " + myHouse.Value);    // My House is worth: 250000

public class Asset
{
    public string Name { get; set; }       // Automatic property
    public virtual decimal Value => 0;     // Virtual - default value is 0
}

public class Stock : Asset
{
    public decimal CurrentPrice { get; set; }    // Automatic property
    public decimal SharesOwned { get; set; }     // Automatic property

    public override decimal Value => CurrentPrice * SharesOwned;  // Overridden - calculates worth
}

public class House : Asset
{
    public decimal Mortgage { get; set; }         // Automatic property
    public override decimal Value => Mortgage;    // Overridden - returns mortgage
}
