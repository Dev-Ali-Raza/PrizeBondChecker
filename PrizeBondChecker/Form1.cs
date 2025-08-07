using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Media;
using System.Text.RegularExpressions;

namespace PrizeBondChecker
{
    public partial class MainPage : Form
    {

        String cs = ConfigurationManager.ConnectionStrings["MYCON"].ConnectionString;
        public MainPage()
        {
            InitializeComponent();
        }

        private void MainPage_Load(object sender, EventArgs e)
        {

        }

        private void comboBox_KeyDown(object sender, KeyEventArgs e)
        {
           

            if (comboBox.SelectedIndex == 1 || comboBox.SelectedIndex == 2 || comboBox.SelectedIndex == 4 || comboBox.SelectedIndex == 6 || comboBox.SelectedIndex == 7)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox.SelectedIndex = 0;
                }
            }
            else if (comboBox.SelectedIndex == 0)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox.SelectedIndex = 3;
                }
            }
            else if (comboBox.SelectedIndex == 3)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox.SelectedIndex = 5;
                }
            }
            else if (comboBox.SelectedIndex == 5)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox.SelectedIndex = 0;
                }
            }
            if (comboBox.SelectedIndex == 0 || comboBox.SelectedIndex == 3 || comboBox.SelectedIndex == 4 || comboBox.SelectedIndex == 5 || comboBox.SelectedIndex == 7)
            {
                if (e.KeyCode == Keys.NumPad2 || e.KeyCode == Keys.F2)
                {
                    comboBox.SelectedIndex = 1;
                }
            }
            else if (comboBox.SelectedIndex == 1)
            {
                if (e.KeyCode == Keys.NumPad2 || e.KeyCode == Keys.F2)
                {
                    comboBox.SelectedIndex = 6;
                }
            }
            else if (comboBox.SelectedIndex == 6)
            {
                if (e.KeyCode == Keys.NumPad2 || e.KeyCode == Keys.F2)
                {
                    comboBox.SelectedIndex = 1;
                }
            }

            if (comboBox.SelectedIndex == 0 || comboBox.SelectedIndex == 1 || comboBox.SelectedIndex == 3 || comboBox.SelectedIndex == 5 || comboBox.SelectedIndex == 6 || comboBox.SelectedIndex == 7)
            {
                if (e.KeyCode == Keys.NumPad7 || e.KeyCode == Keys.F3)
                {
                    comboBox.SelectedIndex = 2;
                }
            }
            else if (comboBox.SelectedIndex == 2)
            {
                if (e.KeyCode == Keys.NumPad7 || e.KeyCode == Keys.F3)
                {
                    comboBox.SelectedIndex = 4;
                }
            }
            else if (comboBox.SelectedIndex == 4)
            {
                if (e.KeyCode == Keys.NumPad7 || e.KeyCode == Keys.F3)
                {
                    comboBox.SelectedIndex = 2;
                }
            }

            if (comboBox.SelectedIndex == 0 || comboBox.SelectedIndex == 1 || comboBox.SelectedIndex == 2 || comboBox.SelectedIndex == 3 || comboBox.SelectedIndex == 4 || comboBox.SelectedIndex == 5 || comboBox.SelectedIndex == 6)
            {
                if (e.KeyCode == Keys.NumPad4 || e.KeyCode == Keys.F4)
                {
                    comboBox.SelectedIndex = 7;
                    e.Handled = true;
                }
            }
           
            if (e.KeyCode == Keys.Enter)
            {
                from.Focus();
                comboBox.Enabled = false;
              
            }
        }

        private void from_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (comboxCheck.Text == "1 - Open")
                {
                    if(from.Text != "")
                    {
                        to.Clear();
                        string a = from.Text;
                        to.Text = to.Text + a;
                        to.SelectionStart = 6;
                        to.Focus();
                    }
                    
                }
                else if (comboxCheck.Text == "2 - Akra" && from.Text != "")
                {
                    if (from.Text.Count() == 1)
                    {
                        MessageBox.Show("Write Valid Input");

                    }
                    else
                    {
                        to.Clear();
                        string a = from.Text;
                        to.Text = to.Text + a;
                        to.SelectionStart = 6;
                        to.Focus();
                    }

                }
                else if (comboxCheck.Text == "3 - Ring" && from.Text != "")
                {
                    if (from.Text.Count() == 1 || from.Text.Count() == 2)
                    {
                        MessageBox.Show("Write Valid Input");

                    }
                    else
                    {
                        to.Clear();
                        string a = from.Text;
                        to.Text = to.Text + a;
                        to.SelectionStart = 6;
                        to.Focus();
                    }

                }
                else if (comboxCheck.Text == "4 - Serial" && from.Text != "")
                {
                    if (from.Text.Count() == 1 || from.Text.Count() == 2 || from.Text.Count() == 3)
                    {
                        MessageBox.Show("Write Valid Input");

                    }
                    else
                    {
                        to.Clear();
                        string a = from.Text;
                        to.Text = to.Text + a;
                        to.SelectionStart = 6;
                        to.Focus();
                    }

                }
                else if (comboxCheck.Text == "5 - 10 Bond Check" && from.Text != "")
                {
                    if (from.Text.Count() == 1 || from.Text.Count() == 2 || from.Text.Count() == 3 || from.Text.Count() == 4)
                    {
                        MessageBox.Show("Write Valid Input");

                    }
                    else
                    {
                        to.Clear();
                        string a = from.Text;
                        to.Text = to.Text + a;
                        to.SelectionStart = 6;
                        to.Focus();
                    }

                }
                else if (comboxCheck.Text == "6 - Single Bond" && from.Text != "")
                {
                    if (from.Text.Count() == 1 || from.Text.Count() == 2 || from.Text.Count() == 3 || from.Text.Count() == 4 || from.Text.Count() == 5)
                    {
                        MessageBox.Show("Write Valid Input");

                    }
                   
                   
                    else
                    {
                        to.Clear();
                        string a = from.Text;
                        to.Text = to.Text + a;
                        to.SelectionStart = 6;
                        to.Focus();
                    }

                }

                e.SuppressKeyPress = true;
            }
        }

        private void to_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {

                if (from.Text != "" && to.Text != "")
                {
                    string x = from.Text;
                    string y = to.Text;
                    int b1 = int.Parse(y);
                    if (comboxCheck.Text == "1 - Open")
                    {
                        if (x.Count() == 1)
                        {
                            x = x + "00001";
                            int a1 = int.Parse(x);
                            if (from.Text == "9")
                            {
                                b1 = a1 + 99998;
                            }
                            else
                            {
                                b1 = a1 + 99999;
                            }

                        }

                        else if (x.Count() == 2)
                        {
                            x = x + "0001";
                            int a1 = int.Parse(x);

                            if (from.Text == "99")
                            {
                                b1 = a1 + 9998;
                            }
                            else
                            {
                                b1 = a1 + 9999;
                            }

                            

                        }
                        else if (x.Count() == 3)
                        {
                            x = x + "001";
                            int a1 = int.Parse(x);

                            if (from.Text == "999")
                            {
                                b1 = a1 + 998;
                            }
                            else
                            {
                                b1 = a1 + 999;
                            }

                        }
                        else if (x.Count() == 4)
                        {
                            x = x + "01";
                            int a1 = int.Parse(x);

                            if (from.Text == "9999")
                            {
                                b1 = a1 + 98;
                            }
                            else
                            {
                                b1 = a1 + 99;
                            }

                        }
                        else if (x.Count() == 5)
                        {
                            x = x + "1";
                            int a1 = int.Parse(x);

                            if (from.Text == "99999")
                            {
                                b1 = a1 + 8;
                            }
                            else
                            {
                                b1 = a1 + 9;
                            }

                        }
                        else if (x.Count() == 6)
                        {
                           int a1 = int.Parse(x);
                        }

                    }
                    else if (comboxCheck.Text == "2 - Akra")
                    {
                      
                          if (x.Count() == 2)
                        {
                            x = x + "0001";
                            int a1 = int.Parse(x);

                            if (from.Text == "99")
                            {
                                b1 = a1 + 9998;
                            }
                            else
                            {
                                b1 = a1 + 9999;
                            }



                        }
                        else if (x.Count() == 3)
                        {
                            x = x + "001";
                            int a1 = int.Parse(x);

                            if (from.Text == "999")
                            {
                                b1 = a1 + 998;
                            }
                            else
                            {
                                b1 = a1 + 999;
                            }

                        }
                        else if (x.Count() == 4)
                        {
                            x = x + "01";
                            int a1 = int.Parse(x);

                            if (from.Text == "9999")
                            {
                                b1 = a1 + 98;
                            }
                            else
                            {
                                b1 = a1 + 99;
                            }

                        }
                        else if (x.Count() == 5)
                        {
                            x = x + "1";
                            int a1 = int.Parse(x);

                            if (from.Text == "99999")
                            {
                                b1 = a1 + 8;
                            }
                            else
                            {
                                b1 = a1 + 9;
                            }

                        }
                        else if (x.Count() == 6)
                        {
                            int a1 = int.Parse(x);
                        }

                    }
                    else if (comboxCheck.Text == "3 - Ring")
                    {
                       if (x.Count() == 3)
                        {
                            x = x + "001";
                            int a1 = int.Parse(x);

                            if (from.Text == "999")
                            {
                                b1 = a1 + 998;
                            }
                            else
                            {
                                b1 = a1 + 999;
                            }

                        }
                        else if (x.Count() == 4)
                        {
                            x = x + "01";
                            int a1 = int.Parse(x);

                            if (from.Text == "9999")
                            {
                                b1 = a1 + 98;
                            }
                            else
                            {
                                b1 = a1 + 99;
                            }

                        }
                        else if (x.Count() == 5)
                        {
                            x = x + "1";
                            int a1 = int.Parse(x);

                            if (from.Text == "99999")
                            {
                                b1 = a1 + 8;
                            }
                            else
                            {
                                b1 = a1 + 9;
                            }

                        }
                        else if (x.Count() == 6)
                        {
                            int a1 = int.Parse(x);
                        }

                    }
                    else if (comboxCheck.Text == "4 - Serial")
                    {

                        if (x.Count() == 4)
                        {
                            x = x + "01";
                            int a1 = int.Parse(x);

                            if (from.Text == "9999")
                            {
                                b1 = a1 + 98;
                            }
                            else
                            {
                                b1 = a1 + 99;
                            }

                        }
                        else if (x.Count() == 5)
                        {
                            x = x + "1";
                            int a1 = int.Parse(x);

                            if (from.Text == "99999")
                            {
                                b1 = a1 + 8;
                            }
                            else
                            {
                                b1 = a1 + 9;
                            }

                        }
                        else if (x.Count() == 6)
                        {
                            int a1 = int.Parse(x);
                        }

                    }
                    else if (comboxCheck.Text == "5 - 10 Bond Check")
                    {
                        if (x.Count() == 5)
                        {
                            x = x + "1";
                            int a1 = int.Parse(x);


                            b1 = a1 + 9;

                        }
                        else if (x.Count() == 6)
                        {

                            int a1 = int.Parse(x);


                            

                        }

                    }
                    else if (comboxCheck.Text == "6 - Single Bond")
                    {

                    
                        if (x.Count() == 6)
                        {

                            int a1 = int.Parse(x);


                            b1 = a1;

                        }

                    }
            

                int a = int.Parse(x);

                string b2 = pad_an_int(b1,6);
                    int b = int.Parse(b2);
            


                if (a > b)
                {
                    MessageBox.Show("Please Write Smaller Number on First Text Bar");
                }
            

            else
            {
                int index = 0;
                for (
                    int id = 0; id <= richTextBox1.Lines.Length - 1; id++)
                {
                    index = id;
                }

                int c = b - a + 1;
                count.Text = count.Text + c.ToString();
                richTextBox1.Text = richTextBox1.Text + comboBox.Text + "\t  " + x + "\t  " + b2 + "\t  " + count.Text + "\t     " + " \n";


                richTextBox1.SelectAll();
                richTextBox1.SelectionBackColor = richTextBox1.BackColor;
                var lines = richTextBox1.Lines;
                if (index < 0 || index >= lines.Length)
                    return;
                var start = richTextBox1.GetFirstCharIndexFromLine(index);  // Get the 1st char index of the appended text
                var length = lines[index].Length;
                richTextBox1.Select(start, length);                 // Select from there to the end
                richTextBox1.SelectionBackColor = Color.LightBlue;



                int d = int.Parse(count.Text);
                int f = int.Parse(TotalCount.Text);

                int g = d + f;

                TotalCount.Text = g.ToString();
                RichBoxforPrint.Text =   x + " " + b2 + "\n" + RichBoxforPrint.Text;

                if (radioButton1.Checked == true)
                {
                    if (ShowingcontinueWinning.Checked == false)
                    {
                                if (highlightlastdraw.Checked == true)
                                {
                                    SqlConnection con = new SqlConnection(cs);
                                    string[] Num = RichBoxforPrint.Lines[0].Split(' ');
                                    Array.Resize(ref Num, Num.Length);
                                    string n = Num[0];
                                    String p = Num[1];
                                    string query = "select * from  " + comboBox.Text + " where NUMBER Between '" + n + "' AND '" + p + "%' Order By Draw ASC ";
                                    string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + "";
                                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                    SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                                    DataTable dt = new DataTable();
                                    DataTable dt1 = new DataTable();
                                    sda.Fill(dt);
                                    sda1.Fill(dt1);
                                    string field = dt1.Rows[0]["DRAW"].ToString();
                                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                    dataGridView.DataSource = dt;
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["DRAW"].Value.ToString() == field)
                                        {
                                            row.DefaultCellStyle.BackColor = Color.Red;
                                            row.DefaultCellStyle.ForeColor = Color.White;
                                        }
                                    }
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                        {
                                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                                        }
                                    }
                                    dataGridView.AllowUserToAddRows = false;
                                    int d1 = dataGridView.RowCount;
                                    TotalWinning.Text = d1.ToString();
                                    RichBoxforPrint.Clear();
                                    con.Close();
                                    string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                    if (show.Checked == true)
                                    {
                                        string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                        SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                        DataTable dt2 = new DataTable();
                                        dt2.Clear();
                                        sda2.Fill(dt2);
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;

                                    }
                                    /**   DataTable dt3 = new DataTable();
                                    

                                     dt3.Columns.Add("NAME");
                                     dt3.Columns.Add("NUMBER");
                                     dt3.Columns.Add("RUPEES");


                                     for (int it = 0; it < dt.Rows.Count; it++)
                                     {
                                         for (int it1 = 0; it1 < dt2.Rows.Count; it1++)
                                         {
                                             if (dt.Rows[it]["NUMBER"].ToString() == dt2.Rows[it1]["NUMBER"] + "\t".ToString() || dt.Rows[it]["NUMBER"].ToString() == dt2.Rows[it1]["NUMBER"].ToString())
                                             {
                                                 dt3.Rows.Add(dt2.Rows[it1].ItemArray);
                                             }
                                         }
                                     }**/


                                }
                                else
                                {
                                    SqlConnection con = new SqlConnection(cs);
                                    string[] Num = RichBoxforPrint.Lines[0].Split(' ');
                                    Array.Resize(ref Num, Num.Length);
                                    string n = Num[0];
                                    String p = Num[1];
                                    string query = "select * from  " + comboBox.Text + " where NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                    DataTable dt = new DataTable();
                                    sda.Fill(dt);
                                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                    dataGridView.DataSource = dt;
                                    dataGridView.AllowUserToAddRows = false;
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                        {
                                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                                        }
                                    }
                                    int d1 = dataGridView.RowCount;
                                    TotalWinning.Text = d1.ToString();
                                    RichBoxforPrint.Clear();
                                    con.Close();
                                    string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                    if (show.Checked == true)
                                    {
                                        string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                        SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                        DataTable dt2 = new DataTable();
                                        dt2.Clear();
                                        sda2.Fill(dt2);
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;

                                    }
                                }
                    }
                    else
                    {
                                if (highlightlastdraw.Checked == true)
                                {

                                    SqlConnection con = new SqlConnection(cs);
                                    DataTable dt = new DataTable();

                                    for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                    {

                                        string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                        Array.Resize(ref Num, Num.Length);

                                        string n = Num[0];
                                        String p = Num[1];
                                        string query = "select * from  " + comboBox.Text + " where NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                        SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                        sda.Fill(dt);
                                    }

                                    string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + "";

                                    SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);

                                    DataTable dt1 = new DataTable();

                                    sda1.Fill(dt1);
                                    string field = dt1.Rows[0]["DRAW"].ToString();
                                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                    dataGridView.DataSource = dt;
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["DRAW"].Value.ToString() == field)
                                        {
                                            row.DefaultCellStyle.BackColor = Color.Red;
                                            row.DefaultCellStyle.ForeColor = Color.White;

                                        }
                                    }
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                        {
                                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                                        }
                                    }
                                    dataGridView.AllowUserToAddRows = false;
                                    int d1 = dataGridView.RowCount;
                                    TotalWinning.Text = d1.ToString();
                                    if (dt.Rows.Count > 1)
                                    {
                                        //dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                                    }
                                    con.Close();
                                    if (show.Checked == true)
                                    {
                                       
                                        DataTable dt2 = new DataTable();
                                        string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                        for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                        {

                                            string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                            Array.Resize(ref Num, Num.Length);

                                            string n = Num[0];
                                            String p = Num[1];
                                            string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                            sda2.Fill(dt2);
                                        }
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;
                                       
                                    

                                        /**  DataTable dt3 = new DataTable();

                                          dt3.Columns.Add("NAME");
                                          dt3.Columns.Add("NUMBER");
                                          dt3.Columns.Add("RUPEES");


                                          for (int it = 0; it < dt.Rows.Count; it++)
                                          {
                                              for (int it1 = 0; it1 < dt2.Rows.Count; it1++)
                                              {
                                                  if (dt.Rows[it]["NUMBER"].ToString() == dt2.Rows[it1]["NUMBER"] + "\t".ToString() || dt.Rows[it]["NUMBER"].ToString() == dt2.Rows[it1]["NUMBER"].ToString())
                                                  {
                                                      dt3.Rows.Add(dt2.Rows[it1].ItemArray);
                                                  }
                                              }
                                          }**/

                                    }
                                }
                                else
                                {
                                    SqlConnection con = new SqlConnection(cs);
                                    DataTable dt = new DataTable();
                                    for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                    {

                                        string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                        Array.Resize(ref Num, Num.Length);

                                        string n = Num[0];
                                        String p = Num[1];
                                        string query = "select * from  " + comboBox.Text + " where NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                        SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                        sda.Fill(dt);
                                    }
                                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                    dataGridView.DataSource = dt;
                                    dataGridView.AllowUserToAddRows = false;
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                        {
                                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                                        }
                                    }
                                    int d1 = dataGridView.RowCount;
                                    TotalWinning.Text = d1.ToString();
                                    if (dt.Rows.Count > 1)
                                    {
                                       // dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                                    }

                                    con.Close();
                                    if (show.Checked == true)
                                    {

                                        DataTable dt2 = new DataTable();
                                        string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                        for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                        {

                                            string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                            Array.Resize(ref Num, Num.Length);

                                            string n = Num[0];
                                            String p = Num[1];
                                            string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                            sda2.Fill(dt2);
                                        }
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;
                                    }
                                }
                    }
                }
                else if (radioButton2.Checked == true)
                {
                    if (ShowingcontinueWinning.Checked == false)
                    {
                        if (highlightlastdraw.Checked == true)
                        {
                            SqlConnection con = new SqlConnection(cs);
                            string[] Num = RichBoxforPrint.Lines[0].Split(' ');
                            Array.Resize(ref Num, Num.Length);
                            string n = Num[0];
                            String p = Num[1];
                            string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + "";
                            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                            DataTable dt1 = new DataTable();
                            sda1.Fill(dt1);
                            string field = dt1.Rows[0]["DRAW"].ToString();
                            string query = "select * from  " + comboBox.Text + " where DRAW = '" + field + "' AND NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                            SqlDataAdapter sda = new SqlDataAdapter(query, con);
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                            dataGridView.DataSource = dt;
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["DRAW"].Value.ToString() == field)
                                {

                                    row.DefaultCellStyle.BackColor = Color.Red;
                                    row.DefaultCellStyle.ForeColor = Color.White;
                                }
                            }
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                }
                            }
                            dataGridView.AllowUserToAddRows = false;
                            int d1 = dataGridView.RowCount;
                            TotalWinning.Text = d1.ToString();
                            RichBoxforPrint.Clear();
                            con.Close();
                                    string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                    if (show.Checked == true)
                                    {
                                        string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                        SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                        DataTable dt2 = new DataTable();
                                        dt2.Clear();
                                        sda2.Fill(dt2);
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;

                                    }

                                }
                        else
                        {
                            SqlConnection con = new SqlConnection(cs);
                            string[] Num = RichBoxforPrint.Lines[0].Split(' ');
                            string n = Num[0];
                            String p = Num[1];
                            string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + "";
                            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                            DataTable dt1 = new DataTable();
                            sda1.Fill(dt1);
                            string field = dt1.Rows[0]["DRAW"].ToString();
                            string query = "select * from  " + comboBox.Text + " where DRAW = '" + field + "' AND NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                            SqlDataAdapter sda = new SqlDataAdapter(query, con);
                            DataTable dt = new DataTable();
                            sda.Fill(dt);
                            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            dataGridView.DataSource = dt;
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                }
                            }
                            int d1 = dataGridView.RowCount;
                            TotalWinning.Text = d1.ToString();
                            dataGridView.AllowUserToAddRows = false;
                            RichBoxforPrint.Clear();
                            con.Close();
                                    string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                    if (show.Checked == true)
                                    {
                                        string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                        SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                        DataTable dt2 = new DataTable();
                                        dt2.Clear();
                                        sda2.Fill(dt2);
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;

                                    }
                                }
                    }
                    else
                    {
                                if (highlightlastdraw.Checked == true)
                                {
                                    SqlConnection con = new SqlConnection(cs);
                                    string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + "";
                                    SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                                    DataTable dt1 = new DataTable();
                                    sda1.Fill(dt1);
                                    string field = dt1.Rows[0]["DRAW"].ToString();
                                    DataTable dt = new DataTable();
                                    for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                    {

                                        string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                        Array.Resize(ref Num, Num.Length);

                                        string n = Num[0];
                                        String p = Num[1];
                                        string query = "select * from  " + comboBox.Text + " where DRAW = '" + field + "' AND NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                        SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                        sda.Fill(dt);
                                    }

                                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                    dataGridView.DataSource = dt;
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["DRAW"].Value.ToString() == field)
                                        {
                                            row.DefaultCellStyle.BackColor = Color.Red;
                                            row.DefaultCellStyle.ForeColor = Color.White;

                                        }
                                    }
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                        {
                                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                                        }
                                    }
                                    dataGridView.AllowUserToAddRows = false;
                                    int d1 = dataGridView.RowCount;
                                    TotalWinning.Text = d1.ToString();
                                    if (dt.Rows.Count > 1)
                                    {
                                       // dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                                    }
                                    con.Close();
                                    if (show.Checked == true)
                                    {

                                        DataTable dt2 = new DataTable();
                                        string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                        for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                        {

                                            string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                            Array.Resize(ref Num, Num.Length);

                                            string n = Num[0];
                                            String p = Num[1];
                                            string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                            sda2.Fill(dt2);
                                        }
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;

                                    }
                                }
                                else
                                {
                                    SqlConnection con = new SqlConnection(cs);
                                    string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + "";
                                    SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                                    DataTable dt1 = new DataTable();
                                    sda1.Fill(dt1);
                                    string field = dt1.Rows[0]["DRAW"].ToString();
                                    DataTable dt = new DataTable();
                                    for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                    {

                                        string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                        Array.Resize(ref Num, Num.Length);

                                        string n = Num[0];
                                        String p = Num[1];
                                        string query = "select * from  " + comboBox.Text + " where DRAW = '" + field + "' AND NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                        SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                        sda.Fill(dt);
                                    }

                                    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                    dataGridView.DataSource = dt;
                                    dataGridView.AllowUserToAddRows = false;
                                    foreach (DataGridViewRow row in dataGridView.Rows)
                                    {
                                        if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                        {
                                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                                        }
                                    }
                                    int d1 = dataGridView.RowCount;
                                    TotalWinning.Text = d1.ToString();
                                    if (dt.Rows.Count > 1)
                                    {
                                        //dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                                    }
                                    con.Close();
                                    if (show.Checked == true)
                                    {

                                        DataTable dt2 = new DataTable();
                                        string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                        for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                        {

                                            string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                            Array.Resize(ref Num, Num.Length);

                                            string n = Num[0];
                                            String p = Num[1];
                                            string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                            sda2.Fill(dt2);
                                        }
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;
                                    }
                                    }
                    }

                }

                else  //3RD RADIO  BUTTON
                {
                    if (ShowingcontinueWinning.Checked == false)
                    {
                        if (highlightlastdraw.Checked == true)
                        {
                            SqlConnection con = new SqlConnection(cs);
                            DataTable dt = new DataTable();
                                    string n = "0";
                                    string p = "0";
                            for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                            {
                                string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                Array.Resize(ref Num, Num.Length);
                                 n = Num[0];
                                 p = Num[1];
                                string query = "select * from  " + comboBox.Text + "  where DRAW BETWEEN " + DrawNoFirst.Text + " AND " + DrawNoLast.Text + "And  NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                sda.Fill(dt);
                            }
                            string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + "";
                            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                            DataTable dt1 = new DataTable();
                            sda1.Fill(dt1);
                            string field = dt1.Rows[0]["DRAW"].ToString();
                            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            dataGridView.DataSource = dt;
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["DRAW"].Value.ToString() == field)
                                {
                                    row.DefaultCellStyle.BackColor = Color.Red;
                                    row.DefaultCellStyle.ForeColor = Color.White;
                                }
                            }
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                }
                            }
                            dataGridView.AllowUserToAddRows = false;
                            int d1 = dataGridView.RowCount;
                            TotalWinning.Text = d1.ToString();
                            if (dt.Rows.Count > 1)
                            {
                                //dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                            }
                            RichBoxforPrint.Clear();
                            con.Close();
                                    string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                    if (show.Checked == true)
                                    {
                                        string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                        SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                        DataTable dt2 = new DataTable();
                                        dt2.Clear();
                                        sda2.Fill(dt2);
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;

                                    }

                                }
                        else
                        {
                            SqlConnection con = new SqlConnection(cs);
                            DataTable dt = new DataTable();
                                    string n = "0";
                                    string p = "";
                            for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                            {
                                string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                Array.Resize(ref Num, Num.Length);
                                n = Num[0];
                                p = Num[1];
                                string query = "select * from  " + comboBox.Text + "  where DRAW BETWEEN " + DrawNoFirst.Text + " AND " + DrawNoLast.Text + "And  NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                sda.Fill(dt);
                            }
                            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            dataGridView.DataSource = dt;
                            dataGridView.AllowUserToAddRows = false;
                            int d1 = dataGridView.RowCount;
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                }
                            }
                            TotalWinning.Text = d1.ToString();
                            if (dt.Rows.Count > 1)
                            {
                               // dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                            }
                            RichBoxforPrint.Clear();
                            con.Close();
                                    string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                    if (show.Checked == true)
                                    {
                                        string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                        SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                        DataTable dt2 = new DataTable();
                                        dt2.Clear();
                                        sda2.Fill(dt2);
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;

                                    }
                                }
                    }
                    else
                    {
                        if (highlightlastdraw.Checked == true)
                        {
                            SqlConnection con = new SqlConnection(cs);
                            DataTable dt = new DataTable();
                            for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                            {
                                string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                Array.Resize(ref Num, Num.Length);
                                string n = Num[0];
                                String p = Num[1];
                                string query = "select * from  " + comboBox.Text + "  where DRAW BETWEEN " + DrawNoFirst.Text + " AND " + DrawNoLast.Text + "And  NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                sda.Fill(dt);
                            }
                            string query1 = "select MAX(DRAW) as DRAW from " + comboBox.Text + " ";
                            SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                            DataTable dt1 = new DataTable();
                            sda1.Fill(dt1);
                            string field = dt1.Rows[0]["DRAW"].ToString();
                            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            dataGridView.DataSource = dt;
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["DRAW"].Value.ToString() == field)
                                {
                                    row.DefaultCellStyle.BackColor = Color.Red;
                                    row.DefaultCellStyle.ForeColor = Color.White;
                                }
                            }
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                }
                            }
                            dataGridView.AllowUserToAddRows = false;
                            int d1 = dataGridView.RowCount;
                            TotalWinning.Text = d1.ToString();
                            if (dt.Rows.Count > 1)
                            {
                                //dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                            }
                            con.Close();
                                    if (show.Checked == true)
                                    {

                                        DataTable dt2 = new DataTable();
                                        string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                        for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                        {

                                            string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                            Array.Resize(ref Num, Num.Length);

                                            string n = Num[0];
                                            String p = Num[1];
                                            string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                            sda2.Fill(dt2);
                                        }
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;
                                    }

                                    }
                        else
                        {
                            SqlConnection con = new SqlConnection(cs);
                            DataTable dt = new DataTable();
                            for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                            {
                                string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                Array.Resize(ref Num, Num.Length);
                                string n = Num[0];
                                String p = Num[1];
                                string query = "select * from  " + comboBox.Text + "  where DRAW BETWEEN " + DrawNoFirst.Text + " AND " + DrawNoLast.Text + "And  NUMBER Between '" + n + "' AND '" + p + "%' Order By DRAW ASC ";
                                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                                sda.Fill(dt);
                            }
                            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            dataGridView.DataSource = dt;
                            dataGridView.AllowUserToAddRows = false;
                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                if (row.Cells["POSITION"].Value.ToString() == "\t1st\t" || row.Cells["POSITION"].Value.ToString() == "\t2nd\t" || row.Cells["POSITION"].Value.ToString() == "1st" || row.Cells["POSITION"].Value.ToString() == "2nd")
                                {
                                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                                }
                            }
                            int d1 = dataGridView.RowCount;
                            TotalWinning.Text = d1.ToString();
                            if (dt.Rows.Count > 1)
                            {
                                //dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                            };
                            con.Close();
                                    if (show.Checked == true)
                                    {

                                        DataTable dt2 = new DataTable();
                                        string output = Regex.Replace(comboBox.Text, "[^0-9]+", string.Empty);
                                        for (int i = 0; i < RichBoxforPrint.Lines.Length - 1; i++)
                                        {

                                            string[] Num = RichBoxforPrint.Lines[i].Split(' ');
                                            Array.Resize(ref Num, Num.Length);

                                            string n = Num[0];
                                            String p = Num[1];
                                            string query2 = "select * from   Locker where NUMBER Between '" + n + "' AND '" + p + "%' And RUPEES = " + output + " ";
                                            SqlDataAdapter sda2 = new SqlDataAdapter(query2, con);
                                            sda2.Fill(dt2);
                                        }
                                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                                        dataGridView1.AllowUserToAddRows = false;
                                        dataGridView1.DataSource = dt2;
                                    }
                                    }
                    }
                }






                from.Clear();
                to.Clear();
                count.Clear();
                from.Focus();
            }
                }
                else
                {
                    MessageBox.Show("Enter Numbers", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        

        static string pad_an_int(int N, int P)
        {
            string s = "{0:";
            for (int i = 0; i < P; i++)
            {
                s += "0";
            }
            s += "}";

            string value = string.Format(s, N);
            return value;
        }

        private void label11_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            RichBoxforPrint.Clear();
            dataGridView.DataSource = null;
            int a = 0;
            TotalCount.Text = a.ToString();
            TotalWinning.Text = a.ToString();
        }

        private void from_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
            if ((sender as TextBox).Text.Count(Char.IsDigit) >= 6 && ch != 8)
            {
                e.Handled = true;
                SystemSounds.Beep.Play();

            }
        }

        private void to_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
            if ((sender as TextBox).Text.Count(Char.IsDigit) >= 6 && ch != 8)
            {
                e.Handled = true;
                SystemSounds.Beep.Play();

            }
        }

        private void DrawNoFirst_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
        }

        private void DrawNoLast_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!Char.IsDigit(ch) && ch != 8 && ch != 46)
            {
                e.Handled = true;
            }
        }

        private void DrawNoFirst_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DrawNoLast.Focus();
            }
        }

        private void DrawNoLast_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                comboxCheck.Focus();
            }

        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (dataGridView.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "Output.pdf";
                bool fileError = false;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (File.Exists(sfd.FileName))
                    {
                        try
                        {
                            File.Delete(sfd.FileName);
                        }
                        catch (IOException ex)
                        {
                            fileError = true;
                            MessageBox.Show("It wasn't possible to write the data to the disk." + ex.Message);
                        }
                    }
                    if (!fileError)
                    {
                        try
                        {
                            PdfPTable pdfTable = new PdfPTable(dataGridView.Columns.Count);
                            pdfTable.DefaultCell.Padding = 3;
                            pdfTable.WidthPercentage = 100;
                            pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                            foreach (DataGridViewColumn column in dataGridView.Columns)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                                pdfTable.AddCell(cell);
                            }

                            foreach (DataGridViewRow row in dataGridView.Rows)
                            {
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    pdfTable.AddCell(cell.Value.ToString());
                                }
                            }

                            using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                            {
                                Document pdfDoc = new Document(PageSize.A4, 10f, 20f, 20f, 10f);
                                PdfWriter.GetInstance(pdfDoc, stream);
                                pdfDoc.Open();
                                pdfDoc.Add(pdfTable);
                                pdfDoc.Close();
                                stream.Close();
                            }

                            MessageBox.Show("Data Exported Successfully !!!", "Info");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error :" + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No Record To Export !!!", "Info");
            }
        }

    
        private void dataGridView_ColumnStateChanged(object sender, DataGridViewColumnStateChangedEventArgs e)
        {
            e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
          
            if (e.KeyCode == Keys.Enter)
            {
                if (comboBox.Enabled == true)
                {
                    comboBox.Focus();
                    e.SuppressKeyPress = true;
                    
                }
                else
                {
                    from.Focus();
                    e.SuppressKeyPress = true;
                }
            }

          
        }

        private void Update_Click(object sender, EventArgs e)
        {
            Update u = new Update();
            u.Show();
        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RichBoxforPrint.Clear();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            RichBoxforPrint.Clear();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionStart = richTextBox1.Text.Length;
            richTextBox1.ScrollToCaret();
            
        }

        private void ShowingcontinueWinning_CheckedChanged(object sender, EventArgs e)
        {
            RichBoxforPrint.Clear();
        }

        private void comboBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
          
            
        }

        private void highlightlastdraw_CheckedChanged(object sender, EventArgs e)
        {
            RichBoxforPrint.Clear();
        }

        private void count_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void comboxCheck_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void ShowingcontinueWinning_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                highlightlastdraw.Focus();
            }
        }

        private void highlightlastdraw_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                show.Focus();
            }
        }

        private void radioButton1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                comboxCheck.Focus();
            }

        }

        private void radioButton2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                comboxCheck.Focus();
            }
        }

        private void radioButton3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DrawNoFirst.Focus();
            }

        }

        private void comboxCheck_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox1.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            RichBoxforPrint.Clear();
            textBox1.Clear();
            DrawNoFirst.Clear();
            DrawNoLast.Clear();
            dataGridView.DataSource = null;
            dataGridView1.DataSource = null;
            from.Clear();
            to.Clear();
            int a = 0;
            TotalCount.Text = a.ToString();
            TotalWinning.Text = a.ToString();
            show.Checked = true;
            ShowingcontinueWinning.Checked = true;
            highlightlastdraw.Checked = true;
            radioButton1.Checked = true;
            comboBox.SelectedIndex = 0;
            comboBox.Enabled = true;
            comboxCheck.SelectedIndex = 0;

            textBox1.Focus();


        }

        private void ShowingcontinueWinning_Paint(object sender, PaintEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;

            if (checkBox.Focused)
            {
                // e.ClipRectangle is affected by checkBox.Padding. Be careful when changing the Padding.
                ControlPaint.DrawFocusRectangle(e.Graphics, e.ClipRectangle, checkBox.ForeColor, checkBox.BackColor);
            }
        }

        private void highlightlastdraw_Paint(object sender, PaintEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;

            if (checkBox.Focused)
            {
                // e.ClipRectangle is affected by checkBox.Padding. Be careful when changing the Padding.
                ControlPaint.DrawFocusRectangle(e.Graphics, e.ClipRectangle, checkBox.ForeColor, checkBox.BackColor);
            }
        }

        private void radioButton1_Paint(object sender, PaintEventArgs e)
        {
            RadioButton RadioButton = sender as RadioButton;

            if (RadioButton.Focused)
            {
                // e.ClipRectangle is affected by checkBox.Padding. Be careful when changing the Padding.
                ControlPaint.DrawFocusRectangle(e.Graphics, e.ClipRectangle, RadioButton.ForeColor, RadioButton.BackColor);
            }
        }

        private void addNewDrawToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Update up = new Update();
            up.Show();
        }

        private void MainPage_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult dialog = dialog = MessageBox.Show("Do you really want to close the program?", "Prize Bond Checker", MessageBoxButtons.YesNo);
            if (dialog == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void deleteDrawsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteDraw dd = new DeleteDraw();
            dd.Show();
        }

        private void show_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                radioButton1.Focus();
            }
        }

        private void show_CheckedChanged(object sender, EventArgs e)
        {
           
            if (show.Checked == true)
            {
                
                dataGridView.Size = new Size(648, 361);
                dataGridView1.Show();
            }
            else
            {
                dataGridView1.Hide();
                dataGridView.Size = new Size(648, 533);
                dataGridView1.DataSource = null;
                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddBondNumber ab = new AddBondNumber();
            ab.Show();
        }

        private void show_Paint(object sender, PaintEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;

            if (checkBox.Focused)
            {
                // e.ClipRectangle is affected by checkBox.Padding. Be careful when changing the Padding.
                ControlPaint.DrawFocusRectangle(e.Graphics, e.ClipRectangle, checkBox.ForeColor, checkBox.BackColor);
            }
        }

        private void comboBox_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            
        }
    }
}


