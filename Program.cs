//Grupo 1 comision E
//Lanselota Nicolas
//Madroñal Luciano
//Sosa Oscar
//Rojas Ayelen

namespace TP_2_DSOO
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    // Interfaz ItemFacturable: acá se definen las operaciones que deben implementar
    // las clases que representen ItemFacturable
    public interface ItemFacturable
    {
        //Este método es para calcular el precio final de cada servicio.
        decimal CalcularPrecioFinal();
        
        //Este médoto es para mostrar los detalles del ítem
        void MostrarDetalles();
    }

    // Clase Suplemento que implementa ItemFacturable
    public class Suplemento : ItemFacturable
    {
        //Se definen los getters y los setters de la clase
        public string Nombre { get; set; }
        public decimal PorcentajeGanancia { get; set; }
        public decimal PrecioLista { get; set; }

        //Se determina inicializa la variable que contiene el porcentaje de iva a aplicar
        private decimal porcentajeIva = 21;
        
        //Se crea la variable para porcentajeDecimal para incluir en el constructor
        //Suplemento, pero sin inicializar
        private decimal porcentajeDecimal;

        //Constructor del Suplemento
        public Suplemento(string nombre, decimal porcentajeGanancia, decimal precioLista)
        {
            Nombre = nombre;
            PorcentajeGanancia = porcentajeGanancia;
            PrecioLista = precioLista;
            porcentajeDecimal = porcentajeIva / 100;
        }
        
        //Método que calcula el precio final= precio de lista + ganancia + iva        
        public decimal CalcularPrecioFinal()
        {
            decimal ganancia = PrecioLista * (PorcentajeGanancia / 100);
            decimal precioConGanancia = PrecioLista + ganancia;
            decimal precioFinal = precioConGanancia * (1 + porcentajeDecimal); 
            return precioFinal;
        }

        
        public void MostrarDetalles()
        {
            Console.WriteLine($"Suplemento: {Nombre}, Precio Final: ${CalcularPrecioFinal():F2}\n");
        }
    }

    // Clase abstracta ServicioDeportivo que implementa ItemFacturable
    public abstract class ServicioDeportivo : ItemFacturable
    { 
        //Se definen los getters y setters
        public string Tipo { get; set; }

        //Se determina el iva diferencial 
        private decimal ivaDif = 10.5m;

        //Se define la variable porcentajeDecimal sin inicializar
        private decimal porcentajeDecimal;

        //Constructor que inicializa el tipo de ServicioDeportivo
        public ServicioDeportivo(string tipo)
        {
            Tipo = tipo;
        }
        //Método abstracto que debe ser implementado por las clases derivadas para calcular
        //el precio base de cada servicio
        public abstract decimal CalcularPrecio();

        //Método para calcular el precio final = precioBase + recargo de iva
        public decimal CalcularPrecioFinal()
        {
            decimal precioBase = CalcularPrecio();
            decimal porcentajeDecimal = ivaDif / 100;   
            decimal precioFinal = precioBase * (1 + porcentajeDecimal);  
            return precioFinal;
        }

        public abstract void MostrarDetalles();
    }

    // Clase EntrenamientoPersonalizado que hereda de ServicioDeportivo
    public class EntrenamientoPersonalizado : ServicioDeportivo
    {
        //De determinan los getters y los setters
        public decimal DuracionHoras { get; set; }

        //Se defin la variable costoPorHora y se le asigna el valor inicial
        private decimal costoPorHora = 2000;

        //Constructor de EntrenamientoPersonalizado. 
        public EntrenamientoPersonalizado(string tipo, decimal duracionHoras) : base(tipo)
        {
            DuracionHoras = duracionHoras;
         
        }

        //Médoto que calcula el precio del servicio de EntrenamientoPersonalizado
        public override decimal CalcularPrecio()
        {
            return Convert.ToDecimal(DuracionHoras) * costoPorHora;
        }

        //Método para mostrar el detalle del servicio
        public override void MostrarDetalles()
        {
            Console.WriteLine($"Entrenamiento Personalizado: {Tipo}, Duración: {DuracionHoras} horas, Precio Final: ${CalcularPrecioFinal():F2}");
        }
    }

    // Clase ClaseGrupal que hereda de ServicioDeportivo
    public class ClaseGrupal : ServicioDeportivo
    {
        //Se definen los getters y setters
        public int NumeroParticipantes { get; set; }
        public int DuracionMinutos { get; set; }

        //Se crea la variable costoPorMinuto y se la inicializa.
        private decimal costoPorMinuto = 80;
        private decimal descuento = 20;
        private decimal descuentoDecimal;
        
        //Constructor de la ClaseGrupal
        public ClaseGrupal(string tipo, int numeroParticipantes, int duracionMinutos) : base(tipo)
        {
            NumeroParticipantes = numeroParticipantes;
            DuracionMinutos = duracionMinutos;
            descuentoDecimal = descuento / 100;
        }

        //Método de que calcula el percio de la clase grupal y evalua la condicion para aplicar el descuento
        public override decimal CalcularPrecio()
        {
            decimal precioBase = DuracionMinutos * costoPorMinuto;
            if (NumeroParticipantes > 10)
            {
                precioBase *= (1 - descuentoDecimal); 
            }
            return precioBase;
        }

        //Método para mostrar el detalle de los servicios
        public override void MostrarDetalles()
        {
            Console.WriteLine($"Clase Grupal: {Tipo}, Participantes: {NumeroParticipantes}, Duración: {DuracionMinutos} minutos, Precio Final: ${CalcularPrecioFinal():F2}");
        }
    }

    // Clase Factura. Incluye los items y los precios finales
    public class Factura
    {
        //Definicion de los getters y los setters
        public ItemFacturable Item { get; set; }
        public decimal Precio { get; set; }

        //Constructor de Factura
        public Factura(ItemFacturable item)
        {
            Item = item;
            Precio = item.CalcularPrecioFinal();
        }
    }

    // Clase HistorialFacturacion
    public class HistorialFacturacion
    {
        //Lista las facturas del HistorialFacturacion
        public List<Factura> Facturas { get; private set; }

        //Constructor de HistorialFacturacion
        public HistorialFacturacion()
        {
            Facturas = new List<Factura>();
        }

        //Método para agregar una factura al HistorialFacturacion
        public void AgregarFactura(Factura factura)
        {
            Facturas.Add(factura);
        }

        //Método para mostrar el detalle de cada factura en el historial
        public void MostrarHistorial()
        {
            foreach (var factura in Facturas)
            {
                factura.Item.MostrarDetalles();
                Console.WriteLine();
            }
        }

        //Método para calcular el monto total facturado
        public decimal MontoTotalFacturado()
        {
            decimal total = 0;
            foreach (var factura in Facturas)
            {
                total += factura.Precio;
            }
            return total;
        }

        //Método para contar la cantidad de servicios necesarios para luego evaluar el descuento
        public int CantServiciosSimples()
        {
            int count = 0;
            foreach (var factura in Facturas)
            {
                if (factura.Item is ClaseGrupal claseGrupal && claseGrupal.NumeroParticipantes < 10)
                {
                    count++;
                }
            }
            return count;
        }
    }
 
    // Clase Test con el menú para que el usuario ingrese los datos.
    internal class Test
    {
        static void Main(string[] args)
        {
            HistorialFacturacion historial = new HistorialFacturacion();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("Menú:");
                Console.WriteLine("1. Agregar un nuevo servicio");
                Console.WriteLine("2. Mostrar detalles de los servicios");
                Console.WriteLine("3. Salir del programa");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();
                Console.WriteLine();
                switch (opcion)
                {
                    case "1":
                        AgregarNuevoServicio(historial);
                        break;
                    case "2":
                        historial.MostrarHistorial();
                        break;
                    case "3":
                        salir = true;
                        Console.WriteLine($"Monto Total Facturado: ${historial.MontoTotalFacturado():F2}");
                        Console.WriteLine($"Cantidad de Servicios Simples: {historial.CantServiciosSimples()}");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.\n");
                        break;
                }
                Console.WriteLine();
            }
        }

        //Método para agregar un nuevo servicio
        static void AgregarNuevoServicio(HistorialFacturacion historial)
        {
            Console.WriteLine("Tipos de Servicios:");
            Console.WriteLine("1. Suplemento");
            Console.WriteLine("2. Entrenamiento Personalizado");
            Console.WriteLine("3. Clase Grupal");
            Console.Write("Seleccione el tipo de servicio: ");
            string tipoServicio = Console.ReadLine();
            Console.WriteLine();

            switch (tipoServicio)
            {
                case "1":
                    Console.Write("Ingrese el nombre del suplemento: ");
                    string nombre = Console.ReadLine();
                    Console.Write("Ingrese el porcentaje de ganancia (sólo escriba el número): ");
                    decimal porcentajeGanancia = Convert.ToDecimal(Console.ReadLine());
                    Console.Write("Ingrese el precio de lista (sólo escriba el número): ");
                    decimal precioLista = Convert.ToDecimal(Console.ReadLine());
                    Suplemento suplemento = new Suplemento(nombre, porcentajeGanancia, precioLista);
                    historial.AgregarFactura(new Factura(suplemento));
                    Console.WriteLine();
                    break;
                case "2":
                    Console.Write("Ingrese el tipo de entrenamiento: ");
                    string tipoEntrenamiento = Console.ReadLine();
                    Console.Write("Ingrese la duración en horas: ");
                    decimal duracionHoras = Convert.ToDecimal(Console.ReadLine()); 
                    EntrenamientoPersonalizado entrenamiento = new EntrenamientoPersonalizado(tipoEntrenamiento, duracionHoras);
                    historial.AgregarFactura(new Factura(entrenamiento));
                    break;
                case "3":
                    Console.Write("Ingrese el tipo de clase: ");
                    string tipoClase = Console.ReadLine();
                    Console.Write("Ingrese el número de participantes: ");
                    int numeroParticipantes = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Ingrese la duración en minutos: ");
                    int duracionMinutos = Convert.ToInt32(Console.ReadLine());
                    ClaseGrupal claseGrupal = new ClaseGrupal(tipoClase, numeroParticipantes, duracionMinutos);
                    historial.AgregarFactura(new Factura(claseGrupal));
                    break;
                default:
                    Console.WriteLine("Tipo de servicio no válido. Intente de nuevo.");
                    break;
            }
        }
    }
}
