using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Formularios_Frias
{
    public partial class DDA : Form
    {
        private CDDA algoritmo;
        private Timer timerAnimacion;
        private int indiceActual;
        private Bitmap lienzo;
        private const int escala = 20;

        public DDA()
        {
            InitializeComponent();

            // Configuramos el timer para la animación
            timerAnimacion = new Timer();
            timerAnimacion.Interval = 300; // ms entre puntos (ajusta velocidad)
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
            //    Ajusta este rango a tu gusto o elimínalo si no lo necesitas.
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

        private void IniciarLienzo()
        {
            // Crear un bitmap nuevo donde vamos a dibujar
            if (lienzo != null)
                lienzo.Dispose();

            lienzo = new Bitmap(pictureBox1.Width, pictureBox1.Height);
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
                    // Eje X: y = 0 (parte inferior en nuestro sistema lógico)
                    int yAxisX = pictureBox1.Height - 0 * escala; // y lógico = 0
                    g.DrawLine(penAxis, 0, yAxisX, pictureBox1.Width, yAxisX);

                    // Eje Y: x = 0 (borde izquierdo)
                    int xAxisY = 0 * escala; // x lógico = 0
                    g.DrawLine(penAxis, xAxisY, 0, xAxisY, pictureBox1.Height);
                }
            }
        }

        private Point TransformarPunto(Point p)
        {
            // Origen en la esquina inferior izquierda del PictureBox
            int x = p.X * escala;
            int y = pictureBox1.Height - p.Y * escala;

            return new Point(x, y);
        }

        private void DibujarPunto(int indice)
        {
            if (algoritmo == null || lienzo == null) return;
            if (algoritmo.Puntos == null) return;
            if (indice < 0 || indice >= algoritmo.Puntos.Count) return;

            Point pLogico = algoritmo.Puntos[indice];
            Point pPantalla = TransformarPunto(pLogico);

            using (Graphics g = Graphics.FromImage(lienzo))
            {
                int tamaño = 4; // tamaño del "pixel" que se dibuja
                g.FillRectangle(Brushes.Black, pPantalla.X, pPantalla.Y, tamaño, tamaño);
            }

            pictureBox1.Invalidate();
        }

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

        private void Calcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar datos antes de calcular
                if (!ValidarEntradas(out int x0, out int y0, out int x1, out int y1))
                    return;

                // Detener cualquier animación anterior
                timerAnimacion.Stop();
                indiceActual = 0;

                // Crear el algoritmo
                algoritmo = new CDDA(x0, y0, x1, y1);

                // Validar que el algoritmo haya generado puntos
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
                MessageBox.Show($"Ocurrió un error al calcular la línea.\n\nDetalle: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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

        private void Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Estos eventos los puedes dejar vacíos si no los usas
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void Xi_TextChanged(object sender, EventArgs e) { }
        private void Xf_TextChanged(object sender, EventArgs e) { }
        private void Yi_TextChanged(object sender, EventArgs e) { }
        private void Yf_TextChanged(object sender, EventArgs e) { }
    }
}
