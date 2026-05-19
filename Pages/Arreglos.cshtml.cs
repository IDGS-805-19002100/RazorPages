using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EjerciciosRazor.Pages
{
    public class ArreglosModel : PageModel
    {
        public List<int> ArregloOriginal { get; set; } = new List<int>();
        public List<int> ArregloOrdenado { get; set; } = new List<int>();
        public int Suma { get; set; } // [cite: 64]
        public double Promedio { get; set; } // [cite: 65]
        public string Moda { get; set; } = ""; // [cite: 66]
        public double Mediana { get; set; } // [cite: 67]
        public bool Calculado { get; set; } = false;

        public void OnPostGenerar()
        {
            Random rnd = new Random();
            ArregloOriginal = new List<int>();

            // 1. Generar 20 números aleatorios entre 0 y 100 [cite: 63]
            for (int i = 0; i < 20; i++)
            {
                ArregloOriginal.Add(rnd.Next(0, 101)); // [cite: 63]
            }

            // 2. Calcular la Suma [cite: 64]
            Suma = ArregloOriginal.Sum();

            // 3. Calcular la Media Aritmética (Promedio) [cite: 65]
            Promedio = ArregloOriginal.Average();

            // 4. Calcular la Mediana (Número Medio) [cite: 67]
            ArregloOrdenado = ArregloOriginal.OrderBy(n => n).ToList(); // [cite: 73]
            int mitad = ArregloOrdenado.Count / 2;
            if (ArregloOrdenado.Count % 2 == 0)
            {
                Mediana = (ArregloOrdenado[mitad - 1] + ArregloOrdenado[mitad]) / 2.0; // [cite: 76]
            }
            else
            {
                Mediana = ArregloOrdenado[mitad];
            }

            // 5. Calcular la Moda (El o los que más se repiten) [cite: 66]
            var grupos = ArregloOriginal.GroupBy(n => n)
                                        .Select(g => new { Numero = g.Key, Conteo = g.Count() })
                                        .ToList();
            int maxRepeticiones = grupos.Max(g => g.Conteo);

            if (maxRepeticiones > 1)
            {
                var modas = grupos.Where(g => g.Conteo == maxRepeticiones).Select(g => g.Numero);
                Moda = string.Join(" y ", modas); // [cite: 75]
            }
            else
            {
                Moda = "No hay números repetidos (No hay moda)";
            }

            Calculado = true;
        }
    }
}