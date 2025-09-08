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
    public partial class SignUpForm: Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT username FROM USERS WHERE USERNAME=@USERNAME";
            string query1 = "Insert into users (username, password) values (@USERNAME, @PASSWORD)";


            


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();


                string username = textBox1.Text;
                string password = textBox2.Text;

                if (username.Length < 3)
                {
                    MessageBox.Show("Username-ul trebuie sa contina cel putin 3 caractere");
                }
                else if (username.Contains(" "))
                {
                    MessageBox.Show("Username-ul nu poate contine spatii libere ");
                }
                else if (password.Contains(" "))
                {

                    MessageBox.Show("Parola nu poate sa contina spatii libere");

                }
                else if (password.Length < 4)
                {

                    MessageBox.Show("Parola trebuie sa contina cel putin 4 caractere");
                }
                else
                {
                    string dbUsername = "";

                    Boolean userExists = false;
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@USERNAME", username);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // daca exista useru
                                userExists = true;
                        }
                    }

                    using (SqlCommand command = new SqlCommand(query1, connection))
                    {
                        if (!userExists)
                        {
                            command.Parameters.AddWithValue("@USERNAME", username);
                            command.Parameters.AddWithValue("@PASSWORD", password);
                            command.ExecuteNonQuery();
                            MessageBox.Show("Cont creat cu succes!");
                            this.DialogResult = DialogResult.OK;
                        }
                        else MessageBox.Show("Username-ul există deja!");
                    }
                }
            }
        }
    }
}
