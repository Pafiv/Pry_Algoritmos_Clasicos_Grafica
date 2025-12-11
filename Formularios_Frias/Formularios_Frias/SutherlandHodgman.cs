using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FRMAlgoritmos;

namespace Formularios_Frias
{
    public partial class SutherlandHodgman : Form
    {
        private Bitmap bmp;
        private Graphics g;
        private List<Point> polygon;
        private CSutherlandHodgman recortador;

        // Animación
        private Timer animTimer;
        private List<Point> clippedPolygon;

        // Índice del lado que se está animando (punto i → punto i+1)
        private int animSegmentIndex;
        // Paso actual dentro del lado
        private int animSegmentStep;
        // Número de pasos por lado (a más grande, animación más suave)
        private const int animSegmentMaxSteps = 25;

        private PointF animStart;
        private PointF animEnd;
        private PointF animCurrent;

        public SutherlandHodgman()
        {
            InitializeComponent();

            // Reducir parpadeo
            this.DoubleBuffered = true;

            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            bmp = new Bitmap(ancho, alto);
            pictureBox1.Image = bmp;
            g = Graphics.FromImage(bmp);

            // Ventana de recorte fija: xmin=150, ymin=100, width=200, height=150
            Rectangle clipWindow = new Rectangle(150, 100, 200, 150);
            recortador = new CSutherlandHodgman(clipWindow);

            polygon = new List<Point>();

            // Timer para animación
            animTimer = new Timer();
            animTimer.Interval = 15; // ms (ajusta la velocidad de la animación)
            animTimer.Tick += AnimTimer_Tick;

            DibujarEscena();

            // Captura de clics en el área de dibujo
            pictureBox1.MouseClick += PictureBox1_MouseClick;
        }

        private bool Animando => animTimer != null && animTimer.Enabled;

        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            // No permitir modificar los vértices mientras anima
            if (Animando)
                return;

            if (bmp == null || g == null)
                return;

            // Validar clic dentro del PictureBox
            if (e.X < 0 || e.Y < 0 || e.X >= pictureBox1.Width || e.Y >= pictureBox1.Height)
                return;

            polygon.Add(e.Location);
            DibujarEscena();
        }

        private void DibujarEscena()
        {
            if (g == null || bmp == null || recortador == null)
                return;

            g.Clear(Color.White);

            // Dibujar ventana de recorte
            using (Pen ventanaPen = new Pen(Color.Black, 2))
            {
                g.DrawRectangle(ventanaPen, recortador.ClipWindow);
            }

            // Dibujar polígono original en rojo
            using (Pen polyPen = new Pen(Color.Red, 2))
            {
                if (polygon.Count > 1)
                    g.DrawPolygon(polyPen, polygon.ToArray());
                else if (polygon.Count == 1)
                    g.FillEllipse(Brushes.Red, polygon[0].X - 2, polygon[0].Y - 2, 4, 4);
            }

            pictureBox1.Invalidate();
        }

        // Botón CALCULAR
        private void Calcular_Click(object sender, EventArgs e)
        {
            if (Animando)
                return;

            if (recortador == null)
            {
                MessageBox.Show("El recortador Sutherland-Hodgman no está inicializado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (polygon == null || polygon.Count < 3)
            {
                MessageBox.Show("Debes hacer clic al menos 3 veces para definir un polígono.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Llama a la clase de cálculo
                List<Point> resultado = recortador.ClipPolygon(polygon);

                // Redibuja la escena base (ventana + polígono original)
                DibujarEscena();

                if (resultado == null || resultado.Count < 2)
                {
                    MessageBox.Show("El polígono queda completamente fuera de la ventana de recorte.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clippedPolygon = null;
                    pictureBox1.Invalidate();
                    return;
                }

                // Configura animación para todos los lados
                clippedPolygon = resultado;
                animSegmentIndex = 0;
                animSegmentStep = 0;

                // Primer segmento: punto 0 → punto 1 (siempre hay al menos 2)
                animStart = clippedPolygon[0];
                animEnd = clippedPolygon[1];
                animCurrent = animStart;

                animTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al recortar el polígono:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Animación suave del polígono recortado
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (clippedPolygon == null || clippedPolygon.Count < 2 || g == null || bmp == null)
            {
                animTimer.Stop();
                return;
            }

            // Si ya hemos terminado todos los lados
            if (animSegmentIndex >= clippedPolygon.Count)
            {
                animTimer.Stop();
                return;
            }

            try
            {
                // Si ya se completaron todos los pasos de este lado, pasar al siguiente
                if (animSegmentStep >= animSegmentMaxSteps)
                {
                    // Aseguramos dibujar el final exacto del lado
                    using (Pen clippedPen = new Pen(Color.Blue, 2))
                    {
                        g.DrawLine(clippedPen, animCurrent, animEnd);
                    }

                    // Pasar al siguiente lado
                    animSegmentIndex++;
                    animSegmentStep = 0;

                    if (animSegmentIndex >= clippedPolygon.Count)
                    {
                        // Cerramos el polígono: último punto con el primero
                        using (Pen clippedPen = new Pen(Color.Blue, 2))
                        {
                            PointF ultimo = clippedPolygon[clippedPolygon.Count - 1];
                            PointF primero = clippedPolygon[0];
                            g.DrawLine(clippedPen, ultimo, primero);
                        }

                        pictureBox1.Invalidate();
                        animTimer.Stop();
                        return;
                    }

                    // Nuevo segmento: punto i → punto i+1 (o al primero si es el último)
                    int startIndex = animSegmentIndex;
                    int endIndex = (startIndex + 1) % clippedPolygon.Count;

                    animStart = clippedPolygon[startIndex];
                    animEnd = clippedPolygon[endIndex];
                    animCurrent = animStart;

                    pictureBox1.Invalidate();
                    return;
                }

                // Interpolación dentro del lado actual
                float t = (animSegmentStep + 1) / (float)animSegmentMaxSteps;
                PointF nextPoint = new PointF(
                    animStart.X + (animEnd.X - animStart.X) * t,
                    animStart.Y + (animEnd.Y - animStart.Y) * t
                );

                using (Pen clippedPen = new Pen(Color.Blue, 2))
                {
                    g.DrawLine(clippedPen, animCurrent, nextPoint);
                }

                animCurrent = nextPoint;
                animSegmentStep++;

                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                animTimer.Stop();
                MessageBox.Show("Error durante la animación del polígono recortado:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón RESET
        private void Reset_Click(object sender, EventArgs e)
        {
            if (Animando)
                animTimer.Stop();

            if (polygon != null)
                polygon.Clear();

            clippedPolygon = null;
            animSegmentIndex = 0;
            animSegmentStep = 0;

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
            pictureBox1.Image = bmp;
            g = Graphics.FromImage(bmp);

            DibujarEscena();
        }

        // Botón SALIR
        private void Salir_Click_1(object sender, EventArgs e)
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
