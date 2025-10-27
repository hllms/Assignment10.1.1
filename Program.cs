using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Serialization;

namespace Assignment10._1._1
{
    public class Program
    {
        private static readonly List<Student> students = new List<Student>();

        private static readonly string DataDir =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        private static readonly string JsonPath =
            Path.Combine(DataDir, "students.json");
        private static readonly string XmlPath =
            Path.Combine(DataDir, "students.xml");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private static void RunMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== Student Manager =====");
                Console.WriteLine("1) List Students");
                Console.WriteLine("2) Add Student");
                Console.WriteLine("3) Update Student");
                Console.WriteLine("4) Delete Student");
                Console.WriteLine("5) Save JSON (Serialize File)");
                Console.WriteLine("6) Load JSON (Deserialize File)");
                Console.WriteLine("7) Clear In-Memory List");
                Console.WriteLine("------ XML ------");
                Console.WriteLine("8) Save XML (Serialize File)");
                Console.WriteLine("9) Load XML (Deserialize File)");
                Console.WriteLine("0) Exit");
                Console.Write("Choose: ");

                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ListStudents(); break;
                    case "2": AddStudent(); break;
                    case "3": UpdateStudent(); break;
                    case "4": DeleteStudent(); break;
                    case "5": SaveToJson(); break;
                    case "6": LoadFromJson(); break;
                    case "7": ClearInMemory(); break;
                    case "8": SaveToXml(); break;
                    case "9": LoadFromXml(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }
        private static void ListStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students in memory.");
                return;
            }

            Console.WriteLine($"In-memory students ({students.Count}):");
            foreach (var s in students)
                Console.WriteLine(" - " + s);
        }

        private static void AddStudent()
        {
            Console.Write("Name: ");
            var name = Console.ReadLine() ?? "";

            Console.Write("Age: ");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Invalid age.");
                return;
            }

            Console.Write("Student ID: ");
            var id = Console.ReadLine() ?? "";

            if (students.Exists(s => s.StudentID.Equals(id, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("A student with that ID already exists.");
                return;
            }

            students.Add(new Student(name, age, id));
            Console.WriteLine("Student added to memory. (Remember to Save to write to disk.)");
        }

        private static void UpdateStudent()
        {
            Console.Write("Enter Student ID to update: ");
            var id = Console.ReadLine() ?? "";

            var s = students.Find(s => s.StudentID.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (s is null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Console.Write($"New Name (leave blank to keep '{s.Name}'): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) s.Name = name;

            Console.Write($"New Age (leave blank to keep '{s.Age}'): ");
            var ageStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(ageStr))
            {
                if (int.TryParse(ageStr, out int age)) s.Age = age;
                else Console.WriteLine("Invalid age; keeping current.");
            }

            Console.WriteLine("Updated in memory. (Remember to Save to write to disk.)");
        }

        private static void DeleteStudent()
        {
            Console.Write("Enter Student ID to delete: ");
            var id = Console.ReadLine() ?? "";

            int removed = students.RemoveAll(s => s.StudentID.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (removed > 0) Console.WriteLine("Student removed from memory.");
            else Console.WriteLine("Student not found.");
        }

        private static void SaveToJson()
        {
            try
            {
                string json = JsonSerializer.Serialize(students, JsonOptions);
                File.WriteAllText(JsonPath, json);

                Console.WriteLine("=== Serialize JSON File ===");
                Console.WriteLine($"Wrote {students.Count} students to: {JsonPath}");
                Console.WriteLine($"Timestamp: {DateTime.Now}");
                Console.WriteLine();
                Console.WriteLine("Preview of saved JSON:");
                Console.WriteLine(json);
                Console.WriteLine("========================");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving file: " + ex.Message);
            }
        }

        private static void LoadFromJson()
        {
            if (!File.Exists(JsonPath))
            {
                Console.WriteLine("No save file found yet. A default file will be created the next time you Save.");
                return;
            }

            try
            {
                string json = File.ReadAllText(JsonPath);
                var loaded = JsonSerializer.Deserialize<List<Student>>(json, JsonOptions) ?? new List<Student>();

                students.Clear();
                students.AddRange(loaded);

                Console.WriteLine("=== Deserialize File ===");
                Console.WriteLine($"Loaded {students.Count} students from: {JsonPath}");
                Console.WriteLine($"Timestamp: {DateTime.Now}");
                Console.WriteLine("Showing the first few entries:");
                foreach (var s in students.Count > 3 ? students.GetRange(0, 3) : students)
                    Console.WriteLine(" - " + s);
                Console.WriteLine("==========================");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading file: " + ex.Message);
            }
        }

        public static void SaveToXml()
        {
            try
            {
                var serializer = new XmlSerializer(typeof(List<Student>));
                var settings = new XmlWriterSettings { Indent = true, IndentChars = "  ", OmitXmlDeclaration = false };
                var ns = new XmlSerializerNamespaces(); ns.Add(string.Empty, string.Empty); // no xsi/xsd

                using var stream = File.Create(XmlPath);
                using var writer = XmlWriter.Create(stream, settings);
                serializer.Serialize(writer, students, ns);
                stream.Flush();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving XML: " + ex.Message);
                return;
            }

            Console.WriteLine("=== Serialize (XML) File ===");
            Console.WriteLine($"Wrote {students.Count} students to: {XmlPath}");
            Console.WriteLine($"Timestamp: {DateTime.Now}");
            Console.WriteLine("\nPreview of saved XML:");
            try
            {
                // show the first few lines so user can "see" it happened
                int shown = 0;
                foreach (var line in File.ReadLines(XmlPath))
                {
                    Console.WriteLine(line);
                    if (++shown >= 15) { Console.WriteLine("..."); break; }
                }
            }
            catch { /* ignore preview errors */ }
            Console.WriteLine("================================");
        }

        public static void LoadFromXml()
        {
            if (!File.Exists(XmlPath))
            {
                Console.WriteLine("No XML file found yet.");
                return;
            }
            try
            {
                var serializer = new XmlSerializer(typeof(List<Student>));
                using var stream = File.OpenRead(XmlPath);
                var loaded = (List<Student>?)serializer.Deserialize(stream) ?? new List<Student>();

                students.Clear();
                students.AddRange(loaded);

                Console.WriteLine("=== Deserialize (XML) File ===");
                Console.WriteLine($"Loaded {students.Count} students from: {XmlPath}");
                Console.WriteLine($"Timestamp: {DateTime.Now}");
                foreach (var s in (students.Count > 3 ? students.GetRange(0, 3) : students))
                    Console.WriteLine(" - " + s);
                Console.WriteLine("================================");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading XML: " + ex.Message);
            }
        }


        private static void ClearInMemory()
        {
            students.Clear();
            Console.WriteLine("In-memory list cleared. (File not affected until you Save.)");
        }




        static void Main(string[] args)
        {
            Directory.CreateDirectory(DataDir);

            if (!File.Exists(JsonPath))
            {
                students.Add(new Student("Alice", 20, "S1001"));
                students.Add(new Student("Bob", 22, "S1002"));
                students.Add(new Student("Charlie", 19, "S1003"));
                SaveToJson();
            }

            LoadFromJson();

            RunMenu();
        }
    }
}

