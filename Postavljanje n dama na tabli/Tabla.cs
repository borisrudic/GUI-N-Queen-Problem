using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;

namespace Postavljanje_n_dama_na_tabli
{
    class Tabla
    {
        private const int VelicinaSlike = 580;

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

        public Bitmap IscrtajTablu()
        {
            int sirinaPolja = VelicinaSlike / n;
            int stranicaTable = n * sirinaPolja;
            Bitmap slika = new Bitmap(stranicaTable, stranicaTable);
            using Graphics g = Graphics.FromImage(slika);
            g.Clear(Color.White);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if ((i + j) % 2 == 1)
                    {
                        g.FillRectangle(Brushes.Black, i * sirinaPolja, j * sirinaPolja, sirinaPolja, sirinaPolja);
                    }
                }
            }

            return slika;
        }
    }
}