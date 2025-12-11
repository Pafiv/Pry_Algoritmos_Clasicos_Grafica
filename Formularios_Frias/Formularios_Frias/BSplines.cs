using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class BSplines : Form
    {
        private Bitmap bmp;
        private Graphics g;
        private List<PointF> puntosControl;
        private CBSplines calculadora;

        // Animación
        private Timer animTimer;
        private List<PointF> curvaCompleta;
        private int animIndex; // índice del punto actual en la curva

        public BSplines()
        {
            InitializeComponent();

            // Reducir parpadeo
            this.DoubleBuffered = true;

            // Validar tamaño mínimo del pictureBox
            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            bmp = new Bitmap(ancho, alto);
            pictureBox1.Image = bmp;
            g = Graphics.FromImage(bmp);

            puntosControl = new List<PointF>();
            calculadora = new CBSplines();

            // Timer para animación
            animTimer = new Timer();
            animTimer.Interval = 10; // ms, ajusta la velocidad de la animación
            animTimer.Tick += AnimTimer_Tick;

            pictureBox1.MouseClick += PictureBox1_MouseClick;
            InicializarLienzo();
        }

        private bool Animando => animTimer != null && animTimer.Enabled;

        private void InicializarLienzo()
        {
            if (g == null || bmp == null)
                return;

            g.Clear(Color.White);
            puntosControl.Clear();
            curvaCompleta = null;
            animIndex = 0;
            pictureBox1.Invalidate();
        }

        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            // No permitir agregar puntos mientras se está animando
            if (Animando)
                return;

            if (g == null || bmp == null)
                return;

            // Validar que el clic esté dentro del área del pictureBox
            if (e.X < 0 || e.Y < 0 || e.X >= pictureBox1.Width || e.Y >= pictureBox1.Height)
                return;

            PointF punto = new PointF(e.X, e.Y);
            puntosControl.Add(punto);

            try
            {
                // Dibujar punto de control
                g.FillEllipse(Brushes.Blue, punto.X - 3, punto.Y - 3, 6, 6);

                // Dibujar líneas del polígono de control
                if (puntosControl.Count > 1)
                {
                    g.DrawLine(Pens.Gray,
                        puntosControl[puntosControl.Count - 2],
                        puntosControl[puntosControl.Count - 1]);
                }

                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al dibujar el punto de control:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Redibuja únicamente el polígono de control (puntos + líneas grises).
        /// </summary>
        private void RedibujarPoligonoControl()
        {
            if (g == null || bmp == null)
                return;

            g.Clear(Color.White);

            for (int i = 0; i < puntosControl.Count; i++)
            {
                PointF p = puntosControl[i];
                g.FillEllipse(Brushes.Blue, p.X - 3, p.Y - 3, 6, 6);

                if (i > 0)
                {
                    g.DrawLine(Pens.Gray, puntosControl[i - 1], puntosControl[i]);
                }
            }

            pictureBox1.Invalidate();
        }

        /// <summary>
        /// Prepara y arranca la animación de la B-Spline.
        /// </summary>
        private void DibujarBSplineAnimada()
        {
            if (puntosControl == null || puntosControl.Count < 4)
            {
                MessageBox.Show("Haz clic al menos 4 veces para definir los puntos de control.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (calculadora == null)
            {
                MessageBox.Show("La calculadora de B-Splines no está inicializada.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (g == null || bmp == null)
            {
                MessageBox.Show("El lienzo gráfico no está disponible.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Limpiar solo la curva, pero redibujar puntos y polígono de control
            RedibujarPoligonoControl();

            try
            {
                // Calcular todos los puntos de la B-Spline
                curvaCompleta = calculadora.Calcular(puntosControl, 60); // 60 muestras por segmento
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular la curva B-Spline:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                curvaCompleta = null;
                return;
            }

            if (curvaCompleta == null || curvaCompleta.Count < 2)
            {
                MessageBox.Show("No se generaron suficientes puntos de curva para dibujar.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            animIndex = 0;
            animTimer.Start();
            pictureBox1.Invalidate();
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (curvaCompleta == null || curvaCompleta.Count < 2 || g == null || bmp == null)
            {
                animTimer.Stop();
                return;
            }

            if (animIndex >= curvaCompleta.Count - 1)
            {
                animTimer.Stop();
                return;
            }

            try
            {
                // Dibujar un segmento de la curva en cada tick
                using (Pen splinePen = new Pen(Color.Red, 2))
                {
                    g.DrawLine(splinePen, curvaCompleta[animIndex], curvaCompleta[animIndex + 1]);
                }

                animIndex++;
                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                animTimer.Stop();
                MessageBox.Show("Error durante la animación de la curva:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón: CALCULAR
        private void Calcular_Click(object sender, EventArgs e)
        {
            if (Animando)
                return;

            DibujarBSplineAnimada();
        }

        // Botón: RESET
        private void Reset_Click_1(object sender, EventArgs e)
        {
            if (Animando)
                animTimer.Stop();

            if (bmp != null)
            {
                bmp.Dispose();
                bmp = null;
            }

            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            bmp = new Bitmap(ancho, alto);
            pictureBox1.Image = bmp;

            if (g != null)
            {
                g.Dispose();
                g = null;
            }

            g = Graphics.FromImage(bmp);
            InicializarLienzo();
        }

        // Botón: SALIR
        private void Salir_Click(object sender, EventArgs e)
        {
            if (Animando)
                animTimer.Stop();

            this.Close();
        }

        // Limpieza de recursos
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (animTimer != null)
            {
                animTimer.Stop();
                animTimer.Tick -= AnimTimer_Tick;
                animTimer.Dispose();
                animTimer = null;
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
