using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sortingVmykvane
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter numbers separated with a space:");
            int[] nums = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            for (int i = 0; i < nums.Length; i++)
            {
                int temp = nums[i];
                int index = i;  
                while (index > 0 && nums[index - 1] >= temp)
                {
                    nums[index] = nums[index - 1];
                    index--;
                }
                nums[index] = temp;
            }
            Console.WriteLine($"After sorting: {string.Join(", ", nums)}");
        }
    }
}
