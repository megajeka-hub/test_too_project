namespace AdminLoadPrices
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cCODEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.providerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rEALGOODCODDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRODDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iLANDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.i1PCKDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPACKDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iUBFDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iNDSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iWHQDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRIC0DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRICZDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRICMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPRICR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iEANDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jVLSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iNUMCDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vENCODE1CDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.exProviderDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cONTRCODEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pRICEDATEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iNNERGOODCODEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sessionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.createDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.getPricesForTestBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.agEOrderDataSet = new AdminLoadPrices.AgEOrderDataSet();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.INUMC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VENCODE1C = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CONTRCODE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.getPricesForTestBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.getPricesForTestTableAdapter = new AdminLoadPrices.AgEOrderDataSetTableAdapters.GetPricesForTestTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.getPricesForTestBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.agEOrderDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.getPricesForTestBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn1,
            this.cCODEDataGridViewTextBoxColumn,
            this.providerDataGridViewTextBoxColumn,
            this.rEALGOODCODDataGridViewTextBoxColumn,
            this.iNAMEDataGridViewTextBoxColumn,
            this.iPRODDataGridViewTextBoxColumn,
            this.iLANDDataGridViewTextBoxColumn,
            this.i1PCKDataGridViewTextBoxColumn,
            this.iPACKDataGridViewTextBoxColumn,
            this.iUBFDataGridViewTextBoxColumn,
            this.iNDSDataGridViewTextBoxColumn,
            this.iWHQDataGridViewTextBoxColumn,
            this.iPRIC0DataGridViewTextBoxColumn,
            this.iPRICZDataGridViewTextBoxColumn,
            this.iPRICMDataGridViewTextBoxColumn,
            this.IPRICR,
            this.iEANDataGridViewTextBoxColumn,
            this.jVLSDataGridViewTextBoxColumn,
            this.iNUMCDataGridViewTextBoxColumn,
            this.vENCODE1CDataGridViewTextBoxColumn,
            this.exProviderDataGridViewTextBoxColumn,
            this.cONTRCODEDataGridViewTextBoxColumn,
            this.pRICEDATEDataGridViewTextBoxColumn,
            this.iNNERGOODCODEDataGridViewTextBoxColumn,
            this.sessionDataGridViewTextBoxColumn,
            this.activeDataGridViewTextBoxColumn,
            this.createDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.getPricesForTestBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(829, 424);
            this.dataGridView1.TabIndex = 0;
            // 
            // idDataGridViewTextBoxColumn1
            // 
            this.idDataGridViewTextBoxColumn1.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn1.HeaderText = "id";
            this.idDataGridViewTextBoxColumn1.Name = "idDataGridViewTextBoxColumn1";
            this.idDataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // cCODEDataGridViewTextBoxColumn
            // 
            this.cCODEDataGridViewTextBoxColumn.DataPropertyName = "C_CODE";
            this.cCODEDataGridViewTextBoxColumn.HeaderText = "C_CODE";
            this.cCODEDataGridViewTextBoxColumn.Name = "cCODEDataGridViewTextBoxColumn";
            // 
            // providerDataGridViewTextBoxColumn
            // 
            this.providerDataGridViewTextBoxColumn.DataPropertyName = "Provider";
            this.providerDataGridViewTextBoxColumn.HeaderText = "Provider";
            this.providerDataGridViewTextBoxColumn.Name = "providerDataGridViewTextBoxColumn";
            // 
            // rEALGOODCODDataGridViewTextBoxColumn
            // 
            this.rEALGOODCODDataGridViewTextBoxColumn.DataPropertyName = "REALGOODCOD";
            this.rEALGOODCODDataGridViewTextBoxColumn.HeaderText = "REALGOODCOD";
            this.rEALGOODCODDataGridViewTextBoxColumn.Name = "rEALGOODCODDataGridViewTextBoxColumn";
            // 
            // iNAMEDataGridViewTextBoxColumn
            // 
            this.iNAMEDataGridViewTextBoxColumn.DataPropertyName = "INAME";
            this.iNAMEDataGridViewTextBoxColumn.HeaderText = "INAME";
            this.iNAMEDataGridViewTextBoxColumn.Name = "iNAMEDataGridViewTextBoxColumn";
            // 
            // iPRODDataGridViewTextBoxColumn
            // 
            this.iPRODDataGridViewTextBoxColumn.DataPropertyName = "IPROD";
            this.iPRODDataGridViewTextBoxColumn.HeaderText = "IPROD";
            this.iPRODDataGridViewTextBoxColumn.Name = "iPRODDataGridViewTextBoxColumn";
            // 
            // iLANDDataGridViewTextBoxColumn
            // 
            this.iLANDDataGridViewTextBoxColumn.DataPropertyName = "ILAND";
            this.iLANDDataGridViewTextBoxColumn.HeaderText = "ILAND";
            this.iLANDDataGridViewTextBoxColumn.Name = "iLANDDataGridViewTextBoxColumn";
            // 
            // i1PCKDataGridViewTextBoxColumn
            // 
            this.i1PCKDataGridViewTextBoxColumn.DataPropertyName = "I1PCK";
            this.i1PCKDataGridViewTextBoxColumn.HeaderText = "I1PCK";
            this.i1PCKDataGridViewTextBoxColumn.Name = "i1PCKDataGridViewTextBoxColumn";
            // 
            // iPACKDataGridViewTextBoxColumn
            // 
            this.iPACKDataGridViewTextBoxColumn.DataPropertyName = "IPACK";
            this.iPACKDataGridViewTextBoxColumn.HeaderText = "IPACK";
            this.iPACKDataGridViewTextBoxColumn.Name = "iPACKDataGridViewTextBoxColumn";
            // 
            // iUBFDataGridViewTextBoxColumn
            // 
            this.iUBFDataGridViewTextBoxColumn.DataPropertyName = "IUBF";
            this.iUBFDataGridViewTextBoxColumn.HeaderText = "IUBF";
            this.iUBFDataGridViewTextBoxColumn.Name = "iUBFDataGridViewTextBoxColumn";
            // 
            // iNDSDataGridViewTextBoxColumn
            // 
            this.iNDSDataGridViewTextBoxColumn.DataPropertyName = "INDS";
            this.iNDSDataGridViewTextBoxColumn.HeaderText = "INDS";
            this.iNDSDataGridViewTextBoxColumn.Name = "iNDSDataGridViewTextBoxColumn";
            // 
            // iWHQDataGridViewTextBoxColumn
            // 
            this.iWHQDataGridViewTextBoxColumn.DataPropertyName = "IWHQ";
            this.iWHQDataGridViewTextBoxColumn.HeaderText = "IWHQ";
            this.iWHQDataGridViewTextBoxColumn.Name = "iWHQDataGridViewTextBoxColumn";
            // 
            // iPRIC0DataGridViewTextBoxColumn
            // 
            this.iPRIC0DataGridViewTextBoxColumn.DataPropertyName = "IPRIC0";
            this.iPRIC0DataGridViewTextBoxColumn.HeaderText = "IPRIC0";
            this.iPRIC0DataGridViewTextBoxColumn.Name = "iPRIC0DataGridViewTextBoxColumn";
            // 
            // iPRICZDataGridViewTextBoxColumn
            // 
            this.iPRICZDataGridViewTextBoxColumn.DataPropertyName = "IPRICZ";
            this.iPRICZDataGridViewTextBoxColumn.HeaderText = "IPRICZ";
            this.iPRICZDataGridViewTextBoxColumn.Name = "iPRICZDataGridViewTextBoxColumn";
            // 
            // iPRICMDataGridViewTextBoxColumn
            // 
            this.iPRICMDataGridViewTextBoxColumn.DataPropertyName = "IPRICM";
            this.iPRICMDataGridViewTextBoxColumn.HeaderText = "IPRICM";
            this.iPRICMDataGridViewTextBoxColumn.Name = "iPRICMDataGridViewTextBoxColumn";
            // 
            // IPRICR
            // 
            this.IPRICR.DataPropertyName = "IPRICR";
            this.IPRICR.HeaderText = "IPRICR";
            this.IPRICR.Name = "IPRICR";
            // 
            // iEANDataGridViewTextBoxColumn
            // 
            this.iEANDataGridViewTextBoxColumn.DataPropertyName = "IEAN";
            this.iEANDataGridViewTextBoxColumn.HeaderText = "IEAN";
            this.iEANDataGridViewTextBoxColumn.Name = "iEANDataGridViewTextBoxColumn";
            // 
            // jVLSDataGridViewTextBoxColumn
            // 
            this.jVLSDataGridViewTextBoxColumn.DataPropertyName = "JVLS";
            this.jVLSDataGridViewTextBoxColumn.HeaderText = "JVLS";
            this.jVLSDataGridViewTextBoxColumn.Name = "jVLSDataGridViewTextBoxColumn";
            // 
            // iNUMCDataGridViewTextBoxColumn
            // 
            this.iNUMCDataGridViewTextBoxColumn.DataPropertyName = "INUMC";
            this.iNUMCDataGridViewTextBoxColumn.HeaderText = "INUMC";
            this.iNUMCDataGridViewTextBoxColumn.Name = "iNUMCDataGridViewTextBoxColumn";
            // 
            // vENCODE1CDataGridViewTextBoxColumn
            // 
            this.vENCODE1CDataGridViewTextBoxColumn.DataPropertyName = "VENCODE1C";
            this.vENCODE1CDataGridViewTextBoxColumn.HeaderText = "VENCODE1C";
            this.vENCODE1CDataGridViewTextBoxColumn.Name = "vENCODE1CDataGridViewTextBoxColumn";
            // 
            // exProviderDataGridViewTextBoxColumn
            // 
            this.exProviderDataGridViewTextBoxColumn.DataPropertyName = "ExProvider";
            this.exProviderDataGridViewTextBoxColumn.HeaderText = "ExProvider";
            this.exProviderDataGridViewTextBoxColumn.Name = "exProviderDataGridViewTextBoxColumn";
            // 
            // cONTRCODEDataGridViewTextBoxColumn
            // 
            this.cONTRCODEDataGridViewTextBoxColumn.DataPropertyName = "CONTRCODE";
            this.cONTRCODEDataGridViewTextBoxColumn.HeaderText = "CONTRCODE";
            this.cONTRCODEDataGridViewTextBoxColumn.Name = "cONTRCODEDataGridViewTextBoxColumn";
            // 
            // pRICEDATEDataGridViewTextBoxColumn
            // 
            this.pRICEDATEDataGridViewTextBoxColumn.DataPropertyName = "PRICE_DATE";
            this.pRICEDATEDataGridViewTextBoxColumn.HeaderText = "PRICE_DATE";
            this.pRICEDATEDataGridViewTextBoxColumn.Name = "pRICEDATEDataGridViewTextBoxColumn";
            // 
            // iNNERGOODCODEDataGridViewTextBoxColumn
            // 
            this.iNNERGOODCODEDataGridViewTextBoxColumn.DataPropertyName = "INNERGOODCODE";
            this.iNNERGOODCODEDataGridViewTextBoxColumn.HeaderText = "INNERGOODCODE";
            this.iNNERGOODCODEDataGridViewTextBoxColumn.Name = "iNNERGOODCODEDataGridViewTextBoxColumn";
            // 
            // sessionDataGridViewTextBoxColumn
            // 
            this.sessionDataGridViewTextBoxColumn.DataPropertyName = "session";
            this.sessionDataGridViewTextBoxColumn.HeaderText = "session";
            this.sessionDataGridViewTextBoxColumn.Name = "sessionDataGridViewTextBoxColumn";
            // 
            // activeDataGridViewTextBoxColumn
            // 
            this.activeDataGridViewTextBoxColumn.DataPropertyName = "active";
            this.activeDataGridViewTextBoxColumn.HeaderText = "active";
            this.activeDataGridViewTextBoxColumn.Name = "activeDataGridViewTextBoxColumn";
            // 
            // createDataGridViewTextBoxColumn
            // 
            this.createDataGridViewTextBoxColumn.DataPropertyName = "create";
            this.createDataGridViewTextBoxColumn.HeaderText = "create";
            this.createDataGridViewTextBoxColumn.Name = "createDataGridViewTextBoxColumn";
            // 
            // getPricesForTestBindingSource1
            // 
            this.getPricesForTestBindingSource1.DataMember = "GetPricesForTest";
            this.getPricesForTestBindingSource1.DataSource = this.agEOrderDataSet;
            // 
            // agEOrderDataSet
            // 
            this.agEOrderDataSet.DataSetName = "AgEOrderDataSet";
            this.agEOrderDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 444);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Всего записей";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.textBox1.Location = new System.Drawing.Point(105, 442);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(194, 20);
            this.textBox1.TabIndex = 2;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "id";
            this.idDataGridViewTextBoxColumn.HeaderText = "id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // INUMC
            // 
            this.INUMC.DataPropertyName = "INUMC";
            this.INUMC.HeaderText = "INUMC";
            this.INUMC.Name = "INUMC";
            // 
            // VENCODE1C
            // 
            this.VENCODE1C.DataPropertyName = "VENCODE1C";
            this.VENCODE1C.HeaderText = "VENCODE1C";
            this.VENCODE1C.Name = "VENCODE1C";
            // 
            // ExProvider
            // 
            this.ExProvider.DataPropertyName = "ExProvider";
            this.ExProvider.HeaderText = "ExProvider";
            this.ExProvider.Name = "ExProvider";
            // 
            // CONTRCODE
            // 
            this.CONTRCODE.DataPropertyName = "CONTRCODE";
            this.CONTRCODE.HeaderText = "CONTRCODE";
            this.CONTRCODE.Name = "CONTRCODE";
            // 
            // getPricesForTestBindingSource
            // 
            this.getPricesForTestBindingSource.DataMember = "GetPricesForTest";
            this.getPricesForTestBindingSource.DataSource = this.agEOrderDataSet;
            // 
            // getPricesForTestTableAdapter
            // 
            this.getPricesForTestTableAdapter.ClearBeforeFill = true;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(853, 468);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form2";
            this.Text = "tbl LoadPrices c_code=";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.getPricesForTestBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.agEOrderDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.getPricesForTestBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource getPricesForTestBindingSource;
        private AgEOrderDataSet agEOrderDataSet;
        private AgEOrderDataSetTableAdapters.GetPricesForTestTableAdapter getPricesForTestTableAdapter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn INUMC;
        private System.Windows.Forms.DataGridViewTextBoxColumn VENCODE1C;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn CONTRCODE;
        private System.Windows.Forms.DataGridViewTextBoxColumn cCODE1DataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource getPricesForTestBindingSource1;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn cCODEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn providerDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rEALGOODCODDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRODDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iLANDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn i1PCKDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPACKDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iUBFDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iNDSDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iWHQDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRIC0DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRICZDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRICMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPRICR;
        private System.Windows.Forms.DataGridViewTextBoxColumn iEANDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jVLSDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iNUMCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn vENCODE1CDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn exProviderDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cONTRCODEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pRICEDATEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iNNERGOODCODEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sessionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn activeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createDataGridViewTextBoxColumn;
    }
}