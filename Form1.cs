using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prakt11_3_Pashkov
{
    public partial class Robot : Form
    {
        public Robot()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            robot[] robots = new robot[3];
            robots[0] = new robot();
            robots[1] = new robot();
            robots[2] = new robot();
            Random rn = new Random();
            int b = rn.Next(0, 100);
           
            
                robots[0].Setlife(Convert.ToInt32(numericUpDown1.Value));
                label1.Text =" Количество жизней робота1 в начале игры " +robots[0].Getlife();
               robots[1].kollife = Convert.ToInt32(numericUpDown2.Value);
                label3.Text = " Количество жизней робота2 в начале игры " +robots[1].Getlife();
                robots[2].kollife = Convert.ToInt32(numericUpDown3.Value);
                label5.Text = " Количество жизней робота3 в начале игры " + robots[2].Getlife();
                 int a = robots[0].Getlife();
                if (numericUpDown1.Value <= 0 || numericUpDown2.Value <= 0 || numericUpDown3.Value <= 0 ) 
                {
                    MessageBox.Show("Введите кол-во жизней для робота");
                }
                robots[0].Min(robots[0].Getlife());
                label2.Text = " Количество жизней робота1 в конце игры " + Convert.ToString(robots[0].Getlife());
                robots[1].Kol(a, robots[0].Getlife());
                label4.Text = "Количество жизней робота2 в конце игры " + Convert.ToString(robots[1].Getlife());
                robots[2].Kol(a, robots[0].Getlife());
                label6.Text = " Количество жизней робота3 в конце игры " + Convert.ToString(robots[2].Getlife());

            
            
            
        }
    }
}
