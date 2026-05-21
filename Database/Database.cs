using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
namespace Bus_Ticket_Booking_System
{
    internal class Database
    {
        public static SQLiteConnection con =
    new SQLiteConnection("Data Source=busbooking.db");// Create a connection to the SQLite database
        public static void OpenConnection()
        {
            if (con.State == System.Data.ConnectionState.Closed)
            {
                con.Open();
            }
        }

        public static void CloseConnection()
        {
            if (con.State == System.Data.ConnectionState.Open)
            {
                con.Close();

            }
        }
    }
}
