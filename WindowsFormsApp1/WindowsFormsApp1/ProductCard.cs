using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ProductCard : UserControl
    {
        private demo3Entities _db = new demo3Entities();
        public ProductCard()
        {
            InitializeComponent();
        }
        public void SetData(Товары p)
        {
            label1.Text = $"{_db.Категории_товаров.Find(p.Категория_товара)?.Категория_товаров ?? "нет категории"} | {p.Наименование_товара}";
            label2.Text = $"Описание товара: {p.Описание_товара ?? ""}";
            label3.Text = $"Производитель: {_db.Производители.Find(p.Производитель)?.Производитель ?? "Не указан"}";
            label4.Text = $"Поставщик: {_db.Поставщики.Find(p.Поставщик)?.Поставщик ?? "Не указан"}";
            label5.Text = $"Цена: {p.Цена:C}";
            label6.Text = $"Единица измерения: {_db.Единицы_измерения.Find(p.Единица_измерения)?.Единица_измерения ?? "шт."}";
            label7.Text = $"Количество на складе: {p.Количество_на_складе}";
            label8.Text = $"Действующая скидка: {p.Действующая_скидка}%";

            pictureBox1.Image = !string.IsNullOrEmpty(p.Фото) && File.Exists(p.Фото) ? Image.FromFile(p.Фото) : null ;
        }
    }
}
