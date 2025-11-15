using Testconsole.Interface;
using Testconsole.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System;
using System.Configuration;


namespace Testconsole.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly string _connectionString;

        public BookingRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["TrainBookingDB"].ConnectionString;
        }

        public void Add(Booking booking)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO TrainBook (Name,TrainNo, TrainName, Date) VALUES (@PassengerName, @TrainNo, @TrainName, @JourneyDate)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PassengerName", booking.PassengerName);
                cmd.Parameters.AddWithValue("@TrainName", booking.TrainName);
                cmd.Parameters.AddWithValue("@TrainNo", booking.TrainNo);
                cmd.Parameters.AddWithValue("@JourneyDate", booking.JourneyDate);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Booking> GetAll()
        {
            List<Booking> bookings = new List<Booking>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, TrainNo, TrainName, date FROM TrainBook";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bookings.Add(new Booking
                    {
                        Id = (int)reader["Id"],
                        PassengerName = reader["Name"].ToString(),
                        TrainNo = (int)reader["TrainNo"],
                        TrainName = reader["TrainName"].ToString(),
                        JourneyDate = Convert.ToDateTime(reader["date"])
                    });
                }
            }

            return bookings;
        }
    }
}
