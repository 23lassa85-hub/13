// double[,] A = new double[3, 4];
// Random r = new Random();
// for (int i = 0; i < 3; i++)
// {
//     for (int j = 0; j < 4; j++)
//     {
//         A[i, j] = r.NextDouble() * 100;
//         Console.Write($"{A[i, j]:F2} ");
//     }
//     Console.WriteLine();
// }

// int min1 = 0;
// for (int j = 1; j < 4; j++)
//     if (A[0, j] < A[0, min1]) min1 = j;

// int min3 = 0;
// for (int j = 1; j < 4; j++)
//     if (A[2, j] < A[2, min3]) min3 = j;

// double t = A[0, min1];
// A[0, min1] = A[2, min3];
// A[2, min3] = t;

// for (int i = 0; i < 3; i++)
// {
//     for (int j = 0; j < 4; j++)
//         Console.Write($"{A[i, j]:F2} ");
//     Console.WriteLine();
// }

double[,] A = new double[4, 4];
Random r = new Random();
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        A[i, j] = r.NextDouble() * 100;
        Console.Write($"{A[i, j]:F2} ");
    }
    Console.WriteLine();
}

int min_diag = 0;
for (int i = 1; i < 4; i++)
    if (A[i, i] < A[min_diag, min_diag]) min_diag = i;

double[,] B = new double[3, 4];
int k = 0;
for (int i = 0; i < 4; i++)
{
    if (i == min_diag) continue;
    for (int j = 0; j < 4; j++)
        B[k, j] = A[i, j];
    k++;
}
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
        Console.Write($"{B[i, j]:F2} ");
    Console.WriteLine();
}