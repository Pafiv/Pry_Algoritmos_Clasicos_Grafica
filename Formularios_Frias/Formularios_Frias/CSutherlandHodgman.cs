using System;
using System.Collections.Generic;
using System.Drawing;

namespace FRMAlgoritmos
{
    public class CSutherlandHodgman
    {
        private Rectangle _clipWindow;

        public Rectangle ClipWindow
        {
            get => _clipWindow;
            set => _clipWindow = value;
        }

        public CSutherlandHodgman(Rectangle clipWindow)
        {
            _clipWindow = clipWindow;
        }

        private enum Borde
        {
            Left,
            Right,
            Bottom,
            Top
        }

        /// <summary>
        /// Aplica el algoritmo de Sutherland-Hodgman a un polígono de entrada.
        /// Devuelve el polígono recortado (puede venir vacío si queda fuera).
        /// </summary>
        public List<Point> ClipPolygon(List<Point> polygon)
        {
            if (polygon == null)
                throw new ArgumentNullException(nameof(polygon));

            if (polygon.Count < 3)
                return new List<Point>(); // no es polígono válido

            List<Point> resultado = new List<Point>(polygon);

            resultado = Recortar(resultado, Borde.Left);
            resultado = Recortar(resultado, Borde.Right);
            resultado = Recortar(resultado, Borde.Bottom);
            resultado = Recortar(resultado, Borde.Top);

            return resultado;
        }

        private List<Point> Recortar(List<Point> puntos, Borde borde)
        {
            List<Point> salida = new List<Point>();

            if (puntos.Count == 0)
                return salida;

            for (int i = 0; i < puntos.Count; i++)
            {
                Point actual = puntos[i];
                Point anterior = puntos[(i - 1 + puntos.Count) % puntos.Count];

                bool dentroActual = Dentro(actual, borde);
                bool dentroAnterior = Dentro(anterior, borde);

                if (dentroActual)
                {
                    if (!dentroAnterior)
                        salida.Add(Interseccion(anterior, actual, borde));
                    salida.Add(actual);
                }
                else if (dentroAnterior)
                {
                    salida.Add(Interseccion(anterior, actual, borde));
                }
            }

            return salida;
        }

        private bool Dentro(Point p, Borde borde)
        {
            switch (borde)
            {
                case Borde.Left:
                    return p.X >= _clipWindow.Left;
                case Borde.Right:
                    return p.X <= _clipWindow.Right;
                case Borde.Bottom:
                    return p.Y <= _clipWindow.Bottom;
                case Borde.Top:
                    return p.Y >= _clipWindow.Top;
                default:
                    return false;
            }
        }

        private Point Interseccion(Point p1, Point p2, Borde borde)
        {
            float x = p1.X;
            float y = p1.Y;
            float dx = p2.X - p1.X;
            float dy = p2.Y - p1.Y;

            switch (borde)
            {
                case Borde.Left:
                case Borde.Right:
                    if (Math.Abs(dx) < 1e-6f)
                        return p1; // casi vertical, paralelo al borde
                    x = (borde == Borde.Left) ? _clipWindow.Left : _clipWindow.Right;
                    y = p1.Y + dy * (x - p1.X) / dx;
                    break;

                case Borde.Top:
                case Borde.Bottom:
                    if (Math.Abs(dy) < 1e-6f)
                        return p1; // casi horizontal, paralelo al borde
                    y = (borde == Borde.Top) ? _clipWindow.Top : _clipWindow.Bottom;
                    x = p1.X + dx * (y - p1.Y) / dy;
                    break;
            }

            return new Point((int)Math.Round(x), (int)Math.Round(y));
        }
    }
}
