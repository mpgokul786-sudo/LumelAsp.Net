using CsvHelper;
using Dapper;
using System.Formats.Asn1;
using System.Globalization;
using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Models;
using Product = WebApplication1.Models.Product;

namespace WebApplication1.Service
{
    public class DataRefreshService : IDataRefreshService
    {

        private readonly DatabaseHelper _databaseHelper;
        private readonly ILogger<DataRefreshService> _logger;

        public DataRefreshService(DatabaseHelper databaseHelper, ILogger<DataRefreshService> logger)
        {
            _databaseHelper = databaseHelper;
            _logger = logger;
        }

        public async Task<string> RefreshDataAsync(string csvFilePath)
        {

            try
            {
                _logger.LogInformation("Starting The data Refreshment", csvFilePath);
                if (!File.Exists(csvFilePath))
                    return "Error: CSV file not found";

                var order = new List<Order>();
                var product = new List<Product>();
                var customers = new List<Customer>();

                using var reader = new StreamReader(csvFilePath);
                using var record = new CsvReader(reader, CultureInfo.InvariantCulture);
                var records = record.GetRecord<dynamic>().ToList();

                foreach (var item in records)
                {
                    var order1 = new Order
                    {
                        OrderID = item.OrderID,
                        ProductID = item.ProductID,
                        CustomerID = item.CustomerID,
                        DateOfSale = item.DateOfSale,
                        Discount = item.Discount,
                        PaymentMethod = item.PaymentMethod,
                        QuantitySold = item.QuantitySold,
                        Region = item.Region,
                        ShippingCost = item.ShippingCost,
                        UnitPrice = item.UnitPrice
                    };

                    order.Add(order1);

                    if (!product.Any(p => p.ProductID == item.ProductID))
                    {
                        product.Add(new Product
                        {
                            ProductID = item.ProductID,
                            ProductName = item.ProductName,
                            catagory = item.catagory

                        });
                    }

                    if (!customers.Any(c => c.CustomerID == item.CustomerID))
                    {

                        customers.Add(new Customer
                        {
                            CustomerID = item.CustomerID,
                            CustomerAddress = item.CustomerAddress,
                            CustomerEmail = item.CustomerEmail,
                            CustomerName = item.CustomerName
                        });
                    }

                    await _databaseHelper.ExecuteTransaction(async transaction =>
                    {
                        await transaction.Connection.ExecuteAsync(
                            "DELETE FROM Orders",
                            null,
                            transaction);

                        await transaction.Connection.ExecuteAsync(
                            "DELETE FROM Products",
                            null,
                            transaction);

                        await transaction.Connection.ExecuteAsync(
                            "DELETE FROM Customers",
                            null,
                            transaction);


                        const string insertProduct = "INSERT INTO Products (ProductID, ProductName, Category) VALUES (@ProductID, @ProductName, @Category)";
                        foreach (var product in product)
                            await transaction.Connection!.ExecuteAsync(insertProduct, product, transaction);

                        const string insertCustomer = "INSERT INTO Customers (CustomerID, CustomerName, CustomerEmail, CustomerAddress) VALUES (@CustomerID, @CustomerName, @CustomerEmail, @CustomerAddress)";
                        foreach (var customer in customers)
                            await transaction.Connection!.ExecuteAsync(insertCustomer, customer, transaction);

                        const string insertOrder = "INSERT INTO Orders (OrderID, ProductID, CustomerID, Region, DateOfSale, QuantitySold, UnitPrice, Discount, ShippingCost, PaymentMethod) VALUES (@OrderID, @ProductID, @CustomerID, @Region, @DateOfSale, @QuantitySold, @UnitPrice, @Discount, @ShippingCost, @PaymentMethod)";
                        foreach (var order in order)
                            await transaction.Connection!.ExecuteAsync(insertOrder, order, transaction);
                    });

                    _logger.LogInformation("Data refresh completed. Loaded {ProductCount} products, {CustomerCount} customers, {OrderCount} orders",
                        product.Count, customers.Count, order.Count);
                }

                    return $"Success: Loaded {product.Count} products, {customers.Count} customers, {order.Count} orders";
                

                }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Data refresh failed");
                return $"Error: {ex.Message}";
            }
        }
    }
}
