using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Windows.Forms;

namespace PaintByMe
{ 
    public partial class Form1 : Form
    {
        const int righe = 20;
        const int colonne = 80;
        const int dimensionePixel = 20;

        Color[,] matrice = new Color[righe, colonne];

        bool disegnando = false;
        bool Blu = false;
        bool Nero = false;
        Point ultimoPunto;
        public Form1()
        {
            InitializeComponent();
           
        }
        private void BtnNero_Click(object sender, EventArgs e)
        {
            Blu = false;
            Nero = true;
        }

        private void BtnBlue_Click(object sender, EventArgs e)
        {
            Blu = true;
            Nero = false;
        }


        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            disegnando= true;
            ultimoPunto = e.Location;
            DisegnaCella(e.Location);
            pictureBox1.Invalidate();
        }
        private void DisegnaLinea(Point start, Point end)
        {
         
            int x0 = start.X / dimensionePixel;
            int y0 = start.Y / dimensionePixel;
            int x1 = end.X / dimensionePixel;
            int y1 = end.Y / dimensionePixel;

            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (x0 >= 0 && x0 < colonne && y0 >= 0 && y0 < righe)
                    matrice[y0, x0] = Blu ? Color.Blue : Color.Black;

                if (x0 == x1 && y0 == y1) break;

                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }
        private void DisegnaCella(Point p)
        {
            int col = p.X / dimensionePixel;
            int row = p.Y / dimensionePixel;

            if (col >= 0 && col < colonne && row >= 0 && row < righe)
            {
                
                matrice[row, col] = Blu ? Color.Blue : Color.Black;
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (disegnando)
            {
                DisegnaLinea(ultimoPunto, e.Location);
                ultimoPunto = e.Location;
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            for (int r = 0; r < righe; r++)
            {
                for (int c = 0; c < colonne; c++)
                {
                    // se la cella ha colore, disegnala
                    if 
                        (matrice[r, c] != Color.Empty){ 
                        e.Graphics.FillRectangle(new SolidBrush(matrice[r, c]),
                                                 c * dimensionePixel,
                                                 r * dimensionePixel,
                                                 dimensionePixel,
                                                 dimensionePixel);
                    }


                    else {
                        e.Graphics.DrawRectangle(Pens.LightGray,
                                                 c * dimensionePixel,
                                                 r * dimensionePixel,
                                                 dimensionePixel,
                                                 dimensionePixel); }
                    }
            }
        }

       
    }
}
