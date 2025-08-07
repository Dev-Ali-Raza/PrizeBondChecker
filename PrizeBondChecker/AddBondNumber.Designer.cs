namespace PrizeBondChecker
{
    partial class AddBondNumber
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddBondNumber));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.to = new System.Windows.Forms.TextBox();
            this.from = new System.Windows.Forms.TextBox();
            this.comboBox = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Add = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.richtextbox1 = new System.Windows.Forms.RichTextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.datagirdview = new System.Windows.Forms.DataGridView();
            this.Search = new System.Windows.Forms.ComboBox();
            this.Name = new System.Windows.Forms.TextBox();
            this.TotalCount = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.delete1 = new System.Windows.Forms.DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)(this.datagirdview)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 24);
            this.label1.TabIndex = 34;
            this.label1.Text = "Add Bond Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(12, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 24);
            this.label2.TabIndex = 35;
            this.label2.Text = "Name ";
            // 
            // to
            // 
            this.to.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.to.Location = new System.Drawing.Point(95, 200);
            this.to.Name = "to";
            this.to.Size = new System.Drawing.Size(189, 29);
            this.to.TabIndex = 4;
            this.to.KeyDown += new System.Windows.Forms.KeyEventHandler(this.to_KeyDown);
            this.to.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.to_KeyPress);
            // 
            // from
            // 
            this.from.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.from.Location = new System.Drawing.Point(95, 146);
            this.from.Name = "from";
            this.from.Size = new System.Drawing.Size(189, 29);
            this.from.TabIndex = 3;
            this.from.KeyDown += new System.Windows.Forms.KeyEventHandler(this.from_KeyDown);
            this.from.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.from_KeyPress);
            // 
            // comboBox
            // 
            this.comboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox.Items.AddRange(new object[] {
            "100",
            "200",
            "750",
            "1500",
            "7500",
            "15000",
            "25000",
            "40000"});
            this.comboBox.Location = new System.Drawing.Point(95, 94);
            this.comboBox.Name = "comboBox";
            this.comboBox.Size = new System.Drawing.Size(189, 32);
            this.comboBox.TabIndex = 2;
            this.comboBox.Text = "100";
            this.comboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox_KeyDown);
            this.comboBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBox_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 206);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 20);
            this.label7.TabIndex = 39;
            this.label7.Text = "TO";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 152);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 38;
            this.label5.Text = "FROM";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 20);
            this.label4.TabIndex = 37;
            this.label4.Text = "RS";
            // 
            // Add
            // 
            this.Add.BackColor = System.Drawing.Color.DarkTurquoise;
            this.Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add.ForeColor = System.Drawing.Color.White;
            this.Add.Location = new System.Drawing.Point(16, 399);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(126, 40);
            this.Add.TabIndex = 6;
            this.Add.Text = "Add";
            this.Add.UseVisualStyleBackColor = false;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // Delete
            // 
            this.Delete.BackColor = System.Drawing.Color.DarkTurquoise;
            this.Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Delete.ForeColor = System.Drawing.Color.White;
            this.Delete.Location = new System.Drawing.Point(166, 399);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(118, 40);
            this.Delete.TabIndex = 7;
            this.Delete.Text = "Delete";
            this.Delete.UseVisualStyleBackColor = false;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // richtextbox1
            // 
            this.richtextbox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.richtextbox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richtextbox1.Location = new System.Drawing.Point(16, 235);
            this.richtextbox1.Name = "richtextbox1";
            this.richtextbox1.Size = new System.Drawing.Size(268, 158);
            this.richtextbox1.TabIndex = 5;
            this.richtextbox1.Text = "";
            this.richtextbox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.richtextbox1_KeyDown);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.Items.AddRange(new object[] {
            "100",
            "200",
            "750",
            "1500",
            "7500",
            "15000",
            "25000",
            "40000"});
            this.comboBox1.Location = new System.Drawing.Point(644, 18);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(115, 32);
            this.comboBox1.TabIndex = 9;
            this.comboBox1.Text = "100";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.comboBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox1_KeyDown);
            this.comboBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBox1_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(586, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 24);
            this.label3.TabIndex = 48;
            this.label3.Text = "RS";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(339, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 24);
            this.label6.TabIndex = 46;
            this.label6.Text = "Name ";
            // 
            // datagirdview
            // 
            this.datagirdview.AllowUserToAddRows = false;
            this.datagirdview.AllowUserToDeleteRows = false;
            this.datagirdview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagirdview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.delete1});
            this.datagirdview.Location = new System.Drawing.Point(343, 65);
            this.datagirdview.Name = "datagirdview";
            this.datagirdview.ReadOnly = true;
            this.datagirdview.Size = new System.Drawing.Size(454, 343);
            this.datagirdview.TabIndex = 50;
            this.datagirdview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datagirdview_CellContentClick);
            this.datagirdview.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.datagirdview_MouseDoubleClick);
            // 
            // Search
            // 
            this.Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search.FormattingEnabled = true;
            this.Search.Location = new System.Drawing.Point(422, 18);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(135, 32);
            this.Search.TabIndex = 8;
            this.Search.SelectedIndexChanged += new System.EventHandler(this.Search_SelectedIndexChanged);
            // 
            // Name
            // 
            this.Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name.Location = new System.Drawing.Point(95, 47);
            this.Name.Name = "Name";
            this.Name.Size = new System.Drawing.Size(189, 29);
            this.Name.TabIndex = 1;
            this.Name.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Name_KeyDown_1);
            // 
            // TotalCount
            // 
            this.TotalCount.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TotalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalCount.ForeColor = System.Drawing.Color.Red;
            this.TotalCount.Location = new System.Drawing.Point(721, 413);
            this.TotalCount.Name = "TotalCount";
            this.TotalCount.ReadOnly = true;
            this.TotalCount.Size = new System.Drawing.Size(76, 29);
            this.TotalCount.TabIndex = 52;
            this.TotalCount.Text = "0";
            this.TotalCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(586, 419);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(129, 20);
            this.label8.TabIndex = 51;
            this.label8.Text = "TOTAL BOND :";
            // 
            // delete1
            // 
            this.delete1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.delete1.HeaderText = "";
            this.delete1.Image = ((System.Drawing.Image)(resources.GetObject("delete1.Image")));
            this.delete1.Name = "delete1";
            this.delete1.ReadOnly = true;
            this.delete1.Width = 5;
            // 
            // AddBondNumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(809, 451);
            this.Controls.Add(this.TotalCount);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Name);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.datagirdview);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.richtextbox1);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.to);
            this.Controls.Add(this.from);
            this.Controls.Add(this.comboBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            //this.Name = "AddBondNumber";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Bond Number";
            this.Load += new System.EventHandler(this.AddBondNumber_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AddBondNumber_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.AddBondNumber_KeyPress);
            ((System.ComponentModel.ISupportInitialize)(this.datagirdview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox to;
        private System.Windows.Forms.TextBox from;
        private System.Windows.Forms.ComboBox comboBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.Button Delete;
        private System.Windows.Forms.RichTextBox richtextbox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView datagirdview;
        private System.Windows.Forms.ComboBox Search;
        private new System.Windows.Forms.TextBox Name;
        private System.Windows.Forms.TextBox TotalCount;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridViewImageColumn delete1;
    }
}