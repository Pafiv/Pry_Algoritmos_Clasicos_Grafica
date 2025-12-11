using System;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class Scanline : Form
    {
        private CScanline algoritmo;
        private Timer animTimer;

        public Scanline()
        {
            InitializeComponent();

            // Usar tamaño del PictureBox (más robusto que fijo 600x400)
            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            // Crear lógica con el tamaño deseado
            algoritmo = new CScanline(ancho, alto);

            // Asignar bitmap al PictureBox
            pictureBox1.Image = algoritmo.Bitmap;

            // Configurar Timer de animación
            animTimer = new Timer();
            animTimer.Interval = 2; // velocidad de animación
            animTimer.Tick += AnimarScanline;
        }

        private bool Animando => animTimer != null && animTimer.Enabled;

        private void Calcular_Click(object sender, EventArgs e)
        {
            if (algoritmo == null)
            {
                MessageBox.Show("El algoritmo Scanline no está inicializado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Animando)
            {
                MessageBox.Show("Ya hay una animación de Scanline en progreso.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                algoritmo.IniciarScanline();
                animTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar el algoritmo Scanline:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AnimarScanline(object sender, EventArgs e)
        {
            if (algoritmo == null || algoritmo.Bitmap == null)
            {
                animTimer.Stop();
                return;
            }

            try
            {
                // Ejecutar un paso del Scanline
                bool terminado = algoritmo.PasoScanline();

                // Refrescar la imagen
                pictureBox1.Image = algoritmo.Bitmap;
                pictureBox1.Invalidate();

                if (terminado)
                {
                    animTimer.Stop();
                }
            }
            catch (Exception ex)
            {
                animTimer.Stop();
                MessageBox.Show("Error durante la animación del Scanline:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Reset_Click_1(object sender, EventArgs e)
        {
            if (animTimer != null)
                animTimer.Stop();

            if (algoritmo == null)
            {
                int ancho = Math.Max(pictureBox1.Width, 1);
                int alto = Math.Max(pictureBox1.Height, 1);
                algoritmo = new CScanline(ancho, alto);
            }

            try
            {
                algoritmo.Reset();
                pictureBox1.Image = algoritmo.Bitmap;
                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al resetear el algoritmo Scanline:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presiona Calcular para aplicar el algoritmo Scanline de forma animada.",
                "Ayuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Salir_Click(object sender, EventArgs e)
        {
            if (Animando && animTimer != null)
                animTimer.Stop();

            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (animTimer != null)
            {
                animTimer.Stop();
                animTimer.Tick -= AnimarScanline;
                animTimer.Dispose();
                animTimer = null;
            }

            if (algoritmo != null && algoritmo.Bitmap != null)
            {
                algoritmo.Bitmap.Dispose();
            }

            base.OnFormClosing(e);
        }
    }
}
