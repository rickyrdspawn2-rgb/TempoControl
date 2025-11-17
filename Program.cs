using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

public class Program
{
    private static readonly IHost _host;

    //Inyección de Dependencias (DI)
    static Program()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((hostContext, services) =>
            {
                services.AddDbContext<TempoControlDbContext>(options =>
                    options.UseSqlite("Data Source=tempocontrol.db"));

                services.AddTransient<IRepository<Empleado>, EmpleadoRepository>();
                services.AddTransient<IRepository<RegistroFichaje>, RegistroFichajeRepository>();

                services.AddTransient<ICalculadoraHorasService, CalculadoraHorasService>();
                services.AddTransient<IEmpleadoService, EmpleadoService>();
            })
            .Build();
    }

    // Punto de entrada principal
    public static async Task Main(string[] args)
    {
        using (var scope = _host.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<TempoControlDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
        }

        while (true)
        {
            Console.WriteLine("\n=== Sistema TempoControl ===");
            Console.WriteLine("1. Gestionar Empleados");
            Console.WriteLine("2. Registrar Fichaje (Entrada/Salida)");
            Console.WriteLine("3. Generar Reporte Mensual");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            var opcion = Console.ReadLine();

            try
            {
                using (var scope = _host.Services.CreateScope())
                {
                    switch (opcion)
                    {
                        case "1":
                            await GestionarEmpleados(scope.ServiceProvider);
                            break;
                        case "2":
                            await RegistrarFichaje(scope.ServiceProvider);
                            break;
                        case "3":
                            await GenerarReporteMensual(scope.ServiceProvider);
                            break;
                        case "4":
                            return;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nERROR: {ex.Message}");
                Console.ResetColor();
            }
        }
    }

    
    // Gestión de Empleados
    private static async Task GestionarEmpleados(IServiceProvider serviceProvider)
    {
        var empleadoService = serviceProvider.GetRequiredService<IEmpleadoService>();

        Console.WriteLine("\n--- Gestión de Empleados ---");
        Console.WriteLine("1. Crear nuevo empleado");
        Console.WriteLine("2. Listar todos los empleados (Activos)");
        Console.WriteLine("3. Desactivar empleado");
        Console.WriteLine("4. Actualizar empleado"); // <-- NUEVA OPCIÓN
        Console.Write("Opción: ");
        var opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1": 
                Console.Write("Ingrese el nombre completo: ");
                var nombre = Console.ReadLine();
                Console.Write("Ingrese el departamento: ");
                var departamento = Console.ReadLine();
                Console.Write("Ingrese la posición: ");
                var posicion = Console.ReadLine();

                await empleadoService.CrearEmpleadoAsync(nombre, departamento, posicion);
                Console.WriteLine("Empleado creado exitosamente.");
                break;

            case "2": 
                var empleados = await empleadoService.GetAllEmpleadosAsync();
                Console.WriteLine("\n--- Lista de Empleados Activos ---");
                foreach (var emp in empleados)
                {
                    Console.WriteLine($"ID: {emp.Id} | Nombre: {emp.NombreCompleto} | Depto: {emp.Departamento}");
                }
                break;

            case "3": 
                Console.Write("Ingrese el ID del empleado a desactivar: ");
                var id = Console.ReadLine();
                await empleadoService.DesactivarEmpleadoAsync(id);
                Console.WriteLine("Empleado desactivado exitosamente.");
                break;

            case "4": 
                Console.Write("Ingrese el ID del empleado a actualizar: ");
                var idActualizar = Console.ReadLine();

                var empleado = await empleadoService.GetEmpleadoAsync(idActualizar);
                if (empleado == null)
                {
                    Console.WriteLine("Empleado no encontrado.");
                    return;
                }

                Console.WriteLine($"Actualizando a: {empleado.NombreCompleto}");
                Console.WriteLine("¿Qué desea actualizar?");
                Console.WriteLine("  a. Nombre");
                Console.WriteLine("  b. Departamento");
                Console.WriteLine("  c. Posición");
                Console.Write("Opción: ");
                var opcionCampo = Console.ReadLine().ToLower();

                switch (opcionCampo)
                {
                    case "a":
                        Console.Write("Ingrese el nuevo nombre: ");
                        empleado.NombreCompleto = Console.ReadLine();
                        break;
                    case "b":
                        Console.Write("Ingrese el nuevo departamento: ");
                        empleado.Departamento = Console.ReadLine();
                        break;
                    case "c":
                        Console.Write("Ingrese la nueva posición: ");
                        empleado.Posicion = Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Opción de campo no válida.");
                        return;
                }

                
                await empleadoService.UpdateEmpleadoAsync(empleado);
                Console.WriteLine("Empleado actualizado exitosamente.");
                break;

            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
  

    // Registro de Fichaje
    private static async Task RegistrarFichaje(IServiceProvider serviceProvider)
    {
        var empleadoService = serviceProvider.GetRequiredService<IEmpleadoService>();

        Console.WriteLine("\n--- Registrar Fichaje ---");
        Console.Write("Ingrese el ID del empleado: ");
        var empleadoId = Console.ReadLine();

        var empleado = await empleadoService.GetEmpleadoAsync(empleadoId);
        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado.");
            return;
        }

        Console.WriteLine($"Empleado: {empleado.NombreCompleto}");
        Console.WriteLine("1. Registrar ENTRADA");
        Console.WriteLine("2. Registrar SALIDA");
        Console.Write("Opción: ");
        var opcion = Console.ReadLine();

        if (opcion == "1")
        {
            await empleadoService.RegistrarEntradaAsync(empleadoId);
            Console.WriteLine("Entrada registrada exitosamente.");
        }
        else if (opcion == "2")
        {
            await empleadoService.RegistrarSalidaAsync(empleadoId);
            Console.WriteLine("Salida registrada exitosamente.");
        }
        else
        {
            Console.WriteLine("Opción no válida.");
        }
    }

    // Reporte Mensual
    private static async Task GenerarReporteMensual(IServiceProvider serviceProvider)
    {
        var calculadoraService = serviceProvider.GetRequiredService<ICalculadoraHorasService>();

        Console.WriteLine("\n--- Generar Reporte Mensual ---");
        Console.Write("Ingrese el año (ej. 2024): ");
        var año = int.Parse(Console.ReadLine());
        Console.Write("Ingrese el mes (ej. 11): ");
        var mes = int.Parse(Console.ReadLine());

        var reporte = await calculadoraService.CalcularHorasTrabajadasPorMes(año, mes);

        Console.WriteLine($"\n--- Reporte para {mes}/{año} ---");
        if (reporte.DetallesPorEmpleado.Count == 0)
        {
            Console.WriteLine("No se encontraron datos.");
            return;
        }

        foreach (var detalle in reporte.DetallesPorEmpleado)
        {
            if (detalle.DiasTrabajados > 0)
            {
                Console.WriteLine($"\nEmpleado: {detalle.NombreCompleto} (ID: {detalle.EmpleadoId})");
                Console.WriteLine($"Días trabajados: {detalle.DiasTrabajados}");
                Console.WriteLine($"Horas totales: {Math.Floor(detalle.TotalHorasTrabajadas.TotalHours)} horas y {detalle.TotalHorasTrabajadas.Minutes} minutos");
            }
        }
        Console.WriteLine("\n--- Fin del Reporte ---");
    }
}