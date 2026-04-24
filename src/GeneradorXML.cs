using System;
using System.Collections.Generic;
using System.Xml.Linq;

public class GeneradorXML
{
    public static List<string> Generar(int cantidad)
    {
        var lista = new List<string>();
        var random = new Random();

        for (int i = 0; i < cantidad; i++)
        {
            var xml = new XElement("ECF",
                new XElement("Encabezado",
                    new XElement("IdDoc",
                        new XElement("eNCF", $"E310000000{i:D4}")
                    ),
                    new XElement("Emisor",
                        new XElement("RNCEmisor", "130026671")
                    ),
                    new XElement("Comprador",
                        new XElement("RNCComprador", "101801875")
                    ),
                    new XElement("Totales",
                        new XElement("MontoTotal", random.Next(1000, 50000))
                    )
                )
            );

            lista.Add(xml.ToString());
        }

        return lista;
    }
}