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
    public partial class addSour : Form
    {
        public addSour()
        {
            InitializeComponent();
        }

        private void addSour_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.vendor1". При необходимости она может быть перемещена или удалена.
            this.vendor1TableAdapter.Fill(this.agEOrderDataSet.vendor1);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.vendor". При необходимости она может быть перемещена или удалена.
            this.vendorTableAdapter.Fill(this.agEOrderDataSet.vendor);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
      
        }
        public string sname = "";
        public string skod = "";
        public bool n = false;
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                sname = Convert.ToString(((DataRowView)vendor1BindingSource.Current).Row["namevendor"]);
                skod = Convert.ToString(((DataRowView)vendor1BindingSource.Current).Row["eprica_id"]);
                n = true;
                Close();
            }catch(Exception ex)
            { MessageBox.Show(ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                sname = Convert.ToString(((DataRowView)vendor1BindingSource.Current).Row["namevendor"]);
                skod = Convert.ToString(((DataRowView)vendor1BindingSource.Current).Row["eprica_id"]);
                n = true;
                Close();
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }
    }
}
