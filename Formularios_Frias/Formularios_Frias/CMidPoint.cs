using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;

namespace Formularios_Frias
{
    public class CMidPoint
    {
        public int X0 { get; }
        public int Y0 { get; }
        public int X1 { get; }
        public int Y1 { get; }

        public DataTable Tabla { get; }
        public List<Point> Puntos { get; }

        public CMidPoint(int x0, int y0, int x1, int y1)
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
            Tabla.Columns.Add("p", typeof(int));   // usaremos 'err' como parámetro de decisión

            Calcular();
        }

        private void Calcular()
        {
            // Algoritmo de Bresenham general (todos los octantes)
            int x = X0;
            int y = Y0;

            int dx = Math.Abs(X1 - X0);
            int dy = -Math.Abs(Y1 - Y0); // ojo: negativo
            int sx = (X0 < X1) ? 1 : -1;
            int sy = (Y0 < Y1) ? 1 : -1;

            int err = dx + dy; // error acumulado (equivalente al parámetro de decisión)
            int k = 0;

            while (true)
            {
                // Guardar punto y estado
                Puntos.Add(new Point(x, y));
                Tabla.Rows.Add(k, x, y, err);

                if (x == X1 && y == Y1)
                    break;

                int e2 = 2 * err;

                // Avance en X
                if (e2 >= dy)
                {
                    err += dy;
                    x += sx;
                }

                // Avance en Y
                if (e2 <= dx)
                {
                    err += dx;
                    y += sy;
                }

                k++;
            }
        }
    }
}
