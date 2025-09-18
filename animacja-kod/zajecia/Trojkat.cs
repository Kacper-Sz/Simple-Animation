using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zajecia
{
    // [Serializable] do tego musza byc wlasnosci zrobione
    internal class Trojkat : IObiekty
    {
        [Description("predkosc x")]
        int vx;
        [Description("predkosc vy")]
        int vy;
        [Description("kolor")]
        Color color;
        [Description("polozenie x")]
        int x;
        [Description("polozenie y")]
        int y;
        [Description("rozmiar")]
        int size;
        [Description("grubosc lini")]
        int grubosc;

        [Description("szerokosc")]
        int width;
        [Description("wysokosc")]
        int height;
        

        public Trojkat()
        {

        }
        public Trojkat(int max_width, int max_height, Random rnd)
        {
            width = max_width;
            height = max_height;

            vx = rnd.Next(-10, 10);
            while (vx == 0)
            {
                vx = rnd.Next(-10, 10);
            }

            vy = rnd.Next(-10, 10);
            while (vy == 0)
            {
                vy = rnd.Next(-10, 10);
            }

            color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));

            grubosc = rnd.Next(1, 5);

            size = rnd.Next(10, 40);

            x = rnd.Next(0, max_width - size);
            y = rnd.Next(0, max_height - size);
        }


        public void Rysuj(PaintEventArgs e)
        {
            Pen pen = new Pen(color, grubosc);
            e.Graphics.DrawLine(pen, x, y, x, y+size);
            e.Graphics.DrawLine(pen, x, y + size, x + size, y+size);
            e.Graphics.DrawLine(pen, x, y, x + size, y + size);

        }


        public bool AktualizujPozycje(bool animation)
        {
            bool wybuch = false;
            x += vx;
            y += vy;

            int prawa_krawedz = width - size;
            int dolna_krawedz = height - size;

            // krawedzie x
            if (x <= 0)
            {
                if (animation)
                {
                    x = 0;
                    wybuch = true;
                }
                else
                {
                    vx = -vx;
                }

            }
            else if (x >= prawa_krawedz)
            {
                if (animation)
                {
                    x = prawa_krawedz - vx;
                    wybuch = true;
                }
                else
                {
                    vx = -vx;
                }


            }

            // krawedzei y
            if (y <= 0)
            {
                if (animation)
                {
                    y = 0;
                    wybuch = true;
                }
                else
                {
                    vy = -vy;
                }
            }
            else if (y >= dolna_krawedz)
            {
                if (animation)
                {
                    y = dolna_krawedz - vy;
                    wybuch = true;
                }
                else
                {
                    vy = -vy;
                }
            }

            return wybuch;
        }


        public void DostosujDoNowegoRozmiaru(int max_width, int max_height)
        {
            width = max_width;
            height = max_height;

            if (x < 0)
            {
                x = 0;
            }
            else if (x + size > max_width)
            {
                x = max_width - size;
            }


            if (y < 0)
            {
                y = 0;
            }
            else if (y + size > max_height)
            {
                y = max_height - size;
            }
        }

        public string ZapiszDane()
        {
            return $"Trojkat; {color.A}; {color.R}; {color.G}; {color.B}; {x}; {y}; {vx}; {vy}; {size}; {width}; {height}; {grubosc}\n";
        }

        public void NadajParametry(string[] dane)
        {
            int a = int.Parse(dane[1].Trim());
            int r = int.Parse(dane[2].Trim());
            int g = int.Parse(dane[3].Trim());
            int b = int.Parse(dane[4].Trim());

            color = Color.FromArgb(a, r, g, b);
            x = int.Parse(dane[5].Trim());
            y = int.Parse(dane[6].Trim());
            vx = int.Parse(dane[7].Trim());
            vy = int.Parse(dane[8].Trim());
            size = int.Parse(dane[9].Trim());
            width = int.Parse(dane[10].Trim());
            height = int.Parse(dane[11].Trim());
            grubosc = int.Parse(dane[12].Trim());
        }

        public int JakiX()
        {
            return x;
        }

        public int JakiY()
        {
            return y;
        }

        public int JakiSize()
        {
            return size;
        }

    }
}


// maja sie zapisac na tych samych miejscach c byly nawet przy zmianie rozmiaru okna