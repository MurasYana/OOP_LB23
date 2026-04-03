using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LB23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            pictureBoxResult.Paint += new PaintEventHandler(pictureBoxResult_Paint); //для створення графіка
        }

        private void textBoxt_min_KeyPress(object sender, KeyPressEventArgs e) //для введення дійсних чисел
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;   //для введення дійсних чисел
            }

            //замінюємо крапку на кому
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',') //кома не може бути на початку, а у числі лише один раз може
            {
                if (textBoxt_min.SelectionStart == 0)
                {
                    e.Handled = true;
                }
                if (textBoxt_min.Text.IndexOf(',') != -1)
                {
                    e.Handled = true;
                }

            }

            if (e.KeyChar == '-') //знак мінус може бути тільки на початку один раз
            {
                if (textBoxt_min.Text.IndexOf('-') != -1 || textBoxt_min.SelectionStart != 0)
                {
                    e.Handled = true;
                }
            }
            if (e.KeyChar == (char)Keys.Enter)  //при натискані клавіші Enter переходимо до наступного поля введення
            {
                textBoxt_max.Focus();
                e.Handled = true;
            }


        }

        private void textBoxt_max_KeyPress(object sender, KeyPressEventArgs e) //для введення дійсних чисел
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;   //для введення дійсних чисел
            }

            //замінюємо крапку на кому
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',') //кома не може бути на початку, а у числі лише один раз може
            {
                if (textBoxt_max.SelectionStart == 0)
                {
                    e.Handled = true;
                }
                if (textBoxt_max.Text.IndexOf(',') != -1)
                {
                    e.Handled = true;
                }

            }

            if (e.KeyChar == '-') //знак мінус може бути тільки на початку один раз
            {
                if (textBoxt_max.Text.IndexOf('-') != -1 || textBoxt_max.SelectionStart != 0)
                {
                    e.Handled = true;
                }
            }
            if (e.KeyChar == (char)Keys.Enter)  //при натискані клавіші Enter переходимо до наступного поля введення
            {
                textBoxScale.Focus();
                e.Handled = true;
            }
        }

        private void textBoxScale_KeyPress(object sender, KeyPressEventArgs e) //для введення масштабу графіка
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;   //для введення дійсних чисел
            }

            //замінюємо крапку на кому
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',') //кома не може бути на початку, а у числі лише один раз може
            {
                if (textBoxScale.SelectionStart == 0)
                {
                    e.Handled = true;
                }
                if (textBoxScale.Text.IndexOf(',') != -1)
                {
                    e.Handled = true;
                }

            }

            if (e.KeyChar == '-') //знак мінус може бути тільки на початку один раз
            {
                if (textBoxScale.Text.IndexOf('-') != -1 || textBoxScale.SelectionStart != 0)
                {
                    e.Handled = true;
                }
            }
            if (e.KeyChar == (char)Keys.Enter)  //при натискані клавіші Enter переходимо до наступного поля введення
            {
                buttonDraw.Focus();
                e.Handled = true;
            }
        }

        private void pictureBoxResult_Paint(object sender, PaintEventArgs e) //малюємо графік
        {
            Graphics g = e.Graphics; //створюємо об'єкт
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; 
            g.Clear(Color.White);    //оцищаємо

            int width = pictureBoxResult.Width; //визначаємо довжину та ширину екрану для виведення графіка
            int height = pictureBoxResult.Height;
            Point center = new Point(width / 2, height / 2); //визначаємо центр

            // Отримуємо параметри з полів вводу
            if (!double.TryParse(textBoxt_min.Text, out double tMin)) tMin = 0;
            if (!double.TryParse(textBoxt_max.Text, out double tMax)) tMax = 50;
            if (!double.TryParse(textBoxScale.Text, out double scale)) scale = 10;

            DrawAxes(g, center, width, height, scale);
            DrawFunction(g, center, tMin, tMax, scale);
        }


        private void DrawAxes(Graphics g, Point center, int w, int h, double scale)
        {
            Pen axisPen = new Pen(Color.Gray, 1); // Перо для ліній осей (сірий колір, товщина 1 піксель)
            Font font = new Font("Arial", 8);  // Шрифт для цифр на розмітці
            Brush brush = Brushes.Black;   // Пензель для тексту

            // Малюємо осі
            g.DrawLine(axisPen, 0, center.Y, w, center.Y); // X
            g.DrawLine(axisPen, center.X, 0, center.X, h); // Y

            // Назви осей
            g.DrawString("X", new Font("Arial", 10, FontStyle.Bold), brush, w - 20, center.Y + 5); // Назва "X" біля правого краю форми
            g.DrawString("Y", new Font("Arial", 10, FontStyle.Bold), brush, center.X + 5, 5); // Назва "Y" у верхній частині форми

            // Розмітка та значення на осях
            int step = (int)scale * 2; // крок міток (наприклад, кожні 2 одиниці)
            if (step < 20) step = 40; // щоб написи не наповзали один на одного

            for (int i = step; i < w / 2; i += step)
            {
                // Проходимо від центру до країв екрана
                // Позитивні та негативні значення X
                g.DrawLine(axisPen, center.X + i, center.Y - 3, center.X + i, center.Y + 3); //малюємо вертикальні риски 
                g.DrawLine(axisPen, center.X - i, center.Y - 3, center.X - i, center.Y + 3); 
                g.DrawString((i / scale).ToString("F0"), font, brush, center.X + i - 5, center.Y + 5);  //переводимо з пікселів у координати
                g.DrawString((-i / scale).ToString("F0"), font, brush, center.X - i - 5, center.Y + 5);

                // Позитивні та негативні значення Y
                g.DrawLine(axisPen, center.X - 3, center.Y - i, center.X + 3, center.Y - i); //малюємо горизонтальні риски розмітки
                g.DrawLine(axisPen, center.X - 3, center.Y + i, center.X + 3, center.Y + i);
                g.DrawString((i / scale).ToString("F0"), font, brush, center.X + 5, center.Y - i - 5); // і виводимо числові значення праворуч від осі Y
                g.DrawString((-i / scale).ToString("F0"), font, brush, center.X + 5, center.Y + i - 5);
            }
        }

        private void DrawFunction(Graphics g, Point center, double tMin, double tMax, double scale)
        {
            List<PointF> points = new List<PointF>(); //список для збереження точок
            double dt = 0.1; // крок розрахунку

            for (double t = tMin; t <= tMax; t += dt) //переглядаємо значення параметрів від початкового до останнього
            {
                // Параметричні рівняння
                double x = t * Math.Cos(t); //за формулами з варіанту визначаємо x та y
                double y = t * Math.Sin(t);

                // Переклад у координати екрану (враховуючи масштаб та розміщення відносно центру)
                float screenX = (float)(center.X + x * scale); 
                float screenY = (float)(center.Y - y * scale);

                points.Add(new PointF(screenX, screenY)); //додаємо точку до списку
            }

            if (points.Count > 1) //якщо у нас є хочаб дві розраховані точки
            {
                g.DrawLines(new Pen(Color.Blue, 2f), points.ToArray()); //малюємо синім кольором лінію яка з'єднує всі точки
            }
        }

        private void buttonDraw_Click(object sender, EventArgs e)
        {
            pictureBoxResult.Invalidate(); //перемальовуємо результат

        }
    }
}
