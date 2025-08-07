namespace PrizeBondChecker
{
    partial class MainPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainPage));
            this.ShowingcontinueWinning = new System.Windows.Forms.CheckBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.DrawNoFirst = new System.Windows.Forms.TextBox();
            this.DrawNoLast = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.comboBox = new System.Windows.Forms.ComboBox();
            this.from = new System.Windows.Forms.TextBox();
            this.to = new System.Windows.Forms.TextBox();
            this.count = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.TotalWinning = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.Save = new System.Windows.Forms.Button();
            this.TotalCount = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.RichBoxforPrint = new System.Windows.Forms.RichTextBox();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewDrawToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteDrawsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.panel2 = new System.Windows.Forms.Panel();
            this.show = new System.Windows.Forms.CheckBox();
            this.label13 = new System.Windows.Forms.Label();
            this.comboxCheck = new System.Windows.Forms.ComboBox();
            this.highlightlastdraw = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ShowingcontinueWinning
            // 
            this.ShowingcontinueWinning.AutoSize = true;
            this.ShowingcontinueWinning.Checked = true;
            this.ShowingcontinueWinning.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ShowingcontinueWinning.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShowingcontinueWinning.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShowingcontinueWinning.Location = new System.Drawing.Point(3, 6);
            this.ShowingcontinueWinning.Name = "ShowingcontinueWinning";
            this.ShowingcontinueWinning.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowingcontinueWinning.Size = new System.Drawing.Size(281, 27);
            this.ShowingcontinueWinning.TabIndex = 2;
            this.ShowingcontinueWinning.Text = "&Show Continue Winning Prize List";
            this.ShowingcontinueWinning.UseVisualStyleBackColor = true;
            this.ShowingcontinueWinning.CheckedChanged += new System.EventHandler(this.ShowingcontinueWinning_CheckedChanged);
            this.ShowingcontinueWinning.Paint += new System.Windows.Forms.PaintEventHandler(this.ShowingcontinueWinning_Paint);
            this.ShowingcontinueWinning.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ShowingcontinueWinning_KeyDown);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton1.Location = new System.Drawing.Point(333, 5);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(89, 27);
            this.radioButton1.TabIndex = 4;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "All Draw";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            this.radioButton1.Paint += new System.Windows.Forms.PaintEventHandler(this.radioButton1_Paint);
            this.radioButton1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radioButton1_KeyDown);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton2.Location = new System.Drawing.Point(461, 5);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(103, 27);
            this.radioButton2.TabIndex = 5;
            this.radioButton2.Text = "Last Draw";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            this.radioButton2.Paint += new System.Windows.Forms.PaintEventHandler(this.radioButton1_Paint);
            this.radioButton2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radioButton2_KeyDown);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton3.Location = new System.Drawing.Point(596, 5);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(135, 27);
            this.radioButton3.TabIndex = 6;
            this.radioButton3.Text = "Draw No From";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            this.radioButton3.Paint += new System.Windows.Forms.PaintEventHandler(this.radioButton1_Paint);
            this.radioButton3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radioButton3_KeyDown);
            // 
            // DrawNoFirst
            // 
            this.DrawNoFirst.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DrawNoFirst.Location = new System.Drawing.Point(762, 4);
            this.DrawNoFirst.Name = "DrawNoFirst";
            this.DrawNoFirst.Size = new System.Drawing.Size(80, 26);
            this.DrawNoFirst.TabIndex = 7;
            this.DrawNoFirst.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DrawNoFirst.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DrawNoFirst_KeyDown);
            this.DrawNoFirst.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DrawNoFirst_KeyPress);
            // 
            // DrawNoLast
            // 
            this.DrawNoLast.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DrawNoLast.Location = new System.Drawing.Point(925, 4);
            this.DrawNoLast.Name = "DrawNoLast";
            this.DrawNoLast.Size = new System.Drawing.Size(80, 26);
            this.DrawNoLast.TabIndex = 8;
            this.DrawNoLast.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.DrawNoLast.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DrawNoLast_KeyDown);
            this.DrawNoLast.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DrawNoLast_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(867, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 23);
            this.label1.TabIndex = 8;
            this.label1.Text = "To";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Control;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(87, 106);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(167, 22);
            this.textBox1.TabIndex = 2;
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(80, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(226, 24);
            this.label3.TabIndex = 12;
            this.label3.Text = "PRIZE BOND NUMBER";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Black;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(-1, 132);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(376, 32);
            this.panel3.TabIndex = 13;
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.Color.White;
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(0, 222);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(372, 413);
            this.richTextBox1.TabIndex = 14;
            this.richTextBox1.Text = "";
            this.richTextBox1.WordWrap = false;
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(38, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "RS";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(128, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "FROM";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(304, 167);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 20);
            this.label6.TabIndex = 17;
            this.label6.Text = "COUNT";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(243, 167);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 20);
            this.label7.TabIndex = 18;
            this.label7.Text = "TO";
            // 
            // comboBox
            // 
            this.comboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox.Items.AddRange(new object[] {
            "Rs100",
            "Rs200",
            "Rs750",
            "Rs1500",
            "Rs7500",
            "Rs15000",
            "Rs25000",
            "Rs40000"});
            this.comboBox.Location = new System.Drawing.Point(4, 191);
            this.comboBox.Name = "comboBox";
            this.comboBox.Size = new System.Drawing.Size(95, 26);
            this.comboBox.TabIndex = 25;
            this.comboBox.Text = "Rs100";
            this.comboBox.SelectedIndexChanged += new System.EventHandler(this.comboBox_SelectedIndexChanged);
            this.comboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox_KeyDown);
            this.comboBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboBox_KeyPress);
            this.comboBox.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.comboBox_PreviewKeyDown);
            // 
            // from
            // 
            this.from.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.from.Location = new System.Drawing.Point(105, 191);
            this.from.Name = "from";
            this.from.Size = new System.Drawing.Size(95, 26);
            this.from.TabIndex = 21;
            this.from.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.from.KeyDown += new System.Windows.Forms.KeyEventHandler(this.from_KeyDown);
            this.from.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.from_KeyPress);
            // 
            // to
            // 
            this.to.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.to.Location = new System.Drawing.Point(206, 191);
            this.to.Name = "to";
            this.to.Size = new System.Drawing.Size(95, 26);
            this.to.TabIndex = 20;
            this.to.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.to.KeyDown += new System.Windows.Forms.KeyEventHandler(this.to_KeyDown);
            this.to.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.to_KeyPress);
            // 
            // count
            // 
            this.count.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.count.Location = new System.Drawing.Point(307, 191);
            this.count.Name = "count";
            this.count.Size = new System.Drawing.Size(61, 26);
            this.count.TabIndex = 22;
            this.count.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.count.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.count_KeyPress);
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Location = new System.Drawing.Point(0, 668);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1351, 35);
            this.panel4.TabIndex = 23;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(389, 8);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(260, 18);
            this.label10.TabIndex = 29;
            this.label10.Text = "Contact Number  :  03127358583 ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(9, 8);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(297, 18);
            this.label9.TabIndex = 28;
            this.label9.Text = "Designed  &&  Developed by  :  Ali Raza";
            // 
            // panel5
            // 
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.Controls.Add(this.button2);
            this.panel5.Controls.Add(this.button1);
            this.panel5.Controls.Add(this.TotalWinning);
            this.panel5.Controls.Add(this.label12);
            this.panel5.Controls.Add(this.Save);
            this.panel5.Controls.Add(this.TotalCount);
            this.panel5.Controls.Add(this.label8);
            this.panel5.Location = new System.Drawing.Point(0, 636);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1351, 39);
            this.panel5.TabIndex = 24;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Bisque;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(814, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(104, 32);
            this.button2.TabIndex = 31;
            this.button2.Text = "&Add Bond";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Bisque;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(924, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(80, 32);
            this.button1.TabIndex = 30;
            this.button1.Text = "&Ignore";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TotalWinning
            // 
            this.TotalWinning.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TotalWinning.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalWinning.ForeColor = System.Drawing.Color.Red;
            this.TotalWinning.Location = new System.Drawing.Point(587, 3);
            this.TotalWinning.Name = "TotalWinning";
            this.TotalWinning.ReadOnly = true;
            this.TotalWinning.Size = new System.Drawing.Size(80, 29);
            this.TotalWinning.TabIndex = 29;
            this.TotalWinning.Text = "0";
            this.TotalWinning.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(373, 9);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(217, 20);
            this.label12.TabIndex = 28;
            this.label12.Text = "TOTAL WINNING BOND : ";
            // 
            // Save
            // 
            this.Save.BackColor = System.Drawing.Color.Bisque;
            this.Save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Save.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Save.ForeColor = System.Drawing.Color.Black;
            this.Save.Location = new System.Drawing.Point(726, 2);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(82, 32);
            this.Save.TabIndex = 26;
            this.Save.Text = "Save &Result";
            this.Save.UseVisualStyleBackColor = false;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // TotalCount
            // 
            this.TotalCount.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TotalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalCount.ForeColor = System.Drawing.Color.Red;
            this.TotalCount.Location = new System.Drawing.Point(287, 3);
            this.TotalCount.Name = "TotalCount";
            this.TotalCount.ReadOnly = true;
            this.TotalCount.Size = new System.Drawing.Size(80, 29);
            this.TotalCount.TabIndex = 25;
            this.TotalCount.Text = "0";
            this.TotalCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(288, 20);
            this.label8.TabIndex = 11;
            this.label8.Text = "NO OF CHECKING PRIZE BOND : ";
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeColumns = false;
            this.dataGridView.AllowUserToResizeRows = false;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView.Location = new System.Drawing.Point(372, 101);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(648, 363);
            this.dataGridView.TabIndex = 25;
            this.dataGridView.ColumnStateChanged += new System.Windows.Forms.DataGridViewColumnStateChangedEventHandler(this.dataGridView_ColumnStateChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(11, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 24);
            this.label2.TabIndex = 10;
            this.label2.Text = "Name : ";
            // 
            // RichBoxforPrint
            // 
            this.RichBoxforPrint.Location = new System.Drawing.Point(0, 223);
            this.RichBoxforPrint.Name = "RichBoxforPrint";
            this.RichBoxforPrint.Size = new System.Drawing.Size(368, 325);
            this.RichBoxforPrint.TabIndex = 50;
            this.RichBoxforPrint.Text = "";
            this.RichBoxforPrint.Visible = false;
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewDrawToolStripMenuItem,
            this.deleteDrawsToolStripMenuItem});
            this.toolsToolStripMenuItem.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(58, 26);
            this.toolsToolStripMenuItem.Text = "Tool";
            // 
            // addNewDrawToolStripMenuItem
            // 
            this.addNewDrawToolStripMenuItem.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addNewDrawToolStripMenuItem.Name = "addNewDrawToolStripMenuItem";
            this.addNewDrawToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.addNewDrawToolStripMenuItem.Text = "Add New Draw";
            this.addNewDrawToolStripMenuItem.Click += new System.EventHandler(this.addNewDrawToolStripMenuItem_Click);
            // 
            // deleteDrawsToolStripMenuItem
            // 
            this.deleteDrawsToolStripMenuItem.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteDrawsToolStripMenuItem.Name = "deleteDrawsToolStripMenuItem";
            this.deleteDrawsToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.deleteDrawsToolStripMenuItem.Text = "Delete Draws";
            this.deleteDrawsToolStripMenuItem.Click += new System.EventHandler(this.deleteDrawsToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1020, 30);
            this.menuStrip1.TabIndex = 28;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.show);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.comboxCheck);
            this.panel2.Controls.Add(this.highlightlastdraw);
            this.panel2.Controls.Add(this.radioButton2);
            this.panel2.Controls.Add(this.radioButton1);
            this.panel2.Controls.Add(this.radioButton3);
            this.panel2.Controls.Add(this.DrawNoFirst);
            this.panel2.Controls.Add(this.DrawNoLast);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.ShowingcontinueWinning);
            this.panel2.Location = new System.Drawing.Point(0, 30);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1020, 71);
            this.panel2.TabIndex = 29;
            // 
            // show
            // 
            this.show.AutoSize = true;
            this.show.Checked = true;
            this.show.CheckState = System.Windows.Forms.CheckState.Checked;
            this.show.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.show.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.show.Location = new System.Drawing.Point(333, 34);
            this.show.Name = "show";
            this.show.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.show.Size = new System.Drawing.Size(187, 27);
            this.show.TabIndex = 32;
            this.show.Text = "Showing Your Bonds";
            this.show.UseVisualStyleBackColor = true;
            this.show.CheckedChanged += new System.EventHandler(this.show_CheckedChanged);
            this.show.Paint += new System.Windows.Forms.PaintEventHandler(this.show_Paint);
            this.show.KeyDown += new System.Windows.Forms.KeyEventHandler(this.show_KeyDown);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(592, 38);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(115, 23);
            this.label13.TabIndex = 31;
            this.label13.Text = "Check Upto  : ";
            // 
            // comboxCheck
            // 
            this.comboxCheck.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.comboxCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboxCheck.Items.AddRange(new object[] {
            "1 - Open",
            "2 - Akra",
            "3 - Ring",
            "4 - Serial",
            "5 - 10 Bond Check",
            "6 - Single Bond"});
            this.comboxCheck.Location = new System.Drawing.Point(713, 37);
            this.comboxCheck.Name = "comboxCheck";
            this.comboxCheck.Size = new System.Drawing.Size(131, 24);
            this.comboxCheck.TabIndex = 9;
            this.comboxCheck.Text = "1 - Open";
            this.comboxCheck.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboxCheck_KeyDown);
            this.comboxCheck.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.comboxCheck_KeyPress);
            // 
            // highlightlastdraw
            // 
            this.highlightlastdraw.AutoSize = true;
            this.highlightlastdraw.Checked = true;
            this.highlightlastdraw.CheckState = System.Windows.Forms.CheckState.Checked;
            this.highlightlastdraw.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.highlightlastdraw.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.highlightlastdraw.Location = new System.Drawing.Point(3, 34);
            this.highlightlastdraw.Name = "highlightlastdraw";
            this.highlightlastdraw.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.highlightlastdraw.Size = new System.Drawing.Size(174, 27);
            this.highlightlastdraw.TabIndex = 3;
            this.highlightlastdraw.Text = "Highlight Last Draw";
            this.highlightlastdraw.UseVisualStyleBackColor = true;
            this.highlightlastdraw.CheckedChanged += new System.EventHandler(this.highlightlastdraw_CheckedChanged);
            this.highlightlastdraw.Paint += new System.Windows.Forms.PaintEventHandler(this.highlightlastdraw_Paint);
            this.highlightlastdraw.KeyDown += new System.Windows.Forms.KeyEventHandler(this.highlightlastdraw_KeyDown);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Location = new System.Drawing.Point(372, 462);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(648, 173);
            this.dataGridView1.TabIndex = 51;
            // 
            // MainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 701);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.RichBoxforPrint);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.count);
            this.Controls.Add(this.to);
            this.Controls.Add(this.from);
            this.Controls.Add(this.comboBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PRIZE BOND CHECKER";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainPage_FormClosing);
            this.Load += new System.EventHandler(this.MainPage_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox ShowingcontinueWinning;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.TextBox DrawNoFirst;
        private System.Windows.Forms.TextBox DrawNoLast;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBox;
        private System.Windows.Forms.TextBox from;
        private System.Windows.Forms.TextBox to;
        private System.Windows.Forms.TextBox count;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.TextBox TotalCount;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox RichBoxforPrint;
        private System.Windows.Forms.TextBox TotalWinning;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewDrawToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteDrawsToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox comboxCheck;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.CheckBox show;
        private System.Windows.Forms.CheckBox highlightlastdraw;
        private System.Windows.Forms.Button button2;
    }
}

