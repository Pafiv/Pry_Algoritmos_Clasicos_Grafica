using System;
using System.Collections.Generic;
using System.Drawing;

namespace Formularios_Frias
{
    public class CBoundaryFill
    {
        private Bitmap bmp;
        private Graphics g;
        private List<Point> polygonPoints;

        private Color boundaryColor;
        private Color fillColor;

        // Para animación
        private Stack<Point> pila;
        private bool rellenoEnProgreso;

        public CBoundaryFill(int width, int height)
        {
            bmp = new Bitmap(width, height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            // Polígono de ejemplo (puedes cambiarlo)
            polygonPoints = new List<Point>
            {
                new Point(100, 150),
                new Point(200, 100),
                new Point(300, 150),
                new Point(280, 250),
                new Point(120, 250)
            };

            boundaryColor = Color.Black;
            fillColor = Color.Red;

            pila = new Stack<Point>();
            rellenoEnProgreso = false;

            DibujarPoligono();
        }

        public Bitmap Bitmap => bmp;

        public Color FillColor
        {
            get => fillColor;
            set => fillColor = value;
        }

        public bool RellenoEnProgreso => rellenoEnProgreso;

        /// <summary>
        /// Dibuja el polígono de frontera.
        /// </summary>
        private void DibujarPoligono()
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                using (Pen pen = new Pen(boundaryColor, 2))
                {
                    g.DrawPolygon(pen, polygonPoints.ToArray());
                }
            }
        }

        /// <summary>
        /// Inicia el algoritmo Boundary Fill desde el punto (x, y).
        /// Solo prepara la pila para la animación.
        /// </summary>
        public bool IniciarRelleno(int x, int y)
        {
            if (x < 0 || x >= bmp.Width || y < 0 || y >= bmp.Height)
                return false;

            Color c = bmp.GetPixel(x, y);

            // No tiene sentido empezar si ya es frontera o color de relleno
            if (c.ToArgb() == boundaryColor.ToArgb() ||
                c.ToArgb() == fillColor.ToArgb())
                return false;

            pila.Clear();
            pila.Push(new Point(x, y));
            rellenoEnProgreso = true;
            return true;
        }

        /// <summary>
        /// Ejecuta un bloque del algoritmo Boundary Fill (para animación).
        /// Procesa hasta maxPixeles en este paso.
        /// Devuelve true si ya terminó.
        /// </summary>
        public bool PasoRelleno(int maxPixeles = 200)
        {
            if (!rellenoEnProgreso) return true;

            int procesados = 0;

            while (pila.Count > 0 && procesados < maxPixeles)
            {
                Point p = pila.Pop();

                if (p.X < 0 || p.X >= bmp.Width || p.Y < 0 || p.Y >= bmp.Height)
                    continue;

                Color c = bmp.GetPixel(p.X, p.Y);

                if (c.ToArgb() != boundaryColor.ToArgb() &&
                    c.ToArgb() != fillColor.ToArgb())
                {
                    bmp.SetPixel(p.X, p.Y, fillColor);

                    // 4-conectado (puedes ampliar a 8-conectado si quieres)
                    pila.Push(new Point(p.X + 1, p.Y));
                    pila.Push(new Point(p.X - 1, p.Y));
                    pila.Push(new Point(p.X, p.Y + 1));
                    pila.Push(new Point(p.X, p.Y - 1));

                    procesados++;
                }
            }

            if (pila.Count == 0)
            {
                rellenoEnProgreso = false;
                return true; // terminado
            }

            return false; // sigue
        }

        /// <summary>
        /// Reinicia el bitmap y vuelve a dibujar el polígono.
        /// </summary>
        public void Reset()
        {
            bmp = new Bitmap(bmp.Width, bmp.Height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            pila.Clear();
            rellenoEnProgreso = false;

            DibujarPoligono();
        }
    }
}
