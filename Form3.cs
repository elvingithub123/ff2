using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserCheck
{
    public partial class Form3 : Form
    {
        internal static string sifarisID;
        internal static string musteriID;
        internal static string musteriName;
        internal static string miqdar;

        private Form4 form4;
        public Form3(Form4 form4)
        {
            InitializeComponent();
            this.form4 = form4;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            label1.Text = "Welcome, " + Form2.activeuser + "!";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Zehmet olmasa bos xanalari doldurun!", "Xeberdarliq",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            else
            {

            }

            



        }

        private void button2_Click(object sender, EventArgs e)
        {
           if(form4 == null || form4.IsDisposed)
           {
                form4.Close();
            }
           Form2 form2 = Application.OpenForms.OfType<Form2>().FirstOrDefault();
              if (form2 != null)
              {
                 form2.Show();
            }
            this.Close();
        }
    }
}
