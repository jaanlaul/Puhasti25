namespace Puhasti
{
    partial class FormAlarmid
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
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.dataGridAlarmid = new System.Windows.Forms.DataGridView();
            this.buttonSulge = new System.Windows.Forms.Button();
            this.buttonLoetud = new System.Windows.Forms.Button();
            this.alarmiKood = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alarmiNimi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alarmiAlgus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alarmiLõpp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAlarmid)).BeginInit();
            this.SuspendLayout();
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(18, 12);
            this.monthCalendar1.MinDate = new System.DateTime(2016, 1, 1, 0, 0, 0, 0);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 0;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // dataGridAlarmid
            // 
            this.dataGridAlarmid.AllowUserToAddRows = false;
            this.dataGridAlarmid.AllowUserToDeleteRows = false;
            this.dataGridAlarmid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridAlarmid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAlarmid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.alarmiKood,
            this.alarmiNimi,
            this.alarmiAlgus,
            this.alarmiLõpp});
            this.dataGridAlarmid.Location = new System.Drawing.Point(188, 12);
            this.dataGridAlarmid.Name = "dataGridAlarmid";
            this.dataGridAlarmid.ReadOnly = true;
            this.dataGridAlarmid.Size = new System.Drawing.Size(735, 445);
            this.dataGridAlarmid.TabIndex = 1;
            // 
            // buttonSulge
            // 
            this.buttonSulge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSulge.Location = new System.Drawing.Point(848, 463);
            this.buttonSulge.Name = "buttonSulge";
            this.buttonSulge.Size = new System.Drawing.Size(75, 38);
            this.buttonSulge.TabIndex = 4;
            this.buttonSulge.Text = "Sulge";
            this.buttonSulge.UseVisualStyleBackColor = true;
            this.buttonSulge.Click += new System.EventHandler(this.buttonSulge_Click);
            // 
            // buttonLoetud
            // 
            this.buttonLoetud.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLoetud.Location = new System.Drawing.Point(718, 463);
            this.buttonLoetud.Name = "buttonLoetud";
            this.buttonLoetud.Size = new System.Drawing.Size(124, 38);
            this.buttonLoetud.TabIndex = 5;
            this.buttonLoetud.Text = "Märgi kõik loetuks";
            this.buttonLoetud.UseVisualStyleBackColor = true;
            this.buttonLoetud.Click += new System.EventHandler(this.buttonLoetud_Click);
            // 
            // alarmiKood
            // 
            this.alarmiKood.HeaderText = "Kood";
            this.alarmiKood.Name = "alarmiKood";
            this.alarmiKood.ReadOnly = true;
            this.alarmiKood.Width = 40;
            // 
            // alarmiNimi
            // 
            this.alarmiNimi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.alarmiNimi.HeaderText = "Alarmi kirjeldus";
            this.alarmiNimi.Name = "alarmiNimi";
            this.alarmiNimi.ReadOnly = true;
            // 
            // alarmiAlgus
            // 
            this.alarmiAlgus.HeaderText = "Alguse aeg";
            this.alarmiAlgus.Name = "alarmiAlgus";
            this.alarmiAlgus.ReadOnly = true;
            this.alarmiAlgus.Width = 110;
            // 
            // alarmiLõpp
            // 
            this.alarmiLõpp.HeaderText = "Lõpu aeg";
            this.alarmiLõpp.Name = "alarmiLõpp";
            this.alarmiLõpp.ReadOnly = true;
            this.alarmiLõpp.Width = 110;
            // 
            // FormAlarmid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 513);
            this.Controls.Add(this.buttonLoetud);
            this.Controls.Add(this.buttonSulge);
            this.Controls.Add(this.dataGridAlarmid);
            this.Controls.Add(this.monthCalendar1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormAlarmid";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alarmide ajalugu";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FormAlarmid_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAlarmid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.DataGridView dataGridAlarmid;
        private System.Windows.Forms.Button buttonSulge;
        private System.Windows.Forms.Button buttonLoetud;
        private System.Windows.Forms.DataGridViewTextBoxColumn alarmiKood;
        private System.Windows.Forms.DataGridViewTextBoxColumn alarmiNimi;
        private System.Windows.Forms.DataGridViewTextBoxColumn alarmiAlgus;
        private System.Windows.Forms.DataGridViewTextBoxColumn alarmiLõpp;

    }
}