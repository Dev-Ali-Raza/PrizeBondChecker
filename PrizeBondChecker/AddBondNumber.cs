using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Media;

namespace PrizeBondChecker
{
    public partial class AddBondNumber : Form
    {
        String cs = ConfigurationManager.ConnectionStrings["MYCON"].ConnectionString;
        public AddBondNumber()
        {
            InitializeComponent();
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
                e.SuppressKeyPress = true;

            }
        }

        private void AddBondNumber_Load(object sender, EventArgs e)
        {
            Name.Focus();
            BindData();
            SqlConnection con = new SqlConnection(cs);

            DataSet ds = new System.Data.DataSet();
            SqlDataAdapter da = new SqlDataAdapter("select * from Locker Where RUPEES = 1000", con);
            da.Fill(ds);
            datagirdview.DataSource = ds.Tables[0];
            datagirdview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            datagirdview.AllowUserToAddRows = false;
            
        }

        private void from_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (from.Text != "")
                {
                    richtextbox1.Clear();
                    to.Clear();
                    string a = from.Text;
                    to.Text = to.Text + a;
                    to.SelectionStart = 6;
                    to.Focus();
                    e.SuppressKeyPress = true;
                }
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





                    int a = int.Parse(x);

                    int b = b1;



                    if (a > b)
                    {
                        MessageBox.Show("Please Write Smaller Number on First Text Bar");
                    }


