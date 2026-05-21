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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)// REGISTERING A NEW USER 
        {
            if (textBox1.Text == "" || textBox2.Text == "" || comboBox1.Text == "")//   VALIDATION
            {
                MessageBox.Show("Please fill all the fields");//VALIDATION
                return;
            }
            Database.OpenConnection();
            string checkQuery =
   "SELECT * FROM Users WHERE Username=@u";//   CHECKING IF THE USERNAME ALREADY EXISTS IN THE DATABASE

            SQLiteCommand checkCmd =
            new SQLiteCommand(checkQuery, Database.con);

            checkCmd.Parameters.AddWithValue("@u", textBox1.Text);

            SQLiteDataReader dr = checkCmd.ExecuteReader();

            if (dr.Read())
            {
                MessageBox.Show("User Already Found");

                Database.CloseConnection();
                return;
            }
           
            else
            {

                string query = "INSERT INTO Users(Username,Password,Role) VALUES(@u,@p,@r)";//   INSERTING THE NEW USER INTO THE DATABASE   

                SQLiteCommand cmd = new SQLiteCommand(query, Database.con);

                cmd.Parameters.AddWithValue("@u", textBox1.Text);
                cmd.Parameters.AddWithValue("@p", textBox2.Text);
                cmd.Parameters.AddWithValue("@r", comboBox1.Text);

                cmd.ExecuteNonQuery();


                MessageBox.Show("Registered Successfully");


                Database.CloseConnection();


                Form1 f = new Form1();
                f.Show();
                this.Hide();
            }
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.Items.Clear();
        }
    }
}
