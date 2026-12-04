namespace _048_GAZZINGAN_JHONMARWIN_FACT1
{
    partial class frmHome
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
            dgvstudents = new DataGridView();
            txtFname = new TextBox();
            txtLname = new TextBox();
            txtAddress = new TextBox();
            txtAge = new TextBox();
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            groupBox1 = new GroupBox();
            btnReload = new Button();
            btnVRU = new Button();
            btnSR = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvstudents).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvstudents
            // 
            dgvstudents.AllowUserToAddRows = false;
            dgvstudents.AllowUserToDeleteRows = false;
            dgvstudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvstudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvstudents.Location = new Point(12, 12);
            dgvstudents.MultiSelect = false;
            dgvstudents.Name = "dgvstudents";
            dgvstudents.ReadOnly = true;
            dgvstudents.RowHeadersVisible = false;
            dgvstudents.RowHeadersWidth = 51;
            dgvstudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvstudents.Size = new Size(445, 427);
            dgvstudents.TabIndex = 0;
            // 
            // txtFname
            // 
            txtFname.Location = new Point(490, 47);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(281, 27);
            txtFname.TabIndex = 1;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(490, 171);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(281, 27);
            txtLname.TabIndex = 2;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(490, 296);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(281, 27);
            txtAddress.TabIndex = 3;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(501, 393);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(72, 27);
            txtAge.TabIndex = 4;
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Location = new Point(24, 41);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(63, 24);
            rbMale.TabIndex = 5;
            rbMale.TabStop = true;
            rbMale.Text = "Male";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Location = new Point(164, 41);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(78, 24);
            rbFemale.TabIndex = 6;
            rbFemale.TabStop = true;
            rbFemale.Text = "Female";
            rbFemale.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbFemale);
            groupBox1.Controls.Add(rbMale);
            groupBox1.Location = new Point(474, 439);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(314, 85);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sex";
            // 
            // btnReload
            // 
            btnReload.Location = new Point(33, 585);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(123, 32);
            btnReload.TabIndex = 8;
            btnReload.Text = "Reload";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            // 
            // btnVRU
            // 
            btnVRU.Location = new Point(354, 585);
            btnVRU.Name = "btnVRU";
            btnVRU.Size = new Size(192, 32);
            btnVRU.TabIndex = 9;
            btnVRU.Text = "View record and Update";
            btnVRU.UseVisualStyleBackColor = true;
            btnVRU.Click += btnVRU_Click;
            // 
            // btnSR
            // 
            btnSR.Location = new Point(665, 585);
            btnSR.Name = "btnSR";
            btnSR.Size = new Size(123, 32);
            btnSR.TabIndex = 10;
            btnSR.Text = "Save record";
            btnSR.UseVisualStyleBackColor = true;
            btnSR.Click += btnSR_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(490, 24);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 11;
            label1.Text = "First Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(490, 148);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 12;
            label2.Text = "Last name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(490, 273);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 13;
            label3.Text = "Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(498, 370);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 14;
            label4.Text = "Age";
            // 
            // frmHome
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 639);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSR);
            Controls.Add(btnVRU);
            Controls.Add(btnReload);
            Controls.Add(groupBox1);
            Controls.Add(txtAge);
            Controls.Add(txtAddress);
            Controls.Add(txtLname);
            Controls.Add(txtFname);
            Controls.Add(dgvstudents);
            Name = "frmHome";
            Text = "frmHome";
            Load += frmHome_Load;
            ((System.ComponentModel.ISupportInitialize)dgvstudents).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvstudents;
        private TextBox txtFname;
        private TextBox txtLname;
        private TextBox txtAddress;
        private TextBox txtAge;
        private RadioButton rbMale;
        private RadioButton rbFemale;
        private GroupBox groupBox1;
        private Button btnReload;
        private Button btnVRU;
        private Button btnSR;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}