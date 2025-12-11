using System;
using System.Collections.Generic;
using System.Drawing;

namespace Formularios_Frias
{
    public class CFloodFill
    {
        private Bitmap bmp;
        private Graphics g;
        private Color fillColor;
        private List<Point> figura;
        private bool figuraCerrada;

        // Para animación
        private Stack<Point> floodStack;
        private Color floodOriginalColor;
        private Color floodReplacementColor;
        private bool floodEnProgreso;

        public CFloodFill(int width, int height)
        {
            bmp = new Bitmap(width, height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            fillColor = Color.Red;
            figura = new List<Point>();
            figuraCerrada = false;

            floodStack = new Stack<Point>();
            floodEnProgreso = false;
        }

        public Bitmap Bitmap => bmp;
        public bool FiguraCerrada => figuraCerrada;
        public int NumeroPuntos => figura.Count;
        public Color FillColor
        {
            get => fillColor;
            set => fillColor = value;
        }

        public bool FloodEnProgreso => floodEnProgreso;

        /// <summary>
        /// Agrega un punto a la figura (si aún no está cerrada) y dibuja el vértice y el segmento.
        /// </summary>
        public void AgregarPunto(int x, int y)
        {
            if (figuraCerrada) return;

            Point p = new Point(x, y);
            figura.Add(p);

            // Dibuja el punto
            g.FillEllipse(Brushes.Blue, x - 2, y - 2, 4, 4);

            // Dibuja el segmento desde el anterior
            if (figura.Count > 1)
            {
                g.DrawLine(Pens.Gray, figura[figura.Count - 2], figura[figura.Count - 1]);
            }
        }

        /// <summary>
        /// Cierra la figura y la rellena con gris claro.
        /// </summary>
        public void CerrarFigura()
        {
            if (figura.Count >= 3 && !figuraCerrada)
            {
                // Cierra el polígono
                g.DrawLine(Pens.Black, figura[figura.Count - 1], figura[0]);
                g.FillPolygon(Brushes.LightGray, figura.ToArray());
                figuraCerrada = true;
            }
        }

        /// <summary>
        /// Prepara la animación de Flood Fill desde (x, y).
        /// No llena todavía, sólo inicializa la pila.
        /// </summary>
        public bool IniciarFlood(int x, int y)
        {
            if (!figuraCerrada) return false;
            if (x < 0 || x >= bmp.Width || y < 0 || y >= bmp.Height) return false;

            floodOriginalColor = bmp.GetPixel(x, y);
            floodReplacementColor = fillColor;

            if (floodOriginalColor.ToArgb() == floodReplacementColor.ToArgb())
                return false;

            floodStack.Clear();
            floodStack.Push(new Point(x, y));
            floodEnProgreso = true;
            return true;
        }

        /// <summary>
        /// Ejecuta una parte del Flood Fill (para animación).
        /// Procesa hasta maxPixeles en este paso.
        /// Devuelve true si ya terminó.
        /// </summary>
        public bool PasoFlood(int maxPixeles = 100)
        {
            if (!floodEnProgreso) return true;

            int procesados = 0;

            while (floodStack.Count > 0 && procesados < maxPixeles)
            {
                Point p = floodStack.Pop();

                if (p.X < 0 || p.X >= bmp.Width || p.Y < 0 || p.Y >= bmp.Height)
                    continue;

                if (bmp.GetPixel(p.X, p.Y).ToArgb() == floodOriginalColor.ToArgb())
                {
                    bmp.SetPixel(p.X, p.Y, floodReplacementColor);

                    floodStack.Push(new Point(p.X + 1, p.Y));
                    floodStack.Push(new Point(p.X - 1, p.Y));
                    floodStack.Push(new Point(p.X, p.Y + 1));
                    floodStack.Push(new Point(p.X, p.Y - 1));

                    procesados++;
                }
            }

            if (floodStack.Count == 0)
            {
                floodEnProgreso = false;
                return true; // terminado
            }

            return false; // aún sigue
        }

        /// <summary>
        /// Limpia todo y deja el lienzo en blanco.
        /// </summary>
        public void Reset()
        {
            figura.Clear();
            figuraCerrada = false;
            g.Clear(Color.White);

            floodStack.Clear();
            floodEnProgreso = false;
        }
    }
}
