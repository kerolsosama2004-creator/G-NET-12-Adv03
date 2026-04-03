namespace G_NET_12_Adv03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager 

            // 1. Create collection
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // 2. Print info
            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine("Count: " + grades.Count);
            Console.WriteLine("First: " + grades.First());
            Console.WriteLine("Last: " + grades.Last());

            // 3. Sort ascending
            grades.Sort();
            Console.WriteLine("Sorted: " + string.Join(", ", grades));

            // 4. First grade above 90
            int firstAbove90 = grades.FirstOrDefault(g => g > 90);
            Console.WriteLine("First > 90: " + firstAbove90);

            // 5. Grades below 75
            var failing = grades.Where(g => g < 75).ToList();
            Console.WriteLine("Failing: " + string.Join(", ", failing));

            // 6. Remove failing grades
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("After removal: " + string.Join(", ", grades));

            // 7. Check if any equals 100
            Console.WriteLine("Has 100? " + grades.Any(g => g == 100));

            // 8. Convert to List<string>
            List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine(string.Join(", ", gradeStrings));

            #endregion

            #region Exercise 2: Leaderboard

            // 1. SortedDictionary (auto-sorted by key)
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>
        {
            {500, "Ahmed"},
            {200, "Sara"},
            {800, "Ali"},
            {350, "Mona"}
        };

            // 2. Print entries
            foreach (var item in leaderboard)
                Console.WriteLine($"{item.Key} = {item.Value}");

            // 3. First key and value
            Console.WriteLine("First Key: " + leaderboard.First().Key);
            Console.WriteLine("First Value: " + leaderboard.First().Value);

            // 4. Check if score 500 exists
            Console.WriteLine("Has 500? " + leaderboard.ContainsKey(500));

            // 5. Safely get score 999
            if (leaderboard.TryGetValue(999, out var player))
            {
                Console.WriteLine(player);
            }
            else
                Console.WriteLine("Score 999 not found");

            // 6. Remove score 200
            leaderboard.Remove(200);

            Console.WriteLine("After removal:");
            foreach (var item in leaderboard)
                Console.WriteLine($"{item.Key} = {item.Value}");

            #endregion

            #region Exercise 3: Phone Book

            Dictionary<string, string> phoneBook = new Dictionary<string, string>
        {
            {"Ahmed", "111"},
            {"Sara", "222"},
            {"Ali", "333"},
            {"Mona", "444"}
        };

            // 2. Add/update using []
            phoneBook["John"] = "555";

            // 3. Add duplicate using Add()
            try
            {
                phoneBook.Add("Ahmed", "999");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            // 4. TryAdd
            bool added = phoneBook.TryAdd("Ahmed", "999");
            Console.WriteLine("TryAdd success? " + added);

            // 5. Search non-existing
            Console.WriteLine(phoneBook.ContainsKey("Omar"));

            // 6. Get with fallback
            string result = phoneBook.ContainsKey("Omar") ? phoneBook["Omar"] : "Not Found";
            Console.WriteLine(result);

            // 7. Print keys and values
            Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));

            #endregion

            #region Exercise 4: Unique Email Validator

            // 1. Case-insensitive HashSet
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ahmed@test.com",
            "AHMED@test.com",
            "sara@test.com",
            "Sara@Test.Com"
        };

            // 3. Count
            Console.WriteLine("Count: " + emails.Count);
            // Explanation: duplicates ignored بسبب case-insensitive

            // 4. Sets
            HashSet<int> A = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> B = new HashSet<int> { 4, 5, 6, 7, 8 };

            // Union
            var union = new HashSet<int>(A);
            union.UnionWith(B);
            Console.WriteLine("Union: " + string.Join(", ", union));

            // Intersection
            var intersect = new HashSet<int>(A);
            intersect.IntersectWith(B);
            Console.WriteLine("Intersect: " + string.Join(", ", intersect));

            // Except
            var except = new HashSet<int>(A);
            except.ExceptWith(B);
            Console.WriteLine("Except: " + string.Join(", ", except));

            // 6. Subset
            Console.WriteLine(new HashSet<int> { 1, 2 }.IsSubsetOf(A));

            #endregion

            #region Exercise 5: Print Queue Simulator

            Queue<string> queue = new Queue<string>();

            queue.Enqueue("Report.pdf");
            queue.Enqueue("Invoice.pdf");
            queue.Enqueue("Letter.docx");
            queue.Enqueue("Resume.pdf");
            queue.Enqueue("Photo.jpg");

            // 1. Print queue
            Console.WriteLine("Queue: " + string.Join(", ", queue));
            Console.WriteLine("Count: " + queue.Count);

            // 2. Peek
            Console.WriteLine("Next: " + queue.Peek());

            // 3. Process queue
            while (queue.Count > 0)
            {
                Console.WriteLine("Printing: " + queue.Dequeue());
            }

            // 4. TryDequeue
            bool success = queue.TryDequeue(out var doc);
            Console.WriteLine("TryDequeue success? " + success);

            #endregion

            #region Exercise 6: Browser History (Stack)

            Stack<string> history = new Stack<string>();

            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            // 2. Peek
            Console.WriteLine("Current: " + history.Peek());

            // 3. Back 3 times
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Leaving: " + history.Pop());
            }

            // 4. Current page
            Console.WriteLine("Now at: " + history.Peek());

            // 5. TryPop on empty stack
            history.Clear();
            bool tryPopSuccess = history.TryPop(out string? page);
            Console.WriteLine("TryPop success? " + tryPopSuccess);

            #endregion
        }
    }
}
