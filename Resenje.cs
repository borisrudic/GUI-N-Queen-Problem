using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Postavljanje_n_dama_na_tabli
{
    class Resenje
    {
        //static int n;

        //public static int N 
        //{ 
        //    get
        //    { 
        //        return n; 
        //    } 
        //    set 
        //    { 
        //        n = value; 
        //    } 
        //}

        //private bool[,] pozicijeDama
        //{
        //    get
        //    {
        //        return pozicijeDama;
        //    }
        //    set
        //    {
        //        pozicijeDama = new bool[value.GetLength(0), value.GetLength(1)];
        //        for (int i = 0; i < pozicijeDama.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < pozicijeDama.GetLength(1); j++)
        //            {
        //                pozicijeDama[i, j] = value[i, j];
        //            }
        //        }
        //    }
        //}

        //public void IspisiDame()
        //{
        //    for (int i = 0; i < n; i++)
        //    {
        //        for (int j = 0; j < n; j++)
        //        {
        //            if (pozicijeDama[i, j]) Console.Write("K ");
        //            else Console.Write("- ");
        //        }
        //        Console.WriteLine();
        //    }
        //}

        Tabla t;
        bool[,] matrica;

        public Resenje (Tabla t, bool[,] matrica)
        {
            this.t = t;
            this.matrica = matrica;
        }

        public void IscrtajResenje (PictureBox platno, bool[,] matrica)
        {
            Graphics g = platno.CreateGraphics();
            float sirinaPolja = platno.Width / t.N;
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

        public static void IspisiUKonzoli (bool[,] matrica)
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


    }
}
