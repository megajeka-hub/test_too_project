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
    public partial class SrForm3 : Form
    {
        public SrForm3()
        {
            InitializeComponent();
        }

        private void SrForm3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.tmpLoadPrices". При необходимости она может быть перемещена или удалена.
            this.tmpLoadPricesTableAdapter.Fill(this.agEOrderDataSet.tmpLoadPrices);

        }
    }
}
