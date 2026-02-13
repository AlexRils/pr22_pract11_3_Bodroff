using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr22_1_pract11_3_Bodroff
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
            Robot robot1 = new Robot();
            Random rn = new Random();
            int b = rn.Next(0, 100);

            int[] c = new int[3];

            c[0] = Convert.ToInt32(textBox1.Text);
            c[1] = Convert.ToInt32(textBox2.Text);
            c[2] = Convert.ToInt32(textBox3.Text);



            string a = textBox1.Text;

            int a1 = Convert.ToInt32(a);


            label1.Text = "Количество жизней \nробота 1 в начале игры " +
                Convert.ToString(c[0]);

            label4.Text = "Количество жизней \nробота 2 в начале игры " +
               Convert.ToString(c[1]);

            label5.Text = "Количество жизней \nробота 3 в начале игры " +
               Convert.ToString(c[2]);


            label2.Text = "Количество жизней робота 1 после игры " + Convert.ToString(robot1.min(c[0])) +
                "\nКоличество жизней робота 2 после игры " + Convert.ToString(robot1.min(c[1])) +
                "\nКоличество жизней робота 3 после игры " + Convert.ToString(robot1.min(c[2]));

                label6.Text = "";

            }
            catch
            {
                label6.Text = "неверный ввод данных";
            }
               

            }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //первый робот 50%

            if ((textBox1.Text != "") && (textBox2.Text != "") && (textBox3.Text != ""))
            {
                Robot robot1 = new Robot();

                int[] c = new int[3];

                c[0] = Convert.ToInt32(textBox1.Text);
                c[1] = Convert.ToInt32(textBox2.Text);
                c[2] = Convert.ToInt32(textBox3.Text);

                int b1 = robot1.min(c[0]);
                int b2 = robot1.min(c[1]);
                int b3 = robot1.min(c[2]);



                int a1 = robot1.five(b1);

                b2 = b2 + 30;
                b3 = b3 + 30;

                label2.Text = "Количество жизней робота 1 после игры " + Convert.ToString(a1) +
                "\nКоличество жизней робота 2 после игры " + Convert.ToString(b2) +
                "\nКоличество жизней робота 3 после игры " + Convert.ToString(b3);

                label6.Text = "";
            }
            else
            {
                label6.Text = "поля пустые";
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //второй робот 50%


            if ((textBox1.Text != "") && (textBox2.Text != "") && (textBox3.Text != ""))
            {
                Robot robot1 = new Robot();

                int[] c = new int[3];

                c[0] = Convert.ToInt32(textBox1.Text);
                c[1] = Convert.ToInt32(textBox2.Text);
                c[2] = Convert.ToInt32(textBox3.Text);

                int b1 = robot1.min(c[0]);
                int b2 = robot1.min(c[1]);
                int b3 = robot1.min(c[2]);



                int a1 = robot1.five(b2);

                b1 = b1 + 30;
                b3 = b3 + 30;

                label2.Text = "Количество жизней робота 1 после игры " + Convert.ToString(b1) +
                "\nКоличество жизней робота 2 после игры " + Convert.ToString(a1) +
                "\nКоличество жизней робота 3 после игры " + Convert.ToString(b3);

                label6.Text = "";
            }
            else
            {
                label6.Text = "поля пустые";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //третий робот 50%

            if ((textBox1.Text != "") && (textBox2.Text != "") && (textBox3.Text != ""))
            {
                Robot robot1 = new Robot();

                int[] c = new int[3];

                c[0] = Convert.ToInt32(textBox1.Text);
                c[1] = Convert.ToInt32(textBox2.Text);
                c[2] = Convert.ToInt32(textBox3.Text);

                int b1 = robot1.min(c[0]);
                int b2 = robot1.min(c[1]);
                int b3 = robot1.min(c[2]);



                int a1 = robot1.five(b3);

                b1 = b1 + 30;
                b2 = b2 + 30;

                label2.Text = "Количество жизней робота 1 после игры " + Convert.ToString(b1) +
                "\nКоличество жизней робота 2 после игры " + Convert.ToString(b1) +
                "\nКоличество жизней робота 3 после игры " + Convert.ToString(a1);

                label6.Text = "";
            }
            else
            {
                label6.Text = "поля пустые";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //кнопка 1 робота 30

            if ((textBox1.Text != "") && (textBox2.Text != "") && (textBox3.Text != ""))
            {
                Robot robot1 = new Robot();

                int[] c = new int[3];

                c[0] = Convert.ToInt32(textBox1.Text);
                c[1] = Convert.ToInt32(textBox2.Text);
                c[2] = Convert.ToInt32(textBox3.Text);

                int b1 = robot1.min(c[0]);
                int b2 = robot1.min(c[1]);
                int b3 = robot1.min(c[2]);

                int a1 = robot1.three(b1);

                b2 = b2 + 20;
                b3 = b3 + 20;


                label2.Text = "Количество жизней робота 1 после игры " + Convert.ToString(a1) +
                "\nКоличество жизней робота 2 после игры " + Convert.ToString(b2) +
                "\nКоличество жизней робота 3 после игры " + Convert.ToString(b3);

                label6.Text = "";
            }
            else
            {
                label6.Text = "поля пустые";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //кнопка 1 робота 30

            if ((textBox1.Text != "") && (textBox2.Text != "") && (textBox3.Text != ""))
            {
                Robot robot1 = new Robot();

                int[] c = new int[3];

                c[0] = Convert.ToInt32(textBox1.Text);
                c[1] = Convert.ToInt32(textBox2.Text);
                c[2] = Convert.ToInt32(textBox3.Text);

                int b1 = robot1.min(c[0]);
                int b2 = robot1.min(c[1]);
                int b3 = robot1.min(c[2]);

                int a1 = robot1.three(b2);

                b1 = b1 + 20;
                b3 = b3 + 20;


                label2.Text = "Количество жизней робота 1 после игры " + Convert.ToString(b1) +
                "\nКоличество жизней робота 2 после игры " + Convert.ToString(a1) +
                "\nКоличество жизней робота 3 после игры " + Convert.ToString(b3);

                label6.Text = "";
            }
            else
            {
                label6.Text = "поля пустые";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //кнопка 1 робота 30

            if ((textBox1.Text != "") && (textBox2.Text != "") && (textBox3.Text != ""))
            {
                Robot robot1 = new Robot();

                int[] c = new int[3];

                c[0] = Convert.ToInt32(textBox1.Text);
                c[1] = Convert.ToInt32(textBox2.Text);
                c[2] = Convert.ToInt32(textBox3.Text);

                int b1 = robot1.min(c[0]);
                int b2 = robot1.min(c[1]);
                int b3 = robot1.min(c[2]);

                int a1 = robot1.three(b3);

                b1 = b1 + 20;
                b2 = b2 + 20;


                label2.Text = "Количество жизней робота 1 после игры " + Convert.ToString(b1) +
                "\nКоличество жизней робота 2 после игры " + Convert.ToString(b2) +
                "\nКоличество жизней робота 3 после игры " + Convert.ToString(a1);

                label6.Text = "";
            }
            else
            {
                label6.Text = "поля пустые";
            }
        }
    }
}
