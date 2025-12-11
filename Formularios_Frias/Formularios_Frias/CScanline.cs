using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Formularios_Frias
{
    public class CScanline
    {
        private Bitmap bmp;
        private List<Point> polygonPoints;
        private List<Point> vertices;
        private int yActual, yMin, yMax;
        private Color fillColor = Color.FromArgb(255, 255, 215, 0); // Amarillo fuerte visible

        public CScanline(int width, int height)
        {
            bmp = new Bitmap(width, height);

            // Definimos el polígono (igual que en tu código original)
            polygonPoints = new List<Point>
            {
                new Point(100, 150),
                new Point(200, 100),
                new Point(300, 150),
                new Point(280, 250),
                new Point(120, 250)
            };

            // Dibujar el polígono inicial
            DrawPolygon();
        }

        public Bitmap Bitmap => bmp;

        /// <summary>
        /// Dibuja el polígono sobre el bitmap.
        /// </summary>
        private void DrawPolygon()
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                using (Pen pen = new Pen(Color.Black, 2))
                {
                    g.DrawPolygon(pen, polygonPoints.ToArray());
                }
            }
        }

        /// <summary>
        /// Inicia el algoritmo Scanline (prepara yActual, yMin, yMax).
        /// </summary>
        public void IniciarScanline()
        {
            vertices = polygonPoints;
            yMin = vertices.Min(p => p.Y);
            yMax = vertices.Max(p => p.Y);
            yActual = yMin;
        }

        /// <summary>
        /// Ejecuta UN paso de Scanline (una línea horizontal).
        /// Devuelve true si ya terminó (yActual > yMax).
        /// </summary>
        public bool PasoScanline()
        {
            if (yActual > yMax)
                return true; // ya terminó

            List<int> intersecciones = new List<int>();

            for (int i = 0; i < vertices.Count; i++)
            {
                Point p1 = vertices[i];
                Point p2 = vertices[(i + 1) % vertices.Count];

                if (p1.Y == p2.Y) continue; // arista horizontal

                // Verificar si la scanline intersecta el segmento
                if ((yActual >= p1.Y && yActual < p2.Y) || (yActual >= p2.Y && yActual < p1.Y))
                {
                    float x = p1.X + (float)(yActual - p1.Y) * (p2.X - p1.X) / (float)(p2.Y - p1.Y);
                    intersecciones.Add((int)x);
                }
            }

            intersecciones.Sort();

            // Rellenar en pares
            for (int i = 0; i < intersecciones.Count - 1; i += 2)
            {
                int xStart = intersecciones[i];
                int xEnd = intersecciones[i + 1];

                for (int x = xStart; x <= xEnd; x++)
                {
                    if (x >= 0 && x < bmp.Width && yActual >= 0 && yActual < bmp.Height)
                    {
                        bmp.SetPixel(x, yActual, fillColor);
                    }
                }
            }

            yActual++;
            return yActual > yMax;
        }

        /// <summary>
        /// Reinicia el bitmap y vuelve a dibujar el polígono.
        /// </summary>
        public void Reset()
        {
            bmp = new Bitmap(bmp.Width, bmp.Height);
            DrawPolygon();
        }
    }
}
