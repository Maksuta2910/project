using System;
using System.Windows.Forms;

namespace Lab16_ComplexNumbers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupDynamicTables();
        }

        private void SetupDynamicTables()
        {
            // Встановлюємо початкову кількість рядків
            dgvArrayA.RowCount = (int)numM.Value;

            // Додаємо автоматичне оновлення рядків
            numM.ValueChanged += (s, e) =>
            {
                dgvArrayA.RowCount = (int)numM.Value;
            };
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1. БЛОК ОПЕРАЦІЙ (для lblFullReport)
            try
            {
                if (dgvArrayA.RowCount >= 2)
                {
                    double re1 = Convert.ToDouble(dgvArrayA.Rows[0].Cells[0].Value ?? 0);
                    double im1 = Convert.ToDouble(dgvArrayA.Rows[0].Cells[1].Value ?? 0);
                    double re2 = Convert.ToDouble(dgvArrayA.Rows[1].Cells[0].Value ?? 0);
                    double im2 = Convert.ToDouble(dgvArrayA.Rows[1].Cells[1].Value ?? 0);

                    ComplexNumber z1 = new ComplexNumber(re1, im1);
                    ComplexNumber z2 = new ComplexNumber(re2, im2);

                    // 1. Формуємо текст ПОВНИХ рівнянь 
                    string info = "--- ПЕРЕВІРКА ОБЧИСЛЕНЬ  ---\n\n";

                    info += $"({z1}) + ({z2}) = {z1.Add(z2)}\n\n";
                    info += $"({z1}) - ({z2}) = {z1.Subtract(z2)}\n\n";
                    info += $"({z1}) * ({z2}) = {z1.Multiply(z2)}\n\n";

                    if (z2.Modulus() > 0)
                        info += $"({z1}) / ({z2}) = {z1.Divide(z2)}\n\n";
                    else
                        info += $"ДІЛЕННЯ: на нуль неможливе\n\n";

                    info += $"МОДУЛЬ: |{z1}| = {z1.Modulus():F2}";

                    // 2. Виводимо текст у напис на формі
                    lblFullReport.Text = info;
                }
            }
            catch
            {
                lblFullReport.Text = "Помилка в даних для операцій";
            }

            // 2. БЛОК МАТРИЦІ (для dgvMatrixB)
            try
            {
                int M = (int)numM.Value;
                int N = (int)numN.Value;
                ComplexNumber[] arrayA = new ComplexNumber[M];

                for (int j = 0; j < M; j++)
                {
                    double re = Convert.ToDouble(dgvArrayA.Rows[j].Cells[0].Value ?? 0);
                    double im = Convert.ToDouble(dgvArrayA.Rows[j].Cells[1].Value ?? 0);
                    arrayA[j] = new ComplexNumber(re, im);
                }

                dgvMatrixB.ColumnCount = M;
                dgvMatrixB.RowCount = N;

                for (int i = 0; i < N; i++)
                {
                    int power = i + 1;
                    dgvMatrixB.Rows[i].HeaderCell.Value = $"z^{power}";
                    for (int j = 0; j < M; j++)
                    {
                        ComplexNumber result = arrayA[j].Power(power);
                        dgvMatrixB.Rows[i].Cells[j].Value = result.ToString();
                    }
                }
                dgvMatrixB.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка розрахунку матриці: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}