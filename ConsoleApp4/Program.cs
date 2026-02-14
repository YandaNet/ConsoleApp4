using Microsoft.Data.SqlClient;


internal class Program
{

    static string connectionString =@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1_new.mdf;Integrated Security=True";


    static void Main()
    {
        AddCustomer("І", "i@", 25);
        AddCustomer("О", "o@", 30);
        AddCustomer("М", "m@", 22);

        GetCustomers();

        Console.ReadLine();
    }

    static void AddCustomer(string fullName, string email, int age)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = "INSERT INTO Customers (FullName, Email, Age) VALUES (@fullName, @email, @age)";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@fullName", fullName);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@age", age);

                command.ExecuteNonQuery();
            }
        }

    }

    static void GetCustomers()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = "SELECT * FROM Customers";

            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                

                while (reader.Read())
                {
                    Console.WriteLine($"Id: {reader["Id"]}, " +
                                      $"Name: {reader["FullName"]}, " +
                                      $"Email: {reader["Email"]}, " +
                                      $"Age: {reader["Age"]}");
                }
            }
        }
    }
}



