using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AdoNetDataService.Data;
using AdoNetDataService.Models;

namespace AdoNetDataService.Repositories
{
    public class ProductRepository
    {
        // Connected model: SqlConnection + SqlCommand + SqlDataReader.
        public IList<Product> GetAll()
        {
            var products = new List<Product>();
            using (var connection = DbConnectionFactory.Create())
            using (var command = new SqlCommand(
                "SELECT ProductId, Name, Price, Stock, CreatedAt FROM dbo.Products ORDER BY ProductId;", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read()) products.Add(MapProduct(reader));
                }
            }
            return products;
        }

        public Product GetById(int id)
        {
            using (var connection = DbConnectionFactory.Create())
            using (var command = new SqlCommand(
                "SELECT ProductId, Name, Price, Stock, CreatedAt FROM dbo.Products WHERE ProductId = @ProductId;", connection))
            {
                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                    return reader.Read() ? MapProduct(reader) : null;
            }
        }

        public int Create(Product product)
        {
            const string sql = @"INSERT INTO dbo.Products (Name, Price, Stock)
                                 VALUES (@Name, @Price, @Stock);
                                 SELECT CAST(SCOPE_IDENTITY() AS int);";
            using (var connection = DbConnectionFactory.Create())
            using (var command = new SqlCommand(sql, connection))
            {
                AddProductParameters(command, product);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public bool Update(int id, Product product)
        {
            const string sql = @"UPDATE dbo.Products
                                 SET Name = @Name, Price = @Price, Stock = @Stock
                                 WHERE ProductId = @ProductId;";
            using (var connection = DbConnectionFactory.Create())
            using (var command = new SqlCommand(sql, connection))
            {
                AddProductParameters(command, product);
                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = id;
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (var connection = DbConnectionFactory.Create())
            using (var command = new SqlCommand("DELETE FROM dbo.Products WHERE ProductId = @ProductId;", connection))
            {
                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = id;
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        // Disconnected model: SqlDataAdapter fills a DataSet and closes its connection.
        public DataSet GetProductsDataSet()
        {
            var dataSet = new DataSet("ProductData");
            using (var connection = DbConnectionFactory.Create())
            using (var adapter = new SqlDataAdapter(
                "SELECT ProductId, Name, Price, Stock, CreatedAt FROM dbo.Products ORDER BY ProductId;", connection))
            {
                adapter.Fill(dataSet, "Products");
            }
            return dataSet;
        }

        // Multi-table transaction: create an order and decrement stock atomically.
        public int CreateOrder(int productId, int quantity)
        {
            using (var connection = DbConnectionFactory.Create())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        decimal unitPrice;
                        using (var stockCommand = new SqlCommand(
                            "SELECT Price, Stock FROM dbo.Products WITH (UPDLOCK, ROWLOCK) WHERE ProductId = @ProductId;",
                            connection, transaction))
                        {
                            stockCommand.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                            using (var reader = stockCommand.ExecuteReader(CommandBehavior.SingleRow))
                            {
                                if (!reader.Read()) throw new InvalidOperationException("Product was not found.");
                                unitPrice = reader.GetDecimal(0);
                                if (reader.GetInt32(1) < quantity)
                                    throw new InvalidOperationException("Insufficient stock.");
                            }
                        }

                        int orderId;
                        using (var orderCommand = new SqlCommand(
                            @"INSERT INTO dbo.Orders (ProductId, Quantity, UnitPrice, OrderDate)
                              VALUES (@ProductId, @Quantity, @UnitPrice, GETDATE());
                              SELECT CAST(SCOPE_IDENTITY() AS int);", connection, transaction))
                        {
                            orderCommand.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                            orderCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                            var priceParameter = orderCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                            priceParameter.Precision = 18;
                            priceParameter.Scale = 2;
                            priceParameter.Value = unitPrice;
                            orderId = (int)orderCommand.ExecuteScalar();
                        }

                        using (var updateStock = new SqlCommand(
                            "UPDATE dbo.Products SET Stock = Stock - @Quantity WHERE ProductId = @ProductId;",
                            connection, transaction))
                        {
                            updateStock.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                            updateStock.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                            updateStock.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void AddProductParameters(SqlCommand command, Product product)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 120).Value = product.Name;
            var price = command.Parameters.Add("@Price", SqlDbType.Decimal);
            price.Precision = 18;
            price.Scale = 2;
            price.Value = product.Price;
            command.Parameters.Add("@Stock", SqlDbType.Int).Value = product.Stock;
        }

        private static Product MapProduct(SqlDataReader reader)
        {
            return new Product
            {
                ProductId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetDecimal(2),
                Stock = reader.GetInt32(3),
                CreatedAt = reader.GetDateTime(4)
            };
        }
    }
}
