using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Kursovaya_rabota_Bazueva_Sasha
{
    public partial class Form2 : Form
    {
        private Form1 helloWindow;
        private DataTable table;
        private List<float> coorX;
        private List<float> coorY;
        private float summX;
        private float summY;
        private float summX2;
        private float summXY;
        private float a;
        private float b;
        private bool isApproxExist = false;
        public Form2(Form1 form)
        {
            InitializeComponent();

            this.helloWindow = form;
            formulInfo.Visible = false;
            approx.Visible = false;
            coorX = new List<float>();
            coorY = new List<float>();
        }
        private void back_Click(object sender, EventArgs e)
        {
            helloWindow.Visible = true;
            this.Visible = false;
        }
        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        void count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                if (int.Parse(count.Text.ToString()) < 2)
                {
                    errorMessage.Text = "Ошибка!\nВведите количество точек больше 2!";
                    errorMessage.ForeColor = Color.Red;
                    errorMessage.Visible = true;
                }
                else
                {
                    table = new DataTable();
                    table.Columns.Add("№", typeof(int));
                    table.Columns.Add("X", typeof(string));
                    table.Columns.Add("Y", typeof(string));

                    for (int i = 0; i < int.Parse(count.Text.ToString()); i++)
                    {
                        table.Rows.Add(i + 1, "", "");
                    }
                    Params.DataSource = table;
                    Params.Focus();
                    Params.Columns[0].Width = 107;
                    Params.Columns[0].ReadOnly = true;
                    Params.Columns[1].Width = 120;
                    Params.Columns[2].Width = 120;
                    Params.AllowUserToAddRows = false;
                }
            }
        }
        private void clear_Click(object sender, EventArgs e)
        {
            Params.DataSource = null;
            chart.DataSource = null;
            table = null;
            count.Clear();
            coorX.Clear();
            coorY.Clear();
            chart.Series[0].Points.Clear();
            chart.Series[1].Points.Clear();
            approx.Visible = false;
            formulInfo.Visible = false;
            isApproxExist = false;
            prognozInfo.Text = null;
            prognozByX.Clear();
            errorMessage.Visible = false;
            summX = 0;
            summY = 0;
            summX2 = 0;
            summXY = 0;
        }
        private void generate_Click(object sender, EventArgs e)
        {
            string temp;
            int i = 0;
            int n = int.Parse(count.Text.ToString());
            for (i = 0; i < n; i++)
            {
                if (Params[1, i].Value.ToString().Equals("") || Params[1, i].Value.ToString().Equals(null))
                {
                    coorX.Add(0);
                }
                else
                {
                    temp = Params[1, i].Value.ToString();
                    if (temp.Contains(".")) temp = temp.Replace(".", ",");
                    coorX.Add(float.Parse(temp));
                }
                if (Params[2, i].Value.ToString().Equals("") || Params[2, i].Value.ToString().Equals(null))
                {
                    coorY.Add(0);
                }
                else
                {
                    temp = Params[2, i].Value.ToString();
                    if (temp.Contains(".")) temp = temp.Replace(".", ",");
                    coorY.Add(float.Parse(temp));
                }

                chart.Series[0].Points.AddXY(coorX[i], coorY[i]);
            }
            chart.Series[0].ToolTip = "X = #VALX, Y = #VALY";

            for (i = 0; i < n; i++)
            {
                summX += coorX[i];
                summY += coorY[i];
                summX2 += coorX[i] * coorX[i];
                summXY += coorX[i] * coorY[i];
            }
            a = (n * summXY - summX * summY) / (n * summX2 - summX * summX);
            b = (summY - a * summX) / n;
            if (float.IsNaN(a))
            {
                errorMessage.Text = "Ошибка!\nПроверьте правильность введенных данных!";
                errorMessage.ForeColor = Color.Red;
                errorMessage.Visible = true;
            }
            else
            {
                if (b >= 0) approx.Text = String.Format("f(x) = {0:f2} * x + {1:f2}", a, b);
                else approx.Text = String.Format("f(x) = {0:f2} * x - {1:f2}", a, b * (-1));
                for (i = 0; i < n; i++)
                {
                    chart.Series[1].Points.AddXY(coorX[i], a * coorX[i] + b);
                }
                chart.Series[1].ToolTip = "X = #VALX, Y = #VALY";
                approx.Visible = true;
                formulInfo.Visible = true;
                formulInfo.Text = "Формула линейной аппроксимации:";
                formulInfo.ForeColor = Color.Black;
                isApproxExist = true;
            }   
        }
        private void random_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            int first = rand.Next(0, int.Parse(count.Text.ToString()));
            coorX.Add(first);
            for (int i = 0; i < int.Parse(count.Text.ToString()); i++)
            {
                coorX.Add(++first);
                coorY.Add(rand.Next(0, int.Parse(count.Text.ToString()) * first / 2));
                Params[1, i].Value = coorX[i];
                Params[2, i].Value = coorY[i];
            }
        }
        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void prognozButton_Click(object sender, EventArgs e)
        {
            if(isApproxExist)
            {
                prognozInfo.Text = String.Format("Значение функции при заданом X = {0:f2}", float.Parse(prognozByX.Text) * a + b);
            }
        }
    }
}
