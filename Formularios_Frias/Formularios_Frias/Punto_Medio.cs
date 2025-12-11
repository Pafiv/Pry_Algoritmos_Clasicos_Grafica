using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class Punto_Medio : Form
    {
        private CMidPoint algoritmo;
        private Timer timerAnimacion;
        private int indiceActual;
        private Bitmap lienzo;

        // Escala en píxeles por unidad (tamaño de cada “cuadro” de la rejilla)
        private const int escala = 20;

        public Punto_Medio()
        {
            InitializeComponent();

            // Mejora el repintado
            this.DoubleBuffered = true;

            // Configurar timer para la animación
            timerAnimacion = new Timer();
            timerAnimacion.Interval = 300; // milisegundos entre cuadros (ajusta la velocidad)
            timerAnimacion.Tick += TimerAnimacion_Tick;
        }

        // ==========================
        // VALIDACIONES DE ENTRADA
        // ==========================
        private bool ValidarEntradas(out int x0, out int y0, out int x1, out int y1)
        {
            x0 = y0 = x1 = y1 = 0;

            // 1) Validar que no estén vacíos
            if (string.IsNullOrWhiteSpace(Xi.Text) ||
                string.IsNullOrWhiteSpace(Yi.Text) ||
                string.IsNullOrWhiteSpace(Xf.Text) ||
                string.IsNullOrWhiteSpace(Yf.Text))
            {
                MessageBox.Show("Por favor, llena todos los campos (Xi, Yi, Xf, Yf).",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 2) Validar que sean enteros
            if (!int.TryParse(Xi.Text, out x0))
            {
                MessageBox.Show("Xi debe ser un número entero.",
                    "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Xi.Focus();
                return false;
            }

            if (!int.TryParse(Yi.Text, out y0))
            {
                MessageBox.Show("Yi debe ser un número entero.",
                    "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Yi.Focus();
                return false;
            }

            if (!int.TryParse(Xf.Text, out x1))
            {
                MessageBox.Show("Xf debe ser un número entero.",
                    "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Xf.Focus();
                return false;
            }

            if (!int.TryParse(Yf.Text, out y1))
            {
                MessageBox.Show("Yf debe ser un número entero.",
                    "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Yf.Focus();
                return false;
            }

            // 3) (Opcional) Validar rango lógico para que se vea en el lienzo
            int min = -50;
            int max = 50;

            if (x0 < min || x0 > max || y0 < min || y0 > max ||
                x1 < min || x1 > max || y1 < min || y1 > max)
            {
                MessageBox.Show($"Los valores deben estar entre {min} y {max} para visualizarse correctamente.",
                    "Fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Inicializa el lienzo, dibuja fondo, rejilla y ejes.
        /// </summary>
        private void IniciarLienzo()
        {
            // Crear un bitmap nuevo donde vamos a dibujar
            if (lienzo != null)
                lienzo.Dispose();

            int ancho = Math.Max(pictureBox1.Width, 1);
            int alto = Math.Max(pictureBox1.Height, 1);

            lienzo = new Bitmap(ancho, alto);
            pictureBox1.Image = lienzo;

            using (Graphics g = Graphics.FromImage(lienzo))
            {
                // Fondo
                g.Clear(Color.White);

                // ====== DIBUJAR REJILLA ======
                using (Pen penGrid = new Pen(Color.LightGray))
                {
                    penGrid.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;

                    // Líneas verticales cada "escala"
                    for (int x = 0; x <= pictureBox1.Width; x += escala)
                    {
                        g.DrawLine(penGrid, x, 0, x, pictureBox1.Height);
                    }

                    // Líneas horizontales cada "escala"
                    for (int y = 0; y <= pictureBox1.Height; y += escala)
                    {
                        g.DrawLine(penGrid, 0, y, pictureBox1.Width, y);
                    }
                }

                // ====== DIBUJAR EJES X e Y ======
                using (Pen penAxis = new Pen(Color.Black, 2))
                {
                    // Eje X: y lógico = 0 → parte inferior
                    int yAxisX = pictureBox1.Height - 0 * escala;
                    g.DrawLine(penAxis, 0, yAxisX, pictureBox1.Width, yAxisX);

                    // Eje Y: x lógico = 0 → borde izquierdo
                    int xAxisY = 0 * escala;
                    g.DrawLine(penAxis, xAxisY, 0, xAxisY, pictureBox1.Height);
                }
            }
        }

        /// <summary>
        /// Dibuja un “pixel” correspondiente al punto lógico del algoritmo de punto medio.
        /// </summary>
        private void DibujarPunto(int indice)
        {
            if (algoritmo == null || lienzo == null) return;
            if (algoritmo.Puntos == null) return;
            if (indice < 0 || indice >= algoritmo.Puntos.Count) return;

            // Punto lógico (coordenadas calculadas por CMidPoint)
            Point pLogico = algoritmo.Puntos[indice];

            // Convertir a coordenadas del PictureBox con la misma escala
            int xPix = pLogico.X * escala;
            int yPix = pictureBox1.Height - (pLogico.Y + 1) * escala;

            using (Graphics g = Graphics.FromImage(lienzo))
            {
                // Dibujar solo un "punto" (pequeño cuadrado para que sea visible)
                int tamPixel = 6; // puedes ajustar a 3, 4, 5, etc.
                g.FillRectangle(
                    Brushes.Black,
                    xPix + (escala - tamPixel) / 2,
                    yPix + (escala - tamPixel) / 2,
                    tamPixel,
                    tamPixel
                );
            }

            pictureBox1.Invalidate();
        }

        /// <summary>
        /// Avanza la animación punto a punto.
        /// </summary>
        private void TimerAnimacion_Tick(object sender, EventArgs e)
        {
            if (algoritmo == null || algoritmo.Puntos == null)
            {
                timerAnimacion.Stop();
                return;
            }

            if (indiceActual >= algoritmo.Puntos.Count)
            {
                timerAnimacion.Stop();
                return;
            }

            DibujarPunto(indiceActual);
            indiceActual++;
        }

        /// <summary>
        /// Botón Calcular: ejecuta Punto Medio, llena la tabla y arranca la animación.
        /// </summary>
        private void Calcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar primero las entradas
                if (!ValidarEntradas(out int x0, out int y0, out int x1, out int y1))
                    return;

                // Detener animación previa
                timerAnimacion.Stop();
                indiceActual = 0;

                // Crear algoritmo de Punto Medio
                algoritmo = new CMidPoint(x0, y0, x1, y1);

                // Validar que haya puntos generados
                if (algoritmo.Puntos == null || algoritmo.Puntos.Count == 0)
                {
                    MessageBox.Show("No se generaron puntos para la línea especificada.",
                        "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Tabla.DataSource = null;
                    return;
                }

                // Mostrar tabla en el DataGridView
                Tabla.DataSource = algoritmo.Tabla;

                // Preparar animación
                IniciarLienzo();
                timerAnimacion.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al calcular la línea.\n\nDetalle: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Botón Reset: limpia todo.
        /// </summary>
        private void Reset_Click(object sender, EventArgs e)
        {
            timerAnimacion.Stop();
            algoritmo = null;
            indiceActual = 0;

            Xi.Clear();
            Yi.Clear();
            Xf.Clear();
            Yf.Clear();

            Tabla.DataSource = null;

            if (lienzo != null)
            {
                lienzo.Dispose();
                lienzo = null;
            }

            pictureBox1.Image = null;
        }

        /// <summary>
        /// Botón Salir: cierra el formulario.
        /// </summary>
        private void Salir_Click(object sender, EventArgs e)
        {
            this.Close();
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

            if (lienzo != null)
            {
                lienzo.Dispose();
                lienzo = null;
            }

            base.OnFormClosing(e);
        }
    }
}
