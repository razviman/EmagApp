using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ScraperFinal
{
    public partial class Form2 : Form
    {
        public int LoggedUserId { get; private set; }

        public int ConnectionID { get; private set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT ID, username, password FROM USERS WHERE USERNAME=@USERNAME";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                int ID = 0;
                string username = textBox1.Text;
                string password = textBox2.Text;

                string dbUsername = "";
                string dbPassword = "";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@USERNAME", username);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // dacă găsește un user
                        {
                            dbUsername = reader["Username"].ToString();
                            dbPassword = reader["Password"].ToString();
                            ID = Convert.ToInt32(reader["ID"]);
                        }


                    }


                }

                if (username == dbUsername && password == dbPassword)
                {

                    LoggedUserId = ID;
                    ConnectionID = 0;
                    this.DialogResult = DialogResult.OK;

                }
                else MessageBox.Show("Username sau parola incorecte!");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUpForm signUp = new SignUpForm();
            signUp.ShowDialog(); // deschidem signup form
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT ID, username, password FROM ADMINS WHERE USERNAME=@USERNAME";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                int ID = 0;
                string username = textBox1.Text;
                string password = textBox2.Text;

                string dbUsername = "";
                string dbPassword = "";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@USERNAME", username);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // dacă găsește un user
                        {
                            dbUsername = reader["Username"].ToString();
                            dbPassword = reader["Password"].ToString();
                            ID = Convert.ToInt32(reader["ID"]);
                        }


                    }
                }
                if (username == dbUsername && password == dbPassword && username!="")
                {

                    LoggedUserId = ID;
                    ConnectionID = 1;
                    this.DialogResult = DialogResult.OK;

                }
                else MessageBox.Show("Date invalide");
            }
        }
    }
}
