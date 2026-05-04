using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace AdminLoadPrices
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //    LoadPricePDF_v1();
            //    LoadPriceExcel_v2();
            //  loadPriceBukaev();


            sourceproviderBindingSource.MoveFirst();
            for (int i = 0; i < sourceproviderBindingSource.Count; i++)
            {
                string active = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["active"]);
                string id = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["id"]);

                if (active == "1")
                {
                    loadp();
                    //  MessageBox.Show(id);

                } sourceproviderBindingSource.MoveNext();
            }
        }


        class ArSettingFilds {
            public string filename;
            public string toname;
            public ArSettingFilds(string lfilename, string ltoname)
            {
                filename = lfilename;
                toname = ltoname;
            }
        }

        private string GetConnectionString()
        {
            /*  string scon = "Data Source=HOMEANNINO;" +
                "Initial Catalog=AgEOrder;" +
                "User id=sa;" +
                "Password=123123;";*/
            return ConfigurationManager.ConnectionStrings[1].ConnectionString;
        }

        /*     void LoadPriceExcel_v2()
             {


                 SqlConnection conn = new SqlConnection();
                 conn.ConnectionString = GetConnectionString();
                 conn.Open();
                 using (SqlCommand sqlCommand = new SqlCommand("truncate table tmpLoadPrices", conn))
                 {
                     sqlCommand.ExecuteNonQuery();
                 }

                 DataTable dataTable = new DataTable("TmpLoadPrices_v1");
                 dataTable.Columns.Add("ID");
                 dataTable.Columns.Add("PriceName");
                 dataTable.Columns.Add("INAME");
                 dataTable.Columns.Add("IPROD");
                 dataTable.Columns.Add("ILAND");
                 dataTable.Columns.Add("I1PCK");
                 dataTable.Columns.Add("IPACK");
                 dataTable.Columns.Add("IUBF");
                 dataTable.Columns.Add("IWHQ");
                 dataTable.Columns.Add("IPRIC0");
                 dataTable.Columns.Add("IPRICZ");
                 dataTable.Columns.Add("INDS");
                 dataTable.Columns.Add("Provider");
                 dataTable.Columns.Add("IPRICM");
                 dataTable.Columns.Add("REALGOODCOD");
                 dataTable.Columns.Add("IEAN");
                 dataTable.Columns.Add("JVLS");
                 dataTable.Columns.Add("ADDITFILD1");
                 dataTable.Columns.Add("ADDITFILD2");
                 dataTable.Columns.Add("ADDITFILD3");





                 Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application(); //Excel
                 Microsoft.Office.Interop.Excel.Workbook xlWB; //рабочая книга            
                 Microsoft.Office.Interop.Excel.Worksheet xlSht; //лист Excel            
                 Microsoft.Office.Interop.Excel.Range Rng; //диапазон ячеек            

                 xlWB = xlApp.Workbooks.Open(@"E:\AgEOrder\InFiles\Testload\Букаев, прайс 16.04.2021.xlsx"); //название файла Excel                                 
                 xlSht = xlWB.Worksheets[1]; //название листа или 1-й лист в книге xlSht = xlWB.Worksheets[1];
                 int iLastRow = xlSht.Cells[xlSht.Rows.Count, "A"].End[Microsoft.Office.Interop.Excel.XlDirection.xlUp].Row;  //последняя заполненная строка в столбце А
                 var arrData = (object[,])xlSht.Range["A1:H" + iLastRow].Value; //берём данные с листа Excel           
                 object[,] arrResult = new object[arrData.GetUpperBound(0), arrData.GetUpperBound(1)]; //указываем размер нового массива            


                 string prname = "tech_name_01";
                 int iCol = 1; //предполагаем, что у нас лишь 1 столбец с данными в нашем примере
                 int iRowInResultArray = 0;
                 string s = "";
                 DataRow dr;
                 int startColumn = 1;
                 int startRow = 12;

                 string settingfilds = "INAME=1;IPROD=2;IPRIC0=3;IUBF=4;IWHQ=5;IEAN=6;REALGOODCOD=7";
                 string[] lsettingfild = settingfilds.Split(';');
                 List<ArSettingFilds> list2 = new List<ArSettingFilds>();
                 for (int i = 0; i < lsettingfild.Length; i++)
                 {
                     list2.Add(new ArSettingFilds(lsettingfild[i].Split('=')[1], lsettingfild[i].Split('=')[0]));
                 }





                 for (int iRow = startRow; iRow <= arrData.GetUpperBound(0); iRow++) //цикл по строкам
                 {

                     dr = dataTable.NewRow();
                     dr["PriceName"] = prname;

                     foreach (ArSettingFilds ars in list2)
                     {
                         if (arrData[iRow, int.Parse(ars.filename)] != null)
                         {

                             switch (ars.toname)
                             {
                                 case "INAME":
                                     dr["INAME"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "IPROD":
                                     dr["IPROD"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "ILAND":
                                     dr["ILAND"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "I1PCK":
                                     dr["I1PCK"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "IPACK":
                                     dr["IPACK"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "IUBF":
                                     dr["IUBF"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "IWHQ":
                                     dr["IWHQ"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "IPRIC0":
                                     dr["IPRIC0"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "INDS":
                                     dr["INDS"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "Provider":
                                     dr["Provider"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "IPRICM":
                                     dr["IPRICM"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "REALGOODCOD":
                                     dr["REALGOODCOD"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "IEAN":
                                     dr["IEAN"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;                                
                                 case "JVLS":
                                     dr["JVLS"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "ADDITFILD1":
                                     dr["ADDITFILD1"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 case "ADDITFILD2":
                                     dr["ADDITFILD2"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                                 default:
                                      dr["ADDITFILD3"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                     break;
                             }


                         }

                     }




                     dataTable.Rows.Add(dr);

                 }


                 using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(conn))
                 {
                     sqlBulkCopy.BulkCopyTimeout = 100000;
                     sqlBulkCopy.DestinationTableName = "dbo.tmpLoadPrices";
                     sqlBulkCopy.WriteToServer(dataTable);

                 }

                     textBox1.Text += s;                                                                                      //xlWB = xlApp.Workbooks.Add(); //создаём новую книгу
                                                                                                                              //xlWB.Worksheets[1].Range["A1"].Resize[arrResult.GetUpperBound(0), arrResult.GetUpperBound(1) + 1].Value = arrResult; //выгрузка результата на лист 
                 xlWB.Close();
                 xlApp.Quit(); //отображаем Excel 
                 MessageBox.Show("Конец!", "Программа", MessageBoxButtons.OK, MessageBoxIcon.Information);

             }
     */


        /*  void LoadPricePDF_v1()
          {

              SqlConnection conn = new SqlConnection();
              conn.ConnectionString = GetConnectionString();
              conn.Open();
              using (SqlCommand sqlCommand = new SqlCommand("truncate table tmpLoadPrices", conn))
              {
                  sqlCommand.ExecuteNonQuery();
              }


              string sloadfile = @"E:\11\r_07.dbf";
              string filePath = "E:\\11";
              string accrdsql = @"
        '0' as [Id]
        ,'fname' as [PriceName]
        ,[INAME]
        ,[IPROD]
        ,[ILAND]
        ,[I1PCK]
        ,[IPACK]
        ,[IUBF]
        ,[IWHQ]
        ,[IPRIC0]
        ,[IPRICZ]
        ,[INDS]
        ,'' as [Provider]
        ,[IPRICM]
        ,INUMC as [REALGOODCOD]
        ,[IEAN]
        ,[JVLS]
        ,'' as [ADDITFILD1]
        ,'' as [ADDITFILD2]
        ,'' as [ADDITFILD3]
       ";

              accrdsql = accrdsql.Replace("\r\n", string.Empty);
              DataTable dataTable = new DataTable();

              using (OdbcConnection odbcConnection = new OdbcConnection())
              {
                  odbcConnection.ConnectionString = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;fil=dBase IV;Dbq=" + filePath + ";";
                  odbcConnection.Open();

                  OdbcCommand odbcCommand = odbcConnection.CreateCommand();
                  odbcCommand.CommandText = "SELECT " + accrdsql+" FROM " + sloadfile;

                   //   "SELECT  [IPROD]  as [werwerwerwerwerwer]    ,[ILAND]      ,[I1PCK]        FROM " + sloadfile;


                  dataTable.Load(odbcCommand.ExecuteReader());
                  odbcConnection.Close();



              }

              using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(conn))
              {
                  sqlBulkCopy.BulkCopyTimeout = 100000;
                  sqlBulkCopy.DestinationTableName = "dbo.tmpLoadPrices";
                  sqlBulkCopy.WriteToServer(dataTable);

              }



          }
          */
        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet1.vendor". При необходимости она может быть перемещена или удалена.
            this.vendorTableAdapter.Fill(this.agEOrderDataSet1.vendor);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet1.customer". При необходимости она может быть перемещена или удалена.
            this.customerTableAdapter.Fill(this.agEOrderDataSet1.customer);

            if (getavto())
                this.Visible = false;
            else
            {

                Form3 f = new Form3();
                f.sconn = GetConnectionString();
                f.ShowDialog();
                if (f.i != 1) { Close(); return; }
            }

            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.reltab2". При необходимости она может быть перемещена или удалена.
            this.reltab2TableAdapter.Fill(this.agEOrderDataSet.reltab2);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.sourceprovider". При необходимости она может быть перемещена или удалена.
            this.sourceproviderTableAdapter.Fill(this.agEOrderDataSet.sourceprovider);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet1.reltab1". При необходимости она может быть перемещена или удалена.
            this.reltab1TableAdapter.Fill(this.agEOrderDataSet1.reltab1);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.reltab". При необходимости она может быть перемещена или удалена.
            this.reltabTableAdapter.Fill(this.agEOrderDataSet.reltab);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agEOrderDataSet.sourceprovider". При необходимости она может быть перемещена или удалена.
            this.sourceproviderTableAdapter.Fill(this.agEOrderDataSet.sourceprovider);


            if (getavto())
            {
                sourceproviderBindingSource.MoveFirst();
                for (int i = 0; i < sourceproviderBindingSource.Count; i++)
                {
                    string active = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["active"]);
                    string id = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["id"]);

                    if (active == "1")
                    {
                        loadp();
                        //  MessageBox.Show(id);

                    } sourceproviderBindingSource.MoveNext();
                }
                Close();
            }


            getupdatepricemin();
        }


       bool checkP(string s )
        {
            string min = ""; ;
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = GetConnectionString();
            conn.Open();
            using (SqlCommand sqlCommand = new SqlCommand("select id from [dbo].[sourceprovider]  where [SourceC_code] in (select  eprica_id from [dbo].[vendor] where [namevendor]='" + s +"')", conn))
            {
                SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read())
            {
                min = reader["id"].ToString();


            }
                if (min == "") return false;
                else return true;

        }

    }
        private void button2_Click(object sender, EventArgs e)
        {

            // добавляем новое 
           /* string v = Convert.ToString(((DataRowView)vendorBindingSource.Current).Row["namevendor"]);
            if (0 > Convert.ToInt16(((DataRowView)sourceproviderBindingSource.Current).Row["Id"]))
            {

                if (checkP(v)) { MessageBox.Show("поставщик " + v + " уже существует"); return; }
            }
            */
            try
            {
                string sid = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["Id"]);


                this.sourceproviderBindingSource.EndEdit();
                this.sourceproviderTableAdapter.GetData().AcceptChanges();
                this.sourceproviderTableAdapter.Update(this.agEOrderDataSet.sourceprovider);
                this.sourceproviderTableAdapter.Fill(this.agEOrderDataSet.sourceprovider);


                sourceproviderBindingSource.Position = sourceproviderBindingSource.Find("id", sid);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            updatepricemin();
        }


        void updatepricemin()
        {

            string min = textBox18.Text;
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = GetConnectionString();
            conn.Open();
            using (SqlCommand sqlCommand = new SqlCommand("update  [dbo].[reltab] set value='" + min + "' where id=19 and type=6", conn))
            {
                sqlCommand.ExecuteNonQuery();
            }
        }

        void getupdatepricemin()
        {

            string min = textBox18.Text;
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = GetConnectionString();
            conn.Open();


            using (SqlCommand sqlCommand = new SqlCommand("select value from [dbo].[reltab] where id=19 and type=6", conn))
            {
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    min = reader["value"].ToString();


                }
            }

            textBox18.Text = min;


        }
        private void button4_Click(object sender, EventArgs e)
        {
            loadp();
        }


        void ToArh(string sf)
        {
            string a = sf;
            string p = Path.GetDirectoryName(a);



            string sd = DateTime.Now.ToShortDateString() + "_" + DateTime.Now.ToShortTimeString().Replace(":", "."); ; ;
            string fn = Path.GetFileName(a);
            string newparh = p + @"\arh";
            string anewparh = newparh + @"\" + sd + "_" + fn;


            DirectoryInfo dirInfonewparh = new DirectoryInfo(newparh);
            if (!dirInfonewparh.Exists)
            {
                dirInfonewparh.Create();
            }

            File.Move(a, anewparh);


        }
        private void loadp() {
            //   MessageBox.Show(Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["SourceC_code"]));
            if (Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["format"]) == "xlsx")
            {
                //если формат эксель
                textBox1.Text += "L1 Загрузка Эксель" + "\r\n";
                string Id = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["Id"]);
                string SourceC_code = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["SourceC_code"]);
                string SourceProvider = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["SourceProvider"]);
                string folder = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["folder"]);
                string filename = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["filename"]);
                string accordenceandSQL = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["accordenceandSQL"]);
                string startRow = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["startRow"]);
                string PriceName = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["PriceName"]);

                Guid gi = new Guid();
                gi = Guid.NewGuid();
                string sessionguid = gi.ToString();
                //если только один файл


                string dt = DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString();

                if (filename.Length > 0)
                {
                    textBox1.Text += "L1 Загружаем файл " + filename + "\r\n";

                    if (!File.Exists(filename)) {
                        textBox1.Text += "L1 Файл не найден " + filename + "\r\n";
                        return;
                    }
                    SqlConnection conn = new SqlConnection();
                    conn.ConnectionString = GetConnectionString();
                    conn.Open();
                    using (SqlCommand sqlCommand = new SqlCommand("truncate table tmpLoadPrices", conn))
                    {
                        sqlCommand.ExecuteNonQuery();
                    }


                    //проверка на xls

                    string LFfilename = filename;
                    /*   if (LFfilename.Length < 5) { MessageBox.Show("L0998 Название файла меньше 5 букв"); return; }
                       if (LFfilename.Substring(LFfilename.Length-4,4).ToLower()==".xls")
                       {
                           LFfilename = SaveXlsx(LFfilename);
                       }
                    */

                    string sret = LoadExcelFile_v3(SourceC_code,
                            SourceProvider,
                            LFfilename,
                            accordenceandSQL,
                            startRow, PriceName, sessionguid, dt, true
                            );

                    //если все нормально загружено, 
                    //то записываем в лог (через процедуру SetLoagSecces (чтоб там количество показать)
                    //в процедуру также будет записана ошибка если количество будет нулевым
                    if (sret.Substring(0, 7) == "success")
                    {
                        SetLogLoadSuccess(sessionguid, int.Parse(Id));
                    }

                    //если появилось ошибока
                    // записываем в лог ошибку, текст и прочие, SetLogError
                    else
                        SetLogLoadSuccess(sessionguid, "", filename, dt, sret, int.Parse(Id));

                    textBox1.Text += "L2" + sret + "\r\n"; ;
                    textBox1.SelectionStart = textBox1.Text.Length;
                    textBox1.ScrollToCaret();


                    if (getarch())
                    {
                        //архивация
                        if (LFfilename != filename)
                            ToArh(filename);
                        ToArh(LFfilename);

                    }



                }
                else    //если файлов несколько 
                {

                    if (folder.Length < 1)
                    {
                        MessageBox.Show("отсуствует файл или папка, загрузка невозможна");
                        return;
                    }
                    //если файлов несколько 
                    //проверяем каждый файл
                    //файл загружен файл успешно то будет несколько записей в логе
                    //если хоть один файл загружен не успешно, записываем в лог и останавливаем загрузку ( успешные файлы должны остатся 

                    SqlConnection conn = new SqlConnection();
                    conn.ConnectionString = GetConnectionString();
                    conn.Open();

                    using (SqlCommand sqlCommand = new SqlCommand("truncate table tmpLoadPrices", conn))
                    {
                        sqlCommand.ExecuteNonQuery();
                    }

                    foreach (string file in Directory.GetFiles(folder))
                    {


                        textBox1.Text += "L5 Загружаем файл " + file + "\r\n";


                        string Lfilename = file;
                        //проверка на xls
                        /*   if (Lfilename.Length < 5) { MessageBox.Show("L0998 Название файла меньше 5 букв"); return; }
                           if (Lfilename.Substring(filename.Length - 4, 4).ToLower() == ".xls")
                           {
                               Lfilename = SaveXlsx(Lfilename);
                           }
                           */
                        string sret = LoadExcelFile_v3(SourceC_code,
                                SourceProvider,
                                 Lfilename,
                                accordenceandSQL,
                                startRow, PriceName, sessionguid, dt, true
                                );

                        //если все нормально загружено, 
                        //то записываем в лог (через процедуру SetLoagSecces (чтоб там количество показать)
                        //в процедуру также будет записана ошибка если количество будет нулевым
                        if (sret.Substring(0, 7) == "success")
                        {
                            SetLogLoadSuccess(sessionguid, int.Parse(Id));
                        }

                        //если появилось ошибока
                        // записываем в лог ошибку, текст и прочие, SetLogError
                        else
                            SetLogLoadSuccess(sessionguid, "", Lfilename, dt, sret, int.Parse(Id));

                        textBox1.Text += "L6 " + sret + "\r\n"; ;
                        textBox1.SelectionStart = textBox1.Text.Length;
                        textBox1.ScrollToCaret();



                        if (getarch())
                        {
                            //архивация
                            if (getarch())
                            {
                                //архивация
                                if (Lfilename != file)
                                    ToArh(folder + file);
                                ToArh(Lfilename);

                            }
                        }

                    }





                    //обновить таблицу ( с последнеми статусами) ( успешные записываем в успешные, а ошибки в ошибки
                }

                UpdateViewProvider(Id, sessionguid);
                this.sourceproviderTableAdapter.Fill(this.agEOrderDataSet.sourceprovider);
                sourceproviderBindingSource.Position = sourceproviderBindingSource.Find("id", Id);


            }
            if (Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["format"]) == "dbf")
            {
                //если формат эксель
                textBox1.Text += " L7 Загрузка dbf" + "\r\n"; ;


                string Id = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["Id"]);
                string SourceC_code = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["SourceC_code"]);
                string SourceProvider = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["SourceProvider"]);
                string folder = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["folder"]);
                string filename = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["filename"]);
                string accordenceandSQL = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["accordenceandSQL"]);
                string startRow = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["startRow"]);
                string PriceName = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["PriceName"]);

                Guid gi = new Guid();
                gi = Guid.NewGuid();
                string sessionguid = gi.ToString();
                //если только один файл


                string dt = DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString();

                if (filename.Length > 0)
                {


                    textBox1.Text += "L9 Загружаем файл " + filename + "\r\n";

                    if (!File.Exists(filename))
                    {
                        textBox1.Text += "L1 Файл не найден " + filename + "\r\n";
                        return;
                    }

                    //проверка файла

                    // var pathWithEnv = @"%USERPROFILE%\AppData\Local\Cargas - Amostras\";





                    SqlConnection conn = new SqlConnection();
                    conn.ConnectionString = GetConnectionString();
                    conn.Open();
                    using (SqlCommand sqlCommand = new SqlCommand("truncate table tmpLoadPrices", conn))
                    {
                        sqlCommand.ExecuteNonQuery();
                    }


                    string sret = LoadExcelBDF_v3(SourceC_code,
                           SourceProvider,
                           filename,
                           accordenceandSQL,
                           startRow, PriceName, sessionguid, dt, true
                           );

                    //если все нормально загружено, 
                    //то записываем в лог (через процедуру SetLoagSecces (чтоб там количество показать)
                    //в процедуру также будет записана ошибка если количество будет нулевым
                    if (sret.Substring(0, 7) == "success")
                    {
                        SetLogLoadSuccess(sessionguid, int.Parse(Id));
                    }

                    //если появилось ошибока
                    // записываем в лог ошибку, текст и прочие, SetLogError
                    else
                        SetLogLoadSuccess(sessionguid, "", filename, dt, sret, int.Parse(Id));

                    textBox1.Text += "L10 " + sret + "\r\n"; ;
                    textBox1.SelectionStart = textBox1.Text.Length;
                    textBox1.ScrollToCaret();

                    if (getarch())
                    {
                        //архивация

                        ToArh(filename);


                    }


                }
                else
                //если файлов несколько 
                {
                    //проверяем каждый файл
                    //файл загружен файл успешно то будет несколько записей в логе
                    //если хоть один файл загружен не успешно, записываем в лог и останавливаем загрузку ( успешные файлы должны остатся 

                    if (folder.Length < 1)
                    {
                        MessageBox.Show("отсуствует файл или папка, загрузка невозможна");
                        return;
                    }

                    SqlConnection conn = new SqlConnection();
                    conn.ConnectionString = GetConnectionString();
                    conn.Open();
                    using (SqlCommand sqlCommand = new SqlCommand("truncate table tmpLoadPrices", conn))
                    {
                        sqlCommand.ExecuteNonQuery();
                    }


                    foreach (string file in Directory.GetFiles(folder))
                    {

                        string sret = LoadExcelBDF_v3(SourceC_code,
                               SourceProvider,
                                file,
                               accordenceandSQL,
                               startRow, PriceName, sessionguid, dt, true
                               );

                        //если все нормально загружено, 
                        //то записываем в лог (через процедуру SetLoagSecces (чтоб там количество показать)
                        //в процедуру также будет записана ошибка если количество будет нулевым
                        if (sret.Substring(0, 7) == "success")
                        {
                            SetLogLoadSuccess(sessionguid, int.Parse(Id));
                        }

                        //если появилось ошибока
                        // записываем в лог ошибку, текст и прочие, SetLogError
                        else
                            SetLogLoadSuccess(sessionguid, "", file, dt, sret, int.Parse(Id));

                        textBox1.Text += "L11 " + sret + "\r\n"; ;
                        textBox1.SelectionStart = textBox1.Text.Length;
                        textBox1.ScrollToCaret();

                        if (getarch())
                        {
                            ToArh(file);
                        }


                    }







                }



                //обновить таблицу ( с последнеми статусами) ( успешные записываем в успешные, а ошибки в ошибки


                UpdateViewProvider(Id, sessionguid);
                this.sourceproviderTableAdapter.Fill(this.agEOrderDataSet.sourceprovider);
                sourceproviderBindingSource.Position = sourceproviderBindingSource.Find("id", Id);



            }


        }


        bool getarch()
        {
            if (System.Configuration.ConfigurationManager.AppSettings["arh"] == "1")
                return true;
            else
                return false;

        }

        bool getavto()
        {
            if (System.Configuration.ConfigurationManager.AppSettings["avto"] == "1")
                return true;
            else
                return false;

        }
        private string LoadExcelBDF_v3(string sourceC_code, string sourceProvider, string filename,
            string accordenceandSQL, string startRow, string priceName, string sessionguid, string dt, bool ilasf)
        {

            try
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = GetConnectionString();
                conn.Open();


                FileInfo fi = new FileInfo(filename);
                string slast = fi.LastWriteTime.ToShortDateString() + " " + fi.LastWriteTime.ToLongTimeString();



                //архивация

                string fna = filename;
                string p = Path.GetDirectoryName(fna);
                string newp = p + @"\tmp";
                string anew = newp + @"\" + "fntmp.dbf";

                DirectoryInfo dirInfonewp = new DirectoryInfo(newp);
                if (!dirInfonewp.Exists)
                {
                    dirInfonewp.Create();
                }

                File.Copy(fna, anew, true);
                /*
                                string fn = Path.GetFileName(a);
                                string newparh = p + @"\arh";
                                string anewparh = newparh + @"\" + fn;



                                DirectoryInfo dirInfonewparh = new DirectoryInfo(newparh);
                                if (!dirInfonewparh.Exists)
                                {
                                    dirInfonewparh.Create();
                                }

                                File.Move(a, anewparh);

                */


                string accrdsql = @"
      '0' as [Id], " + accordenceandSQL +
          ",'" + priceName + "' as [PriceName],"
          + "'" + sourceProvider + "' as [Provider1],"
          + "" + sourceC_code + " as C_CODE,"
          + "'" + filename + "' as filename, "
          + "'" + slast + "' as createfile, "
          + "'" + dt + "' as datetimeload, "
          + "'" + sessionguid + "' as session";

                accrdsql = accrdsql.Replace("\r\n", string.Empty);

                textBox1.Text += "L12 " + accrdsql + "\r\n"; ;

                DataTable dataTable = new DataTable();

                using (OdbcConnection odbcConnection = new OdbcConnection())
                {

                     odbcConnection.ConnectionString = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;fil=dBase IV;Dbq=" + filename + ";";
                  //  odbcConnection.ConnectionString = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;fil=dBase IV;Dbq=" + Path.GetDirectoryName(anew) + "; ";
                    odbcConnection.Open();

                    OdbcCommand odbcCommand = odbcConnection.CreateCommand();
                    odbcCommand.CommandText = "SELECT " + accrdsql + " FROM " + Path.GetFileName(anew);

                    dataTable.Load(odbcCommand.ExecuteReader());
                    odbcConnection.Close();



                }

                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(conn))
                {
                    sqlBulkCopy.BulkCopyTimeout = 1000000000;
                    sqlBulkCopy.DestinationTableName = "dbo.tmpLoadPrices";
                    sqlBulkCopy.WriteToServer(dataTable);

                }


                using (SqlCommand sqlCommand = new SqlCommand("ConverToProcOne_v1 '" + sessionguid + "'", conn))
                {
                    sqlCommand.CommandTimeout = 900000000;
                    sqlCommand.ExecuteNonQuery();
                }

                return "success " + dt + "\r\n";

            }
            catch (Exception ex)
            {



                return "error L20 " + ex.Message + "\r\n"; ; }


        }

        private void UpdateViewProvider(string id, string sessionguid)
        {


            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = GetConnectionString();
            conn.Open();
            using (SqlCommand sqlCommand = new SqlCommand("UpdateViewProvider @session='" + sessionguid + "', @id=" + id.ToString(), conn))
            {
                sqlCommand.ExecuteNonQuery();
            }


        }

        void ToLog(int istat, string textlog)
        {


            textBox1.Text += "L13 " + istat.ToString() + " " + textlog + "\r\n"; ;
        }


        string SaveXlsx(string filename)
        {
            /*

          
            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application(); //Excel
            Microsoft.Office.Interop.Excel.Workbook xlWB; //рабочая книга  
            xlWB = xlApp.Workbooks.Open(filename); //название файла Excel  

            string xfilename = filename.Replace(".xls",".xlsx");

            File.Delete(xfilename);

            xlWB.SaveAs(xfilename, Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook,
                 Missing.Value, System.Reflection.Missing.Value,
                false, false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlShared,
                false, false, System.Reflection.Missing.Value, System.Reflection.Missing.Value,
                System.Reflection.Missing.Value);
            xlWB.Close(Missing.Value, Missing.Value, Missing.Value);*/
            return filename;

        }
        string LoadExcelFile_v3(string sourceC_code, string sourceProvider, string filename,
            string accordenceandSQL, string s_startRow, string PriceName, string session, string dt, bool ilasf)
        {



            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application(); //Excel
            Microsoft.Office.Interop.Excel.Workbook xlWB; //рабочая книга            
            Microsoft.Office.Interop.Excel.Worksheet xlSht; //лист Excel            
            Microsoft.Office.Interop.Excel.Range Rng; //диапазон ячеек            


            try
            {

                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = GetConnectionString();
                conn.Open();

                using (SqlCommand sqlCommand = new SqlCommand("truncate table tmpLoadPrices", conn))
                {
                    sqlCommand.ExecuteNonQuery();
                }


                DataTable dataTable = new DataTable("TmpLoadPrices_v1");
                dataTable.Columns.Add("ID");

                dataTable.Columns.Add("INAME");
                dataTable.Columns.Add("IPROD");
                dataTable.Columns.Add("ILAND");
                dataTable.Columns.Add("I1PCK");
                dataTable.Columns.Add("IPACK");
                dataTable.Columns.Add("IUBF");
                dataTable.Columns.Add("IWHQ");
                dataTable.Columns.Add("IPRIC0");
                dataTable.Columns.Add("IPRICZ");
                dataTable.Columns.Add("INDS");
                dataTable.Columns.Add("IPRICM");
                dataTable.Columns.Add("REALGOODCOD");
                dataTable.Columns.Add("IEAN");
                dataTable.Columns.Add("JVLS");

                dataTable.Columns.Add("INUMC");
                dataTable.Columns.Add("VENCODE1C");
                dataTable.Columns.Add("ExProvider");
                dataTable.Columns.Add("CONTRCODE");
                dataTable.Columns.Add("IPRICR");


                dataTable.Columns.Add("ADDITFILD1");
                dataTable.Columns.Add("ADDITFILD2");
                dataTable.Columns.Add("ADDITFILD3");

                dataTable.Columns.Add("PriceName");
                dataTable.Columns.Add("Provider1");
                dataTable.Columns.Add("C_CODE");
                dataTable.Columns.Add("filename");
                dataTable.Columns.Add("createfile");
                dataTable.Columns.Add("datetimeload");
                dataTable.Columns.Add("session");





                xlWB = xlApp.Workbooks.Open(filename); //название файла Excel  


                xlSht = xlWB.Worksheets[1]; //название листа или 1-й лист в книге xlSht = xlWB.Worksheets[1];


                string settingfilds = accordenceandSQL;// "INAME=1;IPROD=2;IPRIC0=3;IUBF=4;IWHQ=5;IEAN=6;REALGOODCO=7";
                settingfilds.Replace(";", ",");
                string[] lsettingfild = settingfilds.Split(',');
                List<ArSettingFilds> list2 = new List<ArSettingFilds>();
                for (int i = 0; i < lsettingfild.Length; i++)
                {
                    list2.Add(new ArSettingFilds(lsettingfild[i].Split('=')[1], lsettingfild[i].Split('=')[0]));
                }

                int il = 0;
                int fixcolumn = 1;
                foreach (ArSettingFilds ars in list2.OrderBy(x => x.filename))
                {

                    fixcolumn = int.Parse(ars.filename);
                    goto ner;
                }

                ner:;
                string albCol = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                string bukCol = albCol.Substring(fixcolumn - 1, 1);

                int iLastRow = xlSht.Cells[xlSht.Rows.Count, bukCol].End[Microsoft.Office.Interop.Excel.XlDirection.xlUp].Row;  //последняя заполненная строка в столбце А
                int iLastColumn = xlSht.Cells[int.Parse(s_startRow), xlSht.Columns.Count].End[Microsoft.Office.Interop.Excel.XlDirection.xlToLeft].Column;  //последняя заполненная строка в столбце А


                textBox1.Text += "количество строк всего " + iLastRow.ToString() + "\r\n";
                textBox1.Text += "количество колонок всего " + iLastColumn.ToString() + "\r\n";
                //  xlSht.Columns.Count


                string alb = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                string buk = alb.Substring(iLastColumn + 1, 1);
                var arrData = (object[,])xlSht.Range["A1:" + buk + iLastRow].Value; //берём данные с листа Excel           
                object[,] arrResult = new object[arrData.GetUpperBound(0), arrData.GetUpperBound(1)]; //указываем размер нового массива            


                string prname = PriceName;
                int iCol = 1; //предполагаем, что у нас лишь 1 столбец с данными в нашем примере
                int iRowInResultArray = 0;
                string s = "";
                DataRow dr;
                int startColumn = 1;
                int startRow = int.Parse(s_startRow);



                /*  
                      dt.Rows.Add(dr);

                      dr["PriceName"];
                      dr["INAME"];
                      dr["IPROD"];
                      dr["ILAND"];
                      dr["I1PCK"];
                      dr["IPACK"];
                      dr["IUBF"];
                      dr["IWHQ"];
                      dr["IPRIC0"];
                      dr["IPRICZ"];
                      dr["INDS"];
                      dr["Provider"];
                      dr["IPRICM"];
                      dr["REALGOODCO"];
                      dr["IEAN"];
                      dr["JVLS"];
                      dr["C_CODE"];
                      dr["ADDITFILD1"];
                      dr["ADDITFILD2"];
                      dr["ADDITFILD3"];
                      */


                FileInfo fi = new FileInfo(filename);
                string slast = fi.LastWriteTime.ToShortDateString() + " " + fi.LastWriteTime.ToLongTimeString();

                if (arrData.Length < 2) {
                    xlApp.Quit(); //отображаем Excel 
                    return "error " + "слишком мало строк в эксели !" + "\r\n"; ;


                }
                for (int iRow = startRow; iRow <= arrData.GetUpperBound(0); iRow++) //цикл по строкам
                {


                    dr = dataTable.NewRow();
                    dr["PriceName"] = PriceName;
                    dr["C_CODE"] = sourceC_code;
                    dr["Provider1"] = sourceProvider;
                    dr["filename"] = filename;
                    dr["createfile"] = slast;
                    dr["datetimeload"] = dt;
                    dr["session"] = session;

                    foreach (ArSettingFilds ars in list2)
                    {
                        if (arrData[iRow, int.Parse(ars.filename)] != null)
                        {

                            switch (ars.toname)
                            {
                                case "INAME":
                                    dr["INAME"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IPROD":
                                    dr["IPROD"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "ILAND":
                                    dr["ILAND"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "I1PCK":
                                    dr["I1PCK"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IPACK":
                                    dr["IPACK"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IUBF":
                                    dr["IUBF"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IWHQ":
                                    dr["IWHQ"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IPRIC0":
                                    dr["IPRIC0"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "INDS":
                                    dr["INDS"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IPRICM":
                                    dr["IPRICM"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "REALGOODCOD":
                                    dr["REALGOODCOD"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IEAN":
                                    dr["IEAN"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "JVLS":
                                    dr["JVLS"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "INUMC":
                                    dr["INUMC"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "VENCODE1C":
                                    dr["VENCODE1C"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "ExProvider":
                                    dr["ExProvider"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "CONTRCODE":
                                    dr["CONTRCODE"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "IPRICR":
                                    dr["IPRICR"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "ADDITFILD1":
                                    dr["ADDITFILD1"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                case "ADDITFILD2":
                                    dr["ADDITFILD2"] = arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                                default:
                                    dr["ADDITFILD3"] = dr["ADDITFILD3"] + "&" + arrData[iRow, int.Parse(ars.filename)].ToString();
                                    break;
                            }


                        }

                    }




                    dataTable.Rows.Add(dr);

                }


                using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(conn))
                {
                    sqlBulkCopy.BulkCopyTimeout = 1000000000;
                    sqlBulkCopy.DestinationTableName = "dbo.tmpLoadPrices";
                    sqlBulkCopy.WriteToServer(dataTable);

                }


                //конверт


                //Если файлв несколько , то эту процедуру запускаем только если это последний файл
                if (ilasf)
                {
                    using (SqlCommand sqlCommand = new SqlCommand("ConverToProcOne_v1 '" + session + "'", conn))
                    {
                        sqlCommand.CommandTimeout = 900000000;
                        sqlCommand.ExecuteNonQuery();
                    }
                }

                // если 


                //xlWB = xlApp.Workbooks.Add(); //создаём новую книгу
                //xlWB.Worksheets[1].Range["A1"].Resize[arrResult.GetUpperBound(0), arrResult.GetUpperBound(1) + 1].Value = arrResult; //выгрузка результата на лист 
                xlWB.Close();

                //если успешно все сделано, то записываем в лог типо хорошо все

                return "success " + dt + "\r\n";

            } catch (Exception ex)
            {

                xlApp.Quit(); //отображаем Excel 
                return "error " + ex.Message + "\r\n"; ;
            }


        }




        void SetLogLoadSuccess(string session, int id_sp)
        {

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = GetConnectionString();
            conn.Open();
            using (SqlCommand sqlCommand = new SqlCommand("SetLogLoadSuccess @session='" + session + "',@id_sp=" + id_sp.ToString(), conn))
            {
                sqlCommand.ExecuteNonQuery();
            }

        }



        void SetLogLoadSuccess(string session, string createfile, string filename, string datetimeload, string error, int id_sp)
        {
            string serror = error.Replace("'", " ").Replace(@"\", " ").Replace(@"/", " ").Replace(@"""", "");

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = GetConnectionString();
            conn.Open();
            using (SqlCommand sqlCommand = new SqlCommand(@"SetLogLoadError @session='" + session + "', @createfile='" + createfile + "', @filename='" + filename + "', @datetimeload='" + datetimeload + "', @error= '" + serror + "', @id_sp=" + id_sp.ToString(), conn))
            {
                sqlCommand.ExecuteNonQuery();
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Help hl = new Help();
            hl.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 fr = new Form2();
            fr.c_code = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["SourceC_code"]);
            fr.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Users_1 us = new Users_1();
            us.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SrForm3 sr = new SrForm3();
            sr.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {

                DataTable dataTable = new DataTable();

                using (OdbcConnection odbcConnection = new OdbcConnection())
                {
                    //  odbcConnection.ConnectionString = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;fil=dBase IV;Dbq=" + filename + ";";
                    odbcConnection.ConnectionString = "Driver={Microsoft dBASE Driver (*.dbf)};DriverID=277;fil=dBase IV;Dbq=" + @"C:\M-kvadrat\TK\PricesIN\Протек\arh\;";
                    odbcConnection.Open();

                    OdbcCommand odbcCommand = odbcConnection.CreateCommand();
                    odbcCommand.CommandText = "SELECT  C_CODE FROM " + @"t.dbf";

                    dataTable.Load(odbcCommand.ExecuteReader());
                    odbcConnection.Close();
                    MessageBox.Show("ok");


                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }

            return;
            string a = @"E:\AgEOrder\доступ_programmer2.txt";
            string p = Path.GetDirectoryName(a);
            string newp = p + @"\tmp";
            string anew = newp + @"\" + "f.dbf";

            string fn = Path.GetFileName(a);
            string newparh = p + @"\arh";
            string anewparh = newparh + @"\" + fn;

            DirectoryInfo dirInfonewp = new DirectoryInfo(newp);
            if (!dirInfonewp.Exists)
            {
                dirInfonewp.Create();
            }

            File.Copy(a, anew, true);


            DirectoryInfo dirInfonewparh = new DirectoryInfo(newparh);
            if (!dirInfonewparh.Exists)
            {
                dirInfonewparh.Create();
            }

            File.Move(a, anewparh);


            //  MessageBox.Show(p);

        }

        private void button9_Click(object sender, EventArgs e)
        {


            Loumn l = new Loumn();
            if ("dbf" == comboBox1.Text)
                l.i = 1;
            else if ("xlsx" == comboBox1.Text)
                l.i = 2;

            l.sf = textBox2.Text;
            l.ShowDialog();

            if (l.sgenfor.Length > 0)
                textBox2.Text = l.sgenfor;
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void textBox18_KeyPress(object sender, KeyPressEventArgs e)
        {

            char number = e.KeyChar;

            if (!Char.IsDigit(number))
            {
                e.Handled = true;
            }


        }

        private void sourceproviderBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            try { 
          //  textBox4.Text = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["Id"]);
            if (0> Convert.ToInt16(((DataRowView)sourceproviderBindingSource.Current).Row["Id"]))
            {
                    comboBox5.Enabled = true;
                  // textBox4.Text = "-1 f ";
            }else
                {
                    comboBox5.Enabled = false;

                }
          

        }catch(Exception ex)
            {

            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            addSour ad = new addSour();
            ad.ShowDialog();
            if (ad.n)
            {

                if (checkP(ad.sname)) { MessageBox.Show("поставщик " + ad.sname + " уже существует"); return; }
                
                DataRowView drv = (DataRowView)sourceproviderBindingSource.AddNew();
                DataRow row = drv.Row;
               
                row["SourceProvider"] = ad.sname;
                row["SourceC_code"] = ad.skod;
                sourceproviderBindingSource.EndEdit();

                    try
                    {
                      //  string sid = Convert.ToString(((DataRowView)sourceproviderBindingSource.Current).Row["Id"]);


                        this.sourceproviderBindingSource.EndEdit();
                        this.sourceproviderTableAdapter.GetData().AcceptChanges();
                        this.sourceproviderTableAdapter.Update(this.agEOrderDataSet.sourceprovider);
                        this.sourceproviderTableAdapter.Fill(this.agEOrderDataSet.sourceprovider);

                    this.sourceproviderBindingSource.MoveLast();

                   //     sourceproviderBindingSource.Position = sourceproviderBindingSource.Find("id", sid);
                }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }

                    updatepricemin();

               
            }
        }
           
    }
}
