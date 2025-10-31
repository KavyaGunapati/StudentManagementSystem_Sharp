class Student
{
    public int StudentID { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public double Score { get; set; }
    public double AttendancePercentage { get; set; }

    public Student(int id, string name, string department, double score, double attendance)
    {
        StudentID = id;
        Name = name;
        Department = department;
        Score = score;
        AttendancePercentage = attendance;
    }
}

class Teacher
{
    public string TeacherName { get; set; }
    public string Password { get; set; }
    public Teacher(string teacherName, string password)
    {
        TeacherName = teacherName;
        Password = password;
    }
}

class StudentManager
{
    private List<Student> students = new List<Student>();
    private Dictionary<string, Teacher> registeredTeachers = new Dictionary<string, Teacher>();
    public Teacher LoggedInTeacher = null;
    // ---------- Authentication ----------
    public void RegisterTeacher(string name, string password)
    {
        if (registeredTeachers.ContainsKey(name))
        {
            Console.WriteLine("Teacher already registered.");
            return;
        }
        registeredTeachers[name] = new Teacher(name, password);
        Console.WriteLine("Teacher registered successfully!");
    }

    public bool Login(string name, string password)
    {
        if (registeredTeachers.ContainsKey(name) && registeredTeachers[name].Password == password)
        {
            LoggedInTeacher = registeredTeachers[name];
            Console.WriteLine($"Welcome, {LoggedInTeacher.TeacherName}!");
            return true;
        }
        Console.WriteLine("Invalid credentials.");
        return false;
    }

    public void Logout()
    {
      Console.WriteLine($"{LoggedInTeacher?.TeacherName} logged out.");
        LoggedInTeacher = null;
    }
    // ---------- Student Operations ----------
    public void AddStudent(Student student)
    {
        students.Add(student);
        Console.WriteLine("Student added successfully!");
    }
    public void DisplayStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students available.");
            return;
        }
        Console.WriteLine("\nList of Students:");
        foreach (var s in students)
        {
            Console.WriteLine($"ID: {s.StudentID}, Name: {s.Name}, Dept: {s.Department}, Score: {s.Score}, Attendance: {s.AttendancePercentage}%");
        }
    }
    public void RemoveStudent(int id)
    {
        var student = students.FirstOrDefault(s => s.StudentID == id);
        if (student != null)
        {
            students.Remove(student);
            Console.WriteLine("Student removed successfully.");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }
    public void UpdateStudent(int id, double newScore, double newAttendance)
    {
        var student = students.FirstOrDefault(s => s.StudentID == id);
        if (student != null)
        {
            student.Score = newScore;
            student.AttendancePercentage = newAttendance;
            Console.WriteLine("Student details updated successfully!");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
    }
    // ---------- Search & Filter ----------
    public void SearchByName(string name)
    {
        var found = students.Where(s => s.Name.ToLower().Contains(name.ToLower())).ToList();
        if (found.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }
        Console.WriteLine("\nSearch Results:");
        foreach (var s in found)
        {
            Console.WriteLine($"ID: {s.StudentID}, Name: {s.Name}, Dept: {s.Department}, Score: {s.Score}, Attendance: {s.AttendancePercentage}%");
        }
    }
    public void FilterByDepartment(string dept)
    {
        var filtered = students.Where(s => s.Department.Equals(dept, StringComparison.OrdinalIgnoreCase)).ToList();
        if (filtered.Count == 0)
        {
            Console.WriteLine("No students found in this department.");
            return;
        }
        Console.WriteLine($"\nStudents in {dept} Department:");
        foreach (var s in filtered)
        {
            Console.WriteLine($"ID: {s.StudentID}, Name: {s.Name}, Score: {s.Score}, Attendance: {s.AttendancePercentage}%");
        }
    }

    // ---------- Group & Sort ----------
    public void GroupByDepartment()
    {
        var grouped = students.GroupBy(s => s.Department);
        foreach (var group in grouped)
        {
            Console.WriteLine($"\nDepartment: {group.Key}");
            foreach (var s in group)
            {
                Console.WriteLine($"  ID: {s.StudentID}, Name: {s.Name}, Score: {s.Score}, Attendance: {s.AttendancePercentage}%");
            }
        }
    }
    public void SortStudents()

    {
        Console.WriteLine("\nChoose sorting criteria:");
        Console.WriteLine("1. Name (then ID)");
        Console.WriteLine("2. Score");
        Console.WriteLine("3. Attendance");
        string choice = Console.ReadLine();
        List<Student> sorted = new List<Student>();
        switch (choice)
        {
            case "1":
                sorted = students.OrderBy(s => s.Name).ThenBy(s => s.StudentID).ToList();
                break;
            case "2":
                sorted = students.OrderByDescending(s => s.Score).ThenBy(s => s.StudentID).ToList();
                break;
            case "3":
                sorted = students.OrderByDescending(s => s.AttendancePercentage).ThenBy(s => s.StudentID).ToList();
                break;
            default:
                Console.WriteLine("Invalid choice.");
                return;
        }
        Console.WriteLine("\nSorted Students:");
        foreach (var s in sorted)
        {
            Console.WriteLine($"ID: {s.StudentID}, Name: {s.Name}, Dept: {s.Department}, Score: {s.Score}, Attendance: {s.AttendancePercentage}%");
        }
    }
    // ---------- Analytics ----------
    public void ShowTopPerformers()
    {
        var topStudents = students.OrderByDescending(s => s.Score).Take(3);
        Console.WriteLine("\nTop 3 Performers:");
        foreach (var s in topStudents)
        {
            Console.WriteLine($"{s.Name} - {s.Score}");
        }
    }
    public void AttendanceReport()
    {
        double avg = students.Average(s => s.AttendancePercentage);
        Console.WriteLine($"\nAverage Attendance: {avg:F2}%");
        var lowAttendance = students.Where(s => s.AttendancePercentage < 75).ToList();
        if (lowAttendance.Count > 0)
        {
            Console.WriteLine("Students with attendance below 75%:");
            foreach (var s in lowAttendance)
            {
                Console.WriteLine($"{s.Name} ({s.AttendancePercentage}%)");
            }
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        StudentManager manager = new StudentManager();
        manager.RegisterTeacher("teacher1", "pass123");
        Console.WriteLine("Enter teacher name:");
        string name = Console.ReadLine();
        Console.WriteLine("Enter password:");
        string pass = Console.ReadLine();
        if (!manager.Login(name, pass))
            return;
        // Preloaded students
        manager.AddStudent(new Student(1, "Alice", "CSE", 92, 96));
        manager.AddStudent(new Student(2, "Bob", "ECE", 85, 88));
        manager.AddStudent(new Student(3, "Charlie", "CSE", 92, 78));
        manager.AddStudent(new Student(4, "David", "MECH", 74, 60));
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n------ Student Management System ------");
            Console.WriteLine("1. View All Students");
            Console.WriteLine("2. Add Student");
            Console.WriteLine("3. Remove Student");
            Console.WriteLine("4. Update Student Details");
            Console.WriteLine("5. Search Student by Name");
            Console.WriteLine("6. Filter by Department");
            Console.WriteLine("7. Group by Department");
            Console.WriteLine("8. Sort Students");
            Console.WriteLine("9. Show Top Performers");
            Console.WriteLine("10. Attendance Report");
            Console.WriteLine("11. Logout");
            Console.WriteLine("12. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    manager.DisplayStudents();
                    break;
                case "2":
                    Console.Write("Enter ID: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Enter Name: ");
                    string n = Console.ReadLine();
                    Console.Write("Enter Department: ");
                    string dept = Console.ReadLine();
                    Console.Write("Enter Score: ");
                    double score = double.Parse(Console.ReadLine());
                    Console.Write("Enter Attendance %: ");
                    double att = double.Parse(Console.ReadLine());
                    manager.AddStudent(new Student(id, n, dept, score, att));
                    break;
                case "3":
                    Console.Write("Enter Student ID to remove: ");
                    int rid = int.Parse(Console.ReadLine());
                    manager.RemoveStudent(rid);
                    break;
                case "4":
                    Console.Write("Enter Student ID: ");
                    int uid = int.Parse(Console.ReadLine());
                    Console.Write("Enter New Score: ");
                    double newScore = double.Parse(Console.ReadLine());
                    Console.Write("Enter New Attendance %: ");
                    double newAtt = double.Parse(Console.ReadLine());
                    manager.UpdateStudent(uid, newScore, newAtt);
                    break;
                case "5":
                    Console.Write("Enter name to search: ");
                    string search = Console.ReadLine();
                    manager.SearchByName(search);
                  break;
              case "6":
                  Console.Write("Enter department to filter: ");
                  string filterDept = Console.ReadLine();
                  manager.FilterByDepartment(filterDept);
                 break;
                case "7":
                    manager.GroupByDepartment();
                    break;
                case "8":
                    manager.SortStudents();
                    break;
                case "9":
                    manager.ShowTopPerformers();
                    break;
                case "10":
                   manager.AttendanceReport();
                  break;
                case "11":
                    manager.Logout();
                break;
                case "12":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
 