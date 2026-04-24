using System;
using System.Threading;
using System.Xml.Linq;

namespace Proyecto_FInal_Programacion_Paralela.src
{
    public class ProcesadorXML
    {
        public static Factura Procesar(string xml)
        {
            var doc = XDocument.Parse(xml);
            var encabezado = doc.Root.Element("Encabezado");

            // Simulación de carga real
            Thread.Sleep(50);

            return new Factura
            {
                eNCF = encabezado.Element("IdDoc").Element("eNCF").Value,
                RNCEmisor = encabezado.Element("Emisor").Element("RNCEmisor").Value,
                RNCComprador = encabezado.Element("Comprador").Element("RNCComprador").Value,
                MontoTotal = decimal.Parse(encabezado.Element("Totales").Element("MontoTotal").Value)
            };
        }

        public static void Validar(Factura f)
        {
            if (string.IsNullOrEmpty(f.eNCF))
                throw new Exception("eNCF invalido");

            if (f.MontoTotal <= 0)
                throw new Exception("Monto invalido");
        }
    }
}