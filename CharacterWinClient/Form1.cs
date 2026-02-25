using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using CharacterWinClient.ServiceReference1; 

namespace CharacterWinClient
{
    public partial class Form1 : Form
    {
        private string filePath = "data.txt";
        private CharacterServiceClient _wcfClient;

        public Form1()
        {
            InitializeComponent();
            _wcfClient = new CharacterServiceClient();
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    richTextBox1.Text = File.ReadAllText(filePath);
                }
                else
                {
                    File.WriteAllText(filePath, "Пример текста из файла.");
                    richTextBox1.Text = File.ReadAllText(filePath);
                }
                MessageBox.Show("Файл загружен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            try
            {
                File.WriteAllText(filePath, richTextBox1.Text);
                MessageBox.Show("Файл сохранен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void btnLoadFromDB_Click(object sender, EventArgs e)
        {
            try
            {
                listBoxCharacters.Items.Clear();
                string[] names = _wcfClient.GetAllNames();

                foreach (var name in names)
                {
                    listBoxCharacters.Items.Add(name);
                }

                MessageBox.Show($"Загружено {names.Length} персонажей");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка WCF: {ex.Message}");
            }
        }

        private void btnAddToDB_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtNewCharacter.Text.Trim();
                if (!string.IsNullOrEmpty(name))
                {
                    _wcfClient.AddCharacter(name);
                    txtNewCharacter.Clear();
                    MessageBox.Show("Добавлено!");
                    btnLoadFromDB.PerformClick();
                }
                else
                {
                    MessageBox.Show("Введите имя!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка WCF: {ex.Message}");
            }
        }
    }
}
