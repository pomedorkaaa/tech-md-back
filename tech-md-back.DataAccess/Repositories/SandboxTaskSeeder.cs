using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;

namespace tech_md_back.DataAccess.Repositories
{
    /// <summary>
    /// Seeds the canonical English-language sandbox challenges into the database.
    /// Storing only the English version keeps the table size predictable while still
    /// letting the SPA show localized chrome (buttons, labels) around the data.
    /// </summary>
    public static class SandboxTaskSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Tasks.Any()) return; // idempotent

            db.Tasks.AddRange(BuildTasks());
            db.SaveChanges();
        }

        public static IEnumerable<TaskEntity> BuildTasks() => new[]
        {
            new TaskEntity
            {
                Title = "Sum of Two Numbers",
                Description = "Write a function sumTwoNumbers that takes two integers and returns their sum.\n\nThis is a basic task to check environment setup and function syntax.",
                Difficulty = Difficulty.Easy,
                Category = "Basics",
                Tags = "[\"basics\",\"functions\"]",
                CompanyName = "TechFlow Systems",
                Position = "Senior Frontend Developer",
                Examples = "[{\"input\":\"sumTwoNumbers(2, 3)\",\"output\":\"5\",\"explanation\":\"Simple addition\"},{\"input\":\"sumTwoNumbers(-1, 1)\",\"output\":\"0\",\"explanation\":\"Addition with a negative number\"}]",
                Constraints = "[\"-1000 <= a, b <= 1000\"]",
                SolvedCount = 1842,
                Language = "JavaScript",
                FunctionName = "sumTwoNumbers",
                DefaultCode = "function sumTwoNumbers(a, b) {\n  // Write your solution here\n  \n}",
                TestCases = "[" +
                    "{\"args\":[2,3],\"expected\":5,\"label\":\"sumTwoNumbers(2, 3)\"}," +
                    "{\"args\":[-1,1],\"expected\":0,\"label\":\"sumTwoNumbers(-1, 1)\"}," +
                    "{\"args\":[0,0],\"expected\":0,\"label\":\"sumTwoNumbers(0, 0)\"}," +
                    "{\"args\":[100,-50],\"expected\":50,\"label\":\"sumTwoNumbers(100, -50)\"}," +
                    "{\"args\":[-999,-1],\"expected\":-1000,\"label\":\"sumTwoNumbers(-999, -1)\"}" +
                    "]",
            },
            new TaskEntity
            {
                Title = "Reverse String",
                Description = "Write a function reverseString that takes a string and returns it in reverse order.\n\nDo not use the built-in reverse() method.",
                Difficulty = Difficulty.Easy,
                Category = "Strings",
                Tags = "[\"strings\",\"basics\"]",
                CompanyName = "CloudBase Pro",
                Position = "Backend Engineer",
                Examples = "[{\"input\":\"reverseString('hello')\",\"output\":\"'olleh'\",\"explanation\":\"Characters are reversed\"},{\"input\":\"reverseString('abc')\",\"output\":\"'cba'\"}]",
                Constraints = "[\"0 <= s.length <= 10^5\",\"String contains only printable ASCII characters\"]",
                SolvedCount = 1200,
                Language = "JavaScript",
                FunctionName = "reverseString",
                DefaultCode = "function reverseString(s) {\n  // Write your solution here\n  \n}",
                TestCases = "[" +
                    "{\"args\":[\"hello\"],\"expected\":\"olleh\",\"label\":\"reverseString('hello')\"}," +
                    "{\"args\":[\"abc\"],\"expected\":\"cba\",\"label\":\"reverseString('abc')\"}," +
                    "{\"args\":[\"\"],\"expected\":\"\",\"label\":\"reverseString('')\"}," +
                    "{\"args\":[\"a\"],\"expected\":\"a\",\"label\":\"reverseString('a')\"}," +
                    "{\"args\":[\"racecar\"],\"expected\":\"racecar\",\"label\":\"reverseString('racecar')\"}" +
                    "]",
            },
            new TaskEntity
            {
                Title = "FizzBuzz",
                Description = "Write a function fizzBuzz that takes a number n and returns an array of strings from 1 to n, where:\n- Multiples of 3 are replaced by 'Fizz'\n- Multiples of 5 are replaced by 'Buzz'\n- Multiples of both 3 and 5 are replaced by 'FizzBuzz'\n- Other numbers remain as strings",
                Difficulty = Difficulty.Easy,
                Category = "Basics",
                Tags = "[\"basics\",\"loops\",\"conditions\"]",
                Examples = "[{\"input\":\"fizzBuzz(5)\",\"output\":\"['1', '2', 'Fizz', '4', 'Buzz']\"},{\"input\":\"fizzBuzz(15)\",\"output\":\"['1', '2', 'Fizz', '4', 'Buzz', 'Fizz', '7', '8', 'Fizz', 'Buzz', '11', 'Fizz', '13', '14', 'FizzBuzz']\"}]",
                Constraints = "[\"1 <= n <= 10^4\"]",
                SolvedCount = 980,
                Language = "JavaScript",
                FunctionName = "fizzBuzz",
                DefaultCode = "function fizzBuzz(n) {\n  // Write your solution here\n  \n}",
                TestCases = "[" +
                    "{\"args\":[3],\"expected\":[\"1\",\"2\",\"Fizz\"],\"label\":\"fizzBuzz(3)\"}," +
                    "{\"args\":[5],\"expected\":[\"1\",\"2\",\"Fizz\",\"4\",\"Buzz\"],\"label\":\"fizzBuzz(5)\"}," +
                    "{\"args\":[15],\"expected\":[\"1\",\"2\",\"Fizz\",\"4\",\"Buzz\",\"Fizz\",\"7\",\"8\",\"Fizz\",\"Buzz\",\"11\",\"Fizz\",\"13\",\"14\",\"FizzBuzz\"],\"label\":\"fizzBuzz(15)\"}," +
                    "{\"args\":[1],\"expected\":[\"1\"],\"label\":\"fizzBuzz(1)\"}" +
                    "]",
            },
            new TaskEntity
            {
                Title = "Two Sum",
                Description = "Write a function twoSum that takes an array of integers nums and an integer target. Return the indices of the two numbers such that they add up to target.\n\nYou may assume that each input would have exactly one solution, and you may not use the same element twice.",
                Difficulty = Difficulty.Medium,
                Category = "Arrays",
                Tags = "[\"arrays\",\"hash-table\"]",
                CompanyName = "DataMinds",
                Position = "Senior Data Scientist",
                Examples = "[{\"input\":\"twoSum([2, 7, 11, 15], 9)\",\"output\":\"[0, 1]\",\"explanation\":\"nums[0] + nums[1] = 2 + 7 = 9\"},{\"input\":\"twoSum([3, 2, 4], 6)\",\"output\":\"[1, 2]\"}]",
                Constraints = "[\"2 <= nums.length <= 10^4\",\"-10^9 <= nums[i] <= 10^9\",\"Exactly one solution exists\"]",
                SolvedCount = 456,
                Language = "JavaScript",
                FunctionName = "twoSum",
                DefaultCode = "function twoSum(nums, target) {\n  // Write your solution here\n  \n}",
                TestCases = "[" +
                    "{\"args\":[[2,7,11,15],9],\"expected\":[0,1],\"label\":\"twoSum([2,7,11,15], 9)\"}," +
                    "{\"args\":[[3,2,4],6],\"expected\":[1,2],\"label\":\"twoSum([3,2,4], 6)\"}," +
                    "{\"args\":[[3,3],6],\"expected\":[0,1],\"label\":\"twoSum([3,3], 6)\"}" +
                    "]",
            },
            new TaskEntity
            {
                Title = "Valid Palindrome",
                Description = "Write a function isPalindrome that takes a string and returns true if it is a palindrome, or false otherwise.\n\nConsider only alphanumeric characters and ignore cases.",
                Difficulty = Difficulty.Easy,
                Category = "Strings",
                Tags = "[\"strings\",\"two-pointers\"]",
                Examples = "[{\"input\":\"isPalindrome('A man a plan a canal Panama')\",\"output\":\"true\"},{\"input\":\"isPalindrome('race a car')\",\"output\":\"false\"}]",
                Constraints = "[\"1 <= s.length <= 2 * 10^5\",\"String consists only of printable ASCII characters\"]",
                SolvedCount = 750,
                Language = "JavaScript",
                FunctionName = "isPalindrome",
                DefaultCode = "function isPalindrome(s) {\n  // Write your solution here\n  \n}",
                TestCases = "[" +
                    "{\"args\":[\"A man a plan a canal Panama\"],\"expected\":true,\"label\":\"isPalindrome('A man a plan a canal Panama')\"}," +
                    "{\"args\":[\"race a car\"],\"expected\":false,\"label\":\"isPalindrome('race a car')\"}," +
                    "{\"args\":[\" \"],\"expected\":true,\"label\":\"isPalindrome(' ')\"}," +
                    "{\"args\":[\"ab\"],\"expected\":false,\"label\":\"isPalindrome('ab')\"}" +
                    "]",
            },
            new TaskEntity
            {
                Title = "Maximum Subarray",
                Description = "Write a function maxSubArray that takes an array of integers nums and returns the maximum sum of a contiguous subarray.\n\nUse Kadane's algorithm for an optimal solution.",
                Difficulty = Difficulty.Hard,
                Category = "Dynamic Programming",
                Tags = "[\"dp\",\"arrays\",\"kadane\"]",
                CompanyName = "DataMinds",
                Position = "Algorithm Engineer",
                Examples = "[{\"input\":\"maxSubArray([-2, 1, -3, 4, -1, 2, 1, -5, 4])\",\"output\":\"6\",\"explanation\":\"The subarray [4, -1, 2, 1] has the maximum sum 6\"},{\"input\":\"maxSubArray([1])\",\"output\":\"1\"}]",
                Constraints = "[\"1 <= nums.length <= 10^5\",\"-10^4 <= nums[i] <= 10^4\"]",
                SolvedCount = 89,
                Language = "JavaScript",
                FunctionName = "maxSubArray",
                DefaultCode = "function maxSubArray(nums) {\n  // Write your solution here\n  \n}",
                TestCases = "[" +
                    "{\"args\":[[-2,1,-3,4,-1,2,1,-5,4]],\"expected\":6,\"label\":\"maxSubArray([-2,1,-3,4,-1,2,1,-5,4])\"}," +
                    "{\"args\":[[1]],\"expected\":1,\"label\":\"maxSubArray([1])\"}," +
                    "{\"args\":[[5,4,-1,7,8]],\"expected\":23,\"label\":\"maxSubArray([5,4,-1,7,8])\"}," +
                    "{\"args\":[[-1]],\"expected\":-1,\"label\":\"maxSubArray([-1])\"}," +
                    "{\"args\":[[-2,-1]],\"expected\":-1,\"label\":\"maxSubArray([-2,-1])\"}" +
                    "]",
            },
        };
    }
}
