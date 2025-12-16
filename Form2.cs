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
    public partial class Form2 : Form
    {
        internal static string activeuser;

        public Form2()
        {
            InitializeComponent();
        }
        String admin = "admin";
        String adminpass = "admin123";

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isUsernameCorrect = false;
            bool isPasswordCorrect = false;

            if (textBox1.Text == admin && textBox2.Text == adminpass)
            {
                Form4 form4 = Application.OpenForms.OfType<Form4>().FirstOrDefault();
                form4.Visible = true;
                if (form4 == null)
                {
                    form4 = new Form4();
                    form4.Show();

                }
                this.Hide();
                return;
            }

            for (int j = 0; j < Form1.i; j++)
            {
                if (textBox1.Text == Form1.username[j])
                {
                    activeuser = Form1.username[j];
                    isUsernameCorrect = true;
                }
            }

            for (int j = 0; j < Form1.i; j++)
            {
                if (textBox2.Text == Form1.password[j])
                {
                    isPasswordCorrect = true;
                }
            }

            if (textBox1.Text == "" || textBox2.Text == "")
            {
                errorProvider1.SetError(textBox1, "Please enter username");
                errorProvider2.SetError(textBox2, "Please enter password");
            }
            else
            {
                errorProvider1.Clear();
                errorProvider2.Clear();

                if (isUsernameCorrect && isPasswordCorrect)
                {
                    Form4 form4 = Application.OpenForms.OfType<Form4>().FirstOrDefault();
                    if (form4 == null)
                    {
                        form4 = new Form4();
                        form4.Show();
                        form4.Visible = false;
                    }


                    Form3 form3 = new Form3(form4);
                    form3.Show();
                    this.Hide();
                }
                else
                {
                    richTextBox1.Text = "User not found :(";
                    richTextBox1.ForeColor = Color.DarkRed;
                }
            }
            textBox1.Clear();
            textBox2.Clear();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
