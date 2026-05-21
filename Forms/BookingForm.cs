using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
namespace Bus_Ticket_Booking_System
{
    public partial class BookingForm : Form
    {
        SQLiteConnection con =
new SQLiteConnection("Data Source=BusBooking.db;Version=3;");
        public BookingForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            textBox2.Clear();

        }

        private void button1_Click(object sender, EventArgs e)// BOOKING AND RECEIPT
        {
            string name = textBox1.Text;
            string from = comboBox1.Text;
            string to = comboBox2.Text;
            string time = comboBox3.Text;
            string fare = textBox2.Text;

            ReceiptForm form4 = new ReceiptForm(name, from, to, time, fare);// CHECK EMPTY FIELDS

            if (string.IsNullOrEmpty(textBox1.Text) || comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1 || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Please fill in all the fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                form4.Show();
                this.Hide();
            }
           
        {
            con.Open();// INSERTING BOOKING DATA INTO DATABASE

                string query = @"INSERT INTO Booking
                    (PassengerName, 
                    SeatNo, SourceCity,
                    DestinationCity, TravelDate, Price)

                    VALUES
                    (@name,
                    @seat, @source,
                    @destination, @date, @price)";

            SQLiteCommand cmd = new SQLiteCommand(query, con);// PASSING VALUES TO DATABASE

                cmd.Parameters.AddWithValue("@name",textBox1.Text);
          
           
            cmd.Parameters.AddWithValue("@seat", comboBox3.Text);// SEAT NUMBER
                cmd.Parameters.AddWithValue("@source", comboBox1.Text);
            cmd.Parameters.AddWithValue("@destination", comboBox2.Text);
            cmd.Parameters.AddWithValue("@date", dateTimePicker1.Text);
            cmd.Parameters.AddWithValue("@price", textBox2.Text);

            cmd.ExecuteNonQuery();// EXECUTING QUERY



                MessageBox.Show("Booking Saved Successfully");
                con.Close();
            }
        }

        private void BookingForm_Load(object sender, EventArgs e)
        {
            CreateTable();
        }
        private void CreateTable()// CREATING BOOKING TABLE IN DATABASE
        {
            con.Open();

            string query = @"CREATE TABLE IF NOT EXISTS Booking
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PassengerName TEXT,
                        
                        BusName TEXT,
                        SeatNo TEXT,
                        SourceCity TEXT,
                        DestinationCity TEXT,
                        TravelDate TEXT,
                        Price TEXT
                    )";

            SQLiteCommand cmd = new SQLiteCommand(query, con);// CREATING TABLE
            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Table Created Successfully");
        }
    }
}
    