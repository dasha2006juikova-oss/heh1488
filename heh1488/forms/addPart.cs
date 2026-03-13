using heh1488.service;
using PhoneNumbers;

namespace heh1488.forms
{
    public partial class addPart : Form
    {
        public addPart()
        {
            InitializeComponent();
        }

        private bool CheckValue()
        {
            var surName = textBox1.Text;
            var name = textBox2.Text;
            var email = textBox3.Text;
            var urAdress = textBox4.Text;
            var INN = textBox5.Text;
            var rate = textBox6.Text;

            if (comboBox1.SelectedIndex == null)
            {
                MessageBox.Show("Выберите тип партнёра");
                return false;
            }
            else if (surName.Length == 0)
            {
                MessageBox.Show("Введите фамилию");
                return false;
            }
            else if (name.Length == 0)
            {
                MessageBox.Show("Введите имя");
                return false;
            }
            else if (email.Length == 0)
            {
                MessageBox.Show("Введите почту");
                return false;
            }
            else if (urAdress.Length == 0)
            {
                MessageBox.Show("Введите Юр. адрес");
                return false;
            }
            else if (INN.Length == 0)
            {
                MessageBox.Show("Введите ИНН");
                return false;
            }
            else if (rate.Length == 0)
            {
                MessageBox.Show("Введите рейтинг");
                return false;
            }
            else
            {
                return true;
            }
        }
        /*
        private bool CheckTel(string telefon)
        {
            var phoneNumberUtil = PhoneNumberUtil.GetInstance();
            var phoneNumber = phoneNumberUtil.Parse(telefon, "RU");
            bool isValid = phoneNumberUtil.IsValidNumber(phoneNumber);
            if(isValid == false)
            {
                MessageBox.Show("Проверьте номер");
            }
            return isValid;
        }
        */

        private void button1_Click(object sender, EventArgs e)
        {
            var typePart = comboBox1.Text;
            var surName = textBox7.Text;

            var name = textBox1.Text;
            var email = textBox2.Text;

            var phoneKek = textBox3.Text;

            var urAdress = textBox4.Text;
            var INN = textBox5.Text;

            var rate = textBox6.Text;

            long innExport = Convert.ToInt64(INN);
            int rateExport = Convert.ToInt32(rate);
            if(CheckValue())
            {
                AddPartner.AddPart(typePart, surName, name, email, phoneKek, urAdress, innExport, rateExport);
                this.Close();
            }
        }

        #region обработка кнопок
        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!double.TryParse(textBox6.Text + e.KeyChar.ToString(), out double a) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsDigit(ch) && ch != 8)
            {
                e.Handled = true;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsLetter(ch) && ch != 8 && ch != '.' && ch != ',')
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsDigit(ch) && ch != 8 && ch != '(' && ch != ')' && ch != '+')
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsDigit(ch) && !char.IsLetter(ch) && ch != 8 && ch != '@' && ch != '.')
            {
                e.Handled = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsLetter(ch) && ch != 8)
            {
                e.Handled = true;
            }
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsLetter(ch) && ch != 8)
            {
                e.Handled = true;
            }
        }
        #endregion
    }
}
