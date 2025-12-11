using System;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class CohenSutherland : Form
    {
        private Bitmap bmp;
        private Graphics g;

        private CCohenSutherland recorte;

        private Point? p1 = null;
        private Point? p2 = null;

        private int x0, y0, x1, y1;
        private bool animando = false;
        private bool aceptarFinal;

        private Timer timer;

        public CohenSutherland()
        {
            InitializeComponent();

            // Proteger tamaños mínimos
            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            bmp = new Bitmap(ancho, alto);
            g = Graphics.FromImage(bmp);
            pictureBox1.Image = bmp;

            // Ventana fija (como antes)
            recorte = new CCohenSutherland(100, 100, 300, 250);

            DibujarVentana();

            pictureBox1.MouseClick += PictureBox1_MouseClick;

            timer = new Timer();
            timer.Interval = 500;   // velocidad
            timer.Tick += Timer_Tick;
        }

        private bool Animando => timer != null && timer.Enabled;

        private void DibujarVentana()
        {
            if (g == null || bmp == null || recorte == null)
                return;

            g.Clear(Color.White);

            // Ventana de recorte
            g.DrawRectangle(Pens.Black,
                            recorte.xmin,
                            recorte.ymin,
                            recorte.xmax - recorte.xmin,
                            recorte.ymax - recorte.ymin);

            // Línea original
            if (p1 != null && p2 != null)
                g.DrawLine(Pens.Red, p1.Value, p2.Value);

            pictureBox1.Invalidate();
        }

        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (Animando) return;
            if (bmp == null) return;

            // Validar clic dentro del área
            if (e.X < 0 || e.Y < 0 || e.X >= bmp.Width || e.Y >= bmp.Height)
                return;

            if (p1 == null)
            {
                p1 = e.Location;
            }
            else if (p2 == null)
            {
                p2 = e.Location;
            }
            else
            {
                p1 = e.Location;
                p2 = null;
            }

            DibujarVentana();
        }

        private void Calcular_Click(object sender, EventArgs e)
        {
            if (Animando) return;

            if (p1 == null || p2 == null)
            {
                MessageBox.Show("Debes hacer clic dos veces para definir la línea.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (recorte == null)
            {
                MessageBox.Show("El objeto de recorte no está inicializado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            x0 = p1.Value.X;
            y0 = p1.Value.Y;
            x1 = p2.Value.X;
            y1 = p2.Value.Y;

            animando = true;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (recorte == null || g == null || bmp == null)
            {
                timer.Stop();
                animando = false;
                return;
            }

            try
            {
                bool fin = recorte.Paso(ref x0, ref y0, ref x1, ref y1, out aceptarFinal);

                // Dibujar cada paso
                g.Clear(Color.White);

                // Ventana
                g.DrawRectangle(Pens.Black,
                                recorte.xmin,
                                recorte.ymin,
                                recorte.xmax - recorte.xmin,
                                recorte.ymax - recorte.ymin);

                // Línea original tenue
                if (p1 != null && p2 != null)
                    g.DrawLine(Pens.LightGray, p1.Value, p2.Value);

                // Línea trabajada azul
                g.DrawLine(Pens.Blue, x0, y0, x1, y1);

                pictureBox1.Invalidate();

                if (fin)
                {
                    timer.Stop();
                    animando = false;

                    if (!aceptarFinal)
                        MessageBox.Show("La línea está completamente fuera de la ventana de recorte.",
                            "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                timer.Stop();
                animando = false;
                MessageBox.Show("Error durante el recorte paso a paso:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Reset_Click_1(object sender, EventArgs e)
        {
            if (timer != null)
                timer.Stop();

            animando = false;
            p1 = null;
            p2 = null;

            // Liberar recursos anteriores
            if (g != null)
            {
                g.Dispose();
                g = null;
            }

            if (bmp != null)
            {
                bmp.Dispose();
                bmp = null;
            }

            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            bmp = new Bitmap(ancho, alto);
            g = Graphics.FromImage(bmp);
            pictureBox1.Image = bmp;

            DibujarVentana();
        }

        private void Salir_Click_1(object sender, EventArgs e)
        {
            if (Animando && timer != null)
                timer.Stop();

            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Tick -= Timer_Tick;
                timer.Dispose();
                timer = null;
            }

            if (g != null)
            {
                g.Dispose();
                g = null;
            }

            if (bmp != null)
            {
                bmp.Dispose();
                bmp = null;
            }

            base.OnFormClosing(e);
        }
    }
}
