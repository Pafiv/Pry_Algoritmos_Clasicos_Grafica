using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;

namespace Formularios_Frias
{
    public class CBresenham
    {
        public int X0 { get; }
        public int Y0 { get; }
        public int X1 { get; }
        public int Y1 { get; }

        public DataTable Tabla { get; }
        public List<Point> Puntos { get; }

        public CBresenham(int x0, int y0, int x1, int y1)
        {
            X0 = x0;
            Y0 = y0;
            X1 = x1;
            Y1 = y1;

            Tabla = new DataTable();
            Puntos = new List<Point>();

            Tabla.Columns.Add("k", typeof(int));
            Tabla.Columns.Add("Xk", typeof(int));
            Tabla.Columns.Add("Yk", typeof(int));
            Tabla.Columns.Add("p (error)", typeof(int));

            Calcular();
        }

        private void Calcular()
        {
            int x = X0;
            int y = Y0;

            int dx = Math.Abs(X1 - X0);
            int dy = Math.Abs(Y1 - Y0);

            int sx = (X0 < X1) ? 1 : -1;   // dirección en X
            int sy = (Y0 < Y1) ? 1 : -1;   // dirección en Y

            // Algoritmo Bresenham genérico (todas las pendientes)
            int err = dx - dy;
            int k = 0;

            while (true)
            {
                // Guardamos el punto y el valor actual de error
                Puntos.Add(new Point(x, y));
                Tabla.Rows.Add(k, x, y, err);

                if (x == X1 && y == Y1)
                    break;

                int e2 = 2 * err;

                if (e2 > -dy)
                {
                    err -= dy;
                    x += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y += sy;
                }

                k++;
            }
        }
    }
}
