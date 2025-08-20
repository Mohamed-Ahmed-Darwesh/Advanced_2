using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Problem1();
        Problem2();
        Problem3();
        Problem4();
        Problem5();
        Problem6();
        Problem7();
        Problem8();
        Problem9();
        Problem10();
        Problem11();
    }

    #region Problem_1
    static void Problem1()
    {
        bool flag;
        int n, q;

        do
        {
            Console.Write("size of array: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        do
        {
            Console.Write("number of queries: ");
            flag = int.TryParse(Console.ReadLine(), out q);
        } while (!flag || q <= 0);

        List<int> arr = new List<int>();
        for (int i = 0; i < n; i++)
        {
            int val;
            do
            {
                Console.Write($"element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out val);
            } while (!flag);
            arr.Add(val);
        }

        for (int i = 0; i < q; i++)
        {
            int x;
            do
            {
                Console.Write($"query {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out x);
            } while (!flag);

            int count = 0;
            foreach (int num in arr)
                if (num > x) count++;

            Console.WriteLine($"query {i + 1} answer: {count}");
        }
    }
    #endregion
    #region Problem_2
    static void Problem2()
    {
        bool flag;
        int n;

        do
        {
            Console.Write("size of array: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        List<int> arr = new List<int>();
        for (int i = 0; i < n; i++)
        {
            int val;
            do
            {
                Console.Write($"element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out val);
            } while (!flag);
            arr.Add(val);
        }

        bool isPalindrome = true;
        for (int i = 0; i < n / 2; i++)
        {
            if (arr[i] != arr[n - i - 1])
            {
                isPalindrome = false;
                break;
            }
        }

        Console.WriteLine(isPalindrome ? "YES" : "NO");
    }
    #endregion
    #region Problem_3
    static void Problem3()
    {
        Queue<int> queue = new Queue<int>();
        bool flag;
        int n;

        do
        {
            Console.Write("number of elements in queue: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        for (int i = 0; i < n; i++)
        {
            int value;
            do
            {
                Console.Write($"enter element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out value);
            } while (!flag);
            queue.Enqueue(value);
        }

        Stack<int> stack = new Stack<int>();
        while (queue.Count > 0)
            stack.Push(queue.Dequeue());

        while (stack.Count > 0)
            queue.Enqueue(stack.Pop());

        Console.WriteLine("reversed queue: " + string.Join(", ", queue));
    }
    #endregion
    #region Problem_4
    static void Problem4()
    {
        string? input;
        do
        {
            Console.Write("parentheses string: ");
            input = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(input));

        Stack<char> stack = new Stack<char>();
        bool balanced = true;

        foreach (char c in input)
        {
            if ("([{".Contains(c)) stack.Push(c);
            else if (")]}".Contains(c))
            {
                if (stack.Count == 0)
                {
                    balanced = false;
                    break;
                }

                char top = stack.Pop();
                if ((c == ')' && top != '(') || (c == ']' && top != '[') || (c == '}' && top != '{'))
                {
                    balanced = false;
                    break;
                }
            }
        }

        if (stack.Count > 0)
            balanced = false;
        Console.WriteLine(balanced ? "balanced" : "not balanced");
    }
    #endregion
    #region Problem_5
    static void Problem5()
    {
        bool flag;
        int n;

        do
        {
            Console.Write("size of array: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        List<int> arr = new List<int>();
        for (int i = 0; i < n; i++)
        {
            int val;
            do
            {
                Console.Write($"element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out val);
            } while (!flag);
            arr.Add(val);
        }

        HashSet<int> set = new HashSet<int>(arr);
        Console.WriteLine("arr without duplicates: " + string.Join(", ", set));
    }
    #endregion
    #region Problem_6
    static void Problem6()
    {
        bool flag;
        int n;

        do
        {
            Console.Write("size of list: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        List<int> list = new List<int>();
        for (int i = 0; i < n; i++)
        {
            int value;
            do
            {
                Console.Write($"element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out value);
            } while (!flag);
            list.Add(value);
        }

        list.RemoveAll(x => x % 2 != 0);

        Console.WriteLine("after removing odd numbrs: " + string.Join(", ", list));
    }
    #endregion
    #region Problem_7
    static void Problem7()
    {
        Queue<object> queue = new Queue<object>();

        queue.Enqueue(1);
        queue.Enqueue("apple");
        queue.Enqueue(5.28);

        Console.WriteLine("queue elements:");
        foreach (var item in queue)
            Console.WriteLine(item);
    }
    #endregion
    #region Problem_8
    static void Problem8()
    {
        Stack<int> stack = new Stack<int>();
        bool flag;
        int n;

        do
        {
            Console.Write(" number of elements to push: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        for (int i = 0; i < n; i++)
        {
            int value;
            do
            {
                Console.Write($"element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out value);
            } while (!flag);

            stack.Push(value);
        }

        int target;
        do
        {
            Console.Write("target value: ");
            flag = int.TryParse(Console.ReadLine(), out target);
        } while (!flag);

        int count = 0;
        bool found = false;
        foreach (int val in stack)
        {
            count++;
            if (val == target)
            {
                found = true;
                break;
            }
        }

        if (found)
            Console.WriteLine($"sucessfully found and the count = {count}");
        else
            Console.WriteLine("target was not found");
    }
    #endregion
    #region Problem_9
    static void Problem9()
    {
        bool flag;
        int n1, n2;

        do
        {
            Console.Write("size of first array: ");
            flag = int.TryParse(Console.ReadLine(), out n1);
        } while (!flag || n1 <= 0);

        do
        {
            Console.Write("size of second array: ");
            flag = int.TryParse(Console.ReadLine(), out n2);
        } while (!flag || n2 <= 0);

        List<int> arr1 = new List<int>();
        List<int> arr2 = new List<int>();

        for (int i = 0; i < n1; i++)
        {
            int val;
            do
            {
                Console.Write($"element {i + 1} of first array: ");
                flag = int.TryParse(Console.ReadLine(), out val);
            } while (!flag);
            arr1.Add(val);
        }

        for (int i = 0; i < n2; i++)
        {
            int val;
            do
            {
                Console.Write($"element {i + 1} of second array: ");
                flag = int.TryParse(Console.ReadLine(), out val);
            } while (!flag);
            arr2.Add(val);
        }

        List<int> result = new List<int>();
        Dictionary<int, int> freq = new Dictionary<int, int>();

        foreach (int num in arr1)
        {
            if (!freq.ContainsKey(num)) freq[num] = 0;
            freq[num]++;
        }

        foreach (int num in arr2)
        {
            if (freq.ContainsKey(num) && freq[num] > 0)
            {
                result.Add(num);
                freq[num]--;
            }
        }

        Console.WriteLine("intersection: " + string.Join(", ", result));
    }
    #endregion
    #region Problem_10
    static void Problem10()
    {
        bool flag;
        int n;

        do
        {
            Console.Write("size of array: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        List<int> list = new List<int>();
        for (int i = 0; i < n; i++)
        {
            int val;
            do
            {
                Console.Write($"element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out val);
            } while (!flag);
            list.Add(val);
        }

        int target;
        do
        {
            Console.Write("target sum: ");
            flag = int.TryParse(Console.ReadLine(), out target);
        } while (!flag);

        bool found = false;
        for (int i = 0; i < list.Count; i++)
        {
            int sum = 0;
            for (int j = i; j < list.Count; j++)
            {
                sum += list[j];
                if (sum == target)
                {
                    Console.WriteLine("contiguous sub list: [" + string.Join(", ", list.GetRange(i, j - i + 1)) + "]");
                    found = true;
                    break;
                }
            }
            if (found) break;
        }

        if (!found)
            Console.WriteLine("no sub list found");
    }
    #endregion
    #region Problem_11
    static void Problem11()
    {
        Queue<int> queue = new Queue<int>();
        bool flag;
        int n, k;

        do
        {
            Console.Write("size of queue: ");
            flag = int.TryParse(Console.ReadLine(), out n);
        } while (!flag || n <= 0);

        for (int i = 0; i < n; i++)
        {
            int value;
            do
            {
                Console.Write($"element {i + 1}: ");
                flag = int.TryParse(Console.ReadLine(), out value);
            } while (!flag);

            queue.Enqueue(value);
        }

        do
        {
            Console.Write("enter k (number of elements to reverse): ");
            flag = int.TryParse(Console.ReadLine(), out k);
        } while (!flag || k < 0 || k > n);

        Stack<int> stack = new Stack<int>();
        for (int i = 0; i < k; i++)
            stack.Push(queue.Dequeue());

        List<int> result = new List<int>();
        while (stack.Count > 0)
            result.Add(stack.Pop());

        while (queue.Count > 0)
            result.Add(queue.Dequeue());

        Console.WriteLine("result: " + string.Join(", ", result) + "");
    }
    #endregion
}
