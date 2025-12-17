namespace MiniFTP_Client
{
    partial class FormClient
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
            btnDiscn = new Button();
            btnConnect = new Button();
            tbPort = new TextBox();
            label4 = new Label();
            tbPass = new TextBox();
            label3 = new Label();
            tbUser = new TextBox();
            label2 = new Label();
            tbHost = new TextBox();
            label1 = new Label();
            tvRemoteSite = new TreeView();
            lvRemote = new ListView();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(btnDiscn);
            panel1.Controls.Add(btnConnect);
            panel1.Controls.Add(tbPort);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(tbPass);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(tbUser);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(tbHost);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(808, 132);
            panel1.TabIndex = 0;
            // 
            // btnDiscn
            // 
            btnDiscn.Font = new Font("Segoe UI", 10F);
            btnDiscn.Location = new Point(566, 75);
            btnDiscn.Name = "btnDiscn";
            btnDiscn.Size = new Size(154, 52);
            btnDiscn.TabIndex = 9;
            btnDiscn.Text = "DisConnect";
            btnDiscn.UseVisualStyleBackColor = true;
            btnDiscn.Click += btnDiscn_Click;
            // 
            // btnConnect
            // 
            btnConnect.Font = new Font("Segoe UI", 10F);
            btnConnect.Location = new Point(566, 14);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(154, 52);
            btnConnect.TabIndex = 8;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // tbPort
            // 
            tbPort.Location = new Point(85, 75);
            tbPort.Name = "tbPort";
            tbPort.Size = new Size(150, 31);
            tbPort.TabIndex = 7;
            tbPort.TextAlign = HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(22, 78);
            label4.Name = "label4";
            label4.Size = new Size(52, 28);
            label4.TabIndex = 6;
            label4.Text = "Port:";
            // 
            // tbPass
            // 
            tbPass.Location = new Point(337, 78);
            tbPass.Name = "tbPass";
            tbPass.PasswordChar = '*';
            tbPass.Size = new Size(150, 31);
            tbPass.TabIndex = 5;
            tbPass.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(274, 81);
            label3.Name = "label3";
            label3.Size = new Size(52, 28);
            label3.TabIndex = 4;
            label3.Text = "Pass:";
            // 
            // tbUser
            // 
            tbUser.Location = new Point(337, 23);
            tbUser.Name = "tbUser";
            tbUser.Size = new Size(150, 31);
            tbUser.TabIndex = 3;
            tbUser.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(274, 26);
            label2.Name = "label2";
            label2.Size = new Size(55, 28);
            label2.TabIndex = 2;
            label2.Text = "User:";
            // 
            // tbHost
            // 
            tbHost.Location = new Point(85, 23);
            tbHost.Name = "tbHost";
            tbHost.Size = new Size(150, 31);
            tbHost.TabIndex = 1;
            tbHost.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(22, 26);
            label1.Name = "label1";
            label1.Size = new Size(57, 28);
            label1.TabIndex = 0;
            label1.Text = "Host:";
            // 
            // tvRemoteSite
            // 
            tvRemoteSite.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tvRemoteSite.Font = new Font("Segoe UI", 10F);
            tvRemoteSite.Location = new Point(0, 138);
            tvRemoteSite.Name = "tvRemoteSite";
            tvRemoteSite.Size = new Size(808, 168);
            tvRemoteSite.TabIndex = 2;
            tvRemoteSite.BeforeExpand += tvRemoteSite_BeforeExpand;
            tvRemoteSite.AfterSelect += tvRemoteSite_AfterSelect;
            // 
            // lvRemote
            // 
            lvRemote.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvRemote.Columns.AddRange(new ColumnHeader[] { columnHeader4, columnHeader5, columnHeader6 });
            lvRemote.Font = new Font("Segoe UI", 10F);
            lvRemote.FullRowSelect = true;
            lvRemote.Location = new Point(0, 312);
            lvRemote.Name = "lvRemote";
            lvRemote.Size = new Size(808, 357);
            lvRemote.TabIndex = 4;
            lvRemote.UseCompatibleStateImageBehavior = false;
            lvRemote.View = View.Details;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Name";
            columnHeader4.Width = 300;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Size";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 200;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Modified";
            columnHeader6.TextAlign = HorizontalAlignment.Center;
            columnHeader6.Width = 300;
            // 
            // FormClient
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(808, 669);
            Controls.Add(lvRemote);
            Controls.Add(tvRemoteSite);
            Controls.Add(panel1);
            Name = "FormClient";
            Text = "Client";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox tbPass;
        private Label label3;
        private TextBox tbUser;
        private Label label2;
        private TextBox tbHost;
        private Button btnDiscn;
        private Button btnConnect;
        private TextBox tbPort;
        private Label label4;
        private TreeView tvRemoteSite;
        private ListView lvRemote;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
    }
}
