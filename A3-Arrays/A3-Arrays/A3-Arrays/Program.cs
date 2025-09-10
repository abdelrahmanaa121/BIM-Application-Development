using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A3_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sol of T1:");
            t1();
            Console.WriteLine("Sol of T2:");
            t2();
            Console.WriteLine("Sol of T3:");
            t3();
            Console.WriteLine("Sol of T4:");
            t4();
            Console.WriteLine("Sol of T5:");
            t5();
            Console.WriteLine("Sol of T6:");
            t6();
            Console.WriteLine("Sol of T7:");
            t7();
            Console.WriteLine("Sol of T8:");
            t8();
            Console.WriteLine("Sol of T9:");
            t9();
            Console.WriteLine("Sol of T10:");
            t10();
            Console.WriteLine("Sol of T11:");
            t11();
            Console.WriteLine("Sol of T12:");
            t12();

        }
        #region MyhelpFun

        static int arrlenght1d()
        {
            int lenght;
            //protect
            while (true)
            {
                //Ask for lengh
                Console.Write("Array length = ");
                if (int.TryParse(Console.ReadLine(), out lenght) && lenght > 0)
                {
                    break;//valid input
                }
                Console.WriteLine("Invalid, try again");
            }
            return lenght;
        }
        static void FillArray1d(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                while (true)
                {
                    Console.Write($" index {i} = ");
                    if (int.TryParse(Console.ReadLine(), out arr[i]))
                    {
                        break;
                    }
                    Console.WriteLine("Invalid, try again");
                }

            }
        }


        #endregion
        static void t1()
        {

            int lenght;
            //protect
            while (true)
            {
                //Ask for lengh
                Console.Write("Array length = ");
                if (int.TryParse(Console.ReadLine(), out lenght) && lenght>0)
                {
                    break;//valid input
                }
                Console.WriteLine("Invalid number, try again");
            }
            //create array
            double[] arr = new double[lenght];
            //Get numbers
            
            for (int i = 0; i < arr.Length; i++)
            {
                while (true)
                {
                    Console.Write($" index {i} = ");
                    if (double.TryParse(Console.ReadLine(),out arr[i]))
                    {
                        break;
                    }
                    Console.WriteLine("Invalid number, try again");
                }
                
            }
            double sum = 0;
            foreach (var num in arr)
            {
                sum += num;
            }
            double avg = sum / arr.Length;
            //round
            sum = Math.Round(sum, 2);
            avg = Math.Round(avg, 2);
            Console.WriteLine("Sum = " + sum);
            Console.WriteLine("Avg = " + avg);
        }
        static void t2()
        {
            int size = arrlenght1d();
            //create array
            int[] arr = new int[size];
            //fill array
            FillArray1d(arr); //check code in MyHelp fun region
            //number of values in the array
            Console.WriteLine($"number of values in the array = {size}");
            //reverse
            Console.WriteLine("Array in reverse order:");
            for (int i = arr.Length - 1; i >= 0; i--) //sub - 1 from the length of the array to match index based(0)
            {
                Console.Write(arr[i]+" ");
            }
            Console.WriteLine();

        }
        static void t3()
        {
            //Get & validate Size
            int size = arrlenght1d();
            //create arrays
            int[] arr = new int[size];
            int[] arrcopy = new int[size];
            //fill array 1
            FillArray1d(arr);
            //copy array 2 from array 1
            for (int i = 0; i < arrcopy.Length; i++)
            {
                arrcopy[i] = arr[i];
            }
            //print arr1
            Console.WriteLine("Values of the original array: ");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"index {i} : {arr[i]}");
            }
            //print arr2
            Console.WriteLine("Values of the copied array: ");
            for (int i = 0; i < arrcopy.Length; i++)
            {
                Console.WriteLine($"index {i} : {arrcopy[i]}");
            }
        }
        static void t4()
        {
            int size = arrlenght1d();
            int[] arr = new int[size];
            FillArray1d(arr); //all those methods are included in Myhelpfun region
            //separate odd and even integers in 2d array
            //row 0 >>> even , row 1 >>> odd
            int[,] arr2 = new int[2,arr.Length];
            //make counters
            int evenindex = 0, oddindex = 0;
            //fill arr2
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    arr2[0, evenindex] = arr[i];
                    evenindex++;
                }
                else
                {
                    arr2[1, oddindex] = arr[i];
                    oddindex++;
                }
            }
            //print
            Console.WriteLine("2D Array (Row 0 = Evens, Row 1 = Odds):");
            // Print evens
            for (int col = 0; col < evenindex; col++)
            {
                Console.Write(arr2[0, col] + "\t");
            }
            Console.WriteLine();
            // Print odds
            for (int col = 0; col < oddindex; col++)
            {
                Console.Write(arr2[1, col] + "\t");
            }
            Console.WriteLine();


        }
        static void t5()
        {
            int size;
            while (true)
            {
                Console.Write("Array length = ");
                if (int.TryParse(Console.ReadLine(), out size) && size >= 2)
                {
                    break;
                }
                Console.WriteLine("Invalid. Please enter a number >= 2.");
            }
            int[] arr = new int[size];
            FillArray1d(arr);
            int smallest = int.MaxValue;
            int secsmallest = int.MaxValue;
            foreach (var num in arr)
            {
                //example num 10, smallest = secsmallest = 100
                if (num < smallest)
                {
                    secsmallest = smallest;
                    smallest = num; 
                }
                else if (num > smallest && num < secsmallest) 
                {
                    secsmallest = num;
                }
            }
            Console.WriteLine("the second smallest element = "+ secsmallest);
        }
        static void t6()
        {
            int size = arrlenght1d();
            int[] arr = new int[size];
            FillArray1d(arr);
            // Sort in ascending order
            Array.Sort(arr);
            int count = 0;
            for (int i = 0; i < arr.Length -1 ; i++)
            {
                if (arr[i] == arr[i+1])
                {
                    count++;
                }
            }
            Console.WriteLine("Total number of duplicate = " + count);
        }
        static void t7()
        {
            int size = arrlenght1d();
            int[] arr = new int[size];
            FillArray1d(arr);
            List<int> uniq = new List<int>();
            
            foreach (var num in arr)
            {
                if(!uniq.Contains(num))
                {
                    uniq.Add(num);
                }
            }
            //output
            Console.Write("Unique items: {");
            for (int i = 0; i < uniq.Count; i++)
            {
                Console.Write(uniq[i]);
                if (i < uniq.Count - 1) //we dont need comma after last number
                {
                    Console.Write(", "); 
                }
            }

            Console.WriteLine("}");
        }
        static void t8()
        {
            int size = arrlenght1d();
            int[] arr = new int[size];
            FillArray1d(arr);
            Array.Sort(arr);
            Array.Reverse(arr);
            Console.Write("{");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length -1 )
                {
                    Console.Write(", ");
                }
            }
            Console.Write("}");
        }
        static void t9()
        {
            //2D Arrays
            int row, col;
            while (true)
            {
                Console.Write("Number of row  = ");
                if (int.TryParse(Console.ReadLine(), out row) && row > 0)
                {
                    break;//valid input
                }
                Console.WriteLine("Invalid, try again");
            }
            while (true)
            {
                Console.Write("Number of col  = ");
                if (int.TryParse(Console.ReadLine(), out col) && col > 0)
                {
                    break;//valid input
                }
                Console.WriteLine("Invalid, try again");
            }
            int[,] arr1 = new int[row, col];
            int[,] arr2 = new int[row, col];
            int[,] res = new int[row,col];
            Console.WriteLine("Enter the Values of the Array 1");
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"Element {i}:{j} = ");
                    arr1[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Enter the Values of the Array 2");
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"Element {i}:{j} = ");
                    arr2[i, j] = int.Parse(Console.ReadLine());
                }
            }
            //add 2 mat 
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    res[i, j] = arr1[i, j] + arr2[i, j];
                }
            }
            //print
            Console.WriteLine("Resultant Matrix :");
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write(res[i, j] + "\t");
                }
                Console.WriteLine();
            }

        }
        static void t10()
        {
            Console.Write("Enter the number of rows/columns for the square matrix: ");
            int n = int.Parse(Console.ReadLine());

            int[,] matrix = new int[n, n];

            // Input matrix elements
            Console.WriteLine("Enter the elements of the matrix:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
            //print matrix
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            // Calculate sum of the right diagonal
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += matrix[i, n - 1 - i]; // Right diagonal element
            }

            Console.WriteLine("Sum of the right diagonal: " + sum);
        }
        static void t11()
        {
            Console.Write("Enter the number of rows/columns for the square matrix: ");
            int n = int.Parse(Console.ReadLine());

            int[,] matrix = new int[n, n];

            // Input matrix elements
            Console.WriteLine("Enter the elements of the matrix:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
            //print matrix
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
            //check iden
            bool d = true;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j && matrix[i,j] != 1)
                    {
                        d = false;
                        break;
                    }
                    else if (i != j && matrix[i,j] != 0)
                    {
                        d = false;
                        break;
                    }
                    if (!d)
                    {
                        break;
                    }

                }
            }
            if (d)
            {
                Console.WriteLine("the matrix is an Identity Matrix.");
            }
            else
            {
                Console.WriteLine("The matrix is NOT an Identity Matrix.");
            }
        }
        static void t12()
        {
            Console.WriteLine("Enter the size of the square matrices: ");
            int n = int.Parse(Console.ReadLine());
            int[,] matA = new int[n, n];
            int[,] matB = new int[n, n];
            int[,] res = new int[n, n];
            // Input matrix elements
            Console.WriteLine("Enter the elements of the matrix A:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matA[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Enter the elements of the matrix B:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    matB[i, j] = int.Parse(Console.ReadLine());
                }
            }
            //print matrix A
            Console.WriteLine("Matrix A: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matA[i, j] + "\t");
                }
                Console.WriteLine();
            }
            //print matrix B
            Console.WriteLine("Matrix B: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matB[i, j] + "\t");
                }
                Console.WriteLine();
            }
            //Multiply
            Console.WriteLine("Multiply: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    res[i, j] = 0;
                    for (int k = 0; k < n; k++)
                    {
                        res[i, j] += matA[i, k] * matB[i, k];
                    }
                }
            }
            //print matrix
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(res[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

















    }
}
