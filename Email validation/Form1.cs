using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Email_validation
{
    public partial class Form1 : Form
    {
        private readonly DisifyApiClient _apiClient;
        public Form1()
        {
            InitializeComponent();
            _apiClient = new DisifyApiClient();
        }


        private async void buttonCheckDomain_Click(object sender, EventArgs e)
        {
            string domain = textBoxEmail.Text.Trim();

            if (string.IsNullOrEmpty(domain))
            {
                MessageBox.Show("Пожалуйста, введите домен.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            buttonCheckDomain.Enabled = false;
            textBoxResult.Text = "Проверяем домен...";

            try
            {
                DisifyResponse result = await _apiClient.CheckDomainAsync(domain);
                DisplayResult(result);
            }
            catch (Exception ex)
            {
                textBoxResult.Text = $"Ошибка при проверке домена:\r\n{ex.Message}";
            }
            finally
            {
                buttonCheckDomain.Enabled = true;
            }
        }

        private async void buttonCheckEmail_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Пожалуйста, введите email.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            buttonCheckEmail.Enabled = false;
            textBoxResult.Text = "Проверяем email...";

            try
            {
                DisifyResponse result = await _apiClient.CheckEmailAsync(email);
                DisplayResult(result);
            }
            catch (Exception ex)
            {
                textBoxResult.Text = $"Ошибка при проверке email:\r\n{ex.Message}";
            }
            finally
            {
                buttonCheckEmail.Enabled = true;
            }
        }

        private void DisplayResult(DisifyResponse result)
        {
            textBoxResult.Text =
                $"Формат корректен: {result.Format}\r\n" +
                $"Домен: {result.Domain}\r\n" +
                $"Одноразовый (Disposable): {result.Disposable}\r\n" +
                $"DNS записи существуют: {result.Dns}";
        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void AboutForm_Click(object sender, EventArgs e)
        {
            new AboutForm().ShowDialog();
        }
    }
}
