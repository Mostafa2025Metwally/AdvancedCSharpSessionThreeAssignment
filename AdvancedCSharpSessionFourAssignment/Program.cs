using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedCSharpSessionFourAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exercise_1_StudentGradeManager
            Console.WriteLine("=== Exercise_1_StudentGradeManager ====");

            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            Console.WriteLine(grades);
            Console.WriteLine(grades.Count);
            Console.WriteLine($"First Grade: {grades[0]}, Last Grade: {grades[grades.Count - 1]}");

            grades.Sort();
            Console.WriteLine(grades);

            int above90 = grades.Find(x => x > 90);

            ICollection<int> failingGrades = grades.FindAll(x => x < 75);

            grades.RemoveAll(x => x < 75);

            bool gradeEquals100 = grades.Exists(x => x == 100);

            List<string> gradeX = grades.ConvertAll(x => $"Grade: {x}");


            //Exercise_2_Leaderboard
            Console.WriteLine("\n=== Exercise_2_Leaderboard ====");

            SortedList<int, string> leaderBoard = new SortedList<int, string>();
            leaderBoard.Add(500, "Ahmed");
            leaderBoard.Add(200, "Sara");
            leaderBoard.Add(800, "Ali");
            leaderBoard.Add(350, "Mona");

            foreach (KeyValuePair<int, string> player in leaderBoard)
            {
                Console.WriteLine($"{player.Key} = {player.Value}");
            }

            Console.WriteLine($"First Key: {leaderBoard.Keys[0]}");
            Console.WriteLine($"First Value: {leaderBoard.Values[0]}");

            bool scoreExists = leaderBoard.ContainsKey(500);

            if (leaderBoard.TryGetValue(999, out string playerName))
            {
                Console.WriteLine("Player: " + playerName);
            }
            else
            {
                Console.WriteLine("No player found with score 999.");
            }

            leaderBoard.Remove(200);
            Console.WriteLine("Updated Leader Board:");
            foreach (KeyValuePair<int, string> player in leaderBoard)
            {
                Console.WriteLine($"{player.Key} = {player.Value}");
            }


            //Exercise_3_PhoneBook
            Console.WriteLine("\n === Exercise_3_PhoneBook ====");
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "01011111111" },
                { "Sara", "01022222222" },
                { "Ali", "01033333333" },
                { "Mona", "01044444444" }
            };

            phoneBook["Omar"] = "01055555555";

            try
            {
                phoneBook.Add("Ahmed", "01099999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Add Error: " + ex.Message);
            }

            bool added = phoneBook.TryAdd("Sara", "01088888888");
            Console.WriteLine("TryAdd succeeded: " + added);

            bool exists = phoneBook.ContainsKey("Fawzy");
            Console.WriteLine("Fawzy exists: " + exists);

            string phoneNumber = phoneBook.GetValueOrDefault("Fawzy", "Not Found");
            Console.WriteLine("Fawzy's number: " + phoneNumber);

            Console.WriteLine("Names:");
            Console.WriteLine(string.Join(", ", phoneBook.Keys));

            Console.WriteLine("Phone Numbers:");
            Console.WriteLine(string.Join(", ", phoneBook.Values));


            //Exercise_4_UniqueEmailValidator
            Console.WriteLine("\n=== Exercise_4_UniqueEmailValidator ====");
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            Console.WriteLine("Email Count: " + emails.Count);

            // 3, because we make the hashset case insensitive

            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            //UnionWith
            HashSet<int> union = new HashSet<int>(setA);
            union.UnionWith(setB);

            Console.WriteLine("\nUnion:");
            Console.WriteLine(string.Join(", ", union));

            // IntersectWith
            HashSet<int> intersection = new HashSet<int>(setA);
            intersection.IntersectWith(setB);

            Console.WriteLine("\nIntersection:");
            Console.WriteLine(string.Join(", ", intersection));

            // ExceptWith
            HashSet<int> difference = new HashSet<int>(setA);
            difference.ExceptWith(setB);

            Console.WriteLine("\nDifference:");
            Console.WriteLine(string.Join(", ", difference));

            //IsSubsetOf
            HashSet<int> smallSet = new HashSet<int> { 1, 2 };
            bool isSubset = smallSet.IsSubsetOf(setA);
            Console.WriteLine("\nIs {1, 2} a subset of Set A? " + isSubset);


            //Exercise_5_PrintQueueSimulator
            Console.WriteLine("\n=== Exercise_5_PrintQueueSimulator ====");
            Queue<string> printerQueue = new Queue<string>();

            // Enqueue 5 documents
            printerQueue.Enqueue("Report.pdf");
            printerQueue.Enqueue("Invoice.pdf");
            printerQueue.Enqueue("Letter.docx");
            printerQueue.Enqueue("Resume.pdf");
            printerQueue.Enqueue("Photo.jpg");

            // 1. Print queue contents and Count
            Console.WriteLine("Printer Queue:");

            foreach (string document in printerQueue)
            {
                Console.WriteLine(document);
            }

            Console.WriteLine("Count: " + printerQueue.Count);

            // 2. Peek at the next document
            Console.WriteLine("Next document: " + printerQueue.Peek());

            Console.WriteLine("Count after Peek: " + printerQueue.Count);

            // 3. Process the queue
            Console.WriteLine("Processing documents:");

            while (printerQueue.Count > 0)
            {
                string document = printerQueue.Dequeue();

                Console.WriteLine("Printing: " + document);
            }

            // 4. TryDequeue on the empty queue
            bool success = printerQueue.TryDequeue(out string nextDocument);

            Console.WriteLine("TryDequeue succeeded: " + success);

            if (success)
            {
                Console.WriteLine("Next document: " + nextDocument);
            }
            else
            {
                Console.WriteLine("The queue is empty. No document to print.");
            }


            //Exercise_6_BrowserHistory
            Console.WriteLine("\n=== Exercise_6_BrowserHistory ====");
            Stack<string> browserHistory = new Stack<string>();

            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            // 2. See the current page
            Console.WriteLine("Current Page: " + browserHistory.Peek());

            // 3. Press Back 3 times
            Console.WriteLine("Going Back:");

            for (int i = 0; i < 3; i++)
            {
                string leavingPage = browserHistory.Pop();
                Console.WriteLine("Leaving: " + leavingPage);
            }

            // 4. Print current page
            Console.WriteLine("Current Page After Going Back: "
                + browserHistory.Peek());

            // 5. TryPop on an empty stack
            Console.WriteLine("Removing remaining pages:");

            while (browserHistory.Count > 0)
            {
                browserHistory.Pop();
            }

            bool success2 = browserHistory.TryPop(out string page);

            Console.WriteLine("TryPop succeeded: " + success2);

            if (success2)
            {
                Console.WriteLine("Removed page: " + page);
            }
            else
            {
                Console.WriteLine("Stack is empty. No page to remove.");
            }

        }
    }
}
