using System;
using System.Collections;

namespace Assignment04_advanced
{
    internal class Program
    {
        static bool ContainsDuplicates(int[] arr)
        {
            HashSet<int> seen = new HashSet<int>();

            foreach (int num in arr)
            {
                if (seen.Contains(num))
                    return true;

                seen.Add(num);
            }
            return false;
        }
        static void DisplayStudents(SortedDictionary<int, string> dict)
        {
            Console.WriteLine("ID\tName");
            foreach (var pair in dict)
            {
                Console.WriteLine($"{pair.Key}\t{pair.Value}");
            }
        }
        static void DisplayEmployees(SortedList<int, string> list)
        {
            Console.WriteLine("ID\tName");
            foreach (var emp in list)
            {
                Console.WriteLine($"{emp.Key}\t{emp.Value}");
            }
        }
        static List<int> FindMissingNumbers(int[] arr, int N)
        {
            HashSet<int> numbers = new HashSet<int>(arr); 
            List<int> missing = new List<int>();

            for (int i = 1; i <= N; i++)
            {
                if (!numbers.Contains(i))
                {
                    missing.Add(i);
                }
            }

            return missing;
        }
        static void PrintHashtable(Hashtable table)
        {
            foreach (DictionaryEntry entry in table)
            {
                Console.WriteLine($"{entry.Key} : {entry.Value}");
            }
        }
        static void Main(string[] args)
        {
            #region Q1
            //int[] arr = { 1, 2, 2, 3, 3, 3, 4, 1 };
            //Hashtable freqTable = new Hashtable();
            //foreach (int num in arr)
            //{
            //    if (freqTable.ContainsKey(num))
            //    {
            //        freqTable[num] = (int)freqTable[num] + 1;
            //    }
            //    else
            //    {
            //        freqTable[num] = 1;
            //    }
            //}
            //Console.WriteLine("Element : Frequency");
            //foreach (DictionaryEntry entry in freqTable)
            //{
            //    Console.WriteLine($"{entry.Key} : {entry.Value}");
            //}
            #endregion
            #region Q2  
            //Hashtable scores = new Hashtable();
            //scores["Ali"] = 85;
            //scores["Sara"] = 92;
            //scores["Omar"] = 78;
            //scores["Mona"] = 95;
            //scores["Hassan"] = 88;
            //string maxKey = "";
            //int maxValue = int.MinValue;
            //foreach (DictionaryEntry entry in scores)
            //{
            //    int value = (int)entry.Value;
            //    if (value > maxValue)
            //    {
            //        maxValue = value;
            //        maxKey = (string)entry.Key;
            //    }
            //}
            //Console.WriteLine($"The highest value is {maxValue}, associated with key: {maxKey}");
            #endregion
            #region Q3
            //Dictionary<string, Fruit> fruitDict = new Dictionary<string, Fruit>()
            //{
            //{ "key1", new Fruit("apple") },
            //{ "key2", new Fruit("banana") },
            //{ "key3", new Fruit("apple") },
            //{ "key4", new Fruit("orange") }
            //};
            //Console.Write("Enter target value: ");
            //string? targetValue = Console.ReadLine();

            //Fruit targetFruit = new Fruit(targetValue);
            //bool found = false;
            //foreach (KeyValuePair<string, Fruit> entry in fruitDict)
            //{
            //    if (entry.Value.CompareTo(targetFruit) == 0)
            //    {
            //        Console.WriteLine(entry.Key);
            //        found = true;
            //    }
            //}
            //if (!found)
            //{
            //    Console.WriteLine("Key not found");
            //}
            #endregion
            #region Q4
            // i don't understand it
            #endregion
            #region Q5
            //int[] arr = { 1, 2, 3, 4, 5, 2 };
            //bool hasDuplicates = ContainsDuplicates(arr);

            //if (hasDuplicates)
            //    Console.WriteLine("Array contains duplicates.");
            //else
            //    Console.WriteLine("Array does not contain duplicates.");
            #endregion
            #region Q6
            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();
            //students.Add(102, "Ahmed");
            //students.Add(101, "Mona");
            //students.Add(104, "Sara");
            //students.Add(103, "Ali");

            //Console.WriteLine("=== All Students (Sorted by ID) ===");
            //DisplayStudents(students);

            //Console.WriteLine("\nRemoving student with ID = 102...");
            //students.Remove(102);
            //DisplayStudents(students);

            //Console.Write("\nEnter student ID to search: ");
            //int.TryParse(Console.ReadLine(), out int id);
            //if (students.ContainsKey(id))
            //    Console.WriteLine($"Student Name: {students[id]}");
            //else
            //    Console.WriteLine("Student not found.");

            #endregion
            #region Q7
            //SortedList<int, string> employeeDirectory = new SortedList<int, string>();
            //employeeDirectory.Add(103, "Sara");
            //employeeDirectory.Add(101, "Ahmed");
            //employeeDirectory.Add(104, "Omar");
            //employeeDirectory.Add(102, "Mona");

            //Console.WriteLine("=== Employee Directory (Sorted by ID) ===");
            //DisplayEmployees(employeeDirectory);

            //Console.WriteLine("\nRemoving employee with ID = 102...");
            //employeeDirectory.Remove(102);
            //DisplayEmployees(employeeDirectory);

            //Console.Write("\nEnter employee ID to search: ");
            //int.TryParse(Console.ReadLine(), out int id);

            //if (employeeDirectory.ContainsKey(id))
            //    Console.WriteLine($"Employee Name: {employeeDirectory[id]}");
            //else
            //    Console.WriteLine("Employee not found.");
            #endregion
            #region Q8
            //int N = 10;
            //int[] arr = { 1, 2, 4, 6, 7, 10 };
            //Console.WriteLine("Missing numbers are:");
            //List<int> missing = FindMissingNumbers(arr, N);
            //Console.WriteLine(string.Join(", ", missing));
            #endregion
            #region Q9
            //List<int> numbers = new List<int>() { 1, 2, 3, 2, 4, 5, 3, 6, 1 };

            //Console.WriteLine("Original List:");
            //Console.WriteLine(string.Join(", ", numbers));

            //HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

            //Console.WriteLine("\nUnique Values (HashSet):");
            //Console.WriteLine(string.Join(", ", uniqueNumbers));
            #endregion
            #region Q10
            //Hashtable original = new Hashtable();
            //original["A"] = 1;
            //original["B"] = 2;
            //original["C"] = 3;
            //original["D"] = 4;

            //Console.WriteLine("Original Hashtable:");
            //PrintHashtable(original);

            //Hashtable swapped = new Hashtable();

            //foreach (DictionaryEntry entry in original)
            //{
            //    swapped[entry.Value] = entry.Key; 
            //}

            //Console.WriteLine("\nSwapped Hashtable (Keys <-> Values):");
            //PrintHashtable(swapped);
            #endregion
            #region Q11
            //HashSet<int> set1 = new HashSet<int>() { 1, 2, 3, 4 };
            //HashSet<int> set2 = new HashSet<int>() { 3, 4, 5, 6 };

            //Console.WriteLine("Set 1: " + string.Join(", ", set1));
            //Console.WriteLine("Set 2: " + string.Join(", ", set2));

            //HashSet<int> unionSet = new HashSet<int>(set1);
            //unionSet.UnionWith(set2);

            //Console.WriteLine("\nUnion of both sets:");
            //Console.WriteLine(string.Join(", ", unionSet));
            #endregion
            #region Q12
            //Dictionary<string, int> data = new Dictionary<string, int>()
            //{
            //{ "apple", 1 },
            //{ "animal", 2 },
            //{ "airport", 3 },
            //{ "banana", 4 },
            //{ "cat", 5 }
            //};

            //Console.Write("Enter a target character: ");
            //char targetChar = char.ToLower(Console.ReadLine()[0]); 

            //int count = 0;

            //foreach (var key in data.Keys)
            //{
            //    if (key.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase))
            //    {
            //        count++;
            //    }
            //}

            //Console.WriteLine($"Number of keys starting with '{targetChar}': {count}");
            #endregion
            #region Q13
            //SortedSet<int> numbers = new SortedSet<int>() { 1, 3, 5, 7, 9, 11, 13 };

            //Console.Write("Enter a target number: ");
            //int target = int.Parse(Console.ReadLine());
            //List<int> greaterNumbers = new List<int>();
            //foreach (int num in numbers)
            //{
            //    if (num > target)
            //    {
            //        greaterNumbers.Add(num);
            //    }
            //}

            //if (greaterNumbers.Count > 0)
            //{
            //    Console.WriteLine("Elements greater than target:");
            //    Console.WriteLine(string.Join(", ", greaterNumbers));
            //}
            //else
            //{
            //    Console.WriteLine("No elements greater than the target.");
            //}
            #endregion
            #region Q14
            SortedList<int, int> numbers = new SortedList<int, int>()
            {
            { 1, 5 },
            { 2, 8 },
            { 3, 11 },
            { 4, 10 },
            { 5, 7 },
            { 6, 2 }
            };
            Console.WriteLine("SortedList:");
            foreach(var pair in numbers)
            {
                Console.WriteLine($"Key: {pair.Key}, Value: {pair.Value}");
            }
            List<int> evennumbers= new List<int>();
            foreach (var pair in numbers)
            {
                if (pair.Value % 2 == 0)
                {
                    evennumbers.Add(pair.Key);
                }
            }
            Console.WriteLine("Even SortedList:");
            if (evennumbers.Count > 0)
                Console.WriteLine(string.Join(", ", evennumbers));
            else
                Console.WriteLine("No keys found with even values.");
            #endregion
        }
    }
}
