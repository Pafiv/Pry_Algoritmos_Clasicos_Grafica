using System;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class BoundaryFill : Form
    {
        private CBoundaryFill algoritmo;
        private Timer timerAnimacion;
        private ColorDialog colorDialog;

        public BoundaryFill()
        {
            InitializeComponent();

            // Crear lógica con bitmap del tamaño del PictureBox (más robusto que fijar 600x400)
            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            algoritmo = new CBoundaryFill(ancho, alto);

            // Mostrar bitmap en el PictureBox
            pictureBox1.Image = algoritmo.Bitmap;

            // Timer para animación
            timerAnimacion = new Timer();
            timerAnimacion.Interval = 10;  // velocidad de relleno
            timerAnimacion.Tick += TimerAnimacion_Tick;

            // ColorDialog para elegir color de relleno
            colorDialog = new ColorDialog();

            // Click sobre el PictureBox para elegir el punto de inicio
            pictureBox1.MouseClick += PictureBox1_MouseClick;
        }

        private bool Animando => timerAnimacion != null && timerAnimacion.Enabled;

        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            // Validaciones básicas
            if (algoritmo == null || algoritmo.Bitmap == null)
            {
                MessageBox.Show("El algoritmo no está inicializado correctamente.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Animando)
            {
                MessageBox.Show("El relleno aún está en progreso. Espera a que termine antes de iniciar uno nuevo.",
                    "Boundary Fill", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Validar que el clic esté dentro de los límites del bitmap
            if (e.X < 0 || e.Y < 0 || e.X >= algoritmo.Bitmap.Width || e.Y >= algoritmo.Bitmap.Height)
            {
                MessageBox.Show("Haz clic dentro del área de dibujo.",
                    "Boundary Fill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar si es posible iniciar el relleno desde ese punto
            if (!algoritmo.RellenoEnProgreso)
            {
                bool ok;

                try
                {
                    ok = algoritmo.IniciarRelleno(e.X, e.Y);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Se produjo un error al iniciar el relleno:\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (ok)
                {
                    timerAnimacion.Start();
                }
                else
                {
                    MessageBox.Show(
                        "No se puede iniciar el relleno desde ese punto.\n" +
                        "Haz clic dentro del polígono, lejos del borde.",
                        "Boundary Fill",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void TimerAnimacion_Tick(object sender, EventArgs e)
        {
            if (algoritmo == null || algoritmo.Bitmap == null)
            {
                timerAnimacion.Stop();
                return;
            }

            try
            {
                // Paso a paso: rellena cierto número de píxeles por tick
                bool terminado = algoritmo.PasoRelleno(300); // píxeles por tick

                pictureBox1.Invalidate();

                if (terminado)
                {
                    timerAnimacion.Stop();
                }
            }
            catch (Exception ex)
            {
                timerAnimacion.Stop();
                MessageBox.Show("Se produjo un error durante el relleno:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Calcular_Click(object sender, EventArgs e)
        {
            if (Animando || (algoritmo != null && algoritmo.RellenoEnProgreso))
            {
                MessageBox.Show("Ya hay un relleno en progreso. Espera a que termine o resetea.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                "Haz clic dentro del polígono en el área de dibujo para iniciar el algoritmo Boundary Fill (animado).",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void Reset_Click_1(object sender, EventArgs e)
        {
            if (timerAnimacion != null)
                timerAnimacion.Stop();

            if (algoritmo == null)
            {
                // En caso de que se haya quedado nulo por algún error
                int ancho = Math.Max(pictureBox1.Width, 1);
                int alto = Math.Max(pictureBox1.Height, 1);
                algoritmo = new CBoundaryFill(ancho, alto);
            }

            try
            {
                algoritmo.Reset();
                pictureBox1.Image = algoritmo.Bitmap;
                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al resetear el algoritmo:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Salir_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (algoritmo == null)
            {
                MessageBox.Show("El algoritmo no está inicializado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    algoritmo.FillColor = colorDialog.Color;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo aplicar el color de relleno:\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (timerAnimacion != null)
            {
                timerAnimacion.Stop();
                timerAnimacion.Tick -= TimerAnimacion_Tick;
                timerAnimacion.Dispose();
                timerAnimacion = null;
            }

            if (colorDialog != null)
            {
                colorDialog.Dispose();
                colorDialog = null;
            }

            if (algoritmo != null && algoritmo.Bitmap != null)
            {
                algoritmo.Bitmap.Dispose();
            }

            base.OnFormClosing(e);
        }
    }
}
