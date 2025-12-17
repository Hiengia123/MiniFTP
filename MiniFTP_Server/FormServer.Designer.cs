namespace MiniFTP_Server
{
    partial class FormServer
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            tbStatus = new TextBox();
            label2 = new Label();
            btnStop = new Button();
            btnStart = new Button();
            label1 = new Label();
            tbPort = new TextBox();
            lvAccount = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            tvShare = new TreeView();
            lvShare = new ListView();
            columnHeader9 = new ColumnHeader();
            columnHeader10 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            label4 = new Label();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            lvLog = new ListView();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(tbStatus);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnStop);
            panel1.Controls.Add(btnStart);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(tbPort);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1378, 99);
            panel1.TabIndex = 0;
            // 
            // tbStatus
            // 
            tbStatus.Font = new Font("Segoe UI", 12F);
            tbStatus.ForeColor = SystemColors.WindowText;
            tbStatus.Location = new Point(948, 34);
            tbStatus.Name = "tbStatus";
            tbStatus.ReadOnly = true;
            tbStatus.Size = new Size(272, 39);
            tbStatus.TabIndex = 5;
            tbStatus.Text = "Running.../ Stoped";
            tbStatus.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(848, 37);
            label2.Name = "label2";
            label2.Size = new Size(83, 32);
            label2.TabIndex = 4;
            label2.Text = "Status:";
            // 
            // btnStop
            // 
            btnStop.Font = new Font("Segoe UI", 12F);
            btnStop.Location = new Point(569, 33);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(112, 41);
            btnStop.TabIndex = 3;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Segoe UI", 12F);
            btnStart.Location = new Point(401, 35);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 41);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(78, 37);
            label1.Name = "label1";
            label1.Size = new Size(61, 32);
            label1.TabIndex = 1;
            label1.Text = "Port:";
            // 
            // tbPort
            // 
            tbPort.Font = new Font("Segoe UI", 12F);
            tbPort.Location = new Point(145, 37);
            tbPort.Name = "tbPort";
            tbPort.Size = new Size(150, 39);
            tbPort.TabIndex = 0;
            tbPort.TextAlign = HorizontalAlignment.Center;
            // 
            // lvAccount
            // 
            lvAccount.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lvAccount.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            lvAccount.Font = new Font("Segoe UI", 12F);
            lvAccount.LabelEdit = true;
            lvAccount.Location = new Point(0, 202);
            lvAccount.Name = "lvAccount";
            lvAccount.Size = new Size(728, 269);
            lvAccount.TabIndex = 2;
            lvAccount.UseCompatibleStateImageBehavior = false;
            lvAccount.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "User";
            columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Pass";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Root Path";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 264;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Permission";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 264;
            // 
            // tvShare
            // 
            tvShare.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tvShare.Font = new Font("Segoe UI", 12F);
            tvShare.Location = new Point(734, 99);
            tvShare.Name = "tvShare";
            tvShare.Size = new Size(644, 146);
            tvShare.TabIndex = 3;
            tvShare.BeforeExpand += tvShare_BeforeExpand;
            tvShare.AfterSelect += tvShare_AfterSelect;
            // 
            // lvShare
            // 
            lvShare.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvShare.Columns.AddRange(new ColumnHeader[] { columnHeader9, columnHeader10, columnHeader11 });
            lvShare.Font = new Font("Segoe UI", 12F);
            lvShare.FullRowSelect = true;
            lvShare.Location = new Point(734, 251);
            lvShare.Name = "lvShare";
            lvShare.Size = new Size(644, 282);
            lvShare.TabIndex = 4;
            lvShare.UseCompatibleStateImageBehavior = false;
            lvShare.View = View.Details;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "Name";
            columnHeader9.Width = 200;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "Size";
            columnHeader10.TextAlign = HorizontalAlignment.Center;
            columnHeader10.Width = 150;
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "Modified";
            columnHeader11.TextAlign = HorizontalAlignment.Center;
            columnHeader11.Width = 300;
            // 
            // label4
            // 
            label4.BackColor = SystemColors.ButtonHighlight;
            label4.Font = new Font("Segoe UI", 16F);
            label4.Location = new Point(0, 99);
            label4.Name = "label4";
            label4.Size = new Size(728, 93);
            label4.TabIndex = 7;
            label4.Text = "Account Manager";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAdd.Font = new Font("Segoe UI", 12F);
            btnAdd.Location = new Point(0, 477);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(127, 56);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEdit.Font = new Font("Segoe UI", 12F);
            btnEdit.Location = new Point(200, 477);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(127, 56);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Font = new Font("Segoe UI", 12F);
            btnDelete.Location = new Point(401, 477);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(127, 56);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.Font = new Font("Segoe UI", 12F);
            btnSave.Location = new Point(601, 477);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(127, 56);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lvLog
            // 
            lvLog.Columns.AddRange(new ColumnHeader[] { columnHeader5, columnHeader6, columnHeader7, columnHeader8 });
            lvLog.Dock = DockStyle.Bottom;
            lvLog.Font = new Font("Segoe UI", 12F);
            lvLog.Location = new Point(0, 539);
            lvLog.Name = "lvLog";
            lvLog.Size = new Size(1378, 265);
            lvLog.TabIndex = 11;
            lvLog.UseCompatibleStateImageBehavior = false;
            lvLog.View = View.Details;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Time";
            columnHeader5.Width = 300;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Client IP";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 345;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Action";
            columnHeader7.TextAlign = HorizontalAlignment.Center;
            columnHeader7.Width = 365;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "Details";
            columnHeader8.TextAlign = HorizontalAlignment.Center;
            columnHeader8.Width = 365;
            // 
            // FormServer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1378, 804);
            Controls.Add(lvLog);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(label4);
            Controls.Add(lvShare);
            Controls.Add(tvShare);
            Controls.Add(lvAccount);
            Controls.Add(panel1);
            Name = "FormServer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Server";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox tbStatus;
        private Label label2;
        private Button btnStop;
        private Button btnStart;
        private Label label1;
        private TextBox tbPort;
        private ListView lvAccount;
        private TreeView tvShare;
        private ListView lvShare;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private Label label4;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSave;
        private ListView lvLog;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader10;
        private ColumnHeader columnHeader11;
    }
}
