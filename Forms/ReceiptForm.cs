using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Bus_Ticket_Booking_System
{
    public partial class ReceiptForm : Form//       RECEIPT FORM TO DISPLAY THE BOOKING DETAILS 
    {

        string name;
        string from;
        string to;
        string date;
        string fare;
        private SQLiteConnection con;

        public ReceiptForm(string name, string from, string to, string date, string fare)//     CONSTRUCTOR TO INITIALIZE THE RECEIPT FORM WITH THE BOOKING DETAILS
        {
            InitializeComponent();
            this.name = name;
            this.from = from;
            this.to = to;
            this.date = date;
            this.fare = fare;
            con = new SQLiteConnection("Data Source=booking.db;Version=3;");
        }

        private void ReceiptForm_Load(object sender, EventArgs e)// DISPLAYING THE RECEIPT DETAILS ON THE LABELS
        {
            label2.Text = "Passenger Name :" + name;
            label3.Text = "FROM CITY :" + from;
            label4.Text = "TO CITY :" + to;
            label5.Text = "DATE :" + date;
            label6.Text = "FARE :" + fare;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Booking";
            using (var con = new SQLiteConnection("Data Source=booking.db;Version=3;"))// OPENING CONNECTION TO DATABASE AND FETCHING ALL THE BOOKING RECORDS TO DISPLAY IN THE DATAGRIDVIEW
            {
                con.Open();
                using (var da = new SQLiteDataAdapter(query, con))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }
    }
}


