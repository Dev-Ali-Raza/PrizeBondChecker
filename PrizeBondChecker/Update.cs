using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Diagnostics;

namespace PrizeBondChecker
{
    public partial class Update : Form
    {

        String cs = ConfigurationManager.ConnectionStrings["MYCON"].ConnectionString;
        public Update()
        {
            InitializeComponent();
        }

        private void Serach_Click(object sender, EventArgs e)
        {
            OpenFileDialog OpenFile1 = new OpenFileDialog
            {
                Title = "Browse Text File",
                CheckFileExists = true,
                CheckPathExists = true,
                DefaultExt = "txt",
                Filter = "txt files (*.txt)|*.txt",
                FilterIndex = 2,
                RestoreDirectory = true,
                ReadOnlyChecked = true,
                ShowReadOnly = true,

            };

            if(OpenFile1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = OpenFile1.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            try
            {
                

                if (textBox1.Text != "" & comboBox.Text != "" & Pass.Text == "shahid")
                {
                    
                    var dbConn = new SqlConnection(cs);
                    var sr = new StreamReader(textBox1.Text);
                   
                    string line1 = sr.ReadLine();
                    string line = Decode(line1);
                    string[] str = line.Split('\n');
                    string[] strArray = str[0].Split('\t');
                     
                     
                    var dt = new DataTable();

                    for (int index = 0; index < strArray.Length; index++)
                        dt.Columns.Add(new DataColumn());

                    for(int s=0;s<=str.Length-1;s++)
                    {
                        DataRow row = dt.NewRow();
                        
                        string[] itemArray = str[s].Split('\t');
                        row.ItemArray = itemArray;
                        dt.Rows.Add(row);
                    } 

                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        string sql = null;

                        sql = "INSERT INTO " + comboBox.Text + " " +
                                      "(NUMBER ,RUPEES,DRAW,DATE,CITY,POSITION,AMOUNT) " +
                                      "VALUES ('" + dt.Rows[j]["Column1"].ToString() + "','" + dt.Rows[j]["Column2"].ToString() + "','" + dt.Rows[j]["Column3"].ToString() + "','" + dt.Rows[j]["Column4"].ToString() + "','" + dt.Rows[j]["Column5"].ToString() + "','" + dt.Rows[j]["Column6"].ToString() + "','" + dt.Rows[j]["Column7"].ToString() + "')";



                        using (SqlConnection destinationConnection = new SqlConnection(cs))
                        using (var dbcm = new SqlCommand(sql, destinationConnection))
                        {
                            destinationConnection.Open();
                            dbcm.ExecuteNonQuery();
                        }
                    }

                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        string query1 = "select MAX(DRAW)AS MAXDRAW,MIN(DRAW) as MINDRAW from " + comboBox.Text + "";
                        SqlDataAdapter sda1 = new SqlDataAdapter(query1, con);
                        DataTable dt1 = new DataTable();
                        sda1.Fill(dt1);
                        string field = dt1.Rows[0]["MAXDRAW"].ToString();
                        string field1 = dt1.Rows[0]["MINDRAW"].ToString();
                        int a = int.Parse(field);
                        int b = int.Parse(field1);
                        int c = a - b;
                        
                        if(c == 24)
                        {
                            try
                            {
                                
                                    con.Open();
                                    using (SqlCommand command = new SqlCommand("DELETE FROM " + comboBox.Text + " WHERE  DRAW = " + b, con))
                                    {
                                        command.ExecuteNonQuery();
                                    }
                                    con.Close();
                                
                            }
                            catch (SystemException ex)
                            {
                                MessageBox.Show(string.Format("An error occurred: {0}", ex.Message));
                            }
                        }
                    }
                    
                        this.Close();
                    UpdateForm uf = new UpdateForm();
                    uf.Show();
                }
                else
                {
                    MessageBox.Show("PLEASE CHOSE BOND CATEGORY AND BROWSE LIST && YOUR PASSWORD IS WRONG", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    comboBox.Focus();
                    
                }
            }

            catch (Exception)
            {
               
             MessageBox.Show("CHOOSE CORRECT FILE OTHERWISE IT DAMAGE YOUR HARDDISK","ERROR",MessageBoxButtons.OK,MessageBoxIcon.Error);
             
            }
            
              
               


            }
        public static string Decode(string text)
        {
            text = text.Replace('_', '/').Replace('-', '+');
            switch (text.Length % 4)
            {
                case 2:
                    text += "==";
                    break;
                case 3:
                    text += "=";
                    break;
            }
            return Encoding.UTF8.GetString(Convert.FromBase64String(text));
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
                Serach.Focus();
            }
        }

        private void Serach_KeyDown(object sender, KeyEventArgs e)
        {
            
                if (e.KeyCode == Keys.Enter)
                {

                    button2.Focus();
                }
            
        }

        private void Update_Load(object sender, EventArgs e)
        {
            comboBox.Focus();
        }

        private void Update_KeyPress(object sender, KeyPressEventArgs e)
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

