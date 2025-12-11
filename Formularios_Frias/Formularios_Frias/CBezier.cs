using System;
using System.Collections.Generic;
using System.Drawing;

namespace Formularios_Frias
{
    public class CBezier
    {
        /// <summary>
        /// Calcula una curva de Bézier usando el algoritmo de De Casteljau.
        /// </summary>
        public List<PointF> Calcular(List<PointF> puntosControl, int pasos = 1000)
        {
            List<PointF> curva = new List<PointF>();

            for (int i = 0; i <= pasos; i++)
            {
                float t = i / (float)pasos;
                curva.Add(DeCasteljau(puntosControl, t));
            }

            return curva;
        }

        /// <summary>
        /// Calcula un punto de la curva con De Casteljau para un t.
        /// </summary>
        private PointF DeCasteljau(List<PointF> puntos, float t)
        {
            List<PointF> temp = new List<PointF>(puntos);

            int n = temp.Count - 1;
            for (int r = 1; r <= n; r++)
            {
                for (int i = 0; i <= n - r; i++)
                {
                    float x = (1 - t) * temp[i].X + t * temp[i + 1].X;
                    float y = (1 - t) * temp[i].Y + t * temp[i + 1].Y;
                    temp[i] = new PointF(x, y);
                }
            }

            return temp[0];
        }
    }
}
