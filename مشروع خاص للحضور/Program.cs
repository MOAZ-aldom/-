
using System;
using System.Collections.Generic;

// تعريف التقديرات
enum Grade
{
    راسب,
    جيد,
    جيدجدا,
    ممتاز
}

// بيانات الطالب
class Student
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
    public double Mark1 { get; set; }
    public double Mark2 { get; set; }
    public double Average { get; set; }
    public Grade StudentGrade { get; set; }

    // حساب المحصلة
    public void CalculateAverage()
    {
        Average = (Mark1 + Mark2) / 2;

        // تحديد التقدير
        if (Average >= 85)
            StudentGrade = Grade.ممتاز;
        else if (Average >= 75)
            StudentGrade = Grade.جيدجدا;
        else if (Average >= 60)
            StudentGrade = Grade.جيد;
        else
            StudentGrade = Grade.راسب;
    }

    // طباعة بيانات الطالب
    public void PrintStudent()
    {
        Console.WriteLine($"رقم: {ID} | اسم: {Name} | محافظة: {City} | علامة1: {Mark1} | علامة2: {Mark2} | المحصلة: {Average:F2} | التقدير: {StudentGrade}");
    }
}

// عقدة الشجرة
class TreeNode
{
    public Student Data { get; set; }
    public TreeNode Left { get; set; }
    public TreeNode Right { get; set; }

    public TreeNode(Student student)
    {
        Data = student;
        Left = null;
        Right = null;
    }
}

// الشجرة الثنائية
class StudentTree
{
    public TreeNode Root { get; set; }

    public StudentTree()
    {
        Root = null;
    }

    // إضافة طالب للشجرة (حسب الرقم)
    public void Insert(Student student)
    {
        Root = InsertNode(Root, student);
    }

    private TreeNode InsertNode(TreeNode node, Student student)
    {
        if (node == null)
        {
            return new TreeNode(student);
        }

        if (student.ID < node.Data.ID)
        {
            node.Left = InsertNode(node.Left, student);
        }
        else if (student.ID > node.Data.ID)
        {
            node.Right = InsertNode(node.Right, student);
        }

        return node;
    }

    // عرض جميع الطلبة (InOrder Traversal)
    public void DisplayAll()
    {
        Console.WriteLine("\n========== قائمة الطلبة ==========");
        if (Root == null)
        {
            Console.WriteLine("لا يوجد طلبة في النظام!");
            return;
        }
        InOrderDisplay(Root);
        Console.WriteLine("==================================\n");
    }

    private void InOrderDisplay(TreeNode node)
    {
        if (node != null)
        {
            InOrderDisplay(node.Left);
            node.Data.PrintStudent();
            InOrderDisplay(node.Right);
        }
    }

    // البحث عن طلبة بعلامة محددة (recursive)
    public void SearchByMark(double mark)
    {
        Console.WriteLine($"\n========== الطلبة الحاصلين على علامة {mark} ==========");
        bool found = SearchRecursive(Root, mark);
        if (!found)
        {
            Console.WriteLine("لا يوجد طلبة بهذه العلامة!");
        }
        Console.WriteLine("==================================================\n");
    }

    private bool SearchRecursive(TreeNode node, double mark)
    {
        if (node == null)
            return false;

        bool found = false;

        // البحث في الشجرة الفرعية اليسرى
        if (SearchRecursive(node.Left, mark))
            found = true;

        // فحص العقدة الحالية
        if (node.Data.Mark1 == mark || node.Data.Mark2 == mark || node.Data.Average == mark)
        {
            node.Data.PrintStudent();
            found = true;
        }

        // البحث في الشجرة الفرعية اليمنى
        if (SearchRecursive(node.Right, mark))
            found = true;

        return found;
    }

    // عرض الطلبة الذين محصلتهم أعلى من 85
    public void DisplayAbove85()
    {
        Console.WriteLine("\n========== الطلبة الذين محصلتهم أعلى من 85 ==========");
        bool found = DisplayAbove85Recursive(Root);
        if (!found)
        {
            Console.WriteLine("لا يوجد طلبة بمحصلة أعلى من 85!");
        }
        Console.WriteLine("======================================================\n");
    }

private bool DisplayAbove85Recursive(TreeNode node)
    {
        if (node == null)
            return false;

        bool found = false;

        if (DisplayAbove85Recursive(node.Left))
            found = true;

        if (node.Data.Average > 85)
        {
            node.Data.PrintStudent();
            found = true;
        }

        if (DisplayAbove85Recursive(node.Right))
            found = true;

        return found;
    }

    // حذف طالب برقم محدد
    public void DeleteStudent(int id)
    {
        Root = DeleteNode(Root, id);
    }

    private TreeNode DeleteNode(TreeNode node, int id)
    {
        if (node == null)
            return null;

        if (id < node.Data.ID)
        {
            node.Left = DeleteNode(node.Left, id);
        }
        else if (id > node.Data.ID)
        {
            node.Right = DeleteNode(node.Right, id);
        }
        else
        {
            // حالة 1: لا يوجد أبناء
            if (node.Left == null && node.Right == null)
            {
                return null;
            }
            // حالة 2: ابن واحد
            else if (node.Left == null)
            {
                return node.Right;
            }
            else if (node.Right == null)
            {
                return node.Left;
            }
            // حالة 3: ابنان
            else
            {
                TreeNode minNode = FindMin(node.Right);
                node.Data = minNode.Data;
                node.Right = DeleteNode(node.Right, minNode.Data.ID);
            }
        }

        return node;
    }

