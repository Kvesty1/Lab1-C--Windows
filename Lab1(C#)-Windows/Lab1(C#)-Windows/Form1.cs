using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using NCalc;

namespace Lab1_C__Windows
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Метод вычисления
        private void DoCalculate()
        {
            if (!double.TryParse(txtA.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double a))
            { MessageBox.Show("Неверный формат a"); return; }

            if (!double.TryParse(txtB.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double b))
            { MessageBox.Show("Неверный формат b"); return; }

            if (!double.TryParse(txtE.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double epsi))
            { MessageBox.Show("Неверный формат e"); return; }

            if (epsi <= 0)
            { MessageBox.Show("e должно быть > 0"); return; }

            if (!(a < b))
            { MessageBox.Show("a должно быть меньше b"); return; }

            string formula = txtFunc.Text.Trim();
            if (formula == "")
            { MessageBox.Show("Введите формулу f(x)"); return; }

            Func<double, double> eval;

            try
            {
                eval = BuildEvaluator(formula);
                _ = eval(a);
                _ = eval(b);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка в формуле: " + ex.Message);
                return;
            }

            try
            {
                var (xmin, fmin, it) = DichotomyMin(a, b, epsi, eval);
                lblResult.Text = $"xmin = {xmin:F8}, f(xmin) = {fmin:F8}, итераций = {it}";
                Plot(eval, a, b, xmin, fmin);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка вычислений: " + ex.Message);
            }
        }

        // Метод очистки
        private void ClearAll()
        {
            txtA.Clear();
            txtB.Clear();
            txtE.Clear();
            txtFunc.Clear();
            lblResult.Text = "";

            chart.Series[0].Points.Clear();
        }

        // ------------ Построение выражения -----------------

        private Func<double, double> BuildEvaluator(string text)
        {
            string adjusted = ConvertCaretToPow(text);

            return (x) =>
            {
                var expr = new Expression(adjusted, EvaluateOptions.IgnoreCase);
                expr.Parameters["x"] = x;

                expr.EvaluateFunction += (name, args) =>
                {
                    string n = name.ToLower();
                    double p0() => Convert.ToDouble(args.Parameters[0].Evaluate());
                    double p1() => Convert.ToDouble(args.Parameters[1].Evaluate());

                    args.Result = n switch
                    {
                        "sin" => Math.Sin(p0()),
                        "cos" => Math.Cos(p0()),
                        "tan" => Math.Tan(p0()),
                        "sqrt" => Math.Sqrt(p0()),
                        "exp" => Math.Exp(p0()),
                        "log" => Math.Log(p0()),
                        "abs" => Math.Abs(p0()),
                        "pow" => Math.Pow(p0(), p1()),
                        _ => throw new Exception("Неизвестная функция: " + name)
                    };
                };

                return Convert.ToDouble(expr.Evaluate());
            };
        }
        private string ConvertCaretToPow(string input)
        {
            try
            {
                while (input.Contains("^"))
                {
                    int pos = input.IndexOf("^");

                    // --- левая часть ---
                    int leftEnd = pos - 1;
                    if (leftEnd < 0) throw new Exception();

                    int leftStart = leftEnd;

                    if (input[leftEnd] == ')')
                    {
                        int balance = 1;
                        leftStart--;
                        while (leftStart >= 0 && balance > 0)
                        {
                            if (input[leftStart] == ')') balance++;
                            if (input[leftStart] == '(') balance--;
                            leftStart--;
                        }
                        leftStart++;
                    }
                    else
                    {
                        while (leftStart >= 0 &&
                               (char.IsLetterOrDigit(input[leftStart]) ||
                                input[leftStart] == '.' ||
                                input[leftStart] == 'x'))
                            leftStart--;
                        leftStart++;
                    }

                    // --- правая часть ---
                    int rightStart = pos + 1;
                    if (rightStart >= input.Length) throw new Exception();

                    int rightEnd = rightStart;

                    if (input[rightStart] == '(')
                    {
                        int balance = 1;
                        rightEnd++;
                        while (rightEnd < input.Length && balance > 0)
                        {
                            if (input[rightEnd] == '(') balance++;
                            if (input[rightEnd] == ')') balance--;
                            rightEnd++;
                        }
                    }
                    else
                    {
                        while (rightEnd < input.Length &&
                               (char.IsLetterOrDigit(input[rightEnd]) ||
                                input[rightEnd] == '.' ||
                                input[rightEnd] == '-' ||
                                input[rightEnd] == 'x'))
                            rightEnd++;
                    }

                    string left = input.Substring(leftStart, leftEnd - leftStart + 1);
                    string right = input.Substring(rightStart, rightEnd - rightStart);

                    input = input.Substring(0, leftStart)
                          + $"Pow({left},{right})"
                          + input.Substring(rightEnd);
                }
                return input;
            }
            catch
            {
                throw new Exception("Некорректная запись степени. Проверьте формулу.");
            }
        }

        // ---------------- Метод дихотомии -------------------

        private (double, double, int) DichotomyMin(double a, double b, double eps, Func<double, double> f)
        {
            double l = a, r = b;
            double delta = eps / 4;
            int it = 0;

            while ((r - l) / 2 > eps)
            {
                it++;

                double mid = (l + r) / 2;
                double x1 = mid - delta;
                double x2 = mid + delta;

                double f1 = f(x1);
                double f2 = f(x2);

                if (f1 <= f2) r = x2;
                else l = x1;

                if (it > 1000000) throw new Exception("Слишком много итераций");
            }

            double xmin = (l + r) / 2;
            return (xmin, f(xmin), it);
        }

        // ---------------- Построение графика -------------------

        private void Plot(Func<double, double> f, double a, double b, double xmin, double fmin)
        {
            chart.Series["f"].Points.Clear();
            chart.Series["min"].Points.Clear();

            int pts = 400;
            double step = (b - a) / (pts - 1);

            for (int i = 0; i < pts; i++)
            {
                double x = a + step * i;
                chart.Series["f"].Points.AddXY(x, f(x));
            }

            chart.Series["min"].Points.AddXY(xmin, fmin);
            chart.ChartAreas[0].RecalculateAxesScale();
        }

        // Кнопка Рассчитать
        private void рассчитатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoCalculate();
        }

        // Кнопка Очистки
        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
    }
}