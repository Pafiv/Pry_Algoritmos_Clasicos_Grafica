using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void OcultarPortada()
        {
            if (pictureBox1 != null)
            {
                // Opcional: liberar el bitmap para ahorrar memoria
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                pictureBox1.Visible = false;
            }
        }

        private void algoritmoDDAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            DDA formDDA = new DDA();
            formDDA.MdiParent = this;
            formDDA.Show();
        }

        private void algoritmoBresenhamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            Bresenham formBresenham = new Bresenham();
            formBresenham.MdiParent = this;
            formBresenham.Show();
        }

        private void algoritmoPuntoMedioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            Punto_Medio formPuntoMedio = new Punto_Medio();
            formPuntoMedio.MdiParent = this;
            formPuntoMedio.Show();
        }

        private void floodAndFillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            Flood_Fill formFloodDFill = new Flood_Fill();
            formFloodDFill.MdiParent = this;
            formFloodDFill.Show();
        }

        private void scanlineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            Scanline formScanline = new Scanline();
            formScanline.MdiParent = this;
            formScanline.Show();
        }

        private void boundaryFillToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            BoundaryFill fromBoundary = new BoundaryFill();
            fromBoundary.MdiParent = this;
            fromBoundary.Show();
        }

        private void cohenSutherlandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            CohenSutherland cohenSutherland = new CohenSutherland();
            cohenSutherland.MdiParent = this;
            cohenSutherland.Show();
        }

        private void brezierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            CurvaBerzier curvaBerzier = new CurvaBerzier();
            curvaBerzier.MdiParent = this;
            curvaBerzier.Show();
        }

        private void sutherlandHodgmanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            SutherlandHodgman sutherlandHodgman = new SutherlandHodgman();
            sutherlandHodgman.MdiParent = this;
            sutherlandHodgman.Show();
        }

        private void splinesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OcultarPortada();

            BSplines splines = new BSplines();
            splines.MdiParent = this;
            splines.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            int w = pictureBox1.Width;
            int h = pictureBox1.Height;

            if (w <= 0 || h <= 0)
                return;

            // Liberar imagen anterior si existía
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();

            Bitmap bmp = new Bitmap(w, h);
            pictureBox1.Image = bmp;

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // ===============================
                //  FONDO (GRADIENTE + REJILLA)
                // ===============================
                using (LinearGradientBrush fondo = new LinearGradientBrush(
                    new Rectangle(0, 0, w, h),
                    Color.White,
                    Color.LightSteelBlue,
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(fondo, 0, 0, w, h);
                }

                // Rejilla suave
                using (Pen gridPen = new Pen(Color.FromArgb(40, Color.Gray)))
                {
                    gridPen.DashStyle = DashStyle.Dot;
                    int step = 40;

                    for (int x = 0; x < w; x += step)
                        g.DrawLine(gridPen, x, 0, x, h);

                    for (int y = 0; y < h; y += step)
                        g.DrawLine(gridPen, 0, y, w, y);
                }

                // ===============================
                //  BANNER CON TEXTO DEL PROYECTO
                // ===============================
                Rectangle banner = new Rectangle(0, 0, w, 80);
                using (LinearGradientBrush bannerBrush = new LinearGradientBrush(
                    banner,
                    Color.FromArgb(40, 40, 80),
                    Color.FromArgb(80, 80, 150),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(bannerBrush, banner);
                }

                using (Pen bannerBorder = new Pen(Color.White, 2))
                {
                    g.DrawRectangle(bannerBorder, banner);
                }

                string titulo = "Algoritmos clásicos de Computación Gráfica";
                string autor = "Pedro Frias   -   NRC 28475";

                using (Font fontTitulo = new Font("Segoe UI", 16, FontStyle.Bold))
                using (Font fontAutor = new Font("Segoe UI", 10, FontStyle.Regular))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center })
                {
                    g.DrawString(titulo, fontTitulo, Brushes.White,
                        new RectangleF(0, 10, w, 35), sf);

                    g.DrawString(autor, fontAutor, Brushes.WhiteSmoke,
                        new RectangleF(0, 45, w, 25), sf);
                }

                // ===============================
                //  FIGURAS DEMO
                // ===============================

                // 1) Línea (DDA/Bresenham)
                using (Pen linePen = new Pen(Color.DarkRed, 2))
                {
                    g.DrawLine(linePen, 60, 120, 260, 200);
                }

                // 2) Círculo (algoritmo de círculos)
                using (Pen circlePen = new Pen(Color.DarkGreen, 2))
                {
                    int cx = 120, cy = 260, r = 60;
                    g.DrawEllipse(circlePen, cx - r, cy - r, 2 * r, 2 * r);
                }

                // 3) Polígono (rellenos tipo Scanline / Flood / Boundary)
                Point[] poly = new Point[]
                {
                    new Point(w - 220, 130),
                    new Point(w - 80, 150),
                    new Point(w - 70, 210),
                    new Point(w - 190, 250),
                    new Point(w - 230, 190)
                };

                using (Pen polyPen = new Pen(Color.Navy, 2))
                using (SolidBrush polyBrush = new SolidBrush(Color.FromArgb(60, Color.CornflowerBlue)))
                {
                    g.FillPolygon(polyBrush, poly);
                    g.DrawPolygon(polyPen, poly);
                }

                // 4) Ventana de recorte (Cohen-Sutherland / Sutherland-Hodgman)
                Rectangle ventanaRecorte = new Rectangle(180, 160, 150, 100);
                using (Pen clipPen = new Pen(Color.OrangeRed, 2))
                using (SolidBrush clipBrush = new SolidBrush(Color.FromArgb(30, Color.Orange)))
                {
                    g.FillRectangle(clipBrush, ventanaRecorte);
                    g.DrawRectangle(clipPen, ventanaRecorte);
                }

                // 5) Curva Bézier simple
                Point p0 = new Point(80, h - 90);
                Point p1 = new Point(160, h - 160);
                Point p2 = new Point(260, h - 40);
                Point p3 = new Point(340, h - 120);

                using (Pen ctrlPen = new Pen(Color.Gray, 1) { DashStyle = DashStyle.Dot })
                {
                    g.DrawLine(ctrlPen, p0, p1);
                    g.DrawLine(ctrlPen, p1, p2);
                    g.DrawLine(ctrlPen, p2, p3);
                }

                using (Pen bezierPen = new Pen(Color.Purple, 2))
                {
                    g.DrawBezier(bezierPen, p0, p1, p2, p3);
                }

                using (Brush ctrlPointsBrush = new SolidBrush(Color.Purple))
                {
                    void DrawCtrlPoint(Point p)
                    {
                        g.FillEllipse(ctrlPointsBrush, p.X - 3, p.Y - 3, 6, 6);
                    }

                    DrawCtrlPoint(p0);
                    DrawCtrlPoint(p1);
                    DrawCtrlPoint(p2);
                    DrawCtrlPoint(p3);
                }
            }

            pictureBox1.Invalidate();
        }
    }
}
