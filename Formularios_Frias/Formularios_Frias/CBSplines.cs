using System;
using System.Collections.Generic;
using System.Drawing;

namespace Formularios_Frias
{
    /// <summary>
    /// Calculadora de curvas B-Spline cúbicas uniformes abiertas
    /// con N puntos de control (N >= 4).
    /// </summary>
    public class CBSplines
    {
        /// <summary>
        /// Calcula los puntos de la B-Spline en función de los puntos de control.
        /// </summary>
        /// <param name="puntosControl">Lista de puntos de control (N >= 4).</param>
        /// <param name="muestrasPorSegmento">Número de muestras por segmento (entre cuatro puntos).</param>
        /// <returns>Lista de puntos sobre la curva.</returns>
        public List<PointF> Calcular(List<PointF> puntosControl, int muestrasPorSegmento = 50)
        {
            var curva = new List<PointF>();

            if (puntosControl == null || puntosControl.Count < 4 || muestrasPorSegmento <= 0)
                return curva;

            int n = puntosControl.Count;

            // Recorremos los "segmentos" internos: i = 1 .. n-3
            for (int i = 1; i <= n - 3; i++)
            {
                for (int step = 0; step <= muestrasPorSegmento; step++)
                {
                    float u = step / (float)muestrasPorSegmento;
                    PointF p = CalcularPuntoBSpline(puntosControl, i, u);
                    curva.Add(p);
                }
            }

            return curva;
        }

        /// <summary>
        /// Calcula un punto de una B-Spline cúbica uniforme en el segmento i, parámetro u∈[0,1].
        /// Usa las bases estándar:
        /// b0 = (-u^3 + 3u^2 - 3u + 1)/6
        /// b1 = ( 3u^3 - 6u^2 + 4)/6
        /// b2 = (-3u^3 + 3u^2 + 3u + 1)/6
        /// b3 = ( u^3)/6
        /// </summary>
        private PointF CalcularPuntoBSpline(List<PointF> pts, int i, float u)
        {
            PointF p0 = pts[i - 1];
            PointF p1 = pts[i];
            PointF p2 = pts[i + 1];
            PointF p3 = pts[i + 2];

            float u2 = u * u;
            float u3 = u2 * u;

            float b0 = (-u3 + 3f * u2 - 3f * u + 1f) / 6f;
            float b1 = (3f * u3 - 6f * u2 + 4f) / 6f;
            float b2 = (-3f * u3 + 3f * u2 + 3f * u + 1f) / 6f;
            float b3 = (u3) / 6f;

            float x = b0 * p0.X + b1 * p1.X + b2 * p2.X + b3 * p3.X;
            float y = b0 * p0.Y + b1 * p1.Y + b2 * p2.Y + b3 * p3.Y;

            return new PointF(x, y);
        }
    }
}
