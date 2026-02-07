using System;

namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //**** Ahmed Tarek Singer ****// 

            #region  Problem 1
            // int[] arr = new int[3] ;
            //arr[0] = 1 ;
            //arr[1] = 2 ;
            //arr[2] = 3 ;
            //Console.WriteLine(arr[0]);
            //Console.WriteLine(arr[1]);
            //Console.WriteLine(arr[2]);

            //int [] arr2 = new int[] {10 , 20 , 30 } ;
            //Console.WriteLine(arr2[0]);
            //Console.WriteLine(arr2[1]);
            //Console.WriteLine(arr2[2]);

            //int[] arr3 = { 100, 200, 300 };
            //Console.WriteLine(arr3[0]);
            //Console.WriteLine(arr3[1]);
            //Console.WriteLine(arr3[2]);

            //Console.WriteLine(arr3[3]); // exception  
            #endregion

            #region  Problem 2
            // shallow copy
            //int[] arr = { 1, 2, 3, 4, 5 };
            //int[] arr2 = arr;
            //arr2[3] = 100;
            //Console.WriteLine(arr[3]);
            //Console.WriteLine(arr2[3]);

            // Deep Copy
            //int[] arr3 = { 10, 20, 30 , 40 , 50 };
            //int[] arr4 = (int[])arr3.Clone();
            //arr4[4] = 999;
            //Console.WriteLine(arr3[4]);  
            //Console.WriteLine(arr4[4]);  
            #endregion

            #region Problem 3
            //int[,] grades = new int[3, 3];
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine("Enter grades for student " + (i + 1));
            //    for (int j = 0; j < 3; j++)
            //    {
            //        grades[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine("Grades of student " + (i + 1));
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.WriteLine(grades[i, j]);
            //    }
            //}
            #endregion


            #region Problem 4
            //int[] arr = { 5, 2, 8, 1, 3 };

            //Console.WriteLine("Original");
            //foreach (int num in arr) 
            //    Console.Write(num + " ");
            //Console.WriteLine();

            //Array.Sort(arr);
            //Console.WriteLine("After Sort");
            //foreach (int num in arr)
            //    Console.Write(num + " ");
            //Console.WriteLine();

            //Array.Reverse(arr);
            //Console.WriteLine("After Reverse");
            //foreach (int num in arr) 
            //    Console.Write(num + " ");
            //Console.WriteLine();

            //int index = Array.IndexOf(arr, 8);
            //Console.WriteLine("Index of 8 = " + index);

            //int[] arrCopy = new int[5];
            //Array.Copy(arr, arrCopy, arr.Length);
            //Console.WriteLine("After Copy ");
            //foreach (int num in arrCopy) 
            //    Console.Write(num + " ");
            //Console.WriteLine();

            //Array.Clear(arrCopy, 1, 2); 
            //Console.WriteLine("After Clear ");
            //foreach (int num in arrCopy)
            //    Console.Write(num + " ");
            //Console.WriteLine();
            #endregion


            #region  Problem 5
            //int[] arr = { 10, 20, 30, 40, 50 };
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}

            //foreach (int num in arr)
            //{
            //    Console.WriteLine(num);
            //}

            //int index = arr.Length - 1;
            //while (index >= 0)
            //{
            //    Console.WriteLine(arr[index]);
            //    index--;
            //} 
            #endregion

            #region  Problem 6
            //int number;
            //bool isValid;

            //do
            //{
            //    Console.Write("Enter a positive odd number ");
            //    string input = Console.ReadLine();
            //    isValid = int.TryParse(input, out number) && number > 0 && number % 2 != 0;
            //    if (!isValid)
            //    {
            //        Console.WriteLine("Invalid enter a positive odd number.");
            //    }
            //} while (!isValid);

            //Console.WriteLine("valid" + number); 
            #endregion

            #region  Problem 7
            //int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

            //for (int i = 0; i < arr.GetLength(0); i++)  
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++) 
            //    {
            //        Console.Write(arr[i, j] + "  "); 
            //    }
            //    Console.WriteLine();
            //} 
            #endregion


            #region  Problem 8
            //Console.Write("Enter a month number (1-12) ");
            //int month = int.Parse(Console.ReadLine());

            //if (month == 1)
            //    Console.WriteLine("January");
            //else if (month == 2)
            //    Console.WriteLine("February");
            //else if (month == 3)
            //    Console.WriteLine("March");
            //else if (month == 4)
            //    Console.WriteLine("April");
            //else if (month == 5)
            //    Console.WriteLine("May");
            //else if (month == 6)
            //    Console.WriteLine("June");
            //else if (month == 7)
            //    Console.WriteLine("July");
            //else if (month == 8)
            //    Console.WriteLine("August");
            //else if (month == 9)
            //    Console.WriteLine("September");
            //else if (month == 10)
            //    Console.WriteLine("October");
            //else if (month == 11)
            //    Console.WriteLine("November");
            //else if (month == 12)
            //    Console.WriteLine("December");
            //else
            //    Console.WriteLine("Invalid month number");

            //switch (month)
            //{
            //    case 1:
            //        Console.WriteLine("January");
            //        break;
            //    case 2:
            //        Console.WriteLine("February");
            //        break;
            //    case 3:
            //        Console.WriteLine("March");
            //        break;
            //    case 4:
            //        Console.WriteLine("April");
            //        break;
            //    case 5:
            //        Console.WriteLine("May");
            //        break;
            //    case 6:
            //        Console.WriteLine("June");
            //        break;
            //    case 7:
            //        Console.WriteLine("July");
            //        break;
            //    case 8:
            //        Console.WriteLine("August");
            //        break;
            //    case 9:
            //        Console.WriteLine("September");
            //        break;
            //    case 10:
            //        Console.WriteLine("October");
            //        break;
            //    case 11:
            //        Console.WriteLine("November");
            //        break;
            //    case 12:
            //        Console.WriteLine("December");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid month number");
            //        break;

            //} 
            #endregion


            #region  Problem 9 
            //int[] arr = { 4, 2, 5, 1, 3, 2 ,5  };

            //Console.Write("Original ");
            //foreach (int num in arr)
            //    Console.Write(num + " ");
            //Console.WriteLine();

            //Array.Sort(arr);
            //Console.Write("After Sort ");
            //foreach (int num in arr) Console.Write(num + " ");
            //Console.WriteLine();

            //int firstIndex = Array.IndexOf(arr, 2);
            //Console.WriteLine("First index of 2: " + firstIndex);

            //int lastIndex = Array.LastIndexOf(arr, 5);
            //Console.WriteLine("Last index of 2: " + lastIndex); 
            #endregion

            #region  Problem 10 
            //int[] arr = { 1, 2, 3, 4, 5 };

            //int sum  = 0;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    sum += arr[i];
            //}
            //Console.WriteLine("using for loop = " + sum);

            //int sumForeach = 0;
            //foreach (int num in arr)
            //{
            //    sumForeach += num;
            //}
            //Console.WriteLine(" using foreach loop = " + sumForeach); 
            #endregion

            #region  enum
            //Console.Write("Enter a number between 1 - 7 ");
            //string input = Console.ReadLine();
            //int dayNumber;

            //if (int.TryParse(input, out dayNumber))
            //{
            //    try
            //    {
            //        DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dayNumber.ToString());
            //        Console.WriteLine("Day is  " + day);
            //    }
            //    catch
            //    {
            //        Console.WriteLine("Invalid input!! Number must be between 1 and 7.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input!! Please enter a number.");
            //} 
            #endregion  




        }
    }
}

        
 
