namespace AdminLoadPrices
{
    partial class SrForm3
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
            this.tmpLoadPricesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.agEOrderDataSet = new AdminLoadPrices.AgEOrderDataSet();
            this.tmpLoadPricesTableAdapter = new AdminLoadPrices.AgEOrderDataSetTableAdapters.tmpLoadPricesTableAdapter();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRODDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iLANDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.i1PCKDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPACKDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iUBFDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iWHQDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRIC0DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRICZDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPRICR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iNDSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iPRICMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rEALGOODCODDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iEANDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jVLSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.INUMC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VENCODE1C = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExProvider = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CONTRCODE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aDDITFILD1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aDDITFILD2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aDDITFILD3DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.providerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cCODEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.filenameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.createfileDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.datetimeloadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sessionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tmpLoadPricesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.agEOrderDataSet)).BeginInit();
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
            this.idDataGridViewTextBoxColumn,
            this.iNAMEDataGridViewTextBoxColumn,
            this.iPRODDataGridViewTextBoxColumn,
            this.iLANDDataGridViewTextBoxColumn,
            this.i1PCKDataGridViewTextBoxColumn,
            this.iPACKDataGridViewTextBoxColumn,
            this.iUBFDataGridViewTextBoxColumn,
            this.iWHQDataGridViewTextBoxColumn,
            this.iPRIC0DataGridViewTextBoxColumn,
            this.iPRICZDataGridViewTextBoxColumn,
            this.IPRICR,
            this.iNDSDataGridViewTextBoxColumn,
            this.iPRICMDataGridViewTextBoxColumn,
            this.rEALGOODCODDataGridViewTextBoxColumn,
            this.iEANDataGridViewTextBoxColumn,
            this.jVLSDataGridViewTextBoxColumn,
            this.INUMC,
            this.VENCODE1C,
            this.ExProvider,
            this.CONTRCODE,
            this.aDDITFILD1DataGridViewTextBoxColumn,
            this.aDDITFILD2DataGridViewTextBoxColumn,
            this.aDDITFILD3DataGridViewTextBoxColumn,
            this.priceNameDataGridViewTextBoxColumn,
            this.providerDataGridViewTextBoxColumn,
            this.cCODEDataGridViewTextBoxColumn,
            this.filenameDataGridViewTextBoxColumn,
            this.createfileDataGridViewTextBoxColumn,
            this.datetimeloadDataGridViewTextBoxColumn,
            this.sessionDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tmpLoadPricesBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(837, 430);
            this.dataGridView1.TabIndex = 0;
            // 
            // tmpLoadPricesBindingSource
            // 
            this.tmpLoadPricesBindingSource.DataMember = "tmpLoadPrices";
            this.tmpLoadPricesBindingSource.DataSource = this.agEOrderDataSet;
            // 
            // agEOrderDataSet
            // 
            this.agEOrderDataSet.DataSetName = "AgEOrderDataSet";
            this.agEOrderDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tmpLoadPricesTableAdapter
            // 
            this.tmpLoadPricesTableAdapter.ClearBeforeFill = true;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.ReadOnly = true;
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
            // IPRICR
            // 
            this.IPRICR.DataPropertyName = "IPRICR";
            this.IPRICR.HeaderText = "IPRICR";
            this.IPRICR.Name = "IPRICR";
            // 
            // iNDSDataGridViewTextBoxColumn
            // 
            this.iNDSDataGridViewTextBoxColumn.DataPropertyName = "INDS";
            this.iNDSDataGridViewTextBoxColumn.HeaderText = "INDS";
            this.iNDSDataGridViewTextBoxColumn.Name = "iNDSDataGridViewTextBoxColumn";
            // 
            // iPRICMDataGridViewTextBoxColumn
            // 
            this.iPRICMDataGridViewTextBoxColumn.DataPropertyName = "IPRICM";
            this.iPRICMDataGridViewTextBoxColumn.HeaderText = "IPRICM";
            this.iPRICMDataGridViewTextBoxColumn.Name = "iPRICMDataGridViewTextBoxColumn";
            // 
            // rEALGOODCODDataGridViewTextBoxColumn
            // 
            this.rEALGOODCODDataGridViewTextBoxColumn.DataPropertyName = "REALGOODCOD";
            this.rEALGOODCODDataGridViewTextBoxColumn.HeaderText = "REALGOODCOD";
            this.rEALGOODCODDataGridViewTextBoxColumn.Name = "rEALGOODCODDataGridViewTextBoxColumn";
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
            // aDDITFILD1DataGridViewTextBoxColumn
            // 
            this.aDDITFILD1DataGridViewTextBoxColumn.DataPropertyName = "ADDITFILD1";
            this.aDDITFILD1DataGridViewTextBoxColumn.HeaderText = "ADDITFILD1";
            this.aDDITFILD1DataGridViewTextBoxColumn.Name = "aDDITFILD1DataGridViewTextBoxColumn";
            // 
            // aDDITFILD2DataGridViewTextBoxColumn
            // 
            this.aDDITFILD2DataGridViewTextBoxColumn.DataPropertyName = "ADDITFILD2";
            this.aDDITFILD2DataGridViewTextBoxColumn.HeaderText = "ADDITFILD2";
            this.aDDITFILD2DataGridViewTextBoxColumn.Name = "aDDITFILD2DataGridViewTextBoxColumn";
            // 
            // aDDITFILD3DataGridViewTextBoxColumn
            // 
            this.aDDITFILD3DataGridViewTextBoxColumn.DataPropertyName = "ADDITFILD3";
            this.aDDITFILD3DataGridViewTextBoxColumn.HeaderText = "ADDITFILD3";
            this.aDDITFILD3DataGridViewTextBoxColumn.Name = "aDDITFILD3DataGridViewTextBoxColumn";
            // 
            // priceNameDataGridViewTextBoxColumn
            // 
            this.priceNameDataGridViewTextBoxColumn.DataPropertyName = "PriceName";
            this.priceNameDataGridViewTextBoxColumn.HeaderText = "PriceName";
            this.priceNameDataGridViewTextBoxColumn.Name = "priceNameDataGridViewTextBoxColumn";
            // 
            // providerDataGridViewTextBoxColumn
            // 
            this.providerDataGridViewTextBoxColumn.DataPropertyName = "Provider";
            this.providerDataGridViewTextBoxColumn.HeaderText = "Provider";
            this.providerDataGridViewTextBoxColumn.Name = "providerDataGridViewTextBoxColumn";
            // 
            // cCODEDataGridViewTextBoxColumn
            // 
            this.cCODEDataGridViewTextBoxColumn.DataPropertyName = "C_CODE";
            this.cCODEDataGridViewTextBoxColumn.HeaderText = "C_CODE";
            this.cCODEDataGridViewTextBoxColumn.Name = "cCODEDataGridViewTextBoxColumn";
            // 
            // filenameDataGridViewTextBoxColumn
            // 
            this.filenameDataGridViewTextBoxColumn.DataPropertyName = "filename";
            this.filenameDataGridViewTextBoxColumn.HeaderText = "filename";
            this.filenameDataGridViewTextBoxColumn.Name = "filenameDataGridViewTextBoxColumn";
            // 
            // createfileDataGridViewTextBoxColumn
            // 
            this.createfileDataGridViewTextBoxColumn.DataPropertyName = "createfile";
            this.createfileDataGridViewTextBoxColumn.HeaderText = "createfile";
            this.createfileDataGridViewTextBoxColumn.Name = "createfileDataGridViewTextBoxColumn";
            // 
            // datetimeloadDataGridViewTextBoxColumn
            // 
            this.datetimeloadDataGridViewTextBoxColumn.DataPropertyName = "datetimeload";
            this.datetimeloadDataGridViewTextBoxColumn.HeaderText = "datetimeload";
            this.datetimeloadDataGridViewTextBoxColumn.Name = "datetimeloadDataGridViewTextBoxColumn";
            // 
            // sessionDataGridViewTextBoxColumn
            // 
            this.sessionDataGridViewTextBoxColumn.DataPropertyName = "session";
            this.sessionDataGridViewTextBoxColumn.HeaderText = "session";
            this.sessionDataGridViewTextBoxColumn.Name = "sessionDataGridViewTextBoxColumn";
            // 
            // SrForm3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 454);
            this.Controls.Add(this.dataGridView1);
            this.Name = "SrForm3";
            this.Text = "tmpLoadPrices";
            this.Load += new System.EventHandler(this.SrForm3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tmpLoadPricesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.agEOrderDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private AgEOrderDataSet agEOrderDataSet;
        private System.Windows.Forms.BindingSource tmpLoadPricesBindingSource;
        private AgEOrderDataSetTableAdapters.tmpLoadPricesTableAdapter tmpLoadPricesTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRODDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iLANDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn i1PCKDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPACKDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iUBFDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iWHQDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRIC0DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRICZDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPRICR;
        private System.Windows.Forms.DataGridViewTextBoxColumn iNDSDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iPRICMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rEALGOODCODDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iEANDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jVLSDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn INUMC;
        private System.Windows.Forms.DataGridViewTextBoxColumn VENCODE1C;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn CONTRCODE;
        private System.Windows.Forms.DataGridViewTextBoxColumn aDDITFILD1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aDDITFILD2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aDDITFILD3DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn providerDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cCODEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn filenameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createfileDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn datetimeloadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sessionDataGridViewTextBoxColumn;
    }
}