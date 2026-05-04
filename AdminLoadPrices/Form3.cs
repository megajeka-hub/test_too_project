using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AdminLoadPrices
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        public int i = -1;
        public string sconn = "";
        private void button1_Click(object sender, EventArgs e)
        {
            ent();
        }


        void ent()
        {
            string ch = "";
            try
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = sconn;
                conn.Open();

                using (SqlCommand sqlCommand = new SqlCommand("select count(*) as cn from reltab where type=5 and value='" + textBox1.Text + "'", conn))
                {
                    SqlDataReader reader = sqlCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        ch = reader["cn"].ToString();


                    }
                }

                if (ch == "1")
                    i = 1;
                else
                    MessageBox.Show("Неверный пароль!");

                Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Enter)
                ent();

        }
    }
}