    private TreeNode FindMin(TreeNode node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }

    // جمع الطلبة في قائمة
    public List<Student> GetAllStudents()
    {
        List<Student> students = new List<Student>();
        CollectStudents(Root, students);
        return students;
    }

    private void CollectStudents(TreeNode node, List<Student> students)
    {
        if (node != null)
        {
            CollectStudents(node.Left, students);
            students.Add(node.Data);
            CollectStudents(node.Right, students);
        }
    }
}

class Program
{
    static StudentTree tree = new StudentTree();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // إدخال بيانات 5 طلاب
        Console.WriteLine("========== إدخال بيانات الطلبة ==========\n");
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"--- إدخال بيانات الطالب رقم {i} ---");
            Student student = new Student();

            Console.Write("رقم الطالب: ");
            student.ID = int.Parse(Console.ReadLine());

            Console.Write("اسم الطالب: ");
            student.Name = Console.ReadLine();

            Console.Write("المحافظة: ");
            student.City = Console.ReadLine();

            Console.Write("علامة الاختبار الأول: ");
            student.Mark1 = double.Parse(Console.ReadLine());

            Console.Write("علامة الاختبار الثاني: ");
            student.Mark2 = double.Parse(Console.ReadLine());

            student.CalculateAverage();
            tree.Insert(student);

            Console.WriteLine($"تم إضافة الطالب بنجاح! المحصلة: {student.Average:F2}\n");
        }

        // القائمة الرئيسية
        while (true)
        {
            Console.WriteLine("\n========== القائمة الرئيسية ==========");
            Console.WriteLine("1. عرض جميع الطلبة");
            Console.WriteLine("2. فرز الطلبة");
            Console.WriteLine("3. البحث عن طلبة بعلامة محددة");
            Console.WriteLine("4. إضافة طالب جديد");
            Console.WriteLine("5. عرض الطلبة بمحصلة أعلى من 85");
Console.WriteLine("6. حذف طالب برقم محدد");
            Console.WriteLine("7. خروج");
            Console.WriteLine("======================================");
            Console.Write("اختر رقم العملية: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    tree.DisplayAll();
                    break;
                case "2":
                    SortStudents();
                    break;
                case "3":
                    SearchByMark();
                    break;
                case "4":
                    AddNewStudent();
                    break;
                case "5":
                    tree.DisplayAbove85();
                    break;
                case "6":
                    DeleteStudent();
                    break;
                case "7":
                    Console.WriteLine("شكراً لاستخدامك البرنامج!");
                    return;
                default:
                    Console.WriteLine("خيار غير صحيح! حاول مرة أخرى.");
                    break;
            }
        }
    }

    // فرز الطلبة
    static void SortStudents()
    {
        Console.WriteLine("\n--- طريقة الفرز ---");
        Console.WriteLine("1. فرز حسب الاسم (A-Z)");
        Console.WriteLine("2. فرز حسب المحصلة (الأدنى للأعلى)");
        Console.Write("اختر طريقة الفرز: ");

        string choice = Console.ReadLine();
        List<Student> students = tree.GetAllStudents();

        if (students.Count == 0)
        {
            Console.WriteLine("لا يوجد طلبة للفرز!");
            return;
        }

        if (choice == "1")
        {
            students.Sort((s1, s2) => string.Compare(s1.Name, s2.Name));
            Console.WriteLine("\n========== الطلبة مرتبين حسب الاسم ==========");
        }
        else if (choice == "2")
        {
            students.Sort((s1, s2) => s1.Average.CompareTo(s2.Average));
            Console.WriteLine("\n========== الطلبة مرتبين حسب المحصلة ==========");
        }
        else
        {
            Console.WriteLine("خيار غير صحيح!");
            return;
        }

        foreach (var student in students)
        {
            student.PrintStudent();
        }
        Console.WriteLine("============================================\n");
    }

    // البحث عن طلبة بعلامة محددة
    static void SearchByMark()
    {
        Console.Write("\nأدخل العلامة للبحث: ");
        double mark = double.Parse(Console.ReadLine());
        tree.SearchByMark(mark);
    }

    // إضافة طالب جديد
    static void AddNewStudent()
    {
        Console.WriteLine("\n--- إضافة طالب جديد ---");
        Student student = new Student();

        Console.Write("رقم الطالب: ");
        student.ID = int.Parse(Console.ReadLine());

        Console.Write("اسم الطالب: ");
        student.Name = Console.ReadLine();

        Console.Write("المحافظة: ");
        student.City = Console.ReadLine();

        Console.Write("علامة الاختبار الأول: ");
        student.Mark1 = double.Parse(Console.ReadLine());

        Console.Write("علامة الاختبار الثاني: ");
        student.Mark2 = double.Parse(Console.ReadLine());

        student.CalculateAverage();
        tree.Insert(student);

        Console.WriteLine($"\nتم إضافة الطالب بنجاح! المحصلة: {student.Average:F2}");
    }

    // حذف طالب
    static void DeleteStudent()
    {
        Console.Write("\nأدخل رقم الطالب للحذف: ");
        int id = int.Parse(Console.ReadLine());
        tree.DeleteStudent(id);
        Console.WriteLine("تم حذف الطالب بنجاح!");
    }
}
