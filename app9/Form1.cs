using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace app9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime issuedate = dateTimePicker1.Value;
            DateTime returndate = issuedate.AddDays(14);
            textBox2.Text = returndate.ToShortDateString();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            DateTime issueDate = dateTimePicker1.Value.Date;
            DateTime returnDate = issueDate.AddDays(14);
            textBox2.Text = returnDate.ToShortDateString();

            DateTime actualReturnDate = dateTimePicker2.Value.Date;

            int delayDays = (actualReturnDate - returnDate).Days;
            if (delayDays < 0)
            {
                delayDays = 0;
            }

            int penalty = delayDays * 5;
            textBox3.Text = delayDays.ToString();
            textBox4.Text = penalty.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string penalty = string.IsNullOrEmpty(textBox4.Text) ? "0" : textBox4.Text;
            MessageBox.Show("Return the book with " + penalty + " LKR Penalty", "Book Return", MessageBoxButtons.OK, MessageBoxIcon.Information); ;

        }
    }
}