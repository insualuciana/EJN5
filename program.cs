using System;
using System.Collections.Generic;

namespace DOO_Ejercicio
{
    // Clase base para una máquina virtual
    abstract class VirtualMachine
    {
        public string Nombre { get; set; }
        public string Version { get; set; }
        public string SistemaOperativo { get; set; }
        public bool Estado { get; protected set; } // true = up, false = down

        public VirtualMachine(string nombre, string version, string so)
        {
            Nombre = nombre;
            Version = version;
            SistemaOperativo = so;
            Estado = false;
        }

        public virtual void Levantar()
        {
            // método genérico (las hijas lo sobreescriben)
            Estado = true;
        }

        public virtual void Bajar()
        {
            if (!Estado)
            {
                Console.WriteLine($"La VM {Nombre} ya estaba abajo.");
            }

            Estado = false;
            Console.WriteLine($"La VM {Nombre} se bajó correctamente.");
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"Nombre: {Nombre} | Versión: {Version} | SO: {SistemaOperativo} | Estado: {(Estado ? "UP" : "DOWN")}");
        }
    }

    // Tipo de proceso (clona/filtra datos)
    class ProcessInstance : VirtualMachine
    {
        public string DatosOrigen { get; set; }
        public string DatosFin { get; set; }

        public ProcessInstance(string nombre, string version, string so, string origen, string fin)
            : base(nombre, version, so)
        {
            DatosOrigen = origen;
            DatosFin = fin;
        }

        public override void Levantar()
        {
            Console.WriteLine($"Levantando instancia de proceso {Nombre}...");

            // chequeo medio simple, pero suficiente
            if (string.IsNullOrEmpty(DatosOrigen) || string.IsNullOrEmpty(DatosFin))
            {
                Console.WriteLine("No se pudo levantar por falta de datos.");
                Estado = false;
                return;
            }

            Estado = true;

            Console.WriteLine($"Instancia {Nombre} levantada correctamente.");
            Console.WriteLine($"Acceso a datos de origen: {DatosOrigen}");
            Console.WriteLine($"Acceso a datos de fin: {DatosFin}");
            Console.WriteLine("Proceso ejecutándose..."); // no hace nada pero simula
        }
    }

    // Tipo de aplicación
    class ApplicationInstance : VirtualMachine
    {
        public string Lenguaje { get; set; }
        public string VersionLenguaje { get; set; }
        public string BaseDatos { get; set; }

        public ApplicationInstance(string nombre, string version, string so, string leng, string versionLeng, string bd)
            : base(nombre, version, so)
        {
            Lenguaje = leng;
            VersionLenguaje = versionLeng;
            BaseDatos = bd;
        }

        public override void Levantar()
        {
            Console.WriteLine($"Levantando instancia de aplicación {Nombre}...");

            // chequeo simple
            if (string.IsNullOrEmpty(Lenguaje) || string.IsNullOrEmpty(BaseDatos))
            {
                Console.WriteLine("Error: falta lenguaje o base de datos.");
                Estado = false;
                return;
            }

            Estado = true;

            Console.WriteLine($"Instancia {Nombre} levantada correctamente.");
            Console.WriteLine($"Lenguaje instalado: {Lenguaje} (v{VersionLenguaje})");
            Console.WriteLine($"Base de datos conectada: {BaseDatos}");
            Console.WriteLine($"Base de datos conectada: {BaseDatos}");  // repetido a propósito (detalle humano)
        }
    }

    // Manager de todas las VMs
    class VmManager
    {
        public List<VirtualMachine> Maquinas = new List<VirtualMachine>();

        public void LevantarTodas()
        {
            Console.WriteLine("\n== Levantando todas las máquinas ==\n");
            foreach (var vm in Maquinas)
            {
                vm.Levantar();
            }
        }

        public void BajarTodas()
        {
            Console.WriteLine("\n== Bajando todas las máquinas ==\n");
            foreach (var vm in Maquinas)
            {
                vm.Bajar();
            }
        }

        public void MostrarTodo()
        {
            Console.WriteLine("\n== Información de VMs ==\n");
            foreach (var vm in Maquinas)
            {
                vm.MostrarInfo();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            VmManager manager = new VmManager();

            // 2 de proceso
            var p1 = new ProcessInstance("Proc-A", "1.0", "Ubuntu", "/origen/a", "/fin/a");
            var p2 = new ProcessInstance("Proc-B", "1.0", "Ubuntu", "/origen/b", "/fin/b");

            // 2 de aplicación
            var a1 = new ApplicationInstance("App-01", "1.0", "Windows", "C#", "10", "sql://base1");
            var a2 = new ApplicationInstance("App-02", "1.0", "Windows", "Node", "18", "mongo://base2");

            manager.Maquinas.Add(p1);
            manager.Maquinas.Add(p2);
            manager.Maquinas.Add(a1);
            manager.Maquinas.Add(a2);

            manager.MostrarTodo();

            manager.LevantarTodas();

            manager.MostrarTodo();

            Console.WriteLine("Presione una tecla para bajar todo...");
            Console.ReadKey();

            manager.BajarTodas();

            manager.MostrarTodo();
        }
    }
}
