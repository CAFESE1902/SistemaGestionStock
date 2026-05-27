using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;


public abstract class Producto
{
    public int Codigo { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int StockDisponible { get; set; }

    public abstract decimal CalcularPrecioFinal();
    public abstract string Info();
}

public class Heladera : Producto
{
    public int CapacidadDeLitros { get; set; }
    public string Tipo { get; set; }

    public override decimal CalcularPrecioFinal()
    {
        return Precio * 1.21m;

    }
    public override string Info()
    {
        return $"{Nombre} de {CapacidadDeLitros} litros - Stock: {StockDisponible}";
    }
}

public class Televisores : Producto
{
    public uint Pulgadas { get; set; }
    public string TipoDePantalla { get; set; }

    public override decimal CalcularPrecioFinal()
    {
        return Precio * 1.22223m;
    }

    public override string Info()
    {
        return $"{Nombre} de {Pulgadas} pulgadas - Tipo de pantalla: {TipoDePantalla} - Stock: {StockDisponible}";
    }

}


public class Lavarropas : Producto
{
    public decimal Carga { get; set; }
    public string Tipo { get; set; }

    public override decimal CalcularPrecioFinal()
    {
        return Precio * 1.21m;
    }

    public override string Info()
    {
        return $"{Nombre} de {Carga} kilos de carga - Tecnologia: {Tipo} - Stock: {StockDisponible}";
    }
}


public class Sucursal
{

    public string Nombre { get; set; }
    public int StockIndependiente { get; set; }
    public List<Producto> Inventario { get; set; }

    public Sucursal(string nombre)
    {

        Nombre = nombre;
        Inventario = new List<Producto>();
    }

    public void MostrarPreciosFinales()
    {
        Console.WriteLine($"\n--- Precios en {Nombre} ---");

        foreach (var producto in Inventario)
        {

            decimal precioFinal = producto.CalcularPrecioFinal();

            Console.WriteLine($"{producto.Nombre} -- Precio Final: ${precioFinal}");
        }
    }
    public void AgregarProducto(Producto producto)
    {

        Inventario.Add(producto);
    }
    public void RealizarVenta(int codigo, int cantidad)
    {
        foreach (var producto in Inventario)
        {

            if (producto.Codigo == codigo)
            {
                if (producto.StockDisponible >= cantidad)
                {
                    producto.StockDisponible -= cantidad;
                    decimal total = producto.CalcularPrecioFinal() * cantidad;
                    Console.WriteLine($"Venta realizada, total a pagar: ${total}");
                    return;
                }
                else
                    {
                    Console.WriteLine("error");
                    return;
                }
            }
        }

        Console.WriteLine("Producto no encontrado"); //el loop termino sin devolver nada es que no habia ningun "producto" en la lista productos entonces no esta el producto
    }
}


class Program
{

    static Sucursal sucursal_centro = new Sucursal("centro");
    static Sucursal sucursal_norte = new Sucursal("norte");

    static string connectionString = "Server=localhost;Database=ElectrodomesticosDB;Uid=root;Pwd=admin;";


    static void ProbarConexion()
    {
        MySqlConnection conexion = new MySqlConnection(connectionString);
        try
        {
            conexion.Open();
            Console.WriteLine("conexion exitosa :D");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            conexion.Close();
        }   
    }

    static void CargarProductosDesdeBD(Sucursal sucursal, int idSucursal) {
        using (MySqlConnection conexion = new MySqlConnection(connectionString))
        {
            conexion.Open();
            MySqlCommand consulta = new MySqlCommand("select p.*, t.Pulgadas, t.TipoPantalla, h.CapacidadLitros, h.tipo as TipoHeladera, l.CargaKg, l.tipo as TipoLavarropas " +
                 " FROM Producto p LEFT JOIN Televisor t ON p.IdProducto = t.IdProducto "  +
                " LEFT JOIN Heladera h ON p.IdProducto = h.IdProducto "  +
                " LEFT JOIN Lavarropas l ON p.IdProducto = l.IdProducto " +
                "WHERE p.IdSucursal = @idSucursal", conexion);

            consulta.Parameters.AddWithValue("@idSucursal", idSucursal);
            MySqlDataReader reader = consulta.ExecuteReader();

            while(reader.Read()){
            string tipo = reader["TipoProducto"].ToString();
                switch (tipo)
                {
                    case "Heladera":
                        Heladera h = new Heladera()
                        {
                            Codigo = Convert.ToInt32(reader["Codigo"]),
                            Nombre = reader["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            StockDisponible = Convert.ToInt32(reader["Stock"]),
                            CapacidadDeLitros = Convert.ToInt32(reader["CapacidadLitros"]),
                            Tipo = reader["TipoHeladera"].ToString()
                        };
                        sucursal.AgregarProducto(h);
                        break;
                    case "Televisor":
                        Televisores t = new Televisores()
                        {
                            Codigo = Convert.ToInt32(reader["Codigo"]),
                            Nombre = reader["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            StockDisponible = Convert.ToInt32(reader["Stock"]),
                            Pulgadas = Convert.ToUInt32(reader["Pulgadas"]),
                            TipoDePantalla = reader["TipoPantalla"].ToString()
                        };
                        sucursal.AgregarProducto(t);
                        break;
                    case "Lavarropas":
                        Lavarropas l = new Lavarropas()
                        {
                            Codigo = Convert.ToInt32(reader["Codigo"]),
                            Nombre = reader["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            StockDisponible = Convert.ToInt32(reader["Stock"]),
                            Carga = Convert.ToDecimal(reader["CargaKg"]),
                            Tipo = reader["TipoLavarropas"].ToString()
                        };
                        sucursal.AgregarProducto(l);
                        break;
                }
            }
        }

    }

    static void Main(string[] args)
    {
        ProbarConexion();
        CargarProductosDesdeBD(sucursal_centro, 1);
        CargarProductosDesdeBD(sucursal_norte, 2);
        Menu();

    }   
    static void Menu()
    {

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║          SISTEMA DE VENTAS           ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  [1] SUCURSAL CENTRO                 ║");
            Console.WriteLine("║  [2] SUCURSAL NORTE                  ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine("seleccione una opcion: ");
            string opcion = Console.ReadLine();

            if (opcion == "1") MenuSucursal(sucursal_centro);
            else if (opcion == "2") MenuSucursal(sucursal_norte);
            else if (opcion == "3") exit = true;

        }

    }
    static void MenuSucursal(Sucursal s)
    {
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine($"\n Sucursal: {s.Nombre}");
            Console.WriteLine("1.Mostar productos (Lista)\n2. Realizar una venta\n3. Agregar Producto\n4. Volver ");

            Console.Write("Seleccione accion: ");
            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                foreach (var p in s.Inventario) Console.WriteLine(p.Info());
            }
            else if (opcion == "2")
            {
                Console.WriteLine("enter product code");
                int codigo = int.Parse(Console.ReadLine());
                Console.WriteLine("cantidad a vender: ");
                int cant = int.Parse(Console.ReadLine());
                s.RealizarVenta(codigo, cant);
            }
            else if (opcion == "3")
            {

                exit = true;
            }
        
        }
    }



}