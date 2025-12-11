namespace ElementoDetails.API.Services
{
    using ElementoDetails.API.Services.Interfaces;
    using ElementoDetails.Shared.Models;
    using ElementoDetails.Shared.Enums;
    using Npgsql;

    public class DatabaseService : IDatabaseService
    {
        private readonly string connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void Open()
        {
            string query = "SELECT id, name, surname, program, orderstatus FROM customerorders";

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);
            // testovací dotaz - nic nedělá
        }

        public List<Order> GetOrders()
        {
            List<Order> ListOfOrders = new();

            string query = """
                SELECT
                    dateoforder,
                    id,
                    name,
                    surname,
                    program,
                    reservationtime,
                    orderstatus,
                    phonenumber,
                    email
                FROM customerorders;
                """;

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);

            try
            {
                connection.Open();
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListOfOrders.Add(new Order(
                        reader.GetDateTime(0),
                        reader.GetInt32(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        (Programs)reader.GetInt32(4),
                        reader.GetDateTime(5),
                        (Status)reader.GetInt32(6),
                        reader.GetString(7),
                        reader.GetString(8)));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nep\u0159ipojeno {ex.Message}");
            }

            return ListOfOrders;
        }

        public void AddNewOrder(Order order)
        {
            string query = """
                INSERT INTO customerorders (
                    dateoforder, name, surname, program, reservationtime, orderstatus, phonenumber, email
                ) VALUES (
                    @DateOfOrder, @Name, @Surname, @Program, @ReservationTime, @OrderStatus, @PhoneNumber, @Email
                );
                """;

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@DateOfOrder", order.Date);
            cmd.Parameters.AddWithValue("@Name", order.Name);
            cmd.Parameters.AddWithValue("@Surname", order.Surname);
            cmd.Parameters.AddWithValue("@Program", (int)order.SelectedProgram);
            cmd.Parameters.AddWithValue("@ReservationTime", order.ReservationTime);
            cmd.Parameters.AddWithValue("@OrderStatus", (int)order.Status);
            cmd.Parameters.AddWithValue("@PhoneNumber", order.PhoneNumber);
            cmd.Parameters.AddWithValue("@Email", order.Email);

            try
            {
                connection.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void CleanOldTokens()
        {
            DateTime expiryTime = DateTime.UtcNow.AddHours(5);

            string query = "DELETE FROM usertokens WHERE expiry < @time";

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);

            cmd.Parameters.AddWithValue("time", expiryTime);

            try
            {
                connection.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public DateTime? FindToken(string token)
        {
            string query = "SELECT expiry FROM usertokens WHERE token = @token";

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@token", token);

            try
            {
                connection.Open();
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    var expiry = reader.GetDateTime(0);
                    return expiry;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return null;
        }

        public void SaveTokenToDatabase(int userid, string token)
        {
            var expiry = DateTime.UtcNow.AddHours(5);

            string query = "INSERT INTO usertokens (userid, token, expiry) VALUES (@UserId, @Token, @Expiry)";

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@UserId", userid);
            cmd.Parameters.AddWithValue("@Token", token);
            cmd.Parameters.AddWithValue("@Expiry", expiry);

            try
            {
                connection.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public int FindUser(string userName, string hash)
        {
            int userID = 0;
            string query = "SELECT accountid FROM accounts WHERE name = @userName AND passwordhash = @hash";

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@userName", userName);
            cmd.Parameters.AddWithValue("@hash", hash);

            try
            {
                connection.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    userID = reader.GetInt32(0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return userID;
        }

        public DayWithOrders GetDateWithOrders(DateTime selectedDate)
        {
            List<TimeOnly> reservedTimeList = new();
            DayWithOrders ordersInDay = new();

            string query = "SELECT reservationtime FROM customerorders WHERE reservationtime BETWEEN @FromDate AND @ToDate";

            using var connection = new NpgsqlConnection(connectionString);
            using var cmd = new NpgsqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@FromDate", selectedDate);
            cmd.Parameters.AddWithValue("@ToDate", selectedDate.AddDays(1));

            try
            {
                connection.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DateTime time = reader.GetDateTime(0);
                    reservedTimeList.Add(TimeOnly.FromDateTime(time));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nep\u0159ipojeno {ex.Message}");
            }

            ordersInDay.OpenTimeSlots = ordersInDay.OpenTimeSlots.Except(reservedTimeList).ToList();
            return ordersInDay;
        }
    }
}
