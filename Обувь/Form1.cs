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
    public partial class Form1 : Form
    {
        Model1 db;
        List<Product1> products = new List<Product1>();

        public Form1(EF_model.User user)
        {
            InitializeComponent();
            NameLbl.Text = user.Name1;
            if (user.RoleID == 5)
            {
                AddBtn.Visible = false;
                EditBtn.Visible = false;
                InfoBtn.Visible = false;
                textBox1.Visible = false;
                textBox21.Visible = false;
            }

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "обувьDataSet2.Manufactory". При необходимости она может быть перемещена или удалена.
            this.manufactoryTableAdapter.Fill(this.обувьDataSet2.Manufactory);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "обувьDataSet1.Provider". При необходимости она может быть перемещена или удалена.
            this.providerTableAdapter1.Fill(this.обувьDataSet1.Provider);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "обувьDataSet.OrderDetail". При необходимости она может быть перемещена или удалена.
            this.orderDetailTableAdapter.Fill(this.обувьDataSet.OrderDetail);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "обувьDataSet.Product1". При необходимости она может быть перемещена или удалена.
            this.product1TableAdapter.Fill(this.обувьDataSet.Product1);

        }


        

        private void AddBtn_Click(object sender, EventArgs e)
        {

        }
    }
}