                    else
                    {
                        for (; a <= b; a++)
                        {
                            listofnumber(a);
                        }


                    }
                }

                richtextbox1.Focus();
                e.SuppressKeyPress = true;
            }
        }
        public void listofnumber(int a)
        {
            richtextbox1.Text = richtextbox1.Text + a + " ";
        }

     

        private void Add_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string[] Num = richtextbox1.Text.Split(' ');
            Array.Resize(ref Num, Num.Length - 1);
            int n = int.Parse(comboBox.Text);
            int i = 0;
            for (int j = 0; j < Num.Length; j++)
            {
                string query = "insert into Locker values(@NAME,@NUMBER,@RUPEES)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@NAME", Name.Text);
                cmd.Parameters.AddWithValue("@NUMBER", Num[j]);
                cmd.Parameters.AddWithValue("@RUPEES", n);
                con.Open();
                i = cmd.ExecuteNonQuery();


                con.Close();
            }
            if (Name.Text == "" || comboBox.Text == "" || from.Text == "" || to.Text == "")
            {

                MessageBox.Show("Please Fill Empty Fields", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {


                if (i > 0)
                {

                    {
                        MessageBox.Show("Data Inserted Successfully", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        BindData();
                        Name.Clear();
                        to.Clear();
                        from.Clear();
                        Name.Focus();
                        richtextbox1.Clear();
                        
                        


                    }
                }
                else
                {
                    MessageBox.Show("Insertion Fialed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
           
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            DialogResult dialog = dialog = MessageBox.Show("Do you really want to Delete?", "Prize Bond Checker", MessageBoxButtons.YesNo);
            if (dialog == DialogResult.No)
            {

            }
            else
            {
                SqlConnection conn = new SqlConnection(cs);
                string[] Num = richtextbox1.Text.Split(' ');
                Array.Resize(ref Num, Num.Length - 1);
                int a = 0;
                for (int j = 0; j < Num.Length; j++)
                {
                    string query = "delete from Locker where NAME=@name and NUMBER=@Number and RUPEES=@Rup";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", Name.Text);
                    cmd.Parameters.AddWithValue("@Number", Num[j]);
                    cmd.Parameters.AddWithValue("@Rup", comboBox.Text);
                    conn.Open();

                    a = cmd.ExecuteNonQuery();
                    conn.Close();

                }
                if (a > 0)
                {
                    MessageBox.Show("Record Deleted Successfully", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BindData();
                    Name.Focus();
                    Name.Clear();
                    Search.Text = "";
                    datagirdview.DataSource = null;
                    TotalCount.Clear();
                    from.Clear();
                    to.Clear();
                    richtextbox1.Clear();



                }
                else
                {
                    MessageBox.Show("Delete Fialed", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from Locker where NAME Like '" + Search.Text + "' and RUPEES = " + comboBox1.Text + "  ";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter sdr = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            datagirdview.DataSource = dt;
            datagirdview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            datagirdview.AllowUserToAddRows = false;
            con.Close();
            int d1 = datagirdview.RowCount;
            TotalCount.Text = d1.ToString();
        }

        private void Search_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadrecord();
        }

        public void loadrecord()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from Locker where NAME Like '" + Search.Text + "' and RUPEES = " + comboBox1.Text + "  ";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter sdr = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sdr.Fill(dt);
            datagirdview.DataSource = dt;
            datagirdview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            datagirdview.AllowUserToAddRows = false;
            con.Close();
            int d1 = datagirdview.RowCount;
            TotalCount.Text = d1.ToString();
            Name.Text = Search.Text;
        }
        public void BindData()
        {
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            string strCmd = "Select DISTINCT NAME FROM Locker";
            SqlCommand cmd = new SqlCommand(strCmd, con);
            SqlDataAdapter da = new SqlDataAdapter(strCmd, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            Search.ValueMember = "Name";
            Search.DisplayMember = "Name";
            Search.DataSource = ds.Tables[0];
            
            
            Search.Enabled = true;
            this.Search.SelectedIndex = -1;
            cmd.ExecuteNonQuery();
            con.Close();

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

        private void Name_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                comboBox.Focus();
                e.SuppressKeyPress = true;
                

            }
            
        }

        private void richtextbox1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                Add.Focus();
                e.SuppressKeyPress = true;


            }
        }

        private void comboBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (comboBox1.SelectedIndex == 1 || comboBox1.SelectedIndex == 2 || comboBox1.SelectedIndex == 4 || comboBox1.SelectedIndex == 6 || comboBox1.SelectedIndex == 7)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }
            else if (comboBox1.SelectedIndex == 0)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox1.SelectedIndex = 3;
                }
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox1.SelectedIndex = 5;
                }
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.F1)
                {
                    comboBox1.SelectedIndex = 0;
                }
            }
            if (comboBox1.SelectedIndex == 0 || comboBox1.SelectedIndex == 3 || comboBox1.SelectedIndex == 4 || comboBox1.SelectedIndex == 5 || comboBox1.SelectedIndex == 7)
            {
                if (e.KeyCode == Keys.NumPad2 || e.KeyCode == Keys.F2)
                {
                    comboBox1.SelectedIndex = 1;
                }
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                if (e.KeyCode == Keys.NumPad2 || e.KeyCode == Keys.F2)
                {
                    comboBox1.SelectedIndex = 6;
                }
            }
            else if (comboBox1.SelectedIndex == 6)
            {
                if (e.KeyCode == Keys.NumPad2 || e.KeyCode == Keys.F2)
                {
                    comboBox1.SelectedIndex = 1;
                }
            }

            if (comboBox1.SelectedIndex == 0 || comboBox1.SelectedIndex == 1 || comboBox1.SelectedIndex == 3 || comboBox1.SelectedIndex == 5 || comboBox1.SelectedIndex == 6 || comboBox1.SelectedIndex == 7)
            {
                if (e.KeyCode == Keys.NumPad7 || e.KeyCode == Keys.F3)
                {
                    comboBox1.SelectedIndex = 2;
                }
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                if (e.KeyCode == Keys.NumPad7 || e.KeyCode == Keys.F3)
                {
                    comboBox1.SelectedIndex = 4;
                }
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                if (e.KeyCode == Keys.NumPad7 || e.KeyCode == Keys.F3)
                {
                    comboBox1.SelectedIndex = 2;
                }
            }

            if (comboBox1.SelectedIndex == 0 || comboBox1.SelectedIndex == 1 || comboBox1.SelectedIndex == 2 || comboBox1.SelectedIndex == 3 || comboBox1.SelectedIndex == 4 || comboBox1.SelectedIndex == 5 || comboBox1.SelectedIndex == 6)
            {
                if (e.KeyCode == Keys.NumPad4 || e.KeyCode == Keys.F4)
                {
                    comboBox1.SelectedIndex = 7;
                    e.Handled = true;
                }
            }
        }

        private void AddBondNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if((Keys)e.KeyValue == Keys.Escape)
            {
                this.Close();
            }
        }

        private void AddBondNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 27)
            {
                this.Close();
            }
        }

        private void datagirdview_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void datagirdview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = datagirdview.Columns[e.ColumnIndex].Name;
            if (colName == "delete1")
            {
                int a = 0;
                if (MessageBox.Show("Remove this Number?", "Delete?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    
                    SqlConnection conn = new SqlConnection(cs);
                        string query =" delete from Locker where NAME like '" + datagirdview.Rows[e.RowIndex].Cells[1].Value.ToString() + "' and NUMBER = '" + datagirdview.Rows[e.RowIndex].Cells[2].Value.ToString() + "' ";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        conn.Open();

                        a = cmd.ExecuteNonQuery();
                        conn.Close();

                    }
                if (a > 0)
                {
                    MessageBox.Show("Record Deleted Successfully", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    datagirdview.Refresh();
                    Name.Focus();
                    from.Clear();
                    to.Clear();
                    richtextbox1.Clear();
                    loadrecord();




                }
            }
        }
    }
}
