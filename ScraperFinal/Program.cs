using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScraperFinal
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (Form2 login = new Form2())
            {
                if (login.ShowDialog() == DialogResult.OK) // login reușit
                {

                    int userID = login.LoggedUserId;
                    int useradmin = login.ConnectionID;

                    if (useradmin == 0)
                    {
                        Application.Run(new Form1(userID)); // acum Form1 devine formul principal


                    }
                    else if(useradmin== 1) 
                        Application.Run(new Form3(userID));
                    {
                        Application.Exit(); // dacă s-a închis login-ul fără autentificare
                    }
                }
            }
        }
    }
}
