using System;
using System.Drawing;

namespace Formularios_Frias
{
    public class CCohenSutherland
    {
        // Códigos de región
        private const int INSIDE = 0;
        private const int LEFT = 1;
        private const int RIGHT = 2;
        private const int BOTTOM = 4;
        private const int TOP = 8;

        public int xmin, xmax, ymin, ymax;

        public CCohenSutherland(int xmin, int ymin, int xmax, int ymax)
        {
            this.xmin = xmin;
            this.ymin = ymin;
            this.xmax = xmax;
            this.ymax = ymax;
        }

        public int CalcularCodigo(int x, int y)
        {
            int code = INSIDE;

            if (x < xmin) code |= LEFT;
            else if (x > xmax) code |= RIGHT;

            if (y < ymin) code |= BOTTOM;
            else if (y > ymax) code |= TOP;

            return code;
        }

        /// <summary>
        /// Ejecuta un solo paso del algoritmo.
        /// </summary>
        public bool Paso(ref int x0, ref int y0, ref int x1, ref int y1, out bool aceptar)
        {
            int code0 = CalcularCodigo(x0, y0);
            int code1 = CalcularCodigo(x1, y1);

            aceptar = false;

            if ((code0 | code1) == 0)
            {
                aceptar = true;
                return true;     // finaliza
            }
            else if ((code0 & code1) != 0)
            {
                aceptar = false;
                return true;     // finaliza: rechazo
            }
            else
            {
                int codeFuera = (code0 != 0) ? code0 : code1;
                int x = 0, y = 0;

                if ((codeFuera & TOP) != 0)
                {
                    x = x0 + (x1 - x0) * (ymax - y0) / (y1 - y0);
                    y = ymax;
                }
                else if ((codeFuera & BOTTOM) != 0)
                {
                    x = x0 + (x1 - x0) * (ymin - y0) / (y1 - y0);
                    y = ymin;
                }
                else if ((codeFuera & RIGHT) != 0)
                {
                    y = y0 + (y1 - y0) * (xmax - x0) / (x1 - x0);
                    x = xmax;
                }
                else if ((codeFuera & LEFT) != 0)
                {
                    y = y0 + (y1 - y0) * (xmin - x0) / (x1 - x0);
                    x = xmin;
                }

                if (codeFuera == code0)
                {
                    x0 = x;
                    y0 = y;
                }
                else
                {
                    x1 = x;
                    y1 = y;
                }

                return false;   // NO finaliza → continúa animación
            }
        }
    }
}
