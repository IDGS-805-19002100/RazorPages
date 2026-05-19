using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace EjerciciosRazor.Pages
{
    public class BinomioModel : PageModel
    {
        [BindProperty] public double A { get; set; }
        [BindProperty] public double B { get; set; }
        [BindProperty] public double X { get; set; }
        [BindProperty] public double Y { get; set; }
        [BindProperty] public int N { get; set; } // exponente n

        public double? ResultadoFinal { get; set; }
        public string Procedimiento { get; set; } = "";

        public void OnPost()
        {
            if (N >= 0)
            {
                // Calcular usando la fórmula directa por propiedades: (ax + by)^n [cite: 57, 59]
                double termino1 = A * X;
                double termino2 = B * Y;
                ResultadoFinal = Math.Pow(termino1 + termino2, N);

                // Desarrollar la cadena de la sumatoria para mostrar al profesor [cite: 59]
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                sb.Append($"({A}*{X} + {B}*{Y})^{N} = ");

                for (int k = 0; k <= N; k++)
                {
                    double comb = Combinacion(N, k); // [cite: 59]
                    double p1 = Math.Pow(termino1, N - k); // [cite: 59]
                    double p2 = Math.Pow(termino2, k); // [cite: 59]
                    double valorTermino = comb * p1 * p2;

                    sb.Append($"{comb}({termino1})^{N - k}({termino2})^{k}");
                    if (k < N) sb.Append(" + ");
                }

                Procedimiento = sb.ToString();
            }
        }

        private double Combinacion(int n, int k)
        {
            return Factorial(n) / (Factorial(k) * Factorial(n - k)); // [cite: 59]
        }

        private double Factorial(int numero)
        {
            if (numero <= 1) return 1;
            double fact = 1;
            for (int i = 2; i <= numero; i++) fact *= i; // [cite: 60]
            return fact;
        }
    }
}