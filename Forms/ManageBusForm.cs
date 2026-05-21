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
    public partial class ManageBusForm : Form// MANAGING BUSES (ADDING, UPDATING, DELETING)
    {
        public ManageBusForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)// ADDING A NEW BUS
        {


            // CHECK EMPTY FIELDS
            if (txtBusName.Text == "" ||
               txtRoute.Text == "" ||
               txtFare.Text == "")
            {
                MessageBox.Show("Please Fill All Fields");

                return;
            }

            Database.OpenConnection();

            string query =
            "INSERT INTO Buses(BusName,Route,Fare) VALUES(@b,@r,@f)";// SQL QUERY TO INSERT A NEW BUS

            SQLiteCommand cmd =               // CREATING A NEW SQL COMMAND
            new SQLiteCommand(query, Database.con);

            cmd.Parameters.AddWithValue("@b", txtBusName.Text);
            cmd.Parameters.AddWithValue("@r", txtRoute.Text);
            cmd.Parameters.AddWithValue("@f", txtFare.Text);



            MessageBox.Show("Bus Added Successfully");

            Database.CloseConnection();

            LoadBuses();
        }

        private void ManageBusForm_Load(object sender, EventArgs e)
        {
            LoadBuses();
        }
        private void dataGridView1_CellClick(object sender,
DataGridViewCellEventArgs e)// FILLING THE TEXTBOXES WITH THE SELECTED BUS DETAILS FROM THE DATAGRIDVIEW
        {
            txtBusName.Text =
            dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();// FILLING THE BUS NAME TEXTBOX WITH THE VALUE FROM THE SELECTED ROW AND COLUMN 1 (BUSNAME)

            txtRoute.Text =
            dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();//     FILLING THE ROUTE TEXTBOX WITH THE VALUE FROM THE SELECTED ROW AND COLUMN 2 (ROUTE)

            txtFare.Text =
            dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();//     FILLING THE FARE TEXTBOX WITH THE VALUE FROM THE SELECTED ROW AND COLUMN 3 (FARE)
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Database.OpenConnection();

            string query =
            "UPDATE Buses SET Route=@r, Fare=@f WHERE BusName=@b";// SQL QUERY TO UPDATE THE SELECTED BUS DETAILS BASED ON THE BUS NAME

            SQLiteCommand cmd =
            new SQLiteCommand(query, Database.con);

            cmd.Parameters.AddWithValue("@b", txtBusName.Text);
            cmd.Parameters.AddWithValue("@r", txtRoute.Text);
            cmd.Parameters.AddWithValue("@f", txtFare.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Bus Updated");// SHOWING A MESSAGE BOX TO CONFIRM THAT THE BUS DETAILS HAVE BEEN UPDATED

            Database.CloseConnection();

            LoadBuses();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            Database.OpenConnection();// OPENING THE DATABASE CONNECTION TO DELETE THE SELECTED BUS

            string query =
            "DELETE FROM Buses WHERE BusName=@b";// 

            SQLiteCommand cmd =
            new SQLiteCommand(query, Database.con);//   SQL QUERY TO DELETE THE SELECTED BUS BASED ON THE BUS NAME

            cmd.Parameters.AddWithValue("@b", txtBusName.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Bus Deleted");

            Database.CloseConnection();

            LoadBuses();
        }
        private void LoadBuses()
        {
            Database.OpenConnection();///   OPENING THE DATABASE CONNECTION TO LOAD THE BUSES INTO THE DATAGRIDVIEW

            SQLiteDataAdapter da =
            new SQLiteDataAdapter(
            "SELECT * FROM Buses",
            Database.con);

            DataTable dt = new DataTable();// CREATING A NEW DATA TABLE TO HOLD THE BUS DETAILS

            da.Fill(dt);//      FILLING THE DATA TABLE WITH THE BUS DETAILS FROM THE DATABASE

            dataGridView1.DataSource = dt;//     SETTING THE DATA SOURCE OF THE DATAGRIDVIEW TO THE DATA TABLE TO DISPLAY THE BUS DETAILS

            Database.CloseConnection();// CLOSING THE DATABASE CONNECTION
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                txtBusName.Text =
                dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

                txtRoute.Text =
                dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

                txtFare.Text =
                dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }
    }

}
