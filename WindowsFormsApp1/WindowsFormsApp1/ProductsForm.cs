using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ProductsForm : Form
    {
        private demo3Entities _db = new demo3Entities();
        public ProductsForm()
        {
            InitializeComponent();
            LoadProduct();
        }
        public ProductsForm(Пользователи user)
        {
            InitializeComponent();
            label1.Text = $"{user.Фамилия} {user.Имя} {user.Отчество}";
            LoadProduct();
        }
        private void LoadProduct()
        {
            ProductList.Controls.Clear();

            foreach (var product in _db.Товары.ToList())
            { 
                ProductCard card = new ProductCard();
                card.SetData(product);
                ProductList.Controls.Add(card);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CurrentSession.CurrentUser = null;
            Close();
        }
    }
}
