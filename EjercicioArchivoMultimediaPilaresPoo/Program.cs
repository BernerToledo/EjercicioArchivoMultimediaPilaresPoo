using System;
using System.Collections.Generic;

namespace SistemaMultimedia
{
    public abstract class ArchivoMultimedia
    {
        public string Titulo { get; set; }

        public ArchivoMultimedia(string titulo)
        {
            Titulo = titulo;
        }

        public abstract void Reproducir();
    }

    public class Video : ArchivoMultimedia
    {
        public Video(string titulo) : base(titulo) { }

        public override void Reproducir()
        {
            Console.WriteLine($"Reproduciendo video: {Titulo}");
        }
    }

    public class Cancion : ArchivoMultimedia
    {
        public Cancion(string titulo) : base(titulo) { }

        public override void Reproducir()
        {
            Console.WriteLine($"Reproduciendo canción: {Titulo}");
        }
    }

    public class AudioLibro : ArchivoMultimedia
    {
        public AudioLibro(string titulo) : base(titulo) { }

        public override void Reproducir()
        {
            Console.WriteLine($"Reproduciendo audiolibro: {Titulo}");
        }
    }

    public interface IValidador
    {
        bool EsValido(string dato);
    }

    public class ValidadorEmail : IValidador
    {
        public bool EsValido(string dato)
        {
            return dato.Contains("@") && dato.Contains(".");
        }
    }

    public class ValidadorTelefono : IValidador
    {
        public bool EsValido(string dato)
        {
            return dato.Length == 8 && long.TryParse(dato, out _);
        }
    }

    public class ValidadorDPI : IValidador
    {
        public bool EsValido(string dato)
        {
            return dato.Length == 13 && long.TryParse(dato, out _);
        }
    }

    public abstract class DispositivoSalida
    {
        public abstract void MostrarMensaje(string mensaje);
    }

    public class Pantalla : DispositivoSalida
    {
        public override void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }
    }

    public class Proyector : DispositivoSalida
    {
        public override void MostrarMensaje(string mensaje)
        {
            Console.WriteLine($"Lanzando proyección: {mensaje}");
        }
    }

    public class Impresora : DispositivoSalida
    {
        public override void MostrarMensaje(string mensaje)
        {
            Console.WriteLine($"Imprimiendo mensaje: {mensaje}");
        }
    }

    class Program
    {
        static void Main()
        {
            List<ArchivoMultimedia> archivos = new()
            {
                new Video("Documental"),
                new Cancion("Bohemian Rhapsody"),
                new AudioLibro("1984 - George Orwell")
            };

            foreach (var archivo in archivos)
            {
                archivo.Reproducir();
            }

            List<IValidador> validadores = new()
            {
                new ValidadorEmail(),
                new ValidadorTelefono(),
                new ValidadorDPI()
            };

            List<string> datos = new() { "correo@email.com", "12345678", "1234567890123" };

            foreach (var validador in validadores)
            {
                foreach (var dato in datos)
                {
                    Console.WriteLine($"{validador.GetType().Name} valida '{dato}': {validador.EsValido(dato)}");
                }
            }

            List<DispositivoSalida> dispositivos = new()
            {
                new Pantalla(),
                new Proyector(),
                new Impresora()
            };

            foreach (var dispositivo in dispositivos)
            {
                dispositivo.MostrarMensaje("Mensaje de prueba");
            }

            Console.ReadKey();
        }
    }
}
