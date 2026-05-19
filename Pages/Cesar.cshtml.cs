using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace EjerciciosRazor.Pages
{
    public class CesarModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; } = "";

        [BindProperty]
        public int N { get; set; }

        public string Resultado { get; set; } = "";

        // Alfabeto latino de 25 letras solicitado por el profesor (sin la 'W')
        private readonly string Alfabeto = "ABCDEFGHIJKLMOPQRSTUVXYZ"; // [cite: 52]

        public void OnPostCifrar()
        {
            Resultado = ProcesarCesar(Mensaje, N, cifrar: true); // [cite: 55]
        }

        public void OnPostDecifrar()
        {
            Resultado = ProcesarCesar(Mensaje, N, cifrar: false); // [cite: 55]
        }

        private string ProcesarCesar(string texto, int desplazamiento, bool cifrar)
        {
            if (string.IsNullOrEmpty(texto)) return "";

            StringBuilder sb = new StringBuilder();
            texto = texto.ToUpper();
            int m = Alfabeto.Length;

            foreach (char c in texto)
            {
                int idx = Alfabeto.IndexOf(c); // [cite: 52]
                if (idx != -1)
                {
                    int nuevaPos;
                    if (cifrar)
                        nuevaPos = (idx + desplazamiento) % m; // [cite: 52, 53]
                    else
                        nuevaPos = (idx - (desplazamiento % m) + m) % m; // [cite: 55]

                    sb.Append(Alfabeto[nuevaPos]);
                }
                else
                {
                    sb.Append(c); // Mantiene espacios y caracteres especiales intactos
                }
            }
            return sb.ToString();
        }
    }
}