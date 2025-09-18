using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zajecia
{
    internal class Animacja
    {
        int x, y;
        Image[]? images;
        int obecna_klatka = 0;
        int czas_klatki = 0;
        int image_width; // Docelowa szerokość
        int image_height; // Docelowa wysokość

        bool koniec = false;
        public Animacja(int ktora, int wsp_x, int wsp_y, int size)
        {
            if (ktora == 1)
            {
                images = new Image[4];
                images[0] = Image.FromFile("./../../../../klatki/type1/kl1-removebg-preview.png");
                images[1] = Image.FromFile("./../../../../klatki/type1/kl2-removebg-preview.png");
                images[2] = Image.FromFile("./../../../../klatki/type1/kl3-removebg-preview.png");
                images[3] = Image.FromFile("./../../../../klatki/type1/kl4-removebg-preview.png");
            }
            else if (ktora == 2)
            {
                images = new Image[10];
                images[0] = Image.FromFile("./../../../../klatki/type2/kl1-removebg-preview.png");
                images[1] = Image.FromFile("./../../../../klatki/type2/kl2-removebg-preview.png");
                images[2] = Image.FromFile("./../../../../klatki/type2/kl3-removebg-preview.png");
                images[3] = Image.FromFile("./../../../../klatki/type2/kl4-removebg-preview.png");
                images[4] = Image.FromFile("./../../../../klatki/type2/kl5-removebg-preview.png");
                images[5] = Image.FromFile("./../../../../klatki/type2/kl6-removebg-preview.png");
                images[6] = Image.FromFile("./../../../../klatki/type2/kl7-removebg-preview.png");
                images[7] = Image.FromFile("./../../../../klatki/type2/kl8-removebg-preview.png");
                images[8] = Image.FromFile("./../../../../klatki/type2/kl9-removebg-preview.png");
                images[9] = Image.FromFile("./../../../../klatki/type2/kl10-removebg-preview.png");
            }
            else if (ktora == 3)
            {
                images = new Image[7];
                images[0] = Image.FromFile("./../../../../klatki/type3/kl1-removebg-preview.png");
                images[1] = Image.FromFile("./../../../../klatki/type3/kl2-removebg-preview.png");
                images[2] = Image.FromFile("./../../../../klatki/type3/kl3-removebg-preview.png");
                images[3] = Image.FromFile("./../../../../klatki/type3/kl4-removebg-preview.png");
                images[4] = Image.FromFile("./../../../../klatki/type3/kl5-removebg-preview.png");
                images[5] = Image.FromFile("./../../../../klatki/type3/kl6-removebg-preview.png");
                images[6] = Image.FromFile("./../../../../klatki/type3/kl7-removebg-preview.png");
            }

            image_width = size * 3 + 10;
            image_height = size * 3 + 10;

            x = wsp_x - (image_width - size) / 2;
            y = wsp_y - (image_height - size) / 2;
            
        }

        public void Update(PaintEventArgs e)
        {
            if (koniec) return;

            czas_klatki++;

            if (czas_klatki == 3)
            {
                czas_klatki = 0;
                obecna_klatka++;

                if (obecna_klatka >= images.Length)
                {
                    koniec = true;
                    return;
                }
            }

            //e.Graphics.DrawImage(images[obecna_klatka], x, y);
            

            int ok_x = x;
            int ok_y = y;


            //if (x + image_width > e.ClipRectangle.Width) // Prawa krawędź
            //{
            //    ok_x = e.ClipRectangle.Width - image_width;
            //}
            //if (y + image_height > e.ClipRectangle.Height) // Dolna krawędź
            //{
            //    ok_y = e.ClipRectangle.Height - image_height;
            //}

            //if (ok_x < 0) ok_x = 0; // Lewa krawędź
            //if (ok_y < 0) ok_y = 0; // Górna krawędź

            // Rysowanie obrazka w skorygowanej pozycji
            e.Graphics.DrawImage(images[obecna_klatka], ok_x, ok_y, image_width, image_height);
        }


        public bool Koniec()
        {
            return koniec;
        }
    }
}
