using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double? ResultadoIMC { get; set; }
        public string Clasificacion { get; set; } = "";
        public string Recomendacion { get; set; } = "";
        public string ImagenUrl { get; set; } = "";

        public void OnPost()
        {
            if (Peso > 0 && Altura > 0)
            {
                ResultadoIMC = Peso / (Altura * Altura); // [cite: 42]

                if (ResultadoIMC < 18)
                { // [cite: 44]
                    Clasificacion = "Peso Bajo";
                    Recomendacion = "Se recomienda aumentar la ingesta calórica y consultar a un nutricionista.";
                    ImagenUrl = "https://images.unsplash.com/photo-1544367567-0f2fcb009e0b?q=80&w=200"; // [cite: 49]
                }
                else if (ResultadoIMC < 25)
                { // [cite: 45]
                    Clasificacion = "Peso Normal";
                    Recomendacion = "¡Excelente! Mantén una dieta balanceada y ejercicio regular.";
                    ImagenUrl = "https://images.unsplash.com/photo-1517838277536-f5f99be501cd?q=80&w=200"; // [cite: 49]
                }
                else if (ResultadoIMC < 27)
                { // [cite: 46]
                    Clasificacion = "Sobrepeso";
                    Recomendacion = "Se sugiere cuidar las porciones y realizar actividad cardiovascular.";
                    ImagenUrl = "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?q=80&w=200"; // [cite: 49]
                }
                else if (ResultadoIMC < 30)
                { // [cite: 47]
                    Clasificacion = "Obesidad Grado I";
                    Recomendacion = "Es aconsejable planificar un déficit calórico moderado.";
                    ImagenUrl = "https://images.unsplash.com/photo-1476480862126-209bfaa8edc8?q=80&w=200"; // [cite: 49]
                }
                else if (ResultadoIMC < 40)
                { // [cite: 48]
                    Clasificacion = "Obesidad Grado II";
                    Recomendacion = "Se recomienda encarecidamente un seguimiento médico y plan de entrenamiento.";
                    ImagenUrl = "https://images.unsplash.com/photo-1518481612222-68bbe828ecd1?q=80&w=200"; // [cite: 49]
                }
                else
                { // [cite: 48]
                    Clasificacion = "Obesidad Grado III";
                    Recomendacion = "Atención médica prioritaria para diseñar un plan de salud integral.";
                    ImagenUrl = "https://images.unsplash.com/photo-1594882645126-14020914d58d?q=80&w=200"; // [cite: 49]
                }
            }
        }
    }
}