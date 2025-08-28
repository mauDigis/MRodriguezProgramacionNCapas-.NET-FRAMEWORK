using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

//CAPA DE PRESENTACIÓN

namespace PL
{
    public class PLProgram
    {
        static void Main(string[] args)
        {
            /*

            PL.Usuario.Add();

            PL.Usuario.Update();

            PL.Usuario.Delete();

            PL.Usuario.Select();

            PL.Usuario.GetAllSP();

            PL.Usuario.GetUserByIdSP();

            PL.Menu.OpcionesMenu();

            PL.Product productProgram = new PL.Product();
            productProgram.FuncProductos();

            PL.Customer customerProgram = new PL.Customer();
            customerProgram.FuncCustomer();

            */

            PL.Menu.OpcionesMenuService();
        }
    }
    //public class Product
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public decimal Price { get; set; }
    //    public int Stock { get; set; }


    //    public void FuncProductos()
    //    {
    //        var products = new List<Product>
    //        {
    //          new Product { Id = 1, Name = "Laptop", Price = 1000, Stock = 10 },
    //          new Product { Id = 2, Name = "Smartphone", Price = 800, Stock = 20 },
    //          new Product { Id = 3, Name = "Tablet", Price = 400, Stock = 15 },
    //          new Product { Id = 4, Name = "Monitor", Price = 300, Stock = 8 },
    //          new Product { Id = 5, Name = "Keyboard", Price = 50, Stock = 50 },
    //          new Product { Id = 6, Name = "Mouse", Price = 30, Stock = 70 }
    //        };

    //        Console.WriteLine("------ EXPRESIONES LAMBDA CON LINQ ------");

    //        #region EXPRESIONES LAMBDA CON LINQ
    //        /*Usa Where() con una expresión lambda para filtrar los productos

    //        Obtener productos con precio mayor a $500.*/
    //        var productosMayor500 = products.Where(producto => producto.Price > 500).ToList();

    //        // Imprime los productos encontrados
    //        Console.WriteLine("\n Productos con precio mayor a $500: ");
    //        foreach (var product in productosMayor500)
    //        {
    //            Console.WriteLine($"\nId: {product.Id}, Nombre: {product.Name}, Precio: ${product.Price}");
    //        }

    //        //Obtener los nombres de los productos con stock menor a 20.

    //        var productosStock20 = products.Where(producto => producto.Stock < 20).ToList();

    //        Console.WriteLine("--------------------------------");
    //        Console.WriteLine("\nProductos con stock menor a 20: ");
    //        foreach (var product in productosStock20)
    //        {
    //            Console.WriteLine($"\nId: {product.Id}, Nombre: {product.Name}, Stock: ${product.Stock}");
    //        }

    //        //Calcular el precio promedio de todos los productos. //Average

    //        var precioPromedioProductos = products.Average(producto => producto.Price);

    //        Console.WriteLine("--------------------------------");
    //        Console.WriteLine("\nEl precio promedio de los productos es: " + precioPromedioProductos);
    //        Console.WriteLine("");

    //        //Agrupar los productos por su stock (bajo: <20, medio: 20-50, alto: >50). //GroupBy

    //        var productosPorStock = products.GroupBy(producto =>
    //        {
    //            if (producto.Stock < 20)
    //            {
    //                return "Bajo";
    //            }
    //            else if (producto.Stock >= 20 && producto.Stock <= 50)
    //            {
    //                return "Medio";
    //            }
    //            else
    //            {
    //                return "Alto";
    //            }

    //        });

    //        foreach (var grupo in productosPorStock)
    //        {
    //            Console.WriteLine("--------------------------------");
    //            Console.WriteLine("Productos por su Stock: " + grupo.Key);

    //            foreach (var product in grupo)
    //            {
    //                Console.WriteLine($"\nId: {product.Id}, Nombre: {product.Name}, Stock: ${product.Stock}");
    //            }
    //        }

    //        //Obtener el producto más caro. //OrderByDescending

    //        var productoMasCaro = products.OrderByDescending(producto => producto.Price).FirstOrDefault();

    //        if (productoMasCaro != null)
    //        {
    //            Console.WriteLine("--------------------------------");
    //            Console.WriteLine($"\nEl producto más caro es: ID: {productoMasCaro.Id}, Nombre: {productoMasCaro.Name}, Precio: {productoMasCaro.Price}");
    //            Console.WriteLine("");
    //        }

    //        //Verificar si algún producto tiene stock mayor a 60.

    //        var productoStockMayor60 = products.Where(producto => producto.Stock > 60);

    //        if (productoStockMayor60 != null)
    //        {
    //            foreach (var product in productoStockMayor60)
    //            {
    //                Console.WriteLine("--------------------------------");
    //                Console.WriteLine($"\nEl producto con mayor stock es: ID: {product.Id}, Nombre: {product.Name}, Stock: {product.Stock}");
    //                Console.WriteLine("");
    //            }
    //            Console.WriteLine("--------------------------------");

    //        }

    //        //Verificar si todos los productos tienen precio mayor a $20.

    //        var productosPrecioMayor20 = products.OrderByDescending(producto => producto.Price > 20);

    //        if (productosPrecioMayor20 != null)
    //        {
    //            Console.WriteLine("Los productos con precio mayor a 20 son: ");

    //            foreach (var product in productosPrecioMayor20)
    //            {
    //                Console.WriteLine($"\nID: {product.Id}, Nombre: {product.Name}, Precio: {product.Price}");
    //            }
    //            Console.WriteLine("--------------------------------");

    //        }

    //        //Sumar el stock total de todos los productos.

    //        var productosStockTotal = products.Sum(producto => producto.Stock);

    //        Console.WriteLine("\nEl Stock total de todos los productos es: " + productosStockTotal);
    //        Console.WriteLine("\n--------------------------------");

    //        //Obtener los productos ordenados por precio de forma ascendente. --De menos a más--

    //        var productosOrdenadosAscendente = products.OrderBy(productos => productos.Price);

    //        if (productosOrdenadosAscendente != null)
    //        {
    //            Console.WriteLine("Productos ordenados por precio Ascendente: ");
    //            foreach (var product in productosOrdenadosAscendente)
    //            {
    //                Console.WriteLine($"\nID: {product.Id}, Nombre: {product.Name}, Price: {product.Price}");
    //            }
    //            Console.WriteLine("--------------------------------");
    //        }

    //        #endregion

    //    }//metodo

    //}//class product

    //public class Customer
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public int Age { get; set; }

    //    public void FuncCustomer()
    //    {
    //        var customers = new List<Customer>
    //        {
    //          new Customer { Id = 1, Name = "Alice", Age = 28 },
    //          new Customer { Id = 2, Name = "Bob", Age = 35 },
    //          new Customer { Id = 3, Name = "Charlie", Age = 22 },
    //          new Customer { Id = 4, Name = "Diana", Age = 40 }
    //        };

    //        //Obtener los clientes mayores de 30 años.

    //        var clientesMayores30 = customers.Where(clientes => clientes.Age > 30).ToList();

    //        Console.WriteLine("Clientes mayores de 30 años: ");

    //        foreach (var customer in clientesMayores30)
    //        {
    //            Console.WriteLine($"\nID. {customer.Id}, Nombre: {customer.Name}, Edad: {customer.Age}");
    //        }

    //        Console.ReadLine();

    //    }

    //}//class customer

}//namespace
