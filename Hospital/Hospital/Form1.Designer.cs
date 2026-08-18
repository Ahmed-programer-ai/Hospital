namespace Hospital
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
            dataGridView1 = new DataGridView();
            button1 = new Button();
            txtID = new TextBox();
            txtName = new TextBox();
            txtDisease = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button2 = new Button();
            button3 = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtUDisease = new TextBox();
            txtUName = new TextBox();
            txtUID = new TextBox();
            label7 = new Label();
            txtDID = new TextBox();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(128, 64, 0);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.GridColor = Color.White;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(460, 216);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 64, 0);
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(343, 224);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(117, 46);
            button1.TabIndex = 1;
            button1.Text = "Show";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtID
            // 
            txtID.BackColor = Color.FromArgb(128, 64, 0);
            txtID.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            txtID.ForeColor = Color.White;
            txtID.Location = new Point(751, 12);
            txtID.Name = "txtID";
            txtID.Size = new Size(248, 38);
            txtID.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(128, 64, 0);
            txtName.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            txtName.ForeColor = Color.White;
            txtName.Location = new Point(751, 55);
            txtName.Name = "txtName";
            txtName.Size = new Size(248, 38);
            txtName.TabIndex = 3;
            // 
            // txtDisease
            // 
            txtDisease.BackColor = Color.FromArgb(128, 64, 0);
            txtDisease.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            txtDisease.ForeColor = Color.White;
            txtDisease.Location = new Point(751, 99);
            txtDisease.Name = "txtDisease";
            txtDisease.Size = new Size(248, 38);
            txtDisease.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label1.Location = new Point(624, 12);
            label1.Name = "label1";
            label1.Size = new Size(121, 31);
            label1.TabIndex = 5;
            label1.Text = "Patient_id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label2.Location = new Point(624, 62);
            label2.Name = "label2";
            label2.Size = new Size(77, 31);
            label2.TabIndex = 6;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label3.Location = new Point(624, 106);
            label3.Name = "label3";
            label3.Size = new Size(94, 31);
            label3.TabIndex = 7;
            label3.Text = "Disease";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 64, 0);
            button2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(882, 144);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(117, 46);
            button2.TabIndex = 8;
            button2.Text = "Add";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(128, 64, 0);
            button3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(882, 356);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(117, 46);
            button3.TabIndex = 15;
            button3.Text = "Update";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label4.Location = new Point(624, 318);
            label4.Name = "label4";
            label4.Size = new Size(94, 31);
            label4.TabIndex = 14;
            label4.Text = "Disease";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label5.Location = new Point(624, 274);
            label5.Name = "label5";
            label5.Size = new Size(77, 31);
            label5.TabIndex = 13;
            label5.Text = "Name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label6.Location = new Point(624, 224);
            label6.Name = "label6";
            label6.Size = new Size(121, 31);
            label6.TabIndex = 12;
            label6.Text = "Patient_id";
            // 
            // txtUDisease
            // 
            txtUDisease.BackColor = Color.FromArgb(128, 64, 0);
            txtUDisease.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            txtUDisease.ForeColor = Color.White;
            txtUDisease.Location = new Point(751, 311);
            txtUDisease.Name = "txtUDisease";
            txtUDisease.Size = new Size(248, 38);
            txtUDisease.TabIndex = 11;
            // 
            // txtUName
            // 
            txtUName.BackColor = Color.FromArgb(128, 64, 0);
            txtUName.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            txtUName.ForeColor = Color.White;
            txtUName.Location = new Point(751, 267);
            txtUName.Name = "txtUName";
            txtUName.Size = new Size(248, 38);
            txtUName.TabIndex = 10;
            // 
            // txtUID
            // 
            txtUID.BackColor = Color.FromArgb(128, 64, 0);
            txtUID.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            txtUID.ForeColor = Color.White;
            txtUID.Location = new Point(751, 224);
            txtUID.Name = "txtUID";
            txtUID.Size = new Size(248, 38);
            txtUID.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label7.Location = new Point(624, 438);
            label7.Name = "label7";
            label7.Size = new Size(121, 31);
            label7.TabIndex = 17;
            label7.Text = "Patient_id";
            // 
            // txtDID
            // 
            txtDID.BackColor = Color.FromArgb(128, 64, 0);
            txtDID.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            txtDID.ForeColor = Color.White;
            txtDID.Location = new Point(751, 431);
            txtDID.Name = "txtDID";
            txtDID.Size = new Size(248, 38);
            txtDID.TabIndex = 16;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(128, 64, 0);
            button4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(882, 476);
            button4.Margin = new Padding(4);
            button4.Name = "button4";
            button4.Size = new Size(117, 46);
            button4.TabIndex = 18;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(1000, 531);
            Controls.Add(button4);
            Controls.Add(label7);
            Controls.Add(txtDID);
            Controls.Add(button3);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(txtUDisease);
            Controls.Add(txtUName);
            Controls.Add(txtUID);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtDisease);
            Controls.Add(txtName);
            Controls.Add(txtID);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.Black;
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Hospital";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private TextBox txtID;
        private TextBox txtName;
        private TextBox txtDisease;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button2;
        private Button button3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtUDisease;
        private TextBox txtUName;
        private TextBox txtUID;
        private Label label7;
        private TextBox txtDID;
        private Button button4;
    }
}
