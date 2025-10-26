using System.Collections;

namespace ADV_C__1
{
    internal class Program
    {
        #region 2
        //public static void ReverseArrayList(ArrayList list)
        //{
        //    int start = 0;
        //    int end = list.Count - 1;

        //    while (start < end)
        //    {

        //        object temp = list[start];
        //        list[start] = list[end];
        //        list[end] = temp;

        //        start++;
        //        end--;
        //    }
        //} 
        #endregion
        #region 3
        //public static List<int> GetEvenNumbers(List<int> numbers)
        //{
        //    List<int> evenNumbers = new List<int>();

        //    foreach (int num in numbers)
        //    {
        //        if (num % 2 == 0)
        //            evenNumbers.Add(num);
        //    }

        //    return evenNumbers;
        //} 
        #endregion
        #region 5
        //public static int FirstNonRepeatedCharacterIndex(string input)
        //{
        //    Dictionary<char, int> frequency = new Dictionary<char, int>();

        //    foreach (char c in input)
        //    {
        //        if (frequency.ContainsKey(c))
        //            frequency[c]++;
        //        else
        //            frequency[c] = 1;
        //    }

        //    for (int i = 0; i < input.Length; i++)
        //    {
        //        if (frequency[input[i]] == 1)
        //            return i; 
        //    }

        //    return -1;
        //} 
        #endregion
        static void Main(string[] args)
        {
            #region 1
            //Range<int> intRange = new Range<int>(10, 20);
            //Console.WriteLine(intRange);
            //Console.WriteLine($"Is 15 in range? {intRange.IsInRange(15)}");
            //Console.WriteLine($"Range length: {intRange.Length()}");

            //Console.WriteLine("========================");

            //Range<double> doubleRange = new Range<double>(2.5, 5.7);
            //Console.WriteLine(doubleRange);
            //Console.WriteLine($"Is 4.2 in range? {doubleRange.IsInRange(4.2)}");
            //Console.WriteLine($"Range length: {doubleRange.Length()}"); 
            #endregion

            #region 2
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Before Reversing:");
            //foreach (var num in numbers)
            //    Console.Write(num + " ");

            //ReverseArrayList(numbers); 

            //Console.WriteLine("\nAfter Reversing:");
            //foreach (var num in numbers)
            //    Console.Write(num + " "); 
            #endregion

            #region 3
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };

            //Console.WriteLine("Original List:");
            //Console.WriteLine(string.Join(" ", numbers));

            //List<int> evenNumbers = GetEvenNumbers(numbers);

            //Console.WriteLine("Even Numbers:");
            //Console.WriteLine(string.Join(" ", evenNumbers)); 
            #endregion

            #region 4
            //try
            //{
            //    FixedSizeList<int> numbers = new FixedSizeList<int>(3);

            //    numbers.Add(10);
            //    numbers.Add(20);
            //    numbers.Add(30);

            //    Console.WriteLine("Element at index 1: " + numbers.Get(1));

            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //} 
            #endregion

            #region 5
            //string text = "aabxbcc";

            //int index = FirstNonRepeatedCharacterIndex(text);

            //if (index != -1)
            //    Console.WriteLine($"The first non-repeated character is '{text[index]}' at index {index}.");
            //else
            //    Console.WriteLine("No non-repeated character found."); 
            #endregion
        }
    }
}
