namespace ValidadorUsuario
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Validador de Usuário ===");
            Console.WriteLine(" Ingrese un nombre de usuario : ");
            string nombre = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre de usuario no puede estar vacío.");
                return;
            }
            int cantidadLetras = Math.Min(4, nombre.Length);
            string primerasLetras = nombre.Substring(0, cantidadLetras);
            string correo = primerasLetras.ToLower() + "@miumg.edu.gt";

            Console.WriteLine($"Correo institucional: {correo}");
            string resultado = nombre.Length >= 4 && nombre.Length <= 15 ? "Usuario valido" : "Usuario invalido: debe tener entre 4 y 15 caracteres";

            Console.WriteLine(resultado);

            Console.WriteLine($"Longitud: {nombre.Length}");
            string paridad = nombre.Length % 2 == 0
             ? "longitud par"
             : "longitud impar";
            Console.WriteLine(paridad);

        }
    }
}