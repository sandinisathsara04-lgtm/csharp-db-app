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
        float bill;
        int recPOS;
        int recCount;
        DataSet myDS = new DataSet();
        MySqlDataAdapter myDA;
        MySqlConnection connection = new MySqlConnection();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string setupConnStr = @"server=localhost;user id=root;password=;";
            using (MySqlConnection setupConn = new MySqlConnection(setupConnStr))
            {
                setupConn.Open();
                string createSQL = @"
                    CREATE DATABASE IF NOT EXISTS dumindu;
                    USE dumindu;
                    CREATE TABLE IF NOT EXISTS student (
                        StID INT PRIMARY KEY,
                        StName VARCHAR(50),
                        Course VARCHAR(50),
                        Batch VARCHAR(50),
                        Address VARCHAR(100)
                    );
                    INSERT IGNORE INTO student VALUES (1, 'Nethma', 'IT', 'Batch 1', 'Colombo');";

                MySqlCommand setupCmd = new MySqlCommand(createSQL, setupConn);
                setupCmd.ExecuteNonQuery();
            }

            string connectionString = @"server=localhost;user id=root;password=;database=dumindu";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            String getAllSQL = "SELECT * FROM student";
            myDA = new MySqlDataAdapter(getAllSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");

            dataGridView1.DataSource = myDS.Tables["myTBL"];
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            



            recCount = myDS.Tables["myTBL"].Rows.Count;
            if (recCount > 0)
            {
                textBox1.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
                textBox2.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
                textBox3.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
                textBox4.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
                textBox5.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
            }
            connection.Close();
        }

        public void recordcallfromdb()
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
                string insertSQL = "INSERT INTO student VALUES(" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "')";
                MySqlCommand sqlcmd = new MySqlCommand(insertSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("New Record Added!");
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                this.getaallrecord();
                connection.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            recPOS++;
            if (recPOS <= recCount - 1)
            {
                this.recordcallfromdb();
            }
            else
            {
                DialogResult respond = MessageBox.Show("you are in the last record.\nDo you want to move to first record?", "Next element", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = 0;
                    this.recordcallfromdb();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            recPOS--;
            if (recPOS >= 0)
            {
                this.recordcallfromdb();
            }
            else
            {
                DialogResult respond = MessageBox.Show("you are in the last record.\nDo you want to move to first record?", "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = 0;
                    this.recordcallfromdb();
                }
            }
        }

        public void Clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }

        public void getaallrecord()
        {
            String getAllSQL = "SELECT * FROM student";
            myDA = new MySqlDataAdapter(getAllSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");

            dataGridView1.DataSource = myDS.Tables["myTBL"];
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
           

            recCount = myDS.Tables["myTBL"].Rows.Count;
        }

        private void btnup_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("do you real want to update this selected record", "update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                string updatateSQL = "UPDATE student SET StName='" + textBox2.Text.Trim() + "',Course='" + textBox3.Text.Trim() + "',Batch='" + textBox4.Text.Trim() + "',Address='" + textBox5.Text.Trim() + "' WHERE stid='" + int.Parse(textBox1.Text.Trim()) + "'";
                MessageBox.Show(updatateSQL);
                MySqlCommand sqlcmd = new MySqlCommand(updatateSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("Record updated!");
                this.Clear();
                this.getaallrecord();
                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (float.TryParse(txt1.Text, out float quanty))
            {
                float qty1 = quanty;
                float qty2 = quanty;
                bill = qty1 * qty2;
                txt2.Text = bill.ToString();
            }
            else
            {
                bill = 0f;
            }
        }

        private void btndel_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("do you real want to delete this selected record", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                string deleteSQL = "DELETE FROM student WHERE StID='" + int.Parse(textBox1.Text.Trim()) + "'";
                MySqlCommand sqlcmd = new MySqlCommand(deleteSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("Record deleted!");
                this.Clear();
                this.getaallrecord();
                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
