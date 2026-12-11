using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Postavljanje_n_dama_na_tabli
{
    class Tabla
    {
        int n;

        public Tabla () //podrazumevani konstruktor
        {
            n = 4;
        }

        public Tabla (int n)
        {
            this.n = n;
        }

        public int N
        {
            get { return n; }
        }

        public void IscrtajTablu (PictureBox platno)
        {
            SolidBrush cetka = new SolidBrush(Color.Black);
            Bitmap slika = new Bitmap(580, 580);
            Graphics g = Graphics.FromImage(slika);
            g.Clear(Color.White);
            float sirinaPolja = platno.Width / n;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if ((i + j) % 2 == 1)
                    {
                        g.FillRectangle(cetka, i * sirinaPolja, j * sirinaPolja, sirinaPolja, sirinaPolja);
                    }
                }
            }

            platno.Image = slika;
        }
    }
}