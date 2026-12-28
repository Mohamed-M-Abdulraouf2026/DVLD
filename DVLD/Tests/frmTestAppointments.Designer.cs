namespace DVLD
{
    partial class frmTestAppointments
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
            this.lbTestAppointmentName = new System.Windows.Forms.Label();
            this.dvgTestAppointments = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.takeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbRecordsNumber = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnScheduleTest = new System.Windows.Forms.Button();
            this.pbTestType = new System.Windows.Forms.PictureBox();
            this.ctrl_DLAppInfo_AppInfo1 = new DVLD.ctrl_DLAppInfo();
            ((System.ComponentModel.ISupportInitialize)(this.dvgTestAppointments)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTestAppointmentName
            // 
            this.lbTestAppointmentName.AutoSize = true;
            this.lbTestAppointmentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F);
            this.lbTestAppointmentName.ForeColor = System.Drawing.Color.Red;
            this.lbTestAppointmentName.Location = new System.Drawing.Point(223, 140);
            this.lbTestAppointmentName.Name = "lbTestAppointmentName";
            this.lbTestAppointmentName.Size = new System.Drawing.Size(355, 36);
            this.lbTestAppointmentName.TabIndex = 1;
            this.lbTestAppointmentName.Text = "Vision Test Appointments";
            // 
            // dvgTestAppointments
            // 
            this.dvgTestAppointments.AllowUserToAddRows = false;
            this.dvgTestAppointments.AllowUserToDeleteRows = false;
            this.dvgTestAppointments.AllowUserToOrderColumns = true;
            this.dvgTestAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dvgTestAppointments.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dvgTestAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dvgTestAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgTestAppointments.ContextMenuStrip = this.contextMenuStrip1;
            this.dvgTestAppointments.GridColor = System.Drawing.Color.White;
            this.dvgTestAppointments.Location = new System.Drawing.Point(8, 515);
            this.dvgTestAppointments.Name = "dvgTestAppointments";
            this.dvgTestAppointments.Size = new System.Drawing.Size(805, 82);
            this.dvgTestAppointments.TabIndex = 3;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.takeTestToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(121, 48);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD.Properties.Resources.edit_322;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // takeTestToolStripMenuItem
            // 
            this.takeTestToolStripMenuItem.Image = global::DVLD.Properties.Resources.Test_321;
            this.takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            this.takeTestToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.takeTestToolStripMenuItem.Text = "Take Test";
            this.takeTestToolStripMenuItem.Click += new System.EventHandler(this.takeTestToolStripMenuItem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 491);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "Appointments:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(5, 614);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 18);
            this.label3.TabIndex = 7;
            this.label3.Text = "#Records:";
            // 
            // lbRecordsNumber
            // 
            this.lbRecordsNumber.AutoSize = true;
            this.lbRecordsNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRecordsNumber.Location = new System.Drawing.Point(88, 614);
            this.lbRecordsNumber.Name = "lbRecordsNumber";
            this.lbRecordsNumber.Size = new System.Drawing.Size(17, 18);
            this.lbRecordsNumber.TabIndex = 8;
            this.lbRecordsNumber.Text = "0";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(702, 603);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(111, 41);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnScheduleTest
            // 
            this.btnScheduleTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScheduleTest.Image = global::DVLD.Properties.Resources.AddAppointment_32;
            this.btnScheduleTest.Location = new System.Drawing.Point(775, 475);
            this.btnScheduleTest.Name = "btnScheduleTest";
            this.btnScheduleTest.Size = new System.Drawing.Size(38, 34);
            this.btnScheduleTest.TabIndex = 5;
            this.btnScheduleTest.UseVisualStyleBackColor = true;
            this.btnScheduleTest.Click += new System.EventHandler(this.btnScheduleTest_Click);
            // 
            // pbTestType
            // 
            this.pbTestType.Image = global::DVLD.Properties.Resources.Vision_512;
            this.pbTestType.Location = new System.Drawing.Point(312, 0);
            this.pbTestType.Name = "pbTestType";
            this.pbTestType.Size = new System.Drawing.Size(213, 137);
            this.pbTestType.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTestType.TabIndex = 0;
            this.pbTestType.TabStop = false;
            // 
            // ctrl_DLAppInfo_AppInfo1
            // 
            this.ctrl_DLAppInfo_AppInfo1.Location = new System.Drawing.Point(-1, 180);
            this.ctrl_DLAppInfo_AppInfo1.Name = "ctrl_DLAppInfo_AppInfo1";
            this.ctrl_DLAppInfo_AppInfo1.Size = new System.Drawing.Size(814, 289);
            this.ctrl_DLAppInfo_AppInfo1.TabIndex = 2;
            // 
            // frmTestAppointments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 649);
            this.Controls.Add(this.lbRecordsNumber);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lbTestAppointmentName);
            this.Controls.Add(this.btnScheduleTest);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dvgTestAppointments);
            this.Controls.Add(this.ctrl_DLAppInfo_AppInfo1);
            this.Controls.Add(this.pbTestType);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmTestAppointments";
            this.Text = "Test Appointments";
            this.Load += new System.EventHandler(this.frmTestAppointments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgTestAppointments)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbTestType;
        private System.Windows.Forms.Label lbTestAppointmentName;
        private ctrl_DLAppInfo ctrl_DLAppInfo_AppInfo1;
        private System.Windows.Forms.DataGridView dvgTestAppointments;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnScheduleTest;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbRecordsNumber;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem takeTestToolStripMenuItem;
    }
}