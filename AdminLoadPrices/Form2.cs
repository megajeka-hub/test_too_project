using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AdminLoadPrices
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public string c_code = "";
        private void Form2_Load(object sender, EventArgs e)
        {
            this.Text = "LoadPrices c_code =" + c_code;
             getPricesForTestTableAdapter.Fill(agEOrderDataSet.GetPricesForTest, c_code);
            textBox1.Text = getPricesForTestBindingSource.Count.ToString();

        }
    }
}
