class Program
{
    static void Main(string[] args)
    {
        Matrix();

    }

    static void Matrix()
    {
        Console.WriteLine("Input the size of the square matrix:");
        int matrixSize = Convert.ToInt32(Console.ReadLine());
        int[,] matrix = new int[matrixSize, matrixSize];
        for (int i = 0; i < matrixSize; i++)
        {
            for (int j = 0; j < matrixSize; j++)
            {
                Console.WriteLine($"Input element at [{i}, {j}]:");
                int matrixInput = Convert.ToInt32(Console.ReadLine());
                matrix[i, j] = matrixInput;
            }
        }
        int x = 0;
        int matrixSum = 0;
        for (int i = matrixSize - 1; i >= 0; i--)
        {
            int y = i;
            int element = matrix[x, y];
            matrixSum += element;
            x++;
            
        }
        Console.WriteLine($"The right angle diagonal sum is {matrixSum}");
    }
}

