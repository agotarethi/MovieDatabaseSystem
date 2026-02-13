using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace raim2501_lab1.DAL
{
    public class DataAccess
    {
        private readonly string connectionString;

        public DataAccess(string connectionString)
        {
            this.connectionString = connectionString;
        }

        //Mufajok lekerese
        public DataTable GetGenres()
        {
            string sql = "SELECT MufajID, MufajNev FROM Mufajok";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
            {
                DataTable genres = new DataTable();
                adapter.Fill(genres);
                return genres;
            }
        }

        //Filmek lekerese szurokkel
        public DataTable GetMovies(int selectedGenreId = 0, string titleFilter = "")
        {
            string sql = @"
                SELECT f.FilmID, f.Cim, f.KiadasiEV, f.Ar, m.MufajNev
                FROM Filmek f
                INNER JOIN Mufajok m ON f.MufajID = m.MufajID
            ";

            List<string> conditions = new List<string>();
            if (selectedGenreId != 0)
                conditions.Add("f.MufajID = @genreId");
            if (!string.IsNullOrEmpty(titleFilter))
                conditions.Add("f.Cim LIKE @title + '%'");

            if (conditions.Count > 0)
                sql += " WHERE " + string.Join(" AND ", conditions);

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (selectedGenreId != 0)
                    cmd.Parameters.AddWithValue("@genreId", selectedGenreId);
                if (!string.IsNullOrEmpty(titleFilter))
                    cmd.Parameters.AddWithValue("@title", titleFilter);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable movies = new DataTable();
                    adapter.Fill(movies);
                    return movies;
                }
            }
        }

        //*********2.feladat
        public bool DeleteMovie(int filmID)
        {
            using (SqlConnection connection=new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Filmek WHERE FilmID=@FilmID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FilmID", filmID);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        //************3.feladat
        public int UpdatePriceWithCheck(int filmID, int oldPrice, int newPrice)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string checkQuery = "SELECT Ar FROM Filmek WHERE FilmID=@FilmID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@FilmID", filmID);

                object result=checkCmd.ExecuteScalar();
                if (result == null)
                    return 0; //nem letezik az id
                int currentPrice =Convert.ToInt32(result);
                if (currentPrice != oldPrice)
                    return -1; //konkurencia problema

                string updateQuery = "UPDATE Filmek SET Ar = @NewPrice WHERE FilmID = @FilmID";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@NewPrice", newPrice);
                updateCmd.Parameters.AddWithValue("@FilmID", filmID);
                return updateCmd.ExecuteNonQuery();
            }
        }

        public int GetCurrentPrice(int filmID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Ar FROM Filmek WHERE FilmID=@FilmID", conn);
                cmd.Parameters.AddWithValue("@FilmID", filmID);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int UpdatePrice(int filmID, int price)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Filmek SET Ar=@Ar WHERE FilmID=@FilmID", conn);
                cmd.Parameters.AddWithValue("@Ar", price);
                cmd.Parameters.AddWithValue("@FilmID", filmID);
                return cmd.ExecuteNonQuery();
            }
        }

        private byte[] HashPassword(string password, byte[]salt)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] pwdBytes = System.Text.Encoding.UTF8.GetBytes(password);
                byte[] combined = salt.Concat(pwdBytes).ToArray();
                return sha256.ComputeHash(combined);
            }
        }

        private byte[] GenerateSalt(int size = 32)
        {
            byte[] salt = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        public DataRow Authenticate(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT f.FelhasznaloID, f.FelhasznaloNev, f.JelszoHash, f.Salt, f.CsoportID, c.CsoportNev
                FROM Felhasznalok f
                INNER JOIN FelhasznaloCsoportok c ON f.CsoportID = c.CsoportID
                WHERE f.FelhasznaloNev = @username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count == 0)
                    return null;
                DataRow row = dt.Rows[0];
                byte[] dbHash = (byte[])row["JelszoHash"];
                byte[] salt = (byte[])row["Salt"];

                byte[] enteredHash = HashPassword(password, salt);
                if (!enteredHash.SequenceEqual(dbHash))
                    return null;
                return row;
            }
        }

        public DataTable GetFormPermissions(int csoportID)
        {
            string sql = "SELECT * FROM FormPermissions WHERE CsoportID=@CsoportID";
            using (SqlConnection conn = new SqlConnection(connectionString)) 
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CsoportID", csoportID);
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }

        public bool UserExists(string username)
        {
            using(SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM Felhasznalok WHERE FelhasznaloNev=@username", conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        public bool RegisterUser(string username, string password, string fullName, string email, int groupID)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
                return false;
            if (groupID == 1)
                return false; //nem lehet admin regisztralni
            if (UserExists(username))
                return false; //mar letezik
            byte[] salt = GenerateSalt();
            byte[] hash = HashPassword(password, salt);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string insert = @"INSERT INTO Felhasznalok 
                          (FelhasznaloNev, JelszoHash, Salt, TeljesNev, Email, CsoportID) 
                          VALUES (@Username, @JelszoHash, @Salt, @FullName, @Email, @GroupID)";
                using (SqlCommand cmd = new SqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@JelszoHash", hash);
                    cmd.Parameters.AddWithValue("@Salt", salt);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@GroupID", groupID);
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }
    }
}
