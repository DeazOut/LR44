namespace LR44;
public class Map
{
    private int places;
    private int roads;
    private int[,] data;

    private static int Read(string txt, int minVal)
    {
        int value;
        Console.Write(txt);
        while (!int.TryParse(Console.ReadLine(), out value) || value < minVal)
        {
            Console.WriteLine("Неверный ввод");
        }
        return value;
    }

    public Map()
    {
        places = Read("Введите количество пунктов >=2: ", 2);
        roads = Read("Введите количество дорог >=1: ", 1);
        data = new int[places, roads];

        Console.WriteLine("Введите матрицу построчно.");
        Console.WriteLine($"Для каждой строки введите {roads} числа 0 или 1 через пробел.");

        for (int i = 0; i < places; i++)
        {
            int[] row = null;   
            bool ok = false;
            while (!ok)
            {
                Console.Write($"Пункт {i + 1}: ");
                string line = Console.ReadLine();
                string[] parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                
                row = new int[roads];
                ok = true;
                for (int j = 0; j < roads; j++)
                {
                    if (!int.TryParse(parts[j], out row[j]) || (row[j] != 0 && row[j] != 1))
                    {
                        Console.WriteLine("Допустимы только 0 и 1.");
                        ok = false;
                        break;
                    }
                }
            }
            for (int j = 0; j < roads; j++)
                data[i, j] = row[j];
        }
    }

    public void PrintTable()
    {
        Console.WriteLine("\nИсходная матрица:");
        Console.Write("   ");
        for (int j = 0; j < roads; j++)
            Console.Write($"{j + 1,3}");
        Console.WriteLine();
        Console.Write("   ");
        Console.WriteLine(new string('-', roads * 3));
        for (int i = 0; i < places; i++)
        {
            Console.Write($"{i + 1,2}|");
            for (int j = 0; j < roads; j++)
                Console.Write($"{data[i, j],3}");
            Console.WriteLine();
        }
    }

    public void PrintAdjacency()
    {
        Console.WriteLine("\nПункты, с которыми связан каждый пункт:");
        for (int i = 0; i < places; i++)
        {
            var neighbors = new List<int>();
            for (int j = 0; j < roads; j++)
            {
                if (data[i, j] == 1)
                {
                    for (int k = 0; k < places; k++)
                    {
                        if (k != i && data[k, j] == 1 && !neighbors.Contains(k + 1))
                            neighbors.Add(k + 1);
                    }
                }
            }
            neighbors.Sort();
            string result = neighbors.Count > 0 ? string.Join(" ", neighbors) : "(нет)";
            Console.WriteLine($"Пункт {i + 1}: {result}");
        }
    }
}