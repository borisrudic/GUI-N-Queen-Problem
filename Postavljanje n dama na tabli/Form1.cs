using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Postavljanje_n_dama_na_tabli
{
    public partial class Form1 : Form
    {
       public Form1()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;

        }
        int n;
        static int[] nizBrojevaResenja = { 2, 10, 4, 40, 92, 352, 724, 2680, 14200, 73712, 365596 }; //brojevi razlicitih resenja za n od 4 do 14
        Resenje[] nizResenja;
        int brojResenja;

        private void Form1_Load(object sender, EventArgs e)
        {
            Rectangle radnaPovrsina = Screen.FromControl(this).WorkingArea;
            int sirina = Math.Min(Width, radnaPovrsina.Width);
            int visina = Math.Min(Height, radnaPovrsina.Height);
            int x = Math.Clamp(Left, radnaPovrsina.Left, radnaPovrsina.Right - sirina);
            int y = Math.Clamp(Top, radnaPovrsina.Top, radnaPovrsina.Bottom - visina);
            Bounds = new Rectangle(x, y, sirina, visina);
        }

        private void PostavljanjeNDama (bool[,] matrica, int trenutniRed) //bektreking algoritam
        {
            if (trenutniRed == matrica.GetLength(0))
            {
                nizResenja[brojResenja++] = new Resenje(new Tabla(n), (bool[,])matrica.Clone());
                return;
            }

            for (int i = 0; i < matrica.GetLength(0); i++)
            {
                if (!NapadajuSe(matrica, trenutniRed, i))
                {
                    matrica[trenutniRed, i] = true;

                    PostavljanjeNDama(matrica, trenutniRed + 1);

                    matrica[trenutniRed, i] = false;
                }
            }
        }

        private bool NapadajuSe (bool[,] matrica, int red, int kolona) //proverava da li se trenutna dama po dijagonali napada sa bilo kojom iz prethodnih redova
        {
            for (int i = 0; i < red; i++)
            {
                if (matrica[i, kolona]) return true;
            }

            for (int i = red, j = kolona; i >= 0 && j >= 0; i--, j--)
            {
                if (matrica[i, j]) return true;
            }

            for (int i = red, j = kolona; i >= 0 && j < matrica.GetLength(0); i--, j++)
            {
                if (matrica[i, j]) return true;
            }

            return false;
        }

        private void btnGenerisi_Click(object sender, EventArgs e)
        {
            lblBrojTable.Visible = true;

            if (n != Convert.ToInt32(nudN.Value)) //generise se novi niz resenja samo ako se n promenilo
            {
                n = Convert.ToInt32(nudN.Value);
                nizResenja = new Resenje[nizBrojevaResenja[n - 4]];
                brojResenja = 0;
                bool[,] matrica = new bool[n, n];
                hsbTable.Value = 0;
                lblBrojTable.Text = Convert.ToString(hsbTable.Value + 1);

                //za velike vrednosti n (dok se generisu resenja):
                Enabled = false;
                Cursor.Current = Cursors.WaitCursor;
                PostavljanjeNDama(matrica, 0);
                Enabled = true;
                Cursor.Current = Cursors.Default;

                nizResenja[0].IscrtajNaTabli(pbxSlikaTable);

                hsbTable.Maximum = nizResenja.Length - 1;
                hsbTable.Enabled = true;
                btnSacuvaj.Enabled = true;
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            sfd.Filter = "JPG(*.JPG)|*.jpg"; //omogucava da se slika cuva u jpg formatu
            sfd.FileName = $"Tabla broj {lblBrojTable.Text} od {nizBrojevaResenja[n - 4]}";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                pbxSlikaTable.Image.Save(sfd.FileName);
            }
        }

        private void hsbTable_Scroll(object sender, ScrollEventArgs e)
        {
            lblBrojTable.Text = Convert.ToString(hsbTable.Value + 1);
            nizResenja[hsbTable.Value].IscrtajNaTabli(pbxSlikaTable);
        }
    }
}