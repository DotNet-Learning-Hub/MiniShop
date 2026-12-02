using MiniShop.Data;
using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Enums;
using MiniShop.Domain.Models;
using MiniShop.Repository.Contracts;
using MiniShop.Repository.Implementations;
using MiniShop.Services;
using MiniShop.Services.Contracts;
using MiniShop.Storage.Contracts;
using MiniShop.Storage.Implementations;

// Composition Root: all dependencies are selected and connected here.
// Set to false to use only memory (no JSON files are created).
bool useFileStorage = true;

IStorage<User> userStorage;
IStorage<Category> categoryStorage;
IStorage<Product> productStorage;
IStorage<Order> orderStorage;

if (useFileStorage)
{
    string folder = "AppData";
    Directory.CreateDirectory(folder);
    userStorage = new FileStorage<User>(Path.Combine(folder, "users.json"), SeedData.CreateUsers());
    categoryStorage = new FileStorage<Category>(Path.Combine(folder, "categories.json"), SeedData.CreateCategories());
    orderStorage = new FileStorage<Order>(Path.Combine(folder, "orders.json"));

    string physicalPath = Path.Combine(folder, "physical-products.json");
    string digitalPath = Path.Combine(folder, "digital-products.json");
    bool firstProductRun = !File.Exists(physicalPath) && !File.Exists(digitalPath);
    List<PhysicalProduct> physicalSeed = firstProductRun ? SeedData.CreatePhysicalProducts() : new List<PhysicalProduct>();
    List<DigitalProduct> digitalSeed = firstProductRun ? SeedData.CreateDigitalProducts() : new List<DigitalProduct>();

    IStorage<PhysicalProduct> physicalStorage = new FileStorage<PhysicalProduct>(physicalPath, physicalSeed);
    IStorage<DigitalProduct> digitalStorage = new FileStorage<DigitalProduct>(digitalPath, digitalSeed);
    productStorage = new ProductFileStorage(physicalStorage, digitalStorage);
}
else
{
    userStorage = new InMemoryStorage<User>(SeedData.CreateUsers());
    categoryStorage = new InMemoryStorage<Category>(SeedData.CreateCategories());
    productStorage = new InMemoryStorage<Product>(SeedData.CreateProducts());
    orderStorage = new InMemoryStorage<Order>();
}

IUserRepository userRepository = new UserRepository(userStorage);
ICategoryRepository categoryRepository = new CategoryRepository(categoryStorage);
IProductRepository productRepository = new ProductRepository(productStorage);
IOrderRepository orderRepository = new OrderRepository(orderStorage);

IAuthService authService = new AuthService(userRepository);
IUserService userService = new UserService(userRepository);
ICategoryService categoryService = new CategoryService(categoryRepository);
IProductService productService = new ProductService(productRepository, categoryRepository);
IOrderService orderService = new OrderService(productRepository, orderRepository);
IReportService reportService = new ReportService(orderRepository);

ShopConsole app = new ShopConsole(authService, userService, categoryService, productService, orderService, reportService);
app.Run();

public class ShopConsole
{
    private readonly IAuthService _auth;
    private readonly IUserService _users;
    private readonly ICategoryService _categories;
    private readonly IProductService _products;
    private readonly IOrderService _orders;
    private readonly IReportService _reports;

    public ShopConsole(IAuthService auth, IUserService users, ICategoryService categories,
        IProductService products, IOrderService orders, IReportService reports)
    {
        _auth = auth;
        _users = users;
        _categories = categories;
        _products = products;
        _orders = orders;
        _reports = reports;
    }

