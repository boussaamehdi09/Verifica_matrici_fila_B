namespace Verifica_matrici_fila_B
{
    internal class Program
    {
        static bool verifica(int[,] matrice)
        {
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for(int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice.GetLength(0) == matrice[i,j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static int[,] torva(int[,] matrice,int x=0,int y=0) 
        {
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for( int j = 0;j < matrice.GetLength(1); j++)
                {
                    if (matrice[i,j]==1)
                    {
                        Console.WriteLine("trovato");
                    }
                    else if (matrice[x, j] == 0)
                    {
                        Console.WriteLine("sinistra");
                    }
                    else if (matrice[i, y] == 0)
                    {
                        Console.WriteLine("destra");
                    }
                    else if (matrice[x, y] == 0)
                    {
                        Console.WriteLine("stessa");
                    }
                }
            }
            return matrice;
        }
        static int pattern(int[,]matrice)
        {
            int ind = 0;
            for(int i = 0;i < matrice.GetLength(0); i++)
            {
                for(int j = 0; j < matrice.GetLength(1); j++)
                {
                    ind++;
                }
            }
            return ind;
        }
        
        static void Main(string[] args)
        {
            int[,] matrice = { { 0, 0, 0, 0,0  }, { 0, 0, 1, 0,0 }, { 0, 0, 0, 0, 0 }, { 0, 0, 0, 0,0 }, { 0, 0, 0, 0, 0 } };
            int x=0, y=0;
            torva(matrice);

            

        }
    }
}
