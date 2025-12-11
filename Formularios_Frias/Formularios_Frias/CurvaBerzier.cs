using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class CurvaBerzier : Form
    {
        private Bitmap bmp;
        private Graphics g;
        private List<PointF> puntosControl;
        private CBezier calculadora;

        // Animación
        private Timer animTimer;
        private List<PointF> puntosCurva;
        private int indiceCurva;

        public CurvaBerzier()
        {
            InitializeComponent();

            // Doble buffer para menos parpadeo
            this.DoubleBuffered = true;

            // Asegurar tamaño mínimo del lienzo
            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            bmp = new Bitmap(ancho, alto);
            pictureBox1.Image = bmp;
            g = Graphics.FromImage(bmp);

            puntosControl = new List<PointF>();
            calculadora = new CBezier();

            pictureBox1.MouseClick += PictureBox1_MouseClick;

            // Timer de animación
            animTimer = new Timer();
            animTimer.Interval = 5;     // Ajusta la velocidad aquí (ms)
            animTimer.Tick += AnimTimer_Tick;

            LimpiarLienzo();
        }

        private bool Animando => animTimer != null && animTimer.Enabled;

        // -------------------------
        // Captura clics del usuario
        // -------------------------
        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            // No permitir agregar puntos mientras se anima
            if (Animando)
                return;

            if (bmp == null || g == null)
                return;

            // Validar coordenadas dentro del PictureBox
            if (e.X < 0 || e.Y < 0 || e.X >= pictureBox1.Width || e.Y >= pictureBox1.Height)
                return;

            PointF p = new PointF(e.X, e.Y);
            puntosControl.Add(p);

            try
            {
                // Dibuja el punto
                g.FillEllipse(Brushes.Blue, p.X - 3, p.Y - 3, 6, 6);

                // Dibuja líneas entre puntos de control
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

        // -------------------------
        // Dibuja la curva ANIMADA
        // -------------------------
        private void DibujarCurvaAnimada()
        {
            if (puntosControl == null || puntosControl.Count < 2)
            {
                MessageBox.Show("Debes ingresar al menos 2 puntos de control.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (calculadora == null)
            {
                MessageBox.Show("La calculadora de curvas Bézier no está inicializada.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (bmp == null || g == null)
            {
                MessageBox.Show("El lienzo gráfico no está disponible.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Limpia solo la curva, pero redibujamos puntos y líneas guía
                g.Clear(Color.White);

                // Redibujar puntos y polígono de control
                for (int i = 0; i < puntosControl.Count; i++)
                {
                    PointF p = puntosControl[i];
                    g.FillEllipse(Brushes.Blue, p.X - 3, p.Y - 3, 6, 6);

                    if (i > 0)
                    {
                        g.DrawLine(Pens.Gray, puntosControl[i - 1], puntosControl[i]);
                    }
                }

                // Calculamos TODOS los puntos de la curva (con N puntos de control)
                puntosCurva = calculadora.Calcular(puntosControl, 1000);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular o redibujar la curva Bézier:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                puntosCurva = null;
                return;
            }

            if (puntosCurva == null || puntosCurva.Count < 2)
            {
                MessageBox.Show("No se generaron suficientes puntos para dibujar la curva.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            indiceCurva = 0;
            animTimer.Start();
            pictureBox1.Invalidate();
        }

        // -------------------------
        // Tick del Timer: dibuja tramo a tramo
        // -------------------------
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (puntosCurva == null || puntosCurva.Count < 2 || g == null || bmp == null)
            {
                animTimer.Stop();
                return;
            }

            if (indiceCurva >= puntosCurva.Count - 1)
            {
                animTimer.Stop();
                return;
            }

            try
            {
                using (Pen pen = new Pen(Color.Red, 2))
                {
                    g.DrawLine(pen, puntosCurva[indiceCurva], puntosCurva[indiceCurva + 1]);
                }

                indiceCurva++;
                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                animTimer.Stop();
                MessageBox.Show("Error durante la animación de la curva:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------
        // Botón: CALCULAR
        // -------------------------
        private void Calcular_Click(object sender, EventArgs e)
        {
            if (Animando)
                return;

            DibujarCurvaAnimada();
        }

        // -------------------------
        // Botón: RESET
        // -------------------------
        private void Reset_Click(object sender, EventArgs e)
        {
            if (Animando)
                animTimer.Stop();

            LimpiarLienzo();
        }

        // -------------------------
        // Botón: SALIR
        // -------------------------
        private void Salir_Click_1(object sender, EventArgs e)
        {
            if (Animando)
                animTimer.Stop();

            Close();
        }

        // -------------------------
        // Limpia pantalla
        // -------------------------
        private void LimpiarLienzo()
        {
            if (g == null || bmp == null)
                return;

            g.Clear(Color.White);
            puntosControl?.Clear();
            puntosCurva = null;
            indiceCurva = 0;
            pictureBox1.Invalidate();
        }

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
