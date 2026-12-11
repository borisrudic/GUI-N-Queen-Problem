using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Postavljanje_n_dama_na_tabli
{
    class Resenje
    {
        Tabla t;
        bool[,] matrica;

        public Resenje ()
        {
            t = new Tabla();
            matrica = new bool[4, 4];
        }

        public Resenje (Tabla t, bool[,] matrica)
        {
            this.t = t;
            this.matrica = matrica;
        }

        #region metode
        public void IscrtajNaTabli (PictureBox platno)
        {
            t.IscrtajTablu(platno);
            float sirinaPolja = platno.Width / t.N;
            Graphics g = Graphics.FromImage((Bitmap)platno.Image);

            for (int i = 0; i < t.N; i++)
            {
                for (int j = 0; j < t.N; j++)
                {
                    if (matrica[i, j])
                    {
                        g.DrawImage(Properties.Resources.crvenaKraljica, i * sirinaPolja, j * sirinaPolja, sirinaPolja, sirinaPolja);
                    }
                }
            }
        }

        public void IspisiUKonzoli (bool[,] matrica)
        {
            for (int i = 0; i < matrica.GetLength(0); i++)
            {
                for (int j = 0; j < matrica.GetLength(0); j++)
                {
                    Console.Write(Convert.ToInt32(matrica[i, j]) + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        #endregion
    }
}
