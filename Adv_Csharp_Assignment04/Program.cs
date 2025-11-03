using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace Adv_Csharp_Assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Hashtable hashtable = new Hashtable();
            //int[] arr = { 1, 2, 3, 4, 1, 5, 7, 8, 7, 3, 2, 9, 7 };
            //int count;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    count = 1;
            //    for (int j = i + 1; j < arr.Length; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            count++;
            //        }
            //    }
            //    if (!hashtable.ContainsKey(arr[i]))
            //    {
            //        hashtable.Add(arr[i], count);
            //    }
            //}
            //foreach (DictionaryEntry item in hashtable)
            //{
            //    Console.WriteLine($"Element: {item.Key}, Frequency: {item.Value}");
            //}
            #endregion

            #region Q2
            //Hashtable hashtable = new Hashtable()
            //{
            //    ["A"] = 100,
            //    ["B"] = 20,
            //    ["C"] = 60,
            //    ["D"] = 200,
            //    ["E"] = 55
            //};

            //object maxKey = null;
            //int maxValue = int.MinValue;

            //foreach (DictionaryEntry item in hashtable)
            //{
            //    if(item.Value == null) continue;
            //    int currentItem = (int)item.Value;

            //    if (currentItem > maxValue)
            //    {
            //        maxValue = currentItem;
            //        maxKey = item.Key;
            //    }
            //}
            //Console.WriteLine($"Highest value key is: {maxKey}, Value is: {maxValue}");


            #endregion

            #region Q3
            //Hashtable hashtable = new Hashtable()
            //{
            //    { "key1", "apple" },
            //    { "key2", "banana" },
            //    { "key3", "apple" }
            //};

            //Console.Write("Enter target value: ");
            //string? targetValue = Console.ReadLine();

            //bool found = false;

            //foreach (DictionaryEntry item in hashtable)
            //{
            //    if (item.Value?.ToString() == targetValue)
            //    {
            //        Console.WriteLine(item.Key);
            //        found = true;
            //    }
            //}

            //if (!found)
            //{
            //    Console.WriteLine("Key not found");
            //}
            #endregion

            #region Q4
            //string[] words = { "eat", "tea", "tan", "ate", "nat", "bat","aeo" , "eoa" ,"eao" };

            //Dictionary<string, List<string> > groups = new Dictionary<string, List<string>>();

            //foreach (string word in words)
            //{
            //    char[] chars = word.ToCharArray();
            //    Array.Sort(chars);
            //    string sorted = new string(chars);

            //    if (!groups.ContainsKey(sorted))
            //    {
            //        groups[sorted] = new List<string>();
            //    }

            //    groups[sorted].Add(word);
            //}

            //foreach (var group in groups.Values)
            //{
            //    Console.WriteLine($"[{string.Join(", ", group)}]");
            //}
            #endregion

            #region Q5
            //int[] arr = { 1, 2, 3, 4, 5, 2 ,100,200,100 };

            //HashSet<int>  hashset= new HashSet<int>();
            //bool hasDuplicate = false;

            //foreach (int num in arr)
            //{
            //    if (hashset.Contains(num))
            //    {
            //        hasDuplicate = true;
            //        break;
            //    }
            //    hashset.Add(num);
            //}

            //if (hasDuplicate)
            //    Console.WriteLine("Array contains duplicates");
            //else
            //    Console.WriteLine("Array does not contain duplicates");
            #endregion

            #region Q6
            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();

            //students.Add(100, "Ahmed");
            //students.Add(101, "Omar");
            //students.Add(102, "Ali");
            //students.Add(103, "Khaled");
            //students.Add(104, "Youssef");

            //Console.WriteLine("All students:");
            //foreach (KeyValuePair<int , string> student in students)
            //{
            //    Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            //}

            //Console.WriteLine("\nRemoving student with ID = 104 ");
            //students.Remove(104);
            //bool isParsed;
            //int id;
            //do
            //{
            //    Console.Write("\nEnter student ID to search: ");

            //    isParsed = int.TryParse(Console.ReadLine(), out id);
            //} while (!isParsed);

            //if (students.ContainsKey(id))
            //{
            //    Console.WriteLine($"Student Name: {students[id]}");
            //}
            //else
            //{
            //    Console.WriteLine("Student not found!");
            //}

            //Console.WriteLine("\nStudents after modification:");
            //foreach (KeyValuePair<int , string> student in students)
            //{
            //    Console.WriteLine($"ID: {student.Key}, Name: {student.Value}");
            //}

            #endregion

            #region Q7
            //SortedList<int, string> employees = new SortedList<int, string>()
            //{
            //    [101] = "Ahmed",
            //    [105] = "Salma",
            //    [103] = "Omar",
            //    [102] = "Ali"
            //};

            //string empName = employees.GetValueAtIndex(1);
            //Console.WriteLine($"Employee at index 1: {empName}");

            //int empId = employees.GetKeyAtIndex(1);
            //Console.WriteLine($"Employee ID at index 1: {empId}");

            //Console.WriteLine("\nAll Employees :");
            //foreach (KeyValuePair<int, string> emp in employees)
            //    Console.WriteLine($"{emp.Key} - {emp.Value}");

            //Console.WriteLine("\nEmployee IDs:");
            //for (int i = 0; i < employees.Count; i++)
            //    Console.WriteLine(employees.Keys[i]);

            //Console.WriteLine("\nEmployee Names:");
            //for (int i = 0; i < employees.Count; i++)
            //    Console.WriteLine(employees.Values[i]);
            #endregion

            #region Q8
            //int[] numbers = { 10, 20, 40, 60, 70, 90 , 100 }; 
            //int n = 100;

            //List<int> missing = new List<int>();

            //for (int i = 1; i <= n; i++)
            //{
            //    if (Array.IndexOf(numbers, i) == -1)
            //        missing.Add(i);
            //}

            //Console.WriteLine("Missing numbers are:");
            //foreach (int num in missing)
            //    Console.Write(num + " ");
            #endregion

            #region Q9
            //List<int> numbers = new List<int>() { 1, 2, 3, 2, 4, 5, 1, 6, 3,7,8,8,9,10,10 };

            //HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

            //Console.WriteLine("Unique numbers are:");
            //foreach (int num in uniqueNumbers)
            //    Console.Write(num + " ");
            #endregion

            #region Q10
            //Hashtable original = new Hashtable()
            //{
            //    ["A"] = 1,
            //    ["B"] = 2,
            //    ["C"] = 3,
            //    ["D"] = 4
            //};

            //Hashtable swapped = new Hashtable();

            //foreach (DictionaryEntry item in original)
            //{
            //    if(item.Value is not null)
            //        swapped[item.Value] = item.Key;
            //}

            //Console.WriteLine("Swapped Hashtable:");
            //foreach (DictionaryEntry entry in swapped)
            //{
            //    Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            //}
            #endregion

            #region Q11
            //SortedSet<int> set1 = new SortedSet<int>() { 1, 2, 3, 4 ,5,6,7,8 };
            //SortedSet<int> set2 = new SortedSet<int>() { 2,5,9,10,11 };

            //set1.UnionWith(set2);

            //Console.WriteLine("Union of both sets (sorted):");
            //foreach (int item in set1)
            //    Console.Write($"{item} ");
            #endregion

            #region Q12
            //Dictionary<string, int> dict = new Dictionary<string, int>()
            //{
            //    { "apple", 1 },
            //    { "animal", 2 },
            //    { "airport", 3 },
            //    { "banana", 4 }
            //};

            //Console.Write("Enter target character: ");
            //char targetChar = char.ToLower(Console.ReadKey().KeyChar);
            //Console.WriteLine();

            //int count = 0;
            //foreach(KeyValuePair<string,int> key in dict)
            //{
            //    if (key.Key.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase))
            //        count++;
            //}

            //Console.WriteLine($"Number of keys starting with '{targetChar}': {count}");
            #endregion

            #region Q13
            //SortedSet<int> numbers = new SortedSet<int>() { 1, 3, 5, 7, 9, 11, 13,5,6,7,9 };
            //int target;
            //bool isParsed;
            //do { 
            //Console.Write("Enter target number: ");
            //isParsed = int.TryParse(Console.ReadLine(),out target);
            //} while (!isParsed);

            //List<int> list = new List<int>();

            //foreach (int num in numbers)
            //{
            //    if (num > target)
            //        list.Add(num);
            //}

            //Console.WriteLine("\nElements greater than target:");
            //if (list.Count > 0)
            //    Console.WriteLine(string.Join(", ", list));
            //else
            //    Console.WriteLine("No elements greater than the target.");
            #endregion

            #region Q14
            //SortedList<int, int> numbers = new SortedList<int, int>()
            //{
            //    { 1, 10 },
            //    { 2, 15 },
            //    { 3, 22 },
            //    { 4, 33 },
            //    { 5, 44 },
            //    { 6, 55 },
            //    { 7, 60 },
            //    { 8, 71 }
            //};

            //List<int> evenKeys = new List<int>();

            //foreach (KeyValuePair<int, int> item in numbers)
            //{
            //    if (item.Value % 2 == 0)
            //        evenKeys.Add(item.Key);
            //}

            //Console.WriteLine("Keys with even values:");
            //if (evenKeys.Count > 0)
            //    Console.WriteLine(string.Join(", ", evenKeys));
            //else
            //    Console.WriteLine("No even values found.");
            #endregion
        }
    }
}
