using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Обувь.EF_model;

namespace Обувь
{
    public partial class Form_auth : Form
    {
        public Form_auth()
        {
            InitializeComponent();
        }


        private void Form_auth_Load(object sender, EventArgs e)
        {

        }

        private void AuthBtn_Click(object sender, EventArgs e)
        {
            Model1 db = new Model1();

            User user = db.User.Where(u => u.Login == loginTextBox.Text && u.Password == passwordTextBox.Text).FirstOrDefault();
            if (user != null)
            {
                Form1 form1 = new Form1(user);
                Hide();
                form1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Неверные логин или пароль");
            }
        }

        private void GuestBtn_Click(object sender, EventArgs e)
        {
            Model1 db = new Model1();
            User user = db.User.Where(u => u.Login == "Гость" && u.Password == "Гость").FirstOrDefault();
            if (user != null)
            {
                Form1 form1 = new Form1(user);
                Hide();
                form1.ShowDialog();
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
