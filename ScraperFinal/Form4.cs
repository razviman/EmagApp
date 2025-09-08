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
using OpenQA.Selenium.DevTools.V137.FedCm;

namespace ScraperFinal
{
    public partial class Form4: Form
    {
        private int currentUserID;

        public Form4(int userID)
        {
            InitializeComponent();
            currentUserID = userID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "INSERT INTO TICKETS VALUES (@Subiect, @Descriere, @Raspuns, @ID_User)";


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    string subiect = textBox1.Text;
                    string descriere = textBox2.Text;
                    command.Parameters.AddWithValue("@Subiect", subiect);
                    command.Parameters.AddWithValue("@Descriere", descriere);
                    command.Parameters.AddWithValue("@Raspuns", "In asteptare");
                    command.Parameters.AddWithValue("@ID_User", currentUserID);

                    int result = command.ExecuteNonQuery();
                    if (result < 0)
                        MessageBox.Show("Error inserting data into Database!");
                    else
                        MessageBox.Show("Ticket submitted successfully!");
                    this.Close();
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
        }
    }
}
