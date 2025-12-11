using System;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class Flood_Fill : Form
    {
        private CFloodFill algoritmo;
        private ColorDialog colorDialog;
        private Timer timerAnimacion;

        public Flood_Fill()
        {
            InitializeComponent();

            // Usar tamaño del PictureBox (más robusto que un tamaño fijo)
            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            // Crear la lógica con el tamaño deseado
            algoritmo = new CFloodFill(ancho, alto);

            // Asignar el bitmap al PictureBox
            pictureBox1.Image = algoritmo.Bitmap;

            // Color dialog
            colorDialog = new ColorDialog();

            // Evento de click en el PictureBox
            pictureBox1.MouseClick += PictureBox1_MouseClick;

            // Timer para animación
            timerAnimacion = new Timer();
            timerAnimacion.Interval = 5; // ajusta la velocidad (ms)
            timerAnimacion.Tick += TimerAnimacion_Tick;
        }

        private bool Animando => timerAnimacion != null && timerAnimacion.Enabled;

        private void PictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (algoritmo == null || algoritmo.Bitmap == null)
            {
                MessageBox.Show("El algoritmo Flood Fill no está inicializado correctamente.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Mientras rellena, no permitir más clics de relleno
            if (Animando && algoritmo.FloodEnProgreso)
            {
                MessageBox.Show("El relleno todavía está en progreso. Espera a que termine o presiona Reset.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Validar que el clic esté dentro del área del bitmap
            if (e.X < 0 || e.Y < 0 || e.X >= algoritmo.Bitmap.Width || e.Y >= algoritmo.Bitmap.Height)
            {
                MessageBox.Show("Haz clic dentro del área de dibujo.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!algoritmo.FiguraCerrada)
                {
                    // Agregar puntos y segmentos a la figura
                    algoritmo.AgregarPunto(e.X, e.Y);
                    pictureBox1.Invalidate();
                }
                else
                {
                    // Iniciar Flood Fill animado desde el click
                    if (!algoritmo.FloodEnProgreso)
                    {
                        bool iniciado = algoritmo.IniciarFlood(e.X, e.Y);
                        if (iniciado)
                        {
                            timerAnimacion.Start();
                        }
                        else
                        {
                            MessageBox.Show("No se puede iniciar Flood Fill desde ese punto.\n" +
                                            "Asegúrate de hacer clic dentro de la figura cerrada.",
                                            "Flood Fill",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Ya hay un Flood Fill en progreso.",
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se produjo un error al procesar el clic:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Procesar un bloque de píxeles (para animar)
                bool terminado = algoritmo.PasoFlood(200); // 200 píxeles por tick (ajustable)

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
            if (algoritmo == null)
            {
                MessageBox.Show("El algoritmo no está inicializado.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Animando || algoritmo.FloodEnProgreso)
            {
                MessageBox.Show("Hay un relleno en progreso. Espera a que finalice o utiliza Reset.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (algoritmo.NumeroPuntos >= 3 && !algoritmo.FiguraCerrada)
                {
                    algoritmo.CerrarFigura();
                    pictureBox1.Invalidate();
                    MessageBox.Show("La figura se ha cerrado.\nHaz clic dentro de la figura para aplicar Flood Fill (animado).",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (algoritmo.FiguraCerrada)
                {
                    MessageBox.Show("La figura ya está cerrada.\nHaz clic dentro para rellenar (animación).",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Dibuja al menos 3 puntos para cerrar una figura.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar la figura:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Reset_Click_1(object sender, EventArgs e)
        {
            if (timerAnimacion != null)
                timerAnimacion.Stop();

            if (algoritmo == null)
            {
                int ancho = Math.Max(pictureBox1.Width, 1);
                int alto = Math.Max(pictureBox1.Height, 1);
                algoritmo = new CFloodFill(ancho, alto);
            }

            try
            {
                algoritmo.Reset();
                pictureBox1.Image = algoritmo.Bitmap;
                pictureBox1.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al resetear la figura:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Salir_Click_1(object sender, EventArgs e)
        {
            if (timerAnimacion != null)
                timerAnimacion.Stop();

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
