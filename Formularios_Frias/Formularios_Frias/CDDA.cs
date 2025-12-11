using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;

namespace Formularios_Frias
{
    public class CDDA
    {
        public int X0 { get; }
        public int Y0 { get; }
        public int X1 { get; }
        public int Y1 { get; }

        // Tabla con el paso a paso del algoritmo
        public DataTable Tabla { get; }

        // Lista de puntos redondeados que se usarán para el dibujo
        public List<Point> Puntos { get; }

        public CDDA(int x0, int y0, int x1, int y1)
        {
            X0 = x0;
            Y0 = y0;
            X1 = x1;
            Y1 = y1;

            Tabla = new DataTable();
            Puntos = new List<Point>();

            Tabla.Columns.Add("k", typeof(int));
            Tabla.Columns.Add("Xk", typeof(string));
            Tabla.Columns.Add("Redondeo en X", typeof(int));
            Tabla.Columns.Add("Yk", typeof(string));
            Tabla.Columns.Add("Redondeo en Y", typeof(int));

            Calcular();
        }

        private double RedondearMayor(double valor)
        {
            // Redondeo hacia el próximo decimal mayor con ajuste fino
            double factor = 10.0;
            double resultado = Math.Ceiling(valor * factor) / factor;

            if (resultado - Math.Floor(resultado) < 0.05)
            {
                return Math.Floor(valor * factor) / factor;
            }

            return resultado;
        }

        private void Calcular()
        {
            double dx = X1 - X0;
            double dy = Y1 - Y0;

            double m = (dx != 0) ? dy / dx : 0;
            double steps = Math.Max(Math.Abs(dx), Math.Abs(dy));

            // Incrementos “suavizados” como en tu primera versión
            double xIncrement = (m <= 1) ? 1 : RedondearMayor(1 / m);
            double yIncrement = (m > 1) ? 1 : RedondearMayor(m);

            if (dx < 0) xIncrement = -xIncrement;
            if (dy < 0) yIncrement = -yIncrement;

            double x = X0;
            double y = Y0;

            for (int k = 0; k <= steps; k++)
            {
                string xkFormula = (k == 0) ? $"{X0}" : $"{x:F2} + {xIncrement:F2}";
                string ykFormula = (k == 0) ? $"{Y0}" : $"{y:F2} + {yIncrement:F2}";

                double xNext = (k == 0) ? x : x + xIncrement;
                double yNext = (k == 0) ? y : y + yIncrement;

                Tabla.Rows.Add(
                    k,
                    xkFormula + (k == 0 ? "" : " = " + Math.Round(xNext, 2).ToString("F2")),
                    (int)Math.Round(xNext),
                    ykFormula + (k == 0 ? "" : " = " + Math.Round(yNext, 2).ToString("F2")),
                    (int)Math.Round(yNext)
                );

                // Guardamos el punto redondeado para el dibujo
                Puntos.Add(new Point((int)Math.Round(xNext), (int)Math.Round(yNext)));

                x = xNext;
                y = yNext;
            }
        }
    }
}
