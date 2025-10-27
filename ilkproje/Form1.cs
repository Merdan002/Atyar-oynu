using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ilkproje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
      
        private void timer1_Tick(object sender, EventArgs e)
        {
            Random rnd=new Random();
            button1.Left = button1.Left + rnd.Next(5,20);
            button2.Left = button2.Left + rnd.Next(5, 20);
            button3.Left = button3.Left + rnd.Next(5, 20);
            pictureBox1.Left = pictureBox1.Left + rnd.Next(5, 20);

            if(button1.Right>=label1.Left || button2.Right>=label1.Left || button3.Right>=label1.Left || pictureBox1.Right >= label1.Left)
            {
                timer1.Enabled = false;
            }
        }
    }
}
