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
    public partial class Loumn : Form
    {
        public Loumn()
        {
            InitializeComponent();
        }

        private void Loumn_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
            dataGridView1.Rows[0].Cells["source"].Value = "INAME";
            dataGridView1.Rows[0].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[1].Cells["source"].Value = "IPROD";
            dataGridView1.Rows[1].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[2].Cells["source"].Value = "ILAND";
            dataGridView1.Rows[2].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[3].Cells["source"].Value = "I1PCK";
            dataGridView1.Rows[3].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[4].Cells["source"].Value = "IPACK";
            dataGridView1.Rows[4].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[5].Cells["source"].Value = "IUBF";
            dataGridView1.Rows[5].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[6].Cells["source"].Value = "IWHQ";
            dataGridView1.Rows[6].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[7].Cells["source"].Value = "IPRIC0";
            dataGridView1.Rows[7].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[8].Cells["source"].Value = "IPRICZ";
            dataGridView1.Rows[8].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[9].Cells["source"].Value = "INDS";
            dataGridView1.Rows[9].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[10].Cells["source"].Value = "IPRICM";
            dataGridView1.Rows[10].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[11].Cells["source"].Value = "REALGOODCOD";
            dataGridView1.Rows[11].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[12].Cells["source"].Value = "IEAN";
            dataGridView1.Rows[12].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[13].Cells["source"].Value = "JVLS";
            dataGridView1.Rows[13].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[14].Cells["source"].Value = "INUMC";
            dataGridView1.Rows[14].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[15].Cells["source"].Value = "VENCODE1C";
            dataGridView1.Rows[15].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[16].Cells["source"].Value = "ExProvider";
            dataGridView1.Rows[16].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[17].Cells["source"].Value = "CONTRCODE";
            dataGridView1.Rows[17].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[18].Cells["source"].Value = "IPRICR";
            dataGridView1.Rows[18].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[19].Cells["source"].Value = "ADDITFILD1";
            dataGridView1.Rows[19].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[20].Cells["source"].Value = "ADDITFILD2";
            dataGridView1.Rows[20].Cells["get"].Value = "";
            dataGridView1.Rows.Add();
            dataGridView1.Rows[21].Cells["source"].Value = "ADDITFILD3";
            dataGridView1.Rows[21].Cells["get"].Value = "";


            if (i == 1)
                label1.Text = "dbf";
            else if(i==2)
                label1.Text = "xlsx";

            loadF();

        }

        private void loadF()
        {
            if (i == 1)
            {
                //dbf
                string[] sar = sf.Split(',');
                string sh = "";
                foreach (string s in sar)
                {
                    sh = s.Replace("[", "").Replace("]", "");

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string source = row.Cells["source"].Value.ToString();
                        int il = source.Length;
                        if (sh.Contains(source))
                        {
                            row.Cells["get"].Value = sh.Replace(source, "").Replace("as", "");


                        }


                    }


                }

            }
            else if (i == 2)
            {
                sf = sf.Replace(";", ",");
                string[] sar = sf.Split(',');
                string sh = "";
                foreach (string s in sar)
                {
                    sh = s.Replace("[", "").Replace("]", "");

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string source = row.Cells["source"].Value.ToString();
                        int il = source.Length;
                        if (sh.Contains(source))
                        {
                            row.Cells["get"].Value = sh.Replace(source, "").Replace("=", "");


                        }


                    }


                }

            }
        }

        public string sf = "";
        public int i = -1;
        private void button2_Click(object sender, EventArgs e)
        {
            
        }
        public string sgenfor = "";
        private void button1_Click(object sender, EventArgs e)
        {
            if (i == 1)
            {
                string sgen = "";

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    string source = row.Cells["source"].Value.ToString();

                    string get = "";
                    if (row.Cells["get"].Value != null)
                        get = row.Cells["get"].Value.ToString().Replace(" ", "");

                    if (get.Length > 0)
                        sgen += get + " as " + source + ",";
                    else
                        sgen += source + ",";




                }

                textBox1.Text =   sgen.Substring(0, sgen.Length - 1);
                
            }else if(i==2)
            {

              
                    string sgen = "";

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string source = row.Cells["source"].Value.ToString();

                        string get = "";
                        if (row.Cells["get"].Value != null)
                            get = row.Cells["get"].Value.ToString().Replace(" ", "");

                        if (get.Length > 0)
                            sgen +=  source +"="+get +",";
                        




                    }

                    textBox1.Text =  sgen.Substring(0, sgen.Length - 1);
                   


                }
        }

        private void button3_Click(object sender, EventArgs e)
        {
             sgenfor=textBox1.Text;
            Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sgenfor = "";
            Close();

        }
    }
}
