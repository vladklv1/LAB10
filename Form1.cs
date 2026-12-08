using System;
using System.Windows.Forms;

namespace LAB10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxEvent.Items.Add("Программирование");
            comboBoxEvent.Items.Add("Математика");
            comboBoxEvent.Items.Add("Дизайн");
            comboBoxEvent.Items.Add("Робототехника");
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Пожалуйста, введите имя.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxAge.Text, out int age))
            {
                MessageBox.Show("Введите возраст целым числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (age < 0 || age > 120)
            {
                MessageBox.Show("Возраст должен быть от 0 до 120.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxEvent.SelectedItem == null)
            {
                MessageBox.Show("Выберите мероприятие из списка.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string selectedEvent = comboBoxEvent.SelectedItem.ToString();

            string format = "";
            if (radioButtonInPerson.Checked)
                format = "Очно";
            else if (radioButtonOnline.Checked)
                format = "Онлайн";
            else
            {
                MessageBox.Show("Выберите формат участия (Очно или Онлайн).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string notifications = checkBoxNotifications.Checked ? "Включены" : "Выключены";

            labelResult.Text = $"Имя: {name}\nВозраст: {age}\nМероприятие: {selectedEvent}\nФормат: {format}\nУведомления: {notifications}";
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            textBoxAge.Clear();
            comboBoxEvent.SelectedIndex = -1;
            radioButtonInPerson.Checked = false;
            radioButtonOnline.Checked = false;
            checkBoxNotifications.Checked = false;
            labelResult.Text = "";
        }
    }
}