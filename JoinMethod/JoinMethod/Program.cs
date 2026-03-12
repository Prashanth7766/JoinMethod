// See https://aka.ms/new-console-template for more information
class Customer
{
    public int Id;
    public string Name;
}

class Order
{
    public int Id;
    public int CustomerId;
    public decimal TotalAmount;
}

class Product
{
    public int Id;
    public string Name;
}

class OrderItem
{
    public int OrderId;
    public int ProductId;
    public int Quantity;
}

class Program
{
    public static void Main()
    {
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Alice" },
            new Customer { Id = 2, Name = "Bob" },
            new Customer { Id = 3, Name = "Marry" }
        };
        var orders = new List<Order>
        {
            new Order { Id = 101, CustomerId = 1, TotalAmount = 100 },
            new Order { Id = 102, CustomerId = 1, TotalAmount = 150 },
            new Order { Id = 103, CustomerId = 2, TotalAmount = 200 }
        };
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop" },
            new Product { Id = 2, Name = "Phone" },
            new Product { Id = 3, Name = "Device"}
        };
        var orderItems = new List<OrderItem>
        {
            new OrderItem { OrderId = 1, ProductId = 1, Quantity = 1 },
            new OrderItem { OrderId = 1, ProductId = 2, Quantity = 2 },
            new OrderItem { OrderId = 2, ProductId = 1, Quantity = 1 },
            new OrderItem { OrderId = 3, ProductId = 2, Quantity = 3 }
        };


        var result = orders.Join(customers,
                            o => o.CustomerId,
                            c => c.Id,
                            (o, c) => new
                            {
                                OrderId = o.Id,
                                CustomerName = c.Name
                            });

        foreach (var item in result)
            Console.WriteLine($"Name: {item.CustomerName} OrderId: {item.OrderId}");
    }
}
