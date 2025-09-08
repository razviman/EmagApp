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
    public partial class Form3 : Form
    {

        private int currentUserId;
        public Form3(int userId)
        {
            InitializeComponent();
            currentUserId = userId;



        }

        private int userslist = 0;


        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private SqlDataAdapter da;
        private DataTable dt;
        private SqlCommandBuilder cb; // trebuie să fie și el la nivel de clasă

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT * FROM Users";
            userslist = 1;
            label1.Text = "Admin Panel";

            SqlConnection con = new SqlConnection(connectionString);
            da = new SqlDataAdapter(query, con);
            cb = new SqlCommandBuilder(da);

            dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        // Buton pentru salvarea modificărilor
        private void button2_Click(object sender, EventArgs e)
        {
            if (userslist == 0) return;

            if (dt != null && da != null)
            {
                da.Update(dt); // actualizează baza de date cu modificările din GridView
                MessageBox.Show("Datele au fost actualizate!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (userslist == 0) return;


            if (dataGridView1.SelectedRows.Count == 0 || dataGridView1.SelectedRows[0].Cells["ID"].Value == null)
            {
                MessageBox.Show("Selectează un user mai întâi!");
                return;
            }

            // Luăm primul rând selectat
            var row = dataGridView1.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["ID"].Value);

            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
Integrated Security=True;TrustServerCertificate=True;";
            string query = "DELETE FROM USERS WHERE ID=@ID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@ID", id);
                        command.ExecuteNonQuery();
                    }

                    // Ștergem rândul din DataGridView direct
                    dataGridView1.Rows.Remove(row);

                    MessageBox.Show("Userul a fost șters cu succes!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            userslist = 0;


            if (dataGridView1.SelectedRows.Count == 0 || dataGridView1.SelectedRows[0].Cells["ID"].Value ==null)
            {
                MessageBox.Show("Selectează un user mai întâi!");
                return;
            }

            // Luăm primul rând selectat
            var row = dataGridView1.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string username = row.Cells["Username"].Value.ToString(); // luam si useru pt label


            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT * FROM PRODUS WHERE ID_USER=@ID";

            SqlConnection con = new SqlConnection(connectionString);
            da = new SqlDataAdapter(query, con);

            da.SelectCommand.Parameters.AddWithValue("@ID", id);

            cb = new SqlCommandBuilder(da);
            dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            label1.Text = $"{username}'s WishList";
        }

        private void button6_Click(object sender, EventArgs e)
        {

            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT * FROM Tickets";
            
            

            SqlConnection con = new SqlConnection(connectionString);
            da = new SqlDataAdapter(query, con);
            cb = new SqlCommandBuilder(da);

            dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;


        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dt != null && da != null)
            {
                da.Update(dt); // actualizează baza de date cu modificările din GridView
                MessageBox.Show("Datele au fost actualizate!");
            }
        }
    }
}