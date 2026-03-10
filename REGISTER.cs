using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp18
{
    public partial class REGISTER : Form
    {
        public REGISTER()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void REGISTER_Load(object sender, EventArgs e)
        {
            //get the value from textbox and remove extra space
            string username = this.textBox1.Text.Trim();
            string password = this.textBox2.Text.Trim();    

            DBConnect db = new DBConnect();

            try
            {
                //code
                db.Open();
                string query = "SELECT COUNT(*) FROM student_list where username=@usernameValue and password=passwordValue";
                //ir will make sure that our query is ready
                Mysql.Data.MysqlClient.MysqlCommand cmb = Mysql.Data.MysqlClient.MysqlCommand.Create(query db.Connection);
                cmb.Parameters.AddWithValue("usernameValue", username);
                cmb.Parameters.AddWithValue("passwordValue", password);

                int count = Convert.ToInt32(cmb.ExecuteScalar());
                if (count == 0) 
                MessageBox.Show("Wrong username or password");
                { 
                    else
                    {
                        MessageBox.Show("login successfully");
                        new form11().shoe();
                    }
                }
            }
            catch
            {
                MessageBox.Show("something went wrong!");
            }
            finally
            {
            db.Close();
            }
        }
    }
}
