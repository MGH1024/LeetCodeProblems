using System;
using System.Collections.Generic;

namespace LeetCode;

public class TwoSumSolver
{
    // Brute-force O(n^2) solution
    public int[] TwoSum1(int[] nums, int target)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                    return new int[] { i, j };
            }
        }

        return Array.Empty<int>();
    }

    // Efficient O(n) solution using Dictionary
    public int[] TwoSum2(int[] nums, int target)
    {
        var dic = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (dic.ContainsKey(nums[i]))
                return new int[] { dic[nums[i]], i };
            else
                dic[target - nums[i]] = i;
        }

        return Array.Empty<int>();
    }

    // Utility method to print result nicely
    public void PrintResult(int[] result)
    {
        if (result != null && result.Length == 2)
            Console.WriteLine($"{result[0]}, {result[1]}");
        else
            Console.WriteLine("There is no result");
    }
}