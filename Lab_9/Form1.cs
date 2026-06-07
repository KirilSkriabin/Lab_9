using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace Lab_9
{
    public partial class Form1 : Form
    {
        CheckBox checkBoxFile = new CheckBox();
        Label labelTemp = new Label();
        TextBox textBoxTemp = new TextBox();
        Label labelFile = new Label();
        TextBox textBoxFile = new TextBox();
        GroupBox groupBox = new GroupBox();
        RadioButton radioButtonCF = new RadioButton();
        RadioButton radioButtonFC = new RadioButton();
        RadioButton radioButtonCK = new RadioButton();
        Button buttonCalc = new Button();
        TextBox textBoxResult = new TextBox();

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        void BuildUI()
        {
            this.Text = "Конвертер температур";
            this.Size = new Size(350, 380);

            checkBoxFile.Text = "Зчитати з файлу";
            checkBoxFile.Location = new Point(20, 20);
            checkBoxFile.AutoSize = true;
            checkBoxFile.CheckedChanged += (s, e) =>
            {
                textBoxTemp.Visible = !checkBoxFile.Checked;
                labelTemp.Visible = !checkBoxFile.Checked;
                labelFile.Visible = checkBoxFile.Checked;
                textBoxFile.Visible = checkBoxFile.Checked;
            };

            // Введення вручну
            labelTemp.Text = "Температура:";
            labelTemp.Location = new Point(20, 55);
            labelTemp.AutoSize = true;

            textBoxTemp.Location = new Point(120, 52);
            textBoxTemp.Width = 100;

            // Введення шляху до файлу
            labelFile.Text = "Шлях до файлу:";
            labelFile.Location = new Point(20, 55);
            labelFile.AutoSize = true;
            labelFile.Visible = false;

            textBoxFile.Location = new Point(130, 52);
            textBoxFile.Width = 170;
            textBoxFile.Text = "input.txt";
            textBoxFile.Visible = false;

            // GroupBox з RadioButton
            groupBox.Text = "Тип конвертації";
            groupBox.Location = new Point(20, 85);
            groupBox.Size = new Size(290, 100);

            radioButtonCF.Text = "Цельсій → Фаренгейт";
            radioButtonCF.Location = new Point(10, 20);
            radioButtonCF.AutoSize = true;
            radioButtonCF.Checked = true;

            radioButtonFC.Text = "Фаренгейт → Цельсій";
            radioButtonFC.Location = new Point(10, 45);
            radioButtonFC.AutoSize = true;

            radioButtonCK.Text = "Цельсій → Кельвін";
            radioButtonCK.Location = new Point(10, 70);
            radioButtonCK.AutoSize = true;

            groupBox.Controls.Add(radioButtonCF);
            groupBox.Controls.Add(radioButtonFC);
            groupBox.Controls.Add(radioButtonCK);

            buttonCalc.Text = "Розрахувати";
            buttonCalc.Location = new Point(20, 200);
            buttonCalc.Width = 120;
            buttonCalc.Click += ButtonCalc_Click;

            textBoxResult.Location = new Point(20, 240);
            textBoxResult.Width = 290;
            textBoxResult.ReadOnly = true;

            this.Controls.Add(checkBoxFile);
            this.Controls.Add(labelTemp);
            this.Controls.Add(textBoxTemp);
            this.Controls.Add(labelFile);
            this.Controls.Add(textBoxFile);
            this.Controls.Add(groupBox);
            this.Controls.Add(buttonCalc);
            this.Controls.Add(textBoxResult);
        }

        void ButtonCalc_Click(object sender, EventArgs e)
        {
            double temp;

            if (checkBoxFile.Checked)
            {
                string path = textBoxFile.Text.Trim();
                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл не знайдено!");
                    return;
                }
                if (!double.TryParse(File.ReadAllText(path).Trim(), out temp))
                {
                    MessageBox.Show("Невірний формат числа у файлі!");
                    return;
                }
            }
            else
            {
                if (!double.TryParse(textBoxTemp.Text, out temp))
                {
                    MessageBox.Show("Введіть коректне число!");
                    return;
                }
            }

            double result;
            string output;

            if (radioButtonCF.Checked)
            {
                result = temp * 9.0 / 5.0 + 32;
                output = $"{temp}°C = {Math.Round(result, 2)}°F";
            }
            else if (radioButtonFC.Checked)
            {
                result = (temp - 32) * 5.0 / 9.0;
                output = $"{temp}°F = {Math.Round(result, 2)}°C";
            }
            else
            {
                result = temp + 273.15;
                output = $"{temp}°C = {Math.Round(result, 2)} K";
            }

            textBoxResult.Text = output;
            File.WriteAllText("output.txt", output);
        }
    }
}