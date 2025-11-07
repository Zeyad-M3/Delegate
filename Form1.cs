using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__Programming_Level_2
{
    public partial class Form1 : Form
    {
        int num1;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            frmdelegate frm = new frmdelegate();
            // Subscribe to the delegate event
            //frm.databack += new frmdelegate.MyDelegate(ReceiveData);
            frm.databack+= ReceiveData;
            frm.Show();
        }

        // Method that matches the delegate signature
        public int ReceiveData( int num)
        {
            num1 = num ;
            textBox1.Text = num1.ToString();
            return num1;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            button1_Click( sender,  e);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
