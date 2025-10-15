using Dapper;
using EF_Core_Lesson_18_09.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace EF_Core_Lesson_18_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=WIN-UKQRC56FDU3;Database=DapperShop;Trusted_Connection=True;TrustServerCertificate=True;";

            using var connection = new SqlConnection(connectionString);
            connection.Open();

            /////////////////////////////////////Part 1/////////////////////////////////////////////

            //SELECT - отримати вси товари разом з категориями

            /* var sql = "SELECT p.Id, p.Name, p.Price, c.Name AS Category" +
                 "      FROM Products AS p" +
                 "      JOIN Categories AS c ON p.CategoryId = c.Id";

             var products = connection.Query(sql);

             foreach (var product in products)
             {
             Console.WriteLine($"{product.Id}: {product.Name, -10} - {product.Price, -10} - {product.Category}");
             }
             */
            //2 вариант----------------

            /*var sql1 = "SELECT p.Id, p.Name, p.Price, " +
                "              c.Id AS Id, c.Name " +
                       "FROM Products AS p " +
                       "JOIN Categories AS c ON p.CategoryId = c.Id";
            var products = connection.Query<Product, Category, Product>(
                sql1,
                (product, category) =>
                {
                    product.Category = category;
                    return product;
                }, splitOn: "Id"
                ).ToList();

            foreach (var product in products)
            {
                Console.WriteLine($"{product.Id}: {product.Name, -10} - {product.Price, -10} - {product.Category.Name}");
            }*/


            //INSERT - додати новий товар Name = "Mouse", Price = 25.50, CategoryId = 1

            /*string query = "INSERT INTO Products (Name, Price, CategoryId) " +
               "            VALUES (@name, @price, @categoryId)";
            int newId = connection.ExecuteScalar<int>(query, new
            {
               Name = "Mouse",
               Price = 25.50,
               CategoryId = 1
            });
            */

            //UPDATE - оновити цину товару set Price = 27.99 where Name = "Mouse"

            /*var sql = "UPDATE Products " +
                "      SET Price=@price " +
                "      WHERE Name=@name ";
            connection.Execute(sql, new { @price = 27.99, @name = "Mouse" });
            */

            //DELETE - видалити товар Name = "Mouse"

            /*var sql = "DELETE FROM Products " +
                "      WHERE Name=@name";
            connection.Execute(sql, new { @name = "Mouse" });
            */

            ////////////////////////////////////////////Part 2/////////////////////////////////////
            // 1.Отримати вси товари з назвами ихних категорий
            // SELECT з JOIN миж Products та Categories

            /*var sql1 = "SELECT p.Id, p.Name, p.Price, " +
                "              c.Id AS Id, c.Name " +
                       "FROM Products AS p " +
                       "JOIN Categories AS c ON p.CategoryId = c.Id";
            var products = connection.Query<Product, Category, Product>(
                sql1,
                (product, category) =>
                {
                    product.Category = category;
                    return product;
                }, splitOn: "Id"
                ).ToList();

            foreach (var product in products)
            {
                Console.WriteLine($"{product.Id}: {product.Name,-10} - {product.Price,-10} - {product.Category.Name}");
            }
            */

            //2. Отримати вси категории та килькисть товарив у кожний
            // SELECT з GROUP BY

            /*var sql1 = "SELECT c.Name AS CategoryName, COUNT(p.Id) AS ProductCount " +
                       "FROM Categories AS c " +
                       "JOIN Products AS p ON p.CategoryId = c.Id " +
                       "GROUP BY c.Name;";
            var categories = connection.Query( sql1).ToList();

            foreach (var category in categories)
            {
                Console.WriteLine($"Категория: {category.CategoryName, -20} - {category.ProductCount} шт.");
            }*/

            // 3. Отримати вси замовлення з именем покупця, датою та списком товарив у замовленни
            // SELECT з JOIN миж Orders, Customer, OrderProducts, Products

            /*var sql1 = @"SELECT o.OrderDate AS OrderDate, c.FullName AS NameCustomer, p.Name AS ProductName
                        FROM OrderProducts AS op
                        JOIN Orders AS o ON op.OrderId = o.Id
                        JOIN Customers AS c ON o.CustomerId = c.Id
                        JOIN Products AS p ON op.ProductId = p.Id; ";
            var orders = connection.Query(sql1).ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Покупатель: {order.NameCustomer, -20} Дата: {order.OrderDate,-20} Товар - {order.ProductName}");
            }*/

            /*var sql1 = @"-- 1) колонки первого типа: OrderProduct
                        SELECT  op.OrderId, 
                                op.ProductId,

                        -- 2) второй тип: Order (обязательно новые алиасы для splitOn)
                                o.Id AS Order_Id, 
                                o.OrderDate,

                        -- 3) третий тип: Customer
                                c.Id AS Customer_Id, 
                                c.FullName,

                        -- 4) четвертый тип: Product
                                p.Id AS Product_Id, 
                                p.Name 
                        FROM OrderProducts AS op
                        JOIN Orders AS o ON op.OrderId  = o.Id
                        JOIN Customers AS c ON o.CustomerId = c.Id
                        JOIN Products AS p ON op.ProductId = p.Id
                        ORDER BY o.Id; ";
            var orderProducts = connection.Query<OrderProduct, Order, Customer, Product, OrderProduct>(
                sql1,
                (orderProduct, order, customer, product) =>
                {
                    orderProduct.Order = order;
                    order.Customer = customer;
                    orderProduct.Product = product;
                    return orderProduct;
                }, splitOn: "Order_Id, Customer_Id, Product_Id"
                ).ToList();

            foreach (var op in orderProducts)
            {
                Console.WriteLine($"{op.Order.Customer.FullName, -20}: {op.Order.OrderDate,-10} - {op.Product.Name}");
            }
            */

            // 4. Створити нове замовлення для нового покупця
            // INSERT INTO Orders та INSERT INTO OrderProducts

            /*
            //добавляем нового клиента
            string query = @"INSERT INTO Customers (FullName, Email)
                             OUTPUT INSERTED.Id
                             VALUES (@FullName, @Email)";
            int newCustomerId = connection.ExecuteScalar<int>(query, new
            {
                FullName = "Хачатрян Лилия",
                Email = "Liliya@gmail.com"
            });
            Console.WriteLine("Новый клиент добавлен!");

            //добавляем заказ этого клиента
            string query1 = @"INSERT INTO Orders (OrderDate, CustomerId)
                              OUTPUT INSERTED.Id
                              VALUES (@OrderDate, @CustomerId)";
            int newOrderId = connection.ExecuteScalar<int>(query1, new
            {
                OrderDate = DateTime.Parse("2025-10-15"),
                CustomerId = newCustomerId
            });
            Console.WriteLine("Новый клиент добавлен в заказ!");

            //добавляем в этот заказ товары
            string query2 = @"INSERT INTO OrderProducts (OrderId, ProductId, Quantity)
                              VALUES (@OrderId, @ProductId, @Quantity)";
            var newOrderProduct = connection.Execute(query2, new
            {
                OrderId = newOrderId,
                ProductId = 5,
                Quantity = 2
            });
            Console.WriteLine("Товар добавлен в заказ!");
            */


            // 5. ОТримати всих покупцив та килькисть ихних замовлень
            // SELECT з JOIN та GROUP BY

            /*var sql1 = @"SELECT c.FullName AS CustomerName, COUNT(o.Id) AS OrderCount
                         FROM Customers AS c 
                         JOIN Orders AS o ON o.CustomerId = c.Id 
                         GROUP BY c.Id, c.FullName;";
            var customers = connection.Query(sql1).ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine($"Покупатель: {customer.CustomerName,-20} - {customer.OrderCount} шт.");
            }
            */

            // 6. Отримати загальну суму кожного замовлення (сума = цина * килькисть)
            // SELECT з JOIN та агрегацийною функциею SUM

            /*var sql1 = @"SELECT o.Id AS Id, o.OrderDate AS DateOrder, SUM(op.Quantity * p.Price) AS TotalOrder
                         FROM OrderProducts AS op 
                         JOIN Products AS p ON op.ProductId = p.Id 
                         JOIN Orders AS o ON op.OrderId = o.Id
                         GROUP BY o.Id, o.OrderDate;";
            var orderProducts = connection.Query(sql1).ToList();

            foreach (var op in orderProducts)
            {
                Console.WriteLine($"Заказ: {op.Id} {op.DateOrder,-20} - {op.TotalOrder} грн.");
            }
            */

            // 7. Знайти найдорожчий товар и покупця, який його замовив
            // SELECT з JOIN, MAX

            /*var sql1 = @"SELECT TOP 1
                                c.FullName AS NameCustomer,
                                p.Name AS ProductName,
                                p.Price AS Price
                         FROM OrderProducts AS op
                         JOIN Products AS p ON op.ProductId = p.Id
                         JOIN Orders AS o ON op.OrderId = o.Id
                         JOIN Customers AS c ON o.CustomerId = c.Id
                         ORDER BY p.Price DESC;";
            var maxProduct = connection.Query(sql1).ToList();

            foreach (var p in maxProduct)
            {
                Console.WriteLine($"Покупатель: {p.NameCustomer} Товар: {p.ProductName} Цена - {p.Price} грн.");
            }
            */

            /*var sql1 = @"SELECT DISTINCT
                                c.FullName   AS NameCustomer,
                                p.Name       AS ProductName,
                                p.Price      AS Price
                        FROM OrderProducts AS op
                        JOIN Products AS p   ON op.ProductId = p.Id
                        JOIN Orders AS o     ON op.OrderId = o.Id
                        JOIN Customers AS c  ON o.CustomerId = c.Id
                        WHERE p.Price = (SELECT MAX(Price) FROM Products);";
            var maxProduct = connection.Query(sql1).ToList();

            foreach (var p in maxProduct)
            {
                Console.WriteLine($"Покупатель: {p.NameCustomer} Товар: {p.ProductName} Цена - {p.Price} грн.");
            }
            */

            connection.Close();
        }


    }


}
