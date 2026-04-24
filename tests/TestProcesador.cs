using System;

namespace Proyecto_FInal_Programacion_Paralela.src
{
    class TestProcesador
    {
        public static void Run()
        {
            string xml = GeneradorXML.Generar(1)[0];

            var factura = ProcesadorXML.Procesar(xml);

            if (factura.eNCF == null)
                Console.WriteLine("Error en parsing");
            else
                Console.WriteLine("Test OK");
        }
    }
}