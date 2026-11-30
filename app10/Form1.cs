using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace app10
{
    public partial class Form1 : Form
    {
        MySqlConnection connection = new MySqlConnection();
        DataSet myDS = new DataSet();
        MySqlDataAdapter myDA;
        int recPOS;
        double recCount;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string connectionString = @"server=localhost;user id=root;password=;database=student_db";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            // MessageBox.Show(connection.State.ToString());
            this.Getallrecoreds();

            textBox1.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
            connection.Close();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
                string insertSQL = "INSERT INTO information VALUES(" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','"
                    + textBox4.Text + "','" + textBox5.Text + "')";

                MySqlCommand sqlcmd = new MySqlCommand(insertSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("New Record Added!");

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                this.Getallrecoreds();
                connection.Close();
            }
            else
            {

            }
        }

        public void clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        public void Getallrecoreds()
        {
            String getAllSQL = "SELECT * FROM information";
            myDA = new MySqlDataAdapter(getAllSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");
            recCount = myDS.Tables["myTBL"].Rows.Count;
        }

        public void recordallFormDB()
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            recPOS++;
            if (recPOS <= recCount - 1)
            {
                this.recordallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the last record.\nDo you want to move to first record?"
                    , "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = 0;
                    this.recordallFormDB();
                }
                else
                {
                    recPOS = (int)recCount - 1;
                }
            }
        }

        private void btnprevious_Click(object sender, EventArgs e)
        {
            recPOS--;
            if (recPOS >= 0)
            {
                this.recordallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the first record.\nDo you want to move to last record?"
                    , "Previous", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = (int)recCount - 1;
                    this.recordallFormDB();
                }
                else
                {
                    recPOS = 0;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (recCount > 0)
            {
                recPOS = 0;
                this.recordallFormDB();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (recCount > 0)
            {
                recPOS = (int)recCount - 1;
                this.recordallFormDB();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to update this selected record?", "Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (DialogResult == DialogResult.Yes)
            {
                if (int.TryParse(textBox1.Text.Trim(), out int id))
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }

                    string idCol = myDS.Tables["myTBL"].Columns[0].ColumnName;
                    string col1 = myDS.Tables["myTBL"].Columns[1].ColumnName;
                    string col2 = myDS.Tables["myTBL"].Columns[2].ColumnName;
                    string col3 = myDS.Tables["myTBL"].Columns[3].ColumnName;
                    string col4 = myDS.Tables["myTBL"].Columns[4].ColumnName;

                    string updateSQL = "UPDATE information SET `" + col1 + "` = '" + textBox2.Text.Trim() + "', `" + col2 + "` = '"
                        + textBox3.Text.Trim() + "', `" + col3 + "` = '" + textBox4.Text.Trim() + "', `" + col4 + "` = '" + textBox5.Text.Trim()
                        + "' WHERE `" + idCol + "` = " + id + "";

                    MessageBox.Show(updateSQL);

                    MySqlCommand sqlcmd = new MySqlCommand(updateSQL, connection);
                    sqlcmd.ExecuteNonQuery();

                    MessageBox.Show("Record updated!");
                    this.clear();
                    this.Getallrecoreds();

                    if (connection.State != ConnectionState.Closed)
                    {
                        connection.Close();
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to delete this selected record?", "Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (DialogResult == DialogResult.Yes)
            {
                if (int.TryParse(textBox1.Text.Trim(), out int id))
                {
                    if (connection.State != ConnectionState.Open)
                    {
                        connection.Open();
                    }

                    string idCol = myDS.Tables["myTBL"].Columns[0].ColumnName;

                    string deleteSQL = "DELETE FROM information WHERE `" + idCol + "` = " + id + "";

                    MySqlCommand sqlcmd = new MySqlCommand(deleteSQL, connection);
                    sqlcmd.ExecuteNonQuery();

                    MessageBox.Show("Record Deleted!");
                    this.clear();
                    this.Getallrecoreds();

                    if (connection.State != ConnectionState.Closed)
                    {
                        connection.Close();
                    }
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            dataGridView1.Refresh();
            dataGridView1.DataSource = myDS.Tables["myTBL"];

            connection.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            this.caltoDGV();

            connection.Close();
        }

        public void caltoDGV()
        {
            this.Getallrecoreds();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = myDS.Tables["myTBL"];

            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "Select";
            chk.Name = "chkSelect";
            dataGridView1.Columns.Insert(0, chk);

            dataGridView1.Columns[1].HeaderText = "Student ID";
            dataGridView1.Columns[2].HeaderText = "Full Name";
            dataGridView1.Columns[3].HeaderText = "Batch";
            dataGridView1.Columns[4].HeaderText = "Course";
            dataGridView1.Columns[5].HeaderText = "Address";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Refresh();
        }



        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int rowid = dataGridView1.CurrentRow.Index;
                textBox1.Text = dataGridView1.Rows[rowid].Cells[0].Value.ToString();
                textBox2.Text = dataGridView1.Rows[rowid].Cells[1].Value.ToString();
                textBox3.Text = dataGridView1.Rows[rowid].Cells[2].Value.ToString();
                textBox4.Text = dataGridView1.Rows[rowid].Cells[3].Value.ToString();
                textBox5.Text = dataGridView1.Rows[rowid].Cells[4].Value.ToString();
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
           
                textBox1.Text = dataGridView1.Rows[rowid].Cells[1].Value.ToString();
                textBox2.Text = dataGridView1.Rows[rowid].Cells[2].Value.ToString();
                textBox3.Text = dataGridView1.Rows[rowid].Cells[3].Value.ToString();
                textBox4.Text = dataGridView1.Rows[rowid].Cells[4].Value.ToString();
                textBox5.Text = dataGridView1.Rows[rowid].Cells[5].Value.ToString();
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
            for (int x = 0; x <= dataGridView1.Rows.Count - 1; x++)
            {
                bool val = Convert.ToBoolean(dataGridView1.Rows[x].Cells[0].Value);
                if (val)
                {
                    MessageBox.Show(dataGridView1.Rows[x].Cells[1].Value.ToString());
                }
            }
        }
    }
}