using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using t9._1.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace t9._1
{
    public partial class Form1 : Form
    {
        public int Score = 0;
        public Form1()
        {
            InitializeComponent();

            DrinkTimer.Start();
            DrinkTimer.Tick += new EventHandler(DrinkTimer_Tick);

            EetTimer.Start();
            EetTimer.Tick += new EventHandler(EetTimer_Tick);

            ScoreTimer.Start();
            ScoreTimer.Tick += new EventHandler(ScoreTimer_Tick);

            HealthLabel.Text = HealthProgress.Value.ToString();

            HealthTimer.Tick += new EventHandler(Health_tikjes);


        }

        private void DrinkButton_Click(object sender, EventArgs e)
        {
            if (DrinkProgress.Value <= DrinkProgress.Maximum && DrinkProgress.Value >95)
            {
                DrinkProgress.Value = 100;
            }
            else
            {
                DrinkProgress.Value += 5;
            }


        



        }

        void DrinkTimer_Tick(object sender, EventArgs e)
        {
            if (DrinkProgress.Value > DrinkProgress.Minimum)
            {
                DrinkProgress.Value -= 1;
                DrinkLabel.Text = DrinkProgress.Value.ToString();
            }

            if (DrinkProgress.Value == 0 || EetProgress.Value ==0)
            {
                HealthTimer.Start();
                Snorlex.Image = Resources.Snorlexhugry;
            }

            else
            {
                HealthTimer.Stop();
                Snorlex.Image= Resources.snorlaxLevend;
            }

            if (DrinkProgress.Value >= 75 && EetProgress.Value >= 75)
            {
                Snorlex.Image =(Resources.snorlax_full);

            }
        }

        private void EetButton_Click(object sender, EventArgs e)
        {
            if (EetProgress.Value <= EetProgress.Maximum && EetProgress.Value > 95)
            {
                EetProgress.Value = 100;
            }
            else
            {
                EetProgress.Value += 5;
            }
        }

        void EetTimer_Tick(object sender, EventArgs e)
        {
            if (EetProgress.Value > EetProgress.Minimum)
            {
                EetProgress.Value -= 1;
                EetLabel.Text = EetProgress.Value.ToString();
            }

        }


        void ScoreTimer_Tick(Object sender, EventArgs e)
        {
            
            Score++;
            ScoreLabel.Text = Score.ToString();
        }


        void Health_tikjes(object sender, EventArgs e)
        {
            if (HealthProgress.Value >0)
            {
                HealthProgress.Value -= 1;
            }
            else
            {
                DrinkTimer.Stop();
                EetTimer.Stop();
                ScoreTimer.Stop();
                HealthTimer.Stop();
                Snorlex.Image = Resources.snorlax_dood;
                string dood = "Ik ben nu dood, bedankt";
                MessageBox.Show(dood + ", "+ "Je score is " +  Score);
                Application.Exit();
            }
            
            HealthLabel.Text = HealthProgress.Value.ToString();

        }

    }
}
