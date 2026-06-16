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
    public partial class LoginForm : Form
    {
        private demo3Entities _db = new demo3Entities();
        private MessageHelper _mh = new MessageHelper();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Text;

            var user = _db.Пользователи.FirstOrDefault(u => u.Логин == login && u.Пароль == password);
            if(user != null)
            {
                CurrentSession.CurrentUser = user;
                new ProductsForm(user).Show();
            }
            else
            {
                _mh.ShowError("Неверный логин или пароль!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new ProductsForm().Show();
        }
    }
}
