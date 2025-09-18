using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace zajecia
{
    public partial class Form1 : Form
    {
        //IObiekty[] obiekty;
        List<IObiekty> obiekty;

        List<Animacja> animacje = new List<Animacja>();
        int liczba_kulek = 50;
        int liczba_trojkatow = 50;
        bool animation = false;
        Random rnd = new Random();


        public Form1()
        {

            InitializeComponent();
            radioButton1_Bounce.Checked = true;

            obiekty = new List<IObiekty>();

            /*
			for (int i = 0; i < liczba_kulek; i++)
			{
				obiekty[i] = new Kulka(pictureBox1.Width, pictureBox1.Height, rnd);
			}

			for (int i = liczba_kulek; i < liczba_kulek + liczba_trojkatow; i++)
			{
				obiekty[i] = new Trojkat(pictureBox1.Width, pictureBox1.Height, rnd);
			}
			*/

            for (int i = 0; i < liczba_kulek; i++)
            {
                obiekty.Add(new Kulka(pictureBox1.Width, pictureBox1.Height, rnd));
            }

            for (int i = 0; i < liczba_trojkatow; i++)
            {
                obiekty.Add(new Trojkat(pictureBox1.Width, pictureBox1.Height, rnd));
            }



            // okresla czas w ms miedzy wywolywaniami
            timer1.Interval = 17; // ~60 FPS (16.7 =~ 1000ms/60)
            timer1.Stop();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {

            for (int i = 0; i < obiekty.Count; i++)
            {
                obiekty[i].Rysuj(e);

                if (obiekty[i].AktualizujPozycje(animation) && animation)
                {
                    var which_animation = rnd.Next(1,4);
                    animacje.Add(new Animacja(which_animation, obiekty[i].JakiX(), obiekty[i].JakiY(), obiekty[i].JakiSize()));
                    obiekty.Remove(obiekty[i]);
                }

            }



            for (int i = 0; i < animacje.Count; i++)
            {
                animacje[i].Update(e);
                if (animacje[i].Koniec())
                {
                    animacje.Remove(animacje[i]);
                }
            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Refresh();
        }

        private void pictureBox1_SizeChanged(object sender, EventArgs e)
        {
            if (obiekty != null)
            {
                foreach (var element in obiekty)
                {
                    element.DostosujDoNowegoRozmiaru(pictureBox1.Width, pictureBox1.Height);
                }
                pictureBox1.Refresh();
            }
        }

        private void button_stop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void button_start_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button_save_Click(object sender, EventArgs e)
        {

            try
            {
                SaveFileDialog sfd = new SaveFileDialog();

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // tu jest sciezka zapisywania
                    var sciezka = sfd.FileName;

                    // blok using autoamtycznie zamyka i oprozni strumien po zakonczeniu pracy
                    // dodaje go bo przy np 20el nie chchcialo sie zapisywac
                    using (StreamWriter sw = new StreamWriter(sciezka))
                    {
                        SaveLoad save = new SaveLoad();
                        foreach (var el in obiekty)
                        {
                            save.Save(sw, el);
                        }
                    }

                    MessageBox.Show("Dane zapisane");
                }
            }
            catch (Exception blad)
            {
                MessageBox.Show($"Blad: {blad.Message}");
            }

        }

            

        private void button_load_Click(object sender, EventArgs e)
        {

            try
            {
                OpenFileDialog ofd = new OpenFileDialog();

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var sciezka = ofd.FileName;
                    using (StreamReader sr = new StreamReader(sciezka))
                    {
                        SaveLoad load = new SaveLoad();
                        string line = "";
                        obiekty.Clear();
                        while ((line = sr.ReadLine()) != null)
                        {
                            IObiekty el = null!;
                            if (line.StartsWith("Kulka"))
                            {
                                /*
								Kulka k = new Kulka();
								load.Load(sr, k);
                                k.DostosujDoNowegoRozmiaru(pictureBox1.Width, pictureBox1.Height);
                                obiekty.Add(k);
								*/

                                el = new Kulka();
                            }
                            else if (line.StartsWith("Trojkat"))
                            {
                                /*
								Trojkat tr = new Trojkat();
								load.Load(sr, tr);
								tr.DostosujDoNowegoRozmiaru(pictureBox1.Width, pictureBox1.Height);
                                obiekty.Add(tr);
								*/

                                el = new Trojkat();
                            }

                            // ty wywolywac dla jednego obiektu 
                            // te jeden obiekt te same wywolania
                            load.Load(sr, el);
                            el.DostosujDoNowegoRozmiaru(pictureBox1.Width, pictureBox1.Height);
                            obiekty.Add(el);

                            //MessageBox.Show($"wczytano {obiekty.Count} obiektow");
                        }
                    }
                }
                pictureBox1.Refresh();
                MessageBox.Show("Dane wczytane");
            }
            catch (Exception blad)
            {
                MessageBox.Show($"Wyst¹pi³ b³¹d: {blad.Message}");
            }


            

        }

        private void radioButton1_Bounce_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1_Bounce.Checked)
            {
                animation = false;
            }
        }

        private void radioButton2_Crash_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2_Crash.Checked)
            {
                animation = true;
            }
        }
    }
}
