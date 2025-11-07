using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;
using System.Dynamic;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;
class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }

}
class User
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
}
class Order
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public DateTime OrderDate;

}
class Program
{
    static Product CreateProduct()
    {
        Console.Write("Enter Product ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Product Category: ");
        string category = Console.ReadLine();

        Console.Write("Enter Product Price: ");
        double price = double.Parse(Console.ReadLine());

        return new Product { Id = id, Name = name, Category = category, Price = price };
    }
    static User CreateUser()
    {
        Console.Write("Enter User ID: ");
        int userId = int.Parse(Console.ReadLine());

        Console.Write("Enter User Name: ");
        string userName = Console.ReadLine();

        Console.Write("Enter Email: ");
        string email = Console.ReadLine();

        return new User { UserId = userId, UserName = userName, Email = email };
    }
    static async Task SaveProductsToFileAsync(List<Product> products)
    {
        string json = JsonSerializer.Serialize(products);
        await File.WriteAllTextAsync("product.json", json);
    }
    static async Task SaveUsersToFileAsync(List<User> users)
    {
        string json = JsonSerializer.Serialize(users);
        await File.WriteAllTextAsync("users.json", json);
    }
    static async Task<List<Product>> LoadProductsFromFileAsync()
    {
        try
        {
            if (File.Exists("product.json"))
            {
                string json = await File.ReadAllTextAsync("product.json");
                return JsonSerializer.Deserialize<List<Product>>(json);
            }
            else
            {
                Console.WriteLine("No Product File Found");
                return new List<Product>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading Products:{ex.Message}");
            return new List<Product>();
        }
    }
    static async Task<List<User>> LoadUsersFromFileAsync()
    {
        try
        {
            if (File.Exists("users.json"))
            {
                string json = await File.ReadAllTextAsync("users.json");
                return JsonSerializer.Deserialize<List<User>>(json);
            }
            else
            {
                Console.WriteLine("No User File Found");
                return new List<User>();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading Users:{ex.Message}");
            return new List<User>();
        }
    }
    static Order CreateOrder(List<Product> products, List<User> users)
    {
        Console.Write("Enter Order ID: ");
        int orderId = int.Parse(Console.ReadLine());
        Console.Write("Enter User ID: ");
        int userId = int.Parse(Console.ReadLine());
        var userExists = users.Any(u => u.UserId == userId);
        if (!userExists)
        {
            Console.WriteLine("Invalid User Id.Order cannot be placed");
            return null;
        }
        Console.Write("Enter Product ID: ");
        int productId = int.Parse(Console.ReadLine());
        var productExists = products.Any(p => p.Id == productId);
        if (!productExists)
        {
            Console.WriteLine("Invalid Product ID. Order cannot be placed.");
            return null;
        }
        return new Order
        {
            OrderId = orderId,
            UserId = userId,
            ProductId = productId,
            OrderDate = DateTime.Now
        };
    }
    static async Task SaveOrdersToFileAsync(List<Order> orders)
    {
        string json = JsonSerializer.Serialize(orders);
        await File.WriteAllTextAsync("orders.json", json);
    }
    static async Task<List<Order>> LoadOrdersFromFileAsync()
    {
        try
        {
            if (File.Exists("orders.json"))
            {
                string json = await File.ReadAllTextAsync("orders.json");
                return JsonSerializer.Deserialize<List<Order>>(json);
            }
            else
            {
                Console.WriteLine("No orders file found");
                return new List<Order>();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading Orders: {ex.Message}");
            return new List<Order>();
        }
    }
    static void GroupOrdersByUser(List<Order> orders, List<User> users)
    {
        var GroupedOrders = orders.GroupBy(o => o.UserId);
        foreach (var group in GroupedOrders)
        {
            var user = users.FirstOrDefault(u => u.UserId == group.Key);
            Console.WriteLine($"Orders placed by: {user?.UserName ?? "Unknown User"}");
            foreach (var order in group)
            {
                Console.WriteLine($"Order ID:{order.OrderId}, ProductId:{order.ProductId}, Date:{order.OrderDate}");
            }
        }
    }
    static void JoinOrdersWithProducts(List<Order> orders, List<Product> products)
    {
        var joined = from order in orders
                     join product in products
                     on order.ProductId equals product.Id
                     select new
                     {
                         order.OrderId,
                         order.UserId,
                         ProductName = product.Name,
                         product.Price,
                         order.OrderDate

                     };
        Console.WriteLine("Order Details with Product Info");
        foreach (var item in joined)
        {
            Console.WriteLine($"Order ID: {item.OrderId}, User ID: {item.UserId}, Product: {item.ProductName}, Price: ₹{item.Price}, Date: {item.OrderDate}");
        }
    }
    static void FilterByCategory(List<Product> products)
    {
        Console.Write("Enter category to filter:");
        string category = Console.ReadLine();
        var filtered = products.Where(p => p.Category.ToLower().Contains(category.ToLower()));
        Console.WriteLine($"\nProducts in category '{category}':");
        foreach (var product in filtered)
        {
            Console.WriteLine($"{product.Id} - {product.Name} - ₹{product.Price}");
        }
    }
    static void SearchByName(List<Product> products)
    {
        Console.Write("Enter product name to search: ");
        string name = Console.ReadLine();
        var result = products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine($"\nSearch results for '{name}':");
        foreach (var product in result)
        {
            Console.WriteLine($"{product.Id} - {product.Name} - ₹{product.Price}");
        }
    }
    static void SortByPrice(List<Product> products)
    {
        var sorted = products.OrderBy(p => p.Price);
        Console.WriteLine("\nProducts sorted by price:");
        foreach (var product in sorted)
        {
            Console.WriteLine($"{product.Id} - {product.Name} - ₹{product.Price}");
        }
    }
    static void ViewProducts(List<Product> products)
    {
        Console.WriteLine("\n[User A] Viewing Products:");
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Id} - {product.Name} - ₹{product.Price}");
            Thread.Sleep(500);
        }
    }
    static void Placeorders(List<Product> products, List<User> users, List<Order> orders)
    {
        Console.WriteLine("\n[User B] Placing Order:");
        Console.Write("Enter Order ID: ");
        int orderId = int.Parse(Console.ReadLine());
        Console.Write("Enter User ID: ");
        int userId = int.Parse(Console.ReadLine());
        var userExists = users.Any(u => u.UserId == userId);
        if (!userExists)
        {
            Console.WriteLine("Invalid User ID. Order cannot be placed.");
            return ;
        }
        Console.Write("Enter Product ID: ");
        int productId = int.Parse(Console.ReadLine());
        var productExists = products.Any(p => p.Id == productId);
        if (!productExists)
        {
            Console.WriteLine("Invalid Product ID. Order cannot be placed.");
            return;
        }
        Order order = new Order
        {
            OrderId = orderId,
            UserId = userId,
            ProductId = productId,
            OrderDate = DateTime.Now
        };
        orders.Add(order);
        Console.WriteLine($"Order Placed: {order.OrderId} by User {order.UserId} for Product {order.ProductId}");
        Thread.Sleep(1000);
    }
    static async Task Main(string[] args)
    {
        List<Product> products = new List<Product>();
        Console.WriteLine("Do you want to add products?(yes)/(no)");
        string addChoice = Console.ReadLine().ToLower();
        if (addChoice == "yes")
        {
            Console.WriteLine("How many Products do you want to Add?");
            int count = int.Parse(Console.ReadLine());
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nAdding Product {i + 1}:");
                Product p = CreateProduct();
                products.Add(p);
            }
            await SaveProductsToFileAsync(products);
            Console.WriteLine("\nProducts saved successfully to product.json!");
        }
        products = await LoadProductsFromFileAsync();
        List<User> users = await LoadUsersFromFileAsync();
        List<Order> orders = new List<Order>();
         Console.WriteLine("Do you want to register new users? (yes/no)");
        if (Console.ReadLine().ToLower() == "yes")
        {
            Console.Write("How many users to register? ");
            int userCountAtTime = int.Parse(Console.ReadLine());
            for (int i = 0; i < userCountAtTime; i++)
            {
                Console.WriteLine($"\nRegistering User {i + 1}:");
                User user = CreateUser();
                users.Add(user);
            }
            await SaveUsersToFileAsync(users);
            Console.WriteLine("Users saved successfully.");
        }
         Console.WriteLine("Do you want to place an order? (yes/no)");
        if (Console.ReadLine().ToLower() == "yes")
        {
            Order order = CreateOrder(products, users);
            orders.Add(order);
            await SaveOrdersToFileAsync(orders);
            Console.WriteLine("Order placed successfully.");
        }
        if (products.Count == 0)
        {
            Console.WriteLine("No Products to display");
            return;
        }
        List<Task> userTasks = new List<Task>();
        Console.Write("How many users want to access the system simultaneously? ");
        int userCount = int.Parse(Console.ReadLine());
        for (int i = 0; i < userCount; i++)
        {
            Console.WriteLine($"\nUser {i + 1}: Choose action (view/place): ");
            string action = Console.ReadLine().ToLower();
            if (action == "view")
            {
                userTasks.Add(Task.Run(() => ViewProducts(products)));
            }
            else if (action == "place")
            {
                userTasks.Add(Task.Run(() => Placeorders(products, users, orders)));
            }
            else
            {
                Console.WriteLine("Invalid action. Skipping this user.");
            }
        }
         await Task.WhenAll(userTasks.ToArray());
        Console.WriteLine("\nAll users finished accessing the system.");

        Console.WriteLine("\nBoth users finished accessing the system.");
        Console.WriteLine("\nChoose an option:");
        Console.WriteLine("1. Filter by Category");
        Console.WriteLine("2. Search by Name");
        Console.WriteLine("3. Sort by Price");
        Console.WriteLine("4. Group Orders by User");
        Console.WriteLine("5. Join Orders with Products");
        string choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                FilterByCategory(products);
                break;
            case "2":
                SearchByName(products);
                break;
            case "3":
                SortByPrice(products);
                break;
            case "4":
                List<Order> ordersFromFile = await LoadOrdersFromFileAsync();
                GroupOrdersByUser(ordersFromFile, users);
                break;
            case "5":
                ordersFromFile = await LoadOrdersFromFileAsync();
                JoinOrdersWithProducts(ordersFromFile, products);
                break;
            default:
                Console.WriteLine("Invalid Choice");
                break;
        }
    }
}