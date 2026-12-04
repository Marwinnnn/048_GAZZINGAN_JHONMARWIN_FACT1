namespace _048_GAZZINGAN_JHONMARWIN_FACT1
{
    partial class frmUpdate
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
            txtAge = new TextBox();
            txtLast = new TextBox();
            txtFirst = new TextBox();
            txtID = new TextBox();
            txtAddress = new TextBox();
            groupBox1 = new GroupBox();
            rbFemale = new RadioButton();
            rbMale = new RadioButton();
            btnSR = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtFname = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtAge
            // 
            txtAge.Location = new Point(45, 373);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(72, 27);
            txtAge.TabIndex = 8;
            txtAge.TextChanged += txtAge_TextChanged;
            // 
            // txtLast
            // 
            txtLast.Location = new Point(45, 210);
            txtLast.Name = "txtLast";
            txtLast.Size = new Size(281, 27);
            txtLast.TabIndex = 7;
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(45, 121);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(281, 27);
            txtFirst.TabIndex = 6;
            // 
            // txtID
            // 
            txtID.Location = new Point(45, 41);
            txtID.Name = "txtID";
            txtID.Size = new Size(281, 27);
            txtID.TabIndex = 5;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(45, 289);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(281, 27);
            txtAddress.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbFemale);
            groupBox1.Controls.Add(rbMale);
            groupBox1.Location = new Point(45, 456);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(314, 85);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sex";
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
            // btnSR
            // 
            btnSR.Location = new Point(236, 605);
            btnSR.Name = "btnSR";
            btnSR.Size = new Size(123, 32);
            btnSR.TabIndex = 11;
            btnSR.Text = "Save record";
            btnSR.UseVisualStyleBackColor = true;
            btnSR.Click += btnSR_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 350);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 18;
            label4.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 266);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 17;
            label3.Text = "Address";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 187);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 16;
            label2.Text = "Last name";
            // 
            // txtFname
            // 
            txtFname.AutoSize = true;
            txtFname.Location = new Point(45, 98);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(80, 20);
            txtFname.TabIndex = 15;
            txtFname.Text = "First Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 18);
            label5.Name = "label5";
            label5.Size = new Size(22, 20);
            label5.TabIndex = 19;
            label5.Text = "id";
            // 
            // frmUpdate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 668);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtFname);
            Controls.Add(btnSR);
            Controls.Add(groupBox1);
            Controls.Add(txtAddress);
            Controls.Add(txtAge);
            Controls.Add(txtLast);
            Controls.Add(txtFirst);
            Controls.Add(txtID);
            Name = "frmUpdate";
            Text = "frmUpdate";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAge;
        private TextBox txtLast;
        private TextBox txtFirst;
        private TextBox txtID;
        private TextBox txtAddress;
        private GroupBox groupBox1;
        private RadioButton rbFemale;
        private RadioButton rbMale;
        private Button btnSR;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label txtFname;
        private Label label5;
    }
}