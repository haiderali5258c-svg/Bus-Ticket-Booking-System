using System.Data.SQLite;
namespace Bus_Ticket_Booking_System

    
{

    public partial class Form1 : Form// LOGIN FORM
    {

        public Form1()
        {
            InitializeComponent();
        }
        private void CreateTable()// CREATING TABLES FOR USERS AND BUSES
        {
            Database.OpenConnection();// OPENING CONNECTION TO DATABASE

            string query = @"CREATE TABLE IF NOT EXISTS Users(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT,
                    Password TEXT,
                    Role TEXT
                    )";

            SQLiteCommand cmd = new SQLiteCommand(query, Database.con);//   

            cmd.ExecuteNonQuery();//    EXECUTING THE QUERY TO CREATE USERS TABLE

            string busTable =// QUERY TO CREATE BUSES TABLE
        @"CREATE TABLE IF NOT EXISTS Buses(
        BusId INTEGER PRIMARY KEY AUTOINCREMENT,
        BusName TEXT,
        Route TEXT,
        Fare TEXT  )";

            SQLiteCommand cmd2 =
            new SQLiteCommand(busTable, Database.con);//    EXECUTING THE QUERY TO CREATE BUSES TABLE

            cmd2.ExecuteNonQuery();

            Database.CloseConnection();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            Database.OpenConnection();//    OPENING CONNECTION TO DATABASE

            string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";//   QUERY TO CHECK IF THE USERNAME AND PASSWORD MATCH ANY RECORD IN THE USERS TABLE

            SQLiteCommand cmd = new SQLiteCommand(query, Database.con);//    CREATING A NEW SQL COMMAND WITH THE QUERY AND THE DATABASE CONNECTION

            cmd.Parameters.AddWithValue("@u", textBox1.Text);
            cmd.Parameters.AddWithValue("@p", textBox2.Text);

            SQLiteDataReader dr = cmd.ExecuteReader();//        EXECUTING THE QUERY AND GETTING THE RESULT IN A DATA READER

            if (dr.Read())//        CHECKING IF THERE IS A RECORD IN THE DATA READER, WHICH MEANS THE LOGIN CREDENTIALS ARE VALID
            {
                string role = dr["Role"].ToString();//    GETTING THE ROLE OF THE USER FROM THE DATA READER 
                MessageBox.Show("Login Successful");
                if (role == "Admin")
                {
                    AdminDashboard af = new AdminDashboard();//    IF THE ROLE IS ADMIN, OPEN THE ADMIN DASHBOARD   
                    af.Show();
                    this.Hide();
                }
                else if (role == "User")
                {
                    UserDashboard uf = new UserDashboard ();//      IF THE ROLE IS USER, OPEN THE USER DASHBOARD
                    uf.Show();
                    this.Hide();
                }

            }
            else
            {
                MessageBox.Show("Invalid Credentials");
            }

            Database.CloseConnection();
       
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); textBox2.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateTable();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RegisterForm rf = new RegisterForm();//         OPENING THE REGISTRATION FORM WHEN THE REGISTER BUTTON IS CLICKED
            rf.Show();
            this.Hide();
        }
    }
}

