using System;

class Program
{
    static void Main(string[] args)
    {
        int width = 7;
        int height = 5;

        int area = width * height;
        int perimeter = 2 * width + 2 * height;

        // Operadores de asignación compuestos
        width += 3;
        height -= 2;

        // Recalcular con los nuevos valores
        area = width * height;
        perimeter = 2 * width + 2 * height;

        Console.WriteLine("Ancho final: " + width);
        Console.WriteLine("Alto final: " + height);
        Console.WriteLine("Área final: " + area);
        Console.WriteLine("Perímetro final: " + perimeter);
    }
}