    public void Run()
    {
        while (true)
        {
            Heading("MINISHOP | Bootcamp edition");
            Console.WriteLine("1. Login\n2. Register\n0. Exit");
            switch (ConsoleInput.ReadInt("Choose"))
            {
                case 1: Login(); break;
                case 2: Register(); break;
                case 0:
                case -1: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private void Login()
    {
        Heading("LOGIN");
        string username = ConsoleInput.ReadText("Username");
        string password = ConsoleInput.ReadText("Password");
        Result<User> result = _auth.Login(username, password);
        if (!ShowResult(result) || result.Data == null)
            return;

        User user = result.Data;
        Console.WriteLine("Welcome, " + user.FullName);
        if (user.Role == UserRole.Admin)
            AdminMenu(user);
        else
            CustomerMenu(user);
    }

    private void Register()
    {
        Heading("REGISTER");
        string username = ConsoleInput.ReadText("Username");
        string fullName = ConsoleInput.ReadText("Full name");
        string password = ConsoleInput.ReadText("Password");
        Result<User> result = _auth.Register(username, fullName, password);
        if (ShowResult(result) && result.Data != null)
            Console.WriteLine("New user ID: " + result.Data.Id);
    }

    private void CustomerMenu(User customer)
    {
        while (true)
        {
            Heading("CUSTOMER | " + customer.FullName);
            Console.WriteLine("1. Products\n2. Search products\n3. New order\n4. My orders\n5. Cancel order\n6. My profile\n7. Change password\n0. Logout");
            switch (ConsoleInput.ReadInt("Choose"))
            {
                case 1: ShowProducts(customer, "", 0); break;
                case 2: SearchProducts(customer); break;
                case 3: Checkout(customer); break;
                case 4: ShowOrders(_orders.GetMyOrders(customer)); break;
                case 5: CancelOrder(customer); break;
                case 6: ShowProfile(customer); break;
                case 7: ChangePassword(customer); break;
                case 0:
                case -1: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private void AdminMenu(User admin)
    {
        while (true)
        {
            Heading("ADMIN | " + admin.FullName);
            Console.WriteLine("1. Products\n2. Search products\n3. Add physical product\n4. Add digital product\n5. Change price\n6. Activate / deactivate\n7. Restock\n8. Categories\n9. Add category\n10. Rename category\n11. Users\n12. All orders\n13. Cancel order\n14. Sales report\n15. Change password\n0. Logout");
            switch (ConsoleInput.ReadInt("Choose"))
            {
                case 1: ShowProducts(admin, "", 0); break;
                case 2: SearchProducts(admin); break;
                case 3: AddPhysical(admin); break;
                case 4: AddDigital(admin); break;
                case 5: ChangePrice(admin); break;
                case 6: SetActive(admin); break;
                case 7: Restock(admin); break;
                case 8: ShowCategories(); break;
                case 9: AddCategory(admin); break;
                case 10: RenameCategory(admin); break;
                case 11: ShowUsers(admin); break;
                case 12: ShowOrders(_orders.GetAll(admin)); break;
                case 13: CancelOrder(admin); break;
                case 14: ShowSales(admin); break;
                case 15: ChangePassword(admin); break;
                case 0:
                case -1: return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private void ShowCategories()
    {
        Heading("CATEGORIES");
        Result<List<Category>> result = _categories.GetAll();
        if (!ShowResult(result) || result.Data == null)
            return;
        foreach (Category category in result.Data)
            Console.WriteLine($"#{category.Id} | {category.Name}");
    }

    private void AddCategory(User admin)
    {
        string name = ConsoleInput.ReadText("Category name");
        ShowResult(_categories.Add(admin, name));
    }

    private void RenameCategory(User admin)
    {
        ShowCategories();
        int id = ConsoleInput.ReadInt("Category ID");
        string name = ConsoleInput.ReadText("New name");
        ShowResult(_categories.Rename(admin, id, name));
    }

    private void SearchProducts(User user)
    {
        ShowCategories();
        int categoryId = ConsoleInput.ReadInt("Category ID (0 = all)");
        string name = ConsoleInput.ReadText("Search text (empty = all)");
        ShowProducts(user, name, categoryId);
    }

    private void ShowProducts(User user, string name, int categoryId)
    {
        Heading("PRODUCTS");
        Result<List<Product>> result = _products.Search(user, name, categoryId);
        if (!ShowResult(result) || result.Data == null)
            return;
        if (result.Data.Count == 0)
            Console.WriteLine("No matching products.");

        foreach (Product product in result.Data)
        {
            string details = $"#{product.Id} | {product.Name} | Category #{product.CategoryId} | Unit price: {product.GetFinalPrice():N2}";
            if (product is PhysicalProduct physical)
                details += $" | Physical | Stock: {physical.Stock} | Shipping/unit: {physical.ShippingCost:N2}";
            else if (product is DigitalProduct digital)
                details += $" | Digital | Discount: {digital.DiscountPercent}%";
            if (!product.IsActive)
                details += " | INACTIVE";
            Console.WriteLine(details);
        }
    }

    private void AddPhysical(User admin)
    {
        ShowCategories();
        int categoryId = ConsoleInput.ReadInt("Category ID");
        string name = ConsoleInput.ReadText("Product name");
        decimal price = ConsoleInput.ReadDecimal("Base price");
        decimal shipping = ConsoleInput.ReadDecimal("Shipping cost per unit");
        int stock = ConsoleInput.ReadInt("Initial stock");
        ShowResult(_products.AddPhysical(admin, categoryId, name, price, shipping, stock));
    }

    private void AddDigital(User admin)
    {
        ShowCategories();
        int categoryId = ConsoleInput.ReadInt("Category ID");
        string name = ConsoleInput.ReadText("Product name");
        decimal price = ConsoleInput.ReadDecimal("Base price");
        int discount = ConsoleInput.ReadInt("Discount percent (0-100)");
        ShowResult(_products.AddDigital(admin, categoryId, name, price, discount));
    }

    private void ChangePrice(User admin)
    {
        ShowProducts(admin, "", 0);
        int id = ConsoleInput.ReadInt("Product ID");
        decimal price = ConsoleInput.ReadDecimal("New base price");
        ShowResult(_products.ChangePrice(admin, id, price));
    }

    private void SetActive(User admin)
    {
        ShowProducts(admin, "", 0);
        int id = ConsoleInput.ReadInt("Product ID");
        int active = ConsoleInput.ReadInt("1 = active, 0 = inactive");
        if (active != 0 && active != 1)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }
        ShowResult(_products.SetActive(admin, id, active == 1));
    }

    private void Restock(User admin)
    {
        ShowProducts(admin, "", 0);
        int id = ConsoleInput.ReadInt("Physical product ID");
        int quantity = ConsoleInput.ReadInt("Quantity to add");
        ShowResult(_products.Restock(admin, id, quantity));
    }

    private void Checkout(User customer)
    {
        ShowProducts(customer, "", 0);
        List<CartItem> cart = new List<CartItem>();
        while (true)
        {
            Heading("CART");
            foreach (CartItem item in cart)
                Console.WriteLine($"Product #{item.ProductId} | Quantity: {item.Quantity}");
            Console.WriteLine("1. Add item\n2. Remove item\n3. Place order\n0. Discard cart");
            int choice = ConsoleInput.ReadInt("Choose");
            if (choice == 0 || choice == -1)
                return;

            if (choice == 1)
            {
                int id = ConsoleInput.ReadInt("Product ID");
                int quantity = ConsoleInput.ReadInt("Quantity");
                if (id <= 0 || quantity <= 0)
                    Console.WriteLine("Invalid ID or quantity.");
                else if (cart.Exists(item => item.ProductId == id))
                    Console.WriteLine("Product already in cart. Remove it before changing quantity.");
                else
                    cart.Add(new CartItem(id, quantity));
            }
            else if (choice == 2)
            {
                int id = ConsoleInput.ReadInt("Product ID to remove");
                CartItem? item = cart.Find(cartItem => cartItem.ProductId == id);
                if (item != null)
                    cart.Remove(item);
                else
                    Console.WriteLine("Item not found in cart.");
            }
            else if (choice == 3)
            {
                Result<Order> result = _orders.Checkout(customer, cart);
                if (ShowResult(result) && result.Data != null)
                {
                    PrintOrder(result.Data);
                    return;
                }
            }
            else
                Console.WriteLine("Invalid choice.");
        }
    }

    private void CancelOrder(User user)
    {
        if (user.Role == UserRole.Admin)
            ShowOrders(_orders.GetAll(user));
        else
            ShowOrders(_orders.GetMyOrders(user));
        int id = ConsoleInput.ReadInt("Order ID to cancel");
        ShowResult(_orders.Cancel(user, id));
    }

    private void ShowOrders(Result<List<Order>> result)
    {
        Heading("ORDERS");
        if (!ShowResult(result) || result.Data == null)
            return;
        if (result.Data.Count == 0)
            Console.WriteLine("No orders found.");
        foreach (Order order in result.Data)
            PrintOrder(order);
    }

    private void PrintOrder(Order order)
    {
        Console.WriteLine($"Order #{order.Id} | User #{order.UserId} | {order.CreatedAt:g} | {order.Status}");
        foreach (OrderItem item in order.Items)
            Console.WriteLine($"  {item.ProductName} | {item.Quantity} x {item.UnitPrice:N2} = {item.TotalPrice:N2}");
        Console.WriteLine($"Total: {order.TotalPrice:N2}");
    }

    private void ShowUsers(User admin)
    {
        Heading("USERS");
        Result<List<User>> result = _users.GetAll(admin);
        if (!ShowResult(result) || result.Data == null)
            return;
        foreach (User user in result.Data)
            Console.WriteLine($"#{user.Id} | {user.Username} | {user.FullName} | {user.Role}");
    }

    private void ShowProfile(User user)
    {
        Heading("MY PROFILE");
        Console.WriteLine($"#{user.Id} | {user.Username} | {user.FullName} | {user.Role}");
    }

    private void ChangePassword(User user)
    {
        string oldPassword = ConsoleInput.ReadText("Old password");
        string newPassword = ConsoleInput.ReadText("New password");
        ShowResult(_auth.ChangePassword(user, oldPassword, newPassword));
    }

    private void ShowSales(User admin)
    {
        Heading("SALES REPORT");
        Result<SalesSummary> result = _reports.GetSalesSummary(admin);
        if (!ShowResult(result) || result.Data == null)
            return;
        SalesSummary report = result.Data;
        Console.WriteLine($"Placed orders: {report.PlacedOrders}");
        Console.WriteLine($"Cancelled orders: {report.CancelledOrders}");
        Console.WriteLine($"Units sold: {report.UnitsSold}");
        Console.WriteLine($"Total sales: {report.TotalSales:N2}");
    }

    // A generic METHOD: works with Result<User>, Result<Order>, Result<List<Product>>, etc.
    private bool ShowResult<T>(Result<T> result)
    {
        Console.WriteLine((result.IsSuccess ? "[OK] " : "[FAILED] ") + result.Message);
        return result.IsSuccess;
    }

    private void Heading(string text)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine(text);
        Console.WriteLine("========================================");
    }
}

public static class ConsoleInput
{
    public static string ReadText(string prompt)
    {
        Console.Write(prompt + ": ");
        return Console.ReadLine() ?? "";
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + ": ");
            string? input = Console.ReadLine();
            if (input == null)
                return -1;
            if (int.TryParse(input, out int number))
                return number;
            Console.WriteLine("Please enter a whole number.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + ": ");
            string? input = Console.ReadLine();
            if (input == null)
                return -1;
            if (decimal.TryParse(input, out decimal number))
                return number;
            Console.WriteLine("Please enter a valid number.");
        }
    }
}

