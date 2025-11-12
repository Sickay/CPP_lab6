using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int N = 1; // розмір системи
        double[,] A = new double[6, 6]; // матриця A
        double[] B = new double[6]; // вектор B
        double[] X = new double[6]; // вектор рішень

        public Form1()
        {
            InitializeComponent();
        }

        // ====== LU-розклад ======
        // ====== LU-розклад (ВИПРАВЛЕНО) ======
        private void Decomp(int N)
        {
            double sum;

            // LU-розклад: матриця A перетворюється на L і U
            // УСІ ЦИКЛИ ЗМІНЕНО НА 0-БАЗОВАНУ ІНДЕКСАЦІЮ (від 0 до N-1)
            for (int i = 0; i < N; i++)
            {
                // формуємо елементи L
                for (int j = i; j < N; j++)
                {
                    sum = A[j, i];
                    for (int k = 0; k < i; k++) // (було 1...i-1)
                        sum -= A[j, k] * A[k, i];
                    A[j, i] = sum; // L
                }

                // формуємо елементи U
                for (int j = i + 1; j < N; j++)
                {
                    sum = A[i, j];
                    for (int k = 0; k < i; k++) // (було 1...i-1)
                        sum -= A[i, k] * A[k, j];
                    A[i, j] = sum / A[i, i]; // U
                }
            }

            // Вивід результату у грід C_matrix_dgv
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    // (було A[i + 1, j + 1])
                    C_matrix_dgv.Rows[i].Cells[j].Value = A[i, j].ToString();
        }

        // Метод прямого и зворотного ходу для розв'язання LUx = B (ВИПРАВЛЕНО)
        private void Solve(int N)
        {
            // (було [N + 1])
            double[] y = new double[N];
            double sum;

            // Прямий хід: Ly = b
            // УСІ ЦИКЛИ ЗМІНЕНО НА 0-БАЗОВАНУ ІНДЕКСАЦІЮ (від 0 до N-1)
            for (int i = 0; i < N; i++)
            {
                sum = B[i]; // (було B[i])
                for (int j = 0; j < i; j++) // (було 1...i-1)
                    sum -= A[i, j] * y[j];
                y[i] = sum / A[i, i];
            }

            // Зворотний хід: Ux = y
            for (int i = N - 1; i >= 0; i--) // (було N...1)
            {
                sum = y[i];
                for (int j = i + 1; j < N; j++) // (було i+1...N)
                    sum -= A[i, j] * X[j];
                X[i] = sum; // (було X[i])
            }

            // Вивід розв’язку у грід X_vector_dgv
            for (int i = 0; i < N; i++)
                // (було X[i + 1])
                X_vector_dgv[0, i].Value = X[i].ToString();
        }

        // Ìåòîä ïðÿìîãî è îáðàòíîãî õîäà äëÿ ðåøåíèÿ LUx = B
       

        // ====== Метод Гауса ======
        private void SolveGauss(int N)
        {
            double[] Xtemp = new double[N];
            double[,] Atmp = new double[N, N];
            double[] Btmp = new double[N];

            for (int i = 0; i < N; i++)
            {
                Btmp[i] = B[i];
                for (int j = 0; j < N; j++)
                    Atmp[i, j] = A[i, j];
            }

            // Прямий хід
            for (int k = 0; k < N - 1; k++)
            {
                for (int i = k + 1; i < N; i++)
                {
                    double factor = Atmp[i, k] / Atmp[k, k];
                    for (int j = k; j < N; j++)
                        Atmp[i, j] -= factor * Atmp[k, j];
                    Btmp[i] -= factor * Btmp[k];
                }
            }

            // Зворотній хід
            for (int i = N - 1; i >= 0; i--)
            {
                double sum = Btmp[i];
                for (int j = i + 1; j < N; j++)
                    sum -= Atmp[i, j] * Xtemp[j];
                Xtemp[i] = sum / Atmp[i, i];
            }

            // Вивід у DataGridView
            for (int i = 0; i < N; i++)
                X_vector_dgv[0, i].Value = Xtemp[i].ToString("F4");
        }

        // ====== Завантаження форми ======
        private void Form1_Load(object sender, EventArgs e)
        {
            X_vector_dgv.ReadOnly = true;
            A_matrix_dgv.AllowUserToAddRows = false;
            B_vector_dgv.AllowUserToAddRows = false;
            X_vector_dgv.AllowUserToAddRows = false;

            A_matrix_dgv.ColumnCount = 1;
            A_matrix_dgv.RowCount = 1;
            B_vector_dgv.ColumnCount = 1;
            B_vector_dgv.RowCount = 1;
            X_vector_dgv.ColumnCount = 1;
            X_vector_dgv.RowCount = 1;
            C_matrix_dgv.ColumnCount = 1;
            C_matrix_dgv.RowCount = 1;

            // Додати методи у ComboBox
            cbMethod.Items.Clear();
            cbMethod.Items.Add("Метод Гаусса");
            cbMethod.Items.Add("Метод L/U перетворення");
        }

        // ====== Зміна розміру системи ======
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            N = Convert.ToInt16(numericUpDown1.Value);

            A_matrix_dgv.RowCount = N;
            A_matrix_dgv.ColumnCount = N;
            B_vector_dgv.RowCount = N;
            X_vector_dgv.RowCount = N;
            C_matrix_dgv.RowCount = N;
            C_matrix_dgv.ColumnCount = N;
        }

        // ====== Створення та розв’язання СЛАР ======
        private void BCreateGrid_Click(object sender, EventArgs e)
        {
            bool exc_A = false;
            bool exc_B = false;

            // Зчитування матриці A
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    try
                    {
                        A[i, j] = Convert.ToDouble(A_matrix_dgv[j, i].Value);
                        A_matrix_dgv[j, i].Style.ForeColor = Color.Black;
                    }
                    catch
                    {
                        A_matrix_dgv[j, i].Style.ForeColor = Color.Red;
                        exc_A = true;
                    }
                }
            }

            // Зчитування вектора B
            for (int i = 0; i < N; i++)
            {
                try
                {
                    B[i] = Convert.ToDouble(B_vector_dgv[0, i].Value);
                    B_vector_dgv[0, i].Style.ForeColor = Color.Black;
                }
                catch
                {
                    B_vector_dgv[0, i].Style.ForeColor = Color.Red;
                    exc_B = true;
                }
            }

            if (exc_A || exc_B)
            {
                MessageBox.Show("Помилка введення даних! Перевірте червоні поля.");
                return;
            }

            // Виклик обраного методу
            string method = cbMethod.SelectedItem?.ToString();

            if (method == "Метод Гаусса")
            {
                SolveGauss(N);
            }
            else if (method == "Метод L/U перетворення")
            {
                Decomp(N);
                Solve(N);
            }
            else
            {
                MessageBox.Show("Оберіть метод розв’язання СЛАР!");
            }
        }

        // ====== Очищення таблиць ======
        private void BClear_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    A_matrix_dgv[j, i].Value = "";
                    C_matrix_dgv[j, i].Value = "";
                }
                B_vector_dgv[0, i].Value = "";
                X_vector_dgv[0, i].Value = "";
            }
        }

        // ====== Закриття форми ======
        private void BClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
