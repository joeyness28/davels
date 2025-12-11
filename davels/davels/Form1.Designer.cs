namespace davels
{
    partial class Form1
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label9 = new Label();
            txtName = new TextBox();
            txtAge = new TextBox();
            label12 = new Label();
            txtAddress = new TextBox();
            txtContact = new TextBox();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtGender = new TextBox();
            label2 = new Label();
            txtDiagnosis = new TextBox();
            txtId = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 78);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Name";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(258, 105);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Gender";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(271, 67);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 4;
            label5.Text = "Age";
            label5.Click += label5_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(254, 146);
            label9.Name = "label9";
            label9.Size = new Size(49, 15);
            label9.TabIndex = 9;
            label9.Text = "Address";
            label9.Click += label9_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(98, 78);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 10;
            txtName.TextChanged += textBox2_TextChanged;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(319, 67);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 13;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(12, 154);
            label12.Name = "label12";
            label12.Size = new Size(56, 15);
            label12.TabIndex = 17;
            label12.Text = "Contact#";
            label12.Click += label12_Click;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(319, 143);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(100, 23);
            txtAddress.TabIndex = 18;
            // 
            // txtContact
            // 
            txtContact.BackColor = Color.Cornsilk;
            txtContact.Location = new Point(98, 146);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(100, 23);
            txtContact.TabIndex = 20;
            txtContact.TextChanged += textBox9_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(212, 19);
            label7.Name = "label7";
            label7.Size = new Size(207, 15);
            label7.TabIndex = 21;
            label7.Text = "Heaven Hospital Patient Records";
            label7.Click += label7_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(28, 195);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(700, 172);
            dataGridView1.TabIndex = 22;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(147, 394);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 23;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(316, 394);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 24;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(463, 394);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 25;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtGender
            // 
            txtGender.Location = new Point(319, 106);
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(100, 23);
            txtGender.TabIndex = 31;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 114);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 33;
            label2.Text = "Diagnosis";
            // 
            // txtDiagnosis
            // 
            txtDiagnosis.Location = new Point(98, 114);
            txtDiagnosis.Name = "txtDiagnosis";
            txtDiagnosis.Size = new Size(100, 23);
            txtDiagnosis.TabIndex = 34;
            // 
            // txtId
            // 
            txtId.Location = new Point(98, 39);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 36;
            txtId.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 35;
            label1.Text = "Name";
            label1.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(txtId);
            Controls.Add(label1);
            Controls.Add(txtDiagnosis);
            Controls.Add(label2);
            Controls.Add(txtGender);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(label7);
            Controls.Add(txtContact);
            Controls.Add(txtAddress);
            Controls.Add(label12);
            Controls.Add(txtAge);
            Controls.Add(txtName);
            Controls.Add(label9);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label9;
        private TextBox txtName;
        private TextBox txtAge;
        private Label label12;
        private TextBox txtAddress;
        private TextBox txtContact;
        private Label label7;
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtGender;
        private Label label2;
        private TextBox txtDiagnosis;
        private TextBox txtId;
        private Label label1;
    }
}
