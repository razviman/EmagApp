using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using HtmlAgilityPack;
using System.Security.Policy;
using System.Net.Http;
using System.Web;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data;


namespace ScraperFinal
{
    public partial class Form1: Form
    {

        private int currentUserId;
        private bool inSearchMode = false;
        private bool inWishlist = false;
        private bool inTickets = false;

        public Form1(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
         


        }

        private void btnCauta_Click(object sender, EventArgs e)
        {

            inTickets = false;
            inSearchMode = true;
            inWishlist = false;
            string produs = txtProdus.Text.Trim();

            if (string.IsNullOrEmpty(produs))
            {
                MessageBox.Show("Introdu un produs!");
                return;
            }

            // Curățăm DataGridView
            dgvRezultate.DataSource = null;
            dgvRezultate.Rows.Clear(); // acum funcționează fără probleme
            dgvRezultate.Columns.Clear(); // dacă vrei coloanele definite manual
            dgvRezultate.ColumnCount = 3;
            dgvRezultate.Columns[0].Name = "Site";
            dgvRezultate.Columns[1].Name = "Produs";
            dgvRezultate.Columns[2].Name = "Pret";  

            var options = new ChromeOptions();
            options.AddArgument("--headless");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-software-rasterizer");
            options.AddArgument("--disable-dev-shm-usage");

            var service = ChromeDriverService.CreateDefaultService();
            service.SuppressInitialDiagnosticInformation = true;
            service.HideCommandPromptWindow = true;
            service.EnableVerboseLogging = false;

            var driver = new ChromeDriver(service, options);


            Site site = new Site("Emag", "https://www.emag.ro/", "a.card-v2-title", "p.product-new-price", "query");


            try
            {

                // Navigare eMAG
                driver.Navigate().GoToUrl(site.URL);

                // Introducem produsul si il cautam
                var searchBox = driver.FindElement(By.Name(site.Search));
                searchBox.SendKeys(produs + OpenQA.Selenium.Keys.Enter);

                // wait 10 seconds for the results to load
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(d => d.FindElements(By.CssSelector(site.CSSSelectorNume)).Count > 0);

                // take all the results
                var titles = driver.FindElements(By.CssSelector(site.CSSSelectorNume));
                var prices = driver.FindElements(By.CssSelector(site.CSSSelectorPret));

                // luam maxim 5 rezultate
                int count = Math.Min(5, titles.Count);

                for (int i = 0; i < count; i++)
                {
                    string title = titles[i].Text;
                    string price = prices[i].Text;
                    dgvRezultate.Rows.Add(site.Nume, title, price);
                }

                driver.Quit();


            }
            catch
            {
                dgvRezultate.Rows.Add(site.Nume, "Nu am găsit rezultatele", "");
            }
        }
        private void txtProdus_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT ID, Denumire,pret FROM PRODUS where ID_User =@iduser";
            inSearchMode = false;
            inWishlist = true;
            inTickets = false;



            using (SqlConnection con = new SqlConnection(connectionString))
                try
                {
                    {

                        dgvRezultate.DataSource = null;  
                        dgvRezultate.Rows.Clear();   
                        dgvRezultate.Columns.Clear();

                        con.Open();
                        dgvRezultate.ClearSelection();
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@iduser", currentUserId);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable tabel = new DataTable();
                        adapter.Fill(tabel);

                        dgvRezultate.DataSource = tabel;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            inTickets = false;

            if (inWishlist == false)
            {
                MessageBox.Show("Trebuie să fii în Wishlist pentru a șterge un produs!");
                return;
            }


            if (dgvRezultate.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează un produs mai întâi!");
                return;
            }

            // Luăm primul rând selectat
            var row = dgvRezultate.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["ID"].Value); // coloana ID din DataGridView

            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
Integrated Security=True;TrustServerCertificate=True;";
            string query = "DELETE FROM PRODUS WHERE ID=@ID";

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
                    dgvRezultate.Rows.Remove(row);

                    MessageBox.Show("Produsul a fost șters cu succes!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void dgvRezultate_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT ID, Denumire,pret FROM PRODUS where ID_User =@iduser";
            inSearchMode = false;
            inWishlist = true;
            inTickets = false;


            using (SqlConnection con = new SqlConnection(connectionString))
                try
                {
                    {

                        dgvRezultate.DataSource = null;
                        dgvRezultate.Rows.Clear();
                        dgvRezultate.Columns.Clear();

                        con.Open();
                        dgvRezultate.ClearSelection();
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@iduser", currentUserId);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable tabel = new DataTable();
                        adapter.Fill(tabel);

                        dgvRezultate.DataSource = tabel;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "INSERT INTO PRODUS VALUES (@Nume, @Pret, @ID_User)";
            inTickets = false;
            if (inSearchMode == true)
            {

                if (dgvRezultate.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selectează un produs mai întâi!");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();


                    var row = dgvRezultate.SelectedRows[0];

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Nume", row.Cells["Produs"].Value?.ToString() ?? string.Empty);
                        command.Parameters.AddWithValue("@Pret", row.Cells["Pret"].Value?.ToString() ?? string.Empty);
                        command.Parameters.AddWithValue("@ID_User", currentUserId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Produsul a fost adăugat la wishlist!");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT ID, Subiect, descriere, raspuns from Tickets where ID_User =@iduser";
            inSearchMode = false;
            inWishlist = true;
            inTickets = true;



            using (SqlConnection con = new SqlConnection(connectionString))
                try
                {
                    {

                        dgvRezultate.DataSource = null;
                        dgvRezultate.Rows.Clear();
                        dgvRezultate.Columns.Clear();

                        con.Open();
                        dgvRezultate.ClearSelection();
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@iduser", currentUserId);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable tabel = new DataTable();
                        adapter.Fill(tabel);

                        dgvRezultate.DataSource = tabel;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4(currentUserId);
            form4.ShowDialog(); // deschidem signup form
            this.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {


            string connectionString = @"Server=DESKTOP-PB5S12C\SQLEXPRESS;Database=Emag;
        Integrated Security=True;TrustServerCertificate=True;";
            string query = "SELECT ID, Subiect, descriere, raspuns from Tickets where ID_User =@iduser";
            inSearchMode = false;
            inWishlist = true;
            inTickets = true;



            using (SqlConnection con = new SqlConnection(connectionString))
                try
                {
                    {

                        dgvRezultate.DataSource = null;
                        dgvRezultate.Rows.Clear();
                        dgvRezultate.Columns.Clear();

                        con.Open();
                        dgvRezultate.ClearSelection();
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@iduser", currentUserId);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable tabel = new DataTable();
                        adapter.Fill(tabel);

                        dgvRezultate.DataSource = tabel;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4(currentUserId);
            form4.ShowDialog(); // deschidem signup form
            this.Show();
        }
    }
}
