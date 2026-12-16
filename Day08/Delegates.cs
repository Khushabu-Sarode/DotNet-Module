using System;
using MySqlConnector;

namespace BookManagementSystem
{
    internal class Program
    {
        static string connectionString =
            "Server=localhost;Database=BookDB;User ID=root;Password=YourPassword;";

        static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== BOOK MANAGEMENT =====");
                Console.WriteLine("1. Display Books");
                Console.WriteLine("2. Insert Book");
                Console.WriteLine("3. Update Price");
                Console.WriteLine("4. Delete Book");
                Console.WriteLine("5. Exit");

                Console.Write("\nEnter choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        DisplayBooks();
                        break;

                    case 2:
                        InsertBook();
                        break;

                    case 3:
                        UpdateBook();
                        break;

                    case 4:
                        DeleteBook();
                        break;

                    case 5:
                        Console.WriteLine("Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 5);
        }

        // Display all books
        static void DisplayBooks()
        {
            using (MySqlConnection con = GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM Book";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    Console.WriteLine("\nID\tTitle\t\tPublication\tAuthor\t\tPrice");

                    while (dr.Read())
                    {
                        Console.WriteLine(
                            $"{dr["bookid"]}\t" +
                            $"{dr["title"]}\t" +
                            $"{dr["publication"]}\t" +
                            $"{dr["author"]}\t" +
                            $"{dr["price"]}"
                        );
                    }
                }
            }
        }

        // Insert book
        static void InsertBook()
        {
            Console.Write("Enter Book ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Enter Publication: ");
            string publication = Console.ReadLine() ?? "";

            Console.Write("Enter Author: ");
            string author = Console.ReadLine() ?? "";

            Console.Write("Enter Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            string query = @"INSERT INTO Book
                (bookid, title, publication, author, price)
                VALUES (@id, @title, @publication, @author, @price)";

            using (MySqlConnection con = GetConnection())
            {
                con.Open();

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@publication", publication);
                    cmd.Parameters.AddWithValue("@author", author);
                    cmd.Parameters.AddWithValue("@price", price);

                    Console.WriteLine(cmd.ExecuteNonQuery() > 0
                        ? "Book inserted successfully."
                        : "Insertion failed.");
                }
            }
        }

        // Update price to 300
        static void UpdateBook()
        {
            Console.Write("Enter Book ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            ExecuteQuery(
                "UPDATE Book SET price = 300 WHERE bookid = @id",
                id,
                "Price updated to 300.",
                "Book not found."
            );
        }

        // Delete book
        static void DeleteBook()
        {
            Console.Write("Enter Book ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            ExecuteQuery(
                "DELETE FROM Book WHERE bookid = @id",
                id,
                "Book deleted successfully.",
                "Book not found."
            );
        }

        // Common method for Update and Delete
        static void ExecuteQuery(
            string query, int id, string success, string failure)
        {
            using (MySqlConnection con = GetConnection())
            {
                con.Open();

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    Console.WriteLine(
                        cmd.ExecuteNonQuery() > 0 ? success : failure
                    );
                }
            }
        }
    }
}