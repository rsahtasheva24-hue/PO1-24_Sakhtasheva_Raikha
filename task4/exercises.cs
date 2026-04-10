//Task 1
//int[] numbers = { 3, 7, 2, 9, 5, 1 };

//int sum = 0;

//foreach (int num in numbers)
//{
//    sum += num;
//}

//Console.WriteLine("Sum = " + sum);

//Task 2
//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] temps = { 12, -3, 45, 0, 28, -10, 33 };

//        //  Method 1:
//        int[] sortedTemps = (int[])temps.Clone(); // copy array so original is not changed
//        Array.Sort(sortedTemps);

//        int min1 = sortedTemps[0];
//        int max1 = sortedTemps[sortedTemps.Length - 1];

//        Console.WriteLine("Using Array.Sort():");
//        Console.WriteLine($"Min = {min1}, Max = {max1}");

//        //        // Method 2
//        int min2 = temps[0];
//        int max2 = temps[0];

//        foreach (int t in temps)
//        {
//            min2 = Math.Min(min2, t);
//            max2 = Math.Max(max2, t);
//        }

//        Console.WriteLine("\nUsing Math.Min/Max:");
//        Console.WriteLine($"Min = {min2}, Max = {max2}");
//    }
//}

//task3
//Method for loop
//using System;

//class Program
//{
//    static void Main()
//    {
//        string[] words = { "apple", "banana", "cherry", "date" };

//        for (int i = 0; i < words.Length / 2; i++)
//        {
//            string temp = words[i];
//            words[i] = words[words.Length - 1 - i];
//            words[words.Length - 1 - i] = temp;
//        }

//        Console.Write("Manual reverse: ");
//        foreach (string word in words)
//        {
//            Console.Write(word + " ");
//        }
//    }
//}

//Method2 Using Array.Reverse()
//using System;

//class Program
//{
//    static void Main()
//    {
//        string[] words = { "apple", "banana", "cherry", "date" };

//        Array.Reverse(words);

//        Console.Write("Array.Reverse(): ");
//        foreach (string word in words)
//        {
//            Console.Write(word + " ");
//        }
//    }
//}

//Task4 
//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] data = { 4, 7, 2, 11, 6, 9, 14, 3, 8 };

//        int evenCount = 0;
//        int oddCount = 0;

//        for (int i = 0; i < data.Length; i++)
//        {
//            if (data[i] % 2 == 0)
//            {
//                evenCount++;
//            }
//            else
//            {
//                oddCount++;
//            }
//        }

//        Console.WriteLine("Even = " + evenCount + ", Odd = " + oddCount);
//    }
//}
//Task5
//Method1 Using List<T> + Contains()
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        int[] raw = { 1, 3, 2, 3, 5, 1, 4, 2, 5 };

//        List<int> unique = new List<int>();

//        foreach (int value in raw)
//        {
//            if (!unique.Contains(value))
//            {
//                unique.Add(value);
//            }
//        }

//        foreach (int value in unique)
//        {
//            Console.Write(value + " ");
//        }
//    }
//}

//Method2 Using Array.IndexOf()
//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] raw = { 1, 3, 2, 3, 5, 1, 4, 2, 5 };

//        for (int i = 0; i < raw.Length; i++)
//        {
//            if (Array.IndexOf(raw, raw[i]) == i)
//            {
//                Console.Write(raw[i] + " ");
//            }
//        }
//    }
//}

//Task6
//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] arr = { 1, 2, 3, 4, 5, 6, 7 };
//        int k = 3;

//        int[] result = RotateLeft(arr, k);

//        foreach (int num in result)
//        {
//            Console.Write(num + " ");
//        }
//    }

//    static int[] RotateLeft(int[] arr, int k)
//    {
//        int n = arr.Length;
//        int[] rotated = new int[n];

//        k = k % n; // important step

//        for (int i = 0; i < n; i++)
//        {
//            int newIndex = i - k;

//            if (newIndex < 0)
//            {
//                newIndex += n;
//            }

//            rotated[newIndex] = arr[i];
//        }

//        return rotated;
//    }
//}

//Task7  
//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine(IsPalindrome("madam"));    
//        Console.WriteLine(IsPalindrome("hello"));    
//        Console.WriteLine(IsPalindrome("racecar")); 
//    }

//    static bool IsPalindrome(string s)
//    {
//        int left = 0;
//        int right = s.Length - 1;

//        while (left < right)
//        {
//            if (s[left] != s[right])
//            {
//                return false;
//            }

//            left++;
//            right--;
//        }

//        return true;
//    }
//}

//Task8
//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine(Factorial(5));
//        Console.WriteLine(Factorial(7));
//        Console.WriteLine(Factorial(0));
//    }

//    static long Factorial(int n)
//    {
//        long result = 1;

//        for (int i = 1; i <= n; i++)
//        {
//            result *= i;
//        }

//        return result;
//    }
//}

//Task9
//using System;

//class Program
//{
//    static void Main()
//    {
//        for (int i = 1; i <= 20; i++)
//        {
//            Console.WriteLine(FizzBuzz(i));
//        }
//    }

//    static string FizzBuzz(int n)
//    {
//        if (n % 3 == 0 && n % 5 == 0)
//        {
//            return "FizzBuzz";
//        }
//        else if (n % 3 == 0)
//        {
//            return "Fizz";
//        }
//        else if (n % 5 == 0)
//        {
//            return "Buzz";
//        }
//        else
//        {
//            return n.ToString();
//        }
//    }
//}

//Task10using System;

//class Program
//{
//    static void Main()
//    {
//        double[] celsius = { 0, 20, 37, 100, -40 };

//        foreach (double c in celsius)
//        {
//            double f = ToFahrenheit(c);
//            Console.WriteLine($"{c}°C = {f}°F");
//        }

//        Console.WriteLine();

//        double[] fahrenheit = { 32, 68, 98.6, 212, -40 };

//        foreach (double f in fahrenheit)
//        {
//            double c = ToCelsius(f);
//            Console.WriteLine($"{f}°F = {c}°C");
//        }
//    }

//    static double ToFahrenheit(double c)
//    {
//        return c * 9.0 / 5.0 + 32;
//    }

//    static double ToCelsius(double f)
//    {
//        return (f - 32) * 5.0 / 9.0;
//    }
//}
