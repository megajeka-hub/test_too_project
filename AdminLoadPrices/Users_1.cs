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
    public partial class Users_1 : Form
    {
        public Users_1()
        {
            InitializeComponent();
        }

        private void Users_1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet1.reltab". При необходимости она может быть перемещена или удалена.
            this.reltabTableAdapter.Fill(this.agEOrderDataSet1.reltab);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.Users". При необходимости она может быть перемещена или удалена.
            this.usersTableAdapter.Fill(this.agEOrderDataSet.Users);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.usersBindingSource.EndEdit();
            this.usersTableAdapter.GetData().AcceptChanges();
            this.usersTableAdapter.Update(this.agEOrderDataSet.Users);
            this.usersTableAdapter.Fill(this.agEOrderDataSet.Users);
            this.usersBindingSource.MoveLast();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
