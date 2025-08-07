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

namespace PrizeBondChecker
{
    public partial class DeleteDraw : Form
    {
        String cs = ConfigurationManager.ConnectionStrings["MYCON"].ConnectionString;
        public DeleteDraw()
        {
            InitializeComponent();
        }

        private void DeleteDraw_Load(object sender, EventArgs e)
        {
            comboBox.Focus();
        }

        private void comboBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                Pass.Focus();
            }
        }

        private void Pass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                DrawNo.Focus();
            }
        }

        private void DrawNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                button2.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(DrawNo.Text != "" & comboBox.Text != "" & Pass.Text == "shahid")
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    try
                    {
                        string query1 = "select MAX(DRAW)AS MAXDRAW,MIN(DRAW) as MINDRAW from " + comboBox.Text + "";
                        SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                        DataTable dt1 = new DataTable();
                        sda1.Fill(dt1);
                        string field = dt1.Rows[0]["MAXDRAW"].ToString();
                        string field1 = dt1.Rows[0]["MINDRAW"].ToString();
                        int a = int.Parse(field);
                        int b = int.Parse(field1);
                        int c = int.Parse(DrawNo.Text);


                        if (a>=c && b<=c)
                        {
                            con.Open();
                            using (SqlCommand command = new SqlCommand("DELETE FROM " + comboBox.Text + " WHERE  DRAW = " + DrawNo.Text, con))
                            {
                                command.ExecuteNonQuery();
                            }
                           
                            con.Close();
                            MessageBox.Show("Draw Successfully Deleted.", "DELETE DRAW", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("THIS DRAW NUMBER IS NOT IN YOUR PROGRAM");
                        }

                    }
                    catch (SystemException ex)
                    {
                        MessageBox.Show(string.Format("An error occurred: {0}", ex.Message));
                    }
                }
                
            }
            else
            {
                MessageBox.Show("PLEASE CHOSE BOND CATEGORY AND DRAW NUMBER && YOUR PASSWORD IS WRONG TRY AGAIN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comboBox.Focus();
            }
        }

        private void DeleteDraw_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 27)
            {
                this.Close();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool check = checkBox1.Checked;

            switch (check)
            {
                case true:
                    Pass.UseSystemPasswordChar = false;
                    break;
                default:
                    Pass.UseSystemPasswordChar = true;
                    break;

            }
        }
    }
}
