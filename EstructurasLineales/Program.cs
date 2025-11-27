using EstructurasLineales.Colas;
using EstructurasLineales.ColasDobles;
using EstructurasLineales.Pilas;

internal class Program
{
    private static void Main(string[] args)
    {
        int opcion = -1;

        while (opcion != 0)
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ PRINCIPAL =====");
            Console.WriteLine("1. Pilas – Historial de ventanas");
            Console.WriteLine("2. Pilas – Sistema de movimientos (Undo)");
            Console.WriteLine("3. Colas – Restaurante");
            Console.WriteLine("4. Colas – Paquetes en Bodega");
            Console.WriteLine("5. Deque – Editor de Fotos");
            Console.WriteLine("6. Deque – Carril Reversible");
            Console.WriteLine("0. Salir");
            Console.Write("\nSeleccione una opción: ");
            opcion = int.Parse(Console.ReadLine()!);

            switch (opcion)
            {
                case 1:
                    EjecutarPilaVentanas();
                    break;

                case 2:
                    EjecutarPilaMovimientos();
                    break;

                case 3:
                    EjecutarColaRestaurante();
                    break;

                case 4:
                    EjecutarColaPaquetes();
                    break;

                case 5:
                    EjecutarDequeEditor();
                    break;

                case 6:
                    EjecutarCarrilReversible();
                    break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // ============================
    // EJERCICIO 1 – HISTORIAL
    // ============================
    static void EjecutarPilaVentanas()
    {
        Console.Clear();
        Console.WriteLine("=== Ejercicio 1 – Historial de Ventanas ===\n");

        PilaVentanas historial = new PilaVentanas();

        historial.Push("Navegador Chrome");
        historial.Push("Explorador de archivos");
        historial.Push("Visual Studio");
        historial.Push("Spotify");
        historial.Push("Configuración del sistema");
        historial.Push("Bloc de notas");

        Console.WriteLine("Se agregaron 6 ventanas al historial.");
        historial.MostrarPila();

        Console.WriteLine("\nCerrando 3 ventanas...");
        Console.WriteLine("Cerrada: " + historial.Pop());
        Console.WriteLine("Cerrada: " + historial.Pop());
        Console.WriteLine("Cerrada: " + historial.Pop());

        Console.WriteLine("\nVentana actualmente activa: " + historial.Peek());

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }


    // EJERCICIO 2 – UNDO

    static void EjecutarPilaMovimientos()
    {
        Console.Clear();
        Console.WriteLine("=== Ejercicio 2 – Sistema de Movimientos (UNDO) ===\n");

        PilaMovimientos pila = new PilaMovimientos();

        // 1) Insertar movimientos predeterminados
        pila.Push("Mover arriba");
        pila.Push("Mover derecha");
        pila.Push("Saltar");
        pila.Push("Agacharse");
        pila.Push("Disparar");
        pila.Push("Recargar");
        pila.Push("Mover izquierda");
        pila.Push("Rodar");

        Console.WriteLine("Movimientos registrados:");
        pila.MostrarPila();

        // 2) Deshacer los últimos 5 movimientos
        Console.WriteLine("\nDeshaciendo 5 movimientos...\n");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Deshecho: " + pila.Pop());
        }

        // 3) Mostrar el movimiento actual
        if (!pila.IsEmpty())
            Console.WriteLine("\nMovimiento actual: " + pila.Pop());
        else
            Console.WriteLine("\nNo hay movimientos restantes.");

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
    static void EjecutarColaRestaurante()
    {
        Console.Clear();
        Console.WriteLine("=== Ejercicio 3 – Cola de Restaurante ===\n");

        ColaRestaurante cola = new ColaRestaurante();

        // 1) Llegan 9 clientes
        cola.Enqueue("Cliente 1");
        cola.Enqueue("Cliente 2");
        cola.Enqueue("Cliente 3");
        cola.Enqueue("Cliente 4");
        cola.Enqueue("Cliente 5");
        cola.Enqueue("Cliente 6");
        cola.Enqueue("Cliente 7");
        cola.Enqueue("Cliente 8");
        cola.Enqueue("Cliente 9");

        cola.MostrarCola();

        // 2) Atender a 4 clientes
        Console.WriteLine("\nAtendiendo 4 clientes...\n");
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine("Atendido: " + cola.Dequeue());
        }

        // 3) Mostrar los clientes restantes
        Console.WriteLine("\nClientes restantes en la cola:");
        cola.MostrarCola();

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
    static void EjecutarColaPaquetes()
    {
        Console.Clear();
        Console.WriteLine("=== Ejercicio 4 – Cola de Paquetes en Bodega ===\n");

        ColaPaquetesBodega cola = new ColaPaquetesBodega();

        // 1) Ingresar 7 paquetes
        cola.Enqueue("Paquete #001");
        cola.Enqueue("Paquete #002");
        cola.Enqueue("Paquete #003");
        cola.Enqueue("Paquete #004");
        cola.Enqueue("Paquete #005");
        cola.Enqueue("Paquete #006");
        cola.Enqueue("Paquete #007");

        Console.WriteLine("Paquetes ingresados:");
        cola.MostrarCola();

        // 2) Despachar los primeros 3 paquetes
        Console.WriteLine("\nDespachando 3 paquetes...\n");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Despachado: " + cola.Dequeue());
        }

        // 3) Mostrar los paquetes restantes
        Console.WriteLine("\nPaquetes restantes:");
        cola.MostrarCola();

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
    static void EjecutarDequeEditor()
    {
        Console.Clear();
        Console.WriteLine("=== Ejercicio 5 – Editor de Fotos (Deque) ===\n");

        DequeEditorFotos deque = new DequeEditorFotos();

        // Insertar 6 acciones alternando frente/atrás
        deque.InsertFront("Abrir foto");
        deque.InsertRear("Aplicar filtro blanco y negro");
        deque.InsertFront("Recortar imagen");
        deque.InsertRear("Ajustar brillo");
        deque.InsertFront("Agregar texto");
        deque.InsertRear("Guardar foto");

        deque.MostrarDeque();

        // Eliminar 2 acciones desde el frente
        Console.WriteLine("\nEliminando 2 acciones desde el frente...");
        Console.WriteLine("Eliminada: " + deque.DeleteFront());
        Console.WriteLine("Eliminada: " + deque.DeleteFront());

        // Eliminar 1 acción desde atrás
        Console.WriteLine("\nEliminando 1 acción desde atrás...");
        Console.WriteLine("Eliminada: " + deque.DeleteRear());

        // Mostrar historial final
        Console.WriteLine("\nHistorial final:");
        deque.MostrarDeque();

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
    static void EjecutarCarrilReversible()
    {
        Console.Clear();
        Console.WriteLine("=== Ejercicio 6 – Carril Reversible (Deque) ===\n");

        DequeCarrilReversible carril = new DequeCarrilReversible();

        // Entradas desde el norte (por el frente)
        carril.InsertFront("Vehículo Norte #1");
        carril.InsertFront("Vehículo Norte #2");
        carril.InsertFront("Vehículo Norte #3");

        // Entradas desde el sur (por el final)
        carril.InsertRear("Vehículo Sur #1");
        carril.InsertRear("Vehículo Sur #2");
        carril.InsertRear("Vehículo Sur #3");

        Console.WriteLine("Vehículos ingresados al carril:");
        carril.MostrarDeque();

        // Salida de 2 vehículos del norte
        Console.WriteLine("\nSacando 2 vehículos desde el norte...");
        Console.WriteLine("Salió: " + carril.DeleteFront());
        Console.WriteLine("Salió: " + carril.DeleteFront());

        // Salida de 1 vehículo del sur
        Console.WriteLine("\nSacando 1 vehículo desde el sur...");
        Console.WriteLine("Salió: " + carril.DeleteRear());

        // Estado final
        Console.WriteLine("\nEstado final del carril:");
        carril.MostrarDeque();

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
}

