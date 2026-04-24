using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Proyecto_FInal_Programacion_Paralela.src
{
    class Program
    {
        static ConcurrentBag<Factura> baseDatos = new ConcurrentBag<Factura>();

        static void Main()
        {
            var xmls = GeneradorXML.Generar(200);
            TestProcesador.Run();
            EjecutarSecuencial(xmls);
            EjecutarParalelo(xmls);
        }

        //  SECUENCIAL
        static void EjecutarSecuencial(List<string> xmls)
        {
            var sw = Stopwatch.StartNew();

            foreach (var xml in xmls)
            {
                var f = ProcesadorXML.Procesar(xml);
                ProcesadorXML.Validar(f);
                baseDatos.Add(f);
            }

            sw.Stop();
            Console.WriteLine($"Tiempo secuencial: {sw.ElapsedMilliseconds} ms");
        }

        //  PARALELO CON TASKS
        static void EjecutarParalelo(List<string> xmls)
        {
            baseDatos = new ConcurrentBag<Factura>();

            var sw = Stopwatch.StartNew();

            List<Task> tareas = new List<Task>();

            foreach (var xml in xmls)
            {
                var tarea = Task.Factory.StartNew(() =>
                {
                    // Etapa 1: Procesar
                    return ProcesadorXML.Procesar(xml);

                }, TaskCreationOptions.AttachedToParent)

                .ContinueWith(t =>
                {
                    // Etapa 2: Validar
                    ProcesadorXML.Validar(t.Result);
                    return t.Result;

                }, TaskContinuationOptions.OnlyOnRanToCompletion)

                .ContinueWith(t =>
                {
                    // Etapa 3: Guardar
                    baseDatos.Add(t.Result);

                }, TaskContinuationOptions.OnlyOnRanToCompletion);

                tareas.Add(tarea);
            }

            // Ejecutar todas dentro de Task.Run
            Task.Run(() =>
            {
                Task.WaitAll(tareas.ToArray());
            }).Wait();

            sw.Stop();

            Console.WriteLine($"Tiempo paralelo: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"Procesadas: {baseDatos.Count}");

            double throughput = baseDatos.Count / (sw.ElapsedMilliseconds / 1000.0);
            Console.WriteLine($"Throughput: {throughput:F2} facturas/seg");
        }
    }
}