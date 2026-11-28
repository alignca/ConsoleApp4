namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] nums = [74, 51, 66, 99];
            //int evenCount = 0;
            //int oddCount = 0;

            //int evenSum = 0;
            //int oddSum = 0;

            //foreach (var item in nums)
            //{
            //    if (item % 2 == 0)
            //    {
            //        evenCount++;
            //        evenSum += item;
            //    }
            //    else
            //    {
            //        oddCount++;
            //        oddSum += item;
            //    }

            //}

            //Console.WriteLine($"even count: {evenCount}");
            //Console.WriteLine($"odd count: {oddCount}");

            //Console.WriteLine($"even sum: {evenSum}");
            //Console.WriteLine($"odd sum: {oddSum}");



            //int[] nums = [3, 234, 35, 2, 45, 235, 27];
            //int maxIndex = 0;
            //int minIndex = 0;
            //for ( int i = 0; i < nums.Length; i++)
            //{
            //    if (nums[i] > nums[maxIndex])
            //    {
            //        maxIndex = i;

            //    }
            //    if (nums[i] < nums[minIndex])
            //    {
            //        minIndex = i;
            //    }
            //}

            //Console.WriteLine($"Max element: {nums[maxIndex]}");
            //Console.WriteLine($"Max index: {maxIndex}");

            //Console.WriteLine($"Min element: {nums[minIndex]}");
            //Console.WriteLine($"Min index: {minIndex}");




            for (int i = 0; i < 21; i++)
            {
                for (int j = 0; j < 21; j++)
                {
                    if ((i + j == 10) || (j - i == 10))
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();

            }

        }
    }
}
