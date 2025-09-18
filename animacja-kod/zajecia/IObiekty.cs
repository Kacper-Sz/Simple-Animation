using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zajecia
{
    internal interface IObiekty
    {
        public void Rysuj(PaintEventArgs e);

        public bool AktualizujPozycje(bool animation);

        public void DostosujDoNowegoRozmiaru(int max_width, int max_height);

        public string ZapiszDane();

        public void NadajParametry(string[] dane);

        public int JakiX();

        public int JakiY();

        public int JakiSize();
    }
}
