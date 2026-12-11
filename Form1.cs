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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        static int n;
        static Resenje[] nizResenja;
        static int[] niz = { 2, 10, 4, 40, 92, 352, 724, 2680, 14200, 73712, 365596 };
        static int brojResenja;


        public static bool NapadajuSe (bool[,] matrica, int r, int c)
        {
            for (int i = 0; i < r; i++)
            {
                if (matrica[i, c]) return true;
            }

            for (int i = r, j = c; i >= 0 && j >= 0; i--, j--)
            {
                if (matrica[i, j]) return true;
            }

            for (int i = r, j = c; i >= 0 && j < matrica.GetLength(0); i--, j++)
            {
                if (matrica[i, j]) return true;
            }

            return false;
        }

        //public static void IspisiUKonzoli(bool[,] matrica)
        //{
        //    for (int i = 0; i < matrica.GetLength(0); i++)
        //    {
        //        for (int j = 0; j < matrica.GetLength(0); j++)
        //        {
        //            Console.Write(Convert.ToInt32(matrica[i, j]) + " ");
        //        }
        //        Console.WriteLine();
        //    }
        //    Console.WriteLine();
        //}

        public static void nQueen (bool[,] matrica, int r)
        {
            if (r == matrica.GetLength(0))
            {
                nizResenja[brojResenja] = new Resenje(new Tabla(n), matrica);
                return;
            }

            for (int i = 0; i < matrica.GetLength(0); i++)
            {
                // if no two queens threaten each other
                if (!NapadajuSe(matrica, r, i))
                {
                    // place queen on the current square
                    matrica[r, i] = true;

                    // recur for the next row
                    nQueen(matrica, r + 1);

                    // backtrack and remove the queen from the current square
                    matrica[r, i] = false;
                }
            }
        }

        //private void IscrtajTablu (PictureBox platno)
        //{
        //    SolidBrush cetka = new SolidBrush(Color.Black);
        //    Graphics g = platno.CreateGraphics();
        //    g.Clear(Color.White);
        //    float sirinaPolja = platno.Width / n;
        //    //g.FillRectangle(cetka, platno.Width, platno.Height, platno.Width, platno.Height);
        //    for (int i = 0; i < n; i++)
        //    {
        //        for (int j = 0; j < n; j++)
        //        {
        //            if ((i + j) % 2 == 1)
        //            {
        //                g.FillRectangle(cetka, i * sirinaPolja, j * sirinaPolja, sirinaPolja, sirinaPolja);
        //            }
        //        }
        //    }
        //}

        //private void IscrtajResenje (PictureBox platno, bool[,] matrica)
        //{
        //    Graphics g = platno.CreateGraphics();
        //    float sirinaPolja = platno.Width / n;
        //    for (int i = 0; i < n; i++)
        //    {
        //        for (int j = 0; j < n; j++)
        //        {
        //            if (true)
        //            {
        //                g.DrawImage(Properties.Resources.crvenaKraljica, i * sirinaPolja, j * sirinaPolja, sirinaPolja, sirinaPolja);
        //            }
        //        }
        //    }
        //}

        private void btnGenerisi_Click(object sender, EventArgs e)
        {
            n = Convert.ToInt32(nudN.Value);
            nizResenja = new Resenje[n - 4];
            brojResenja = 0;
            bool[,] = new bool []matrica
            nQueen()

        }



    }
}
