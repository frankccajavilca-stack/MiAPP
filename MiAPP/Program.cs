using mipriyect.models;
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<Producto> productos = Producto.ListaProductos();

        // 1️⃣ 3 productos más caros
        var tresMasCaros = productos
            .OrderByDescending(p => p.Precio)
            .Take(3);
        Console.WriteLine("=== 3 PRODUCTOS MÁS CAROS ===");
        foreach (var p in tresMasCaros)
            Console.WriteLine($"{p.Nombre} - S/ {p.Precio}");
        Console.WriteLine();

        // 2️⃣ Productos con precio menor a S/500
        var menoresA500 = productos.Count(p => p.Precio < 500);
        Console.WriteLine($"Productos con precio menor a S/500: {menoresA500}");
        Console.WriteLine();

        // 3️⃣ Productos con stock > 20 ordenados alfabéticamente
        var stockMayor20 = productos
            .Where(p => p.Stock > 20)
            .OrderBy(p => p.Nombre);
        Console.WriteLine("=== PRODUCTOS CON STOCK > 20 ===");
        foreach (var p in stockMayor20)
            Console.WriteLine($"{p.Nombre} - Stock: {p.Stock}");
        Console.WriteLine();

        // 4️⃣ Stock total por categoría
        var stockPorCategoria = productos
            .GroupBy(p => p.Categoria)
            .Select(g => new { Categoria = g.Key, StockTotal = g.Sum(p => p.Stock) });
        Console.WriteLine("=== STOCK TOTAL POR CATEGORÍA ===");
        foreach (var g in stockPorCategoria)
            Console.WriteLine($"{g.Categoria}: {g.StockTotal}");
        Console.WriteLine();

        // 5️⃣ Productos cuyo nombre empieza con "C"
        var productosC = productos
            .Where(p => p.Nombre.StartsWith("C"));
        Console.WriteLine("=== PRODUCTOS QUE EMPIEZAN CON 'C' ===");
        foreach (var p in productosC)
            Console.WriteLine($"{p.Nombre} - {p.Categoria}");
        Console.WriteLine();

        // 6️⃣ Sintaxis tipo SQL para categoría "Decoración"
        var decoracion = from p in productos
                         where p.Categoria == "Decoración"
                         select p;
        Console.WriteLine("=== PRODUCTOS DE DECORACIÓN ===");
        foreach (var p in decoracion)
            Console.WriteLine($"{p.Nombre} - S/ {p.Precio}");
    }
}






