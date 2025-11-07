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
    public partial class frmdelegate : Form
    {
        public frmdelegate()
        {
            InitializeComponent();
        }
        // Delegate declaration
        public delegate int MyDelegate( int num);
        // Method that matches the delegate signature
        public event MyDelegate databack;
        private void button1_Click(object sender, EventArgs e)
        {

        }


        private void frmdelegate_Load(object sender, EventArgs e)
        {

        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            // Invoke the delegate event
            if (databack != null)
            {
                int number = Convert.ToInt32(textBox1.Text);
                databack.Invoke( number);
                this.Close();

            }

        }
    }
}
