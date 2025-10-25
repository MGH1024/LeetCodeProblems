using LeetCode;


Console.WriteLine("twoSum****************************************************");
var arr = new int[] { 2, 7, 11, 15 };
var twoSum = new TwoSumSolver();
var res1 = twoSum.TwoSum1(arr, 9);
var res2 = twoSum.TwoSum2(arr, 9);
twoSum.PrintResult(res1);
twoSum.PrintResult(res2);


Console.WriteLine("press any key to exit...");
Console.ReadLine();
