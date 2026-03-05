using System.Data.SqlClient;

namespace SqlC_home2
{
    internal class Program
    {
        static string connectionString =
            @"Data Source=DESKTOP-8HTGJLL\SQLEXPRESS;Initial Catalog=ShopDB1;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n1. Додати продаж");
                Console.WriteLine("2. Продажі за період");
                Console.WriteLine("3. Остання покупка покупця");
                Console.WriteLine("4. Видалити покупця або продавця");
                Console.WriteLine("5. Найкращий продавець");
                Console.WriteLine("0. Вихід");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1": AddSale(); break;
                    case "2": SalesByPeriod(); break;
                    case "3": LastPurchase(); break;
                    case "4": DeletePerson(); break;
                    case "5": BestSeller(); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний вибір"); break;
                }
            }
        }

        static void AddSale()
        {
            if (!ReadInt("ID покупця: ", out int buyerId)) return;
            if (!ReadInt("ID продавця: ", out int sellerId)) return;
            if (!ReadDecimal("Сума: ", out decimal amount)) return;
            if (!ReadDate("Дата (yyyy-mm-dd): ", out DateTime date)) return;

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            string query = @"INSERT INTO Sales (BuyerId, SellerId, Amount, SaleDate)
                         VALUES (@buyerId, @sellerId, @amount, @date)";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@buyerId", buyerId);
            cmd.Parameters.AddWithValue("@sellerId", sellerId);
            cmd.Parameters.AddWithValue("@amount", amount);
            cmd.Parameters.AddWithValue("@date", date);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Продаж додано!");
        }

        static void SalesByPeriod()
        {
            if (!ReadDate("Дата від (yyyy-mm-dd): ", out DateTime from)) return;
            if (!ReadDate("Дата до (yyyy-mm-dd): ", out DateTime to)) return;

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            string query = @"SELECT * FROM Sales
                         WHERE SaleDate BETWEEN @from AND @to";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["Id"]} | " +
                                  $"Покупець: {reader["BuyerId"]} | " +
                                  $"Продавець: {reader["SellerId"]} | " +
                                  $"Сума: {reader["Amount"]} | " +
                                  $"Дата: {reader["SaleDate"]}");
            }
        }

        static void LastPurchase()
        {
            Console.Write("Ім'я покупця: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Прізвище покупця: ");
            string lastName = Console.ReadLine() ?? "";

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            string query = @"
            SELECT TOP 1 s.Id, s.Amount, s.SaleDate
            FROM Sales s
            JOIN Buyers b ON s.BuyerId = b.Id
            WHERE b.FirstName = @firstName AND b.LastName = @lastName
            ORDER BY s.SaleDate DESC";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@firstName", firstName);
            cmd.Parameters.AddWithValue("@lastName", lastName);

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Console.WriteLine($"ID: {reader["Id"]} | " +
                                  $"Сума: {reader["Amount"]} | " +
                                  $"Дата: {reader["SaleDate"]}");
            }
            else
            {
                Console.WriteLine("Покупок не знайдено.");
            }
        }

        static void DeletePerson()
        {
            Console.WriteLine("1 - Видалити покупця");
            Console.WriteLine("2 - Видалити продавця");
            string choice = Console.ReadLine() ?? "";

            if (!ReadInt("ID: ", out int id)) return;

            string table = choice == "1" ? "Buyers" :
                           choice == "2" ? "Sellers" : "";

            if (table == "")
            {
                Console.WriteLine("Невірний вибір");
                return;
            }

            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            string query = $"DELETE FROM {table} WHERE Id = @id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            Console.WriteLine("Видалено.");
        }

        static void BestSeller()
        {
            using SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            string query = @"
            SELECT TOP 1 se.FirstName, se.LastName,
            SUM(s.Amount) AS TotalSales
            FROM Sales s
            JOIN Sellers se ON s.SellerId = se.Id
            GROUP BY se.FirstName, se.LastName
            ORDER BY TotalSales DESC";

            using SqlCommand cmd = new SqlCommand(query, con);
            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Console.WriteLine($"Найкращий продавець: {reader["FirstName"]} {reader["LastName"]}");
                Console.WriteLine($"Загальна сума продаж: {reader["TotalSales"]}");
            }
            else
            {
                Console.WriteLine("Дані відсутні.");
            }
        }


        static bool ReadInt(string message, out int value)
        {
            Console.Write(message);
            return int.TryParse(Console.ReadLine(), out value);
        }

        static bool ReadDecimal(string message, out decimal value)
        {
            Console.Write(message);
            return decimal.TryParse(Console.ReadLine(), out value);
        }

        static bool ReadDate(string message, out DateTime value)
        {
            Console.Write(message);
            return DateTime.TryParse(Console.ReadLine(), out value);
        }
    }
    }