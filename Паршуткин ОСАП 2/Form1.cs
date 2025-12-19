using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Ставим начальный текст и цвет
            lblStatus.Text = "нет аккаунта";
            lblStatus.ForeColor = Color.Gray;
        }

        // ЭТО ГЛАВНЫЙ МЕТОД - что происходит при нажатии кнопки
        private void btnEnter_Click(object sender, EventArgs e)
        {
            // 1. Берем то, что ввел пользователь

            // Логин - это просто текст, берем как есть
            string login = txtLogin.Text;

            // Имя - тоже просто текст
            string name = txtName.Text;

            // Возраст - нужно превратить текст в число
            int age;
            bool ageIsNumber = int.TryParse(txtAge.Text, out age);

            // ИМТ - нужно превратить текст в дробное число (с точкой)
            double bmi;
            bool bmiIsNumber = double.TryParse(txtBMI.Text, out bmi);

            // 2. Проверяем, что все правильно ввели

            if (login == "")
            {
                MessageBox.Show("Введите логин!");
                return; // останавливаем программу
            }

            if (!ageIsNumber)
            {
                MessageBox.Show("Возраст должен быть числом!");
                return;
            }

            if (!bmiIsNumber)
            {
                MessageBox.Show("ИМТ должен быть числом (например: 22.5)!");
                return;
            }

            // 3. Меняем надпись внизу (требование работы)
            lblStatus.Text = "логин: " + login;
            lblStatus.ForeColor = Color.Yellow;

            // 4. Показываем MessageBox с данными (требование работы)
            string message = $"Данные пользователя:\n\n" +
                            $"Имя: {name}\n" +
                            $"Возраст: {age}\n" +
                            $"ИМТ: {bmi}";

            MessageBox.Show(message, "Регистрация успешна!");
        }
    }
}
