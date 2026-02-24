using System;
using System.Collections.Generic;
#region problem01
//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public decimal Salary { get; set; }
//    public override string ToString()
//    {
//        return $"ID : {Id}, Name : {Name}, Salary : {Salary}";
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Employee[] employees =
//        {
//             new Employee { Id = 1, Name = "Mazen", Salary = 5600 },
//             new Employee { Id = 2, Name = "Ali", Salary = 8600 },
//             new Employee { Id = 3, Name = "Ahmed", Salary = 4600 }
//        };

//        SortingAlgorithm<Employee>.Sort(employees, (a, b) =>
//        a.Salary.ComoareTo(b.Salary));
//        foreach (var e in employees)
//            Console.WriteLine(e);
//    }
//}
//QUESTION01
//Generic = كود واحد لأي نوع و type safety 
#endregion
#region problem02
//class Program
//{
//    static void Main()
//    {
//        int[] ints = { 5, 3, 6, 2 , 1 };
//        SortingAlgorithm<int>.Sort(ints, (a,b) => a.CompareTo(b));
//        foreach (int i in ints)
//            Console.WriteLine(i);
//    }
//}
////Question02
//// كود اقصر و اسهل في التعديل 

#endregion
#region problem03
//class Program
//{
//    static void Main()
//    {
//        string[] words = { "mazen", "hi", "zoo", "ziad" };
//        SortingAlgorithm<string>.Sort(words, (a,b) => a.length.CompareTo(b.length));
//        foreach (string w in words) 
//            Console.WriteLine(w);
//    }
//}
////Question03
////Dynamic Comparer : علشان كل نوع ليه شكل مختلف بدل ما تقعد تغير الكلاس كل شويه 

#endregion
#region problem04
//class Employee
//{
//    public int ID { get; set; }
//    public string Name { get; set; }
//    public decimal Salary { get; set; }
//    public override string ToString()
//    {
//        return $"{ID},{Name},{Salary}";
//    }
//}
//class Manager : Employee, IComparable<Manager>
//{
//    public int CompareTo(Manager other) => this.Salary.CompareTo(other.Salary);
//}
//class Program
//{
//    static void Main()
//    {
//        Manager[] M = {
//            new Manager {ID = 1, Name = "Mazen", Salary = 5600},
//            new Manager {ID = 2, Name = "Abdo", Salary = 15000},
//            new Manager {ID = 3, Name = "Shabaan", Salary = 8600} };
//        Array.Sort(M);                          // يبقى نستعمل دي IComparable<Manager> طلاما عملنا 
//        foreach (Manager m in M) 
//            Console.WriteLine(m);
//    }
//} 
//Question04
// بيخليه كل مره يتقارن تلقائي من غير ما نكتب sort
#endregion
#region problem06
//class Program
//{
//    static void Main()
//    {
//        int[] ints = { 5, 2, 9, 4, 6, 1 };
//        Array.Sort(ints, delegate (int a, int b)
//        {
//            return a.CompareTo(b);
//        });
//        Console.WriteLine("(annonymous function)");
//        foreach (int i in ints)
//            Console.WriteLine(i);

//        ints = new int[] { 5, 2, 9, 4, 6, 1 };
//        Array.Sort(ints,(a,b) => a.CompareTo(b));
//        Console.WriteLine("(Lambda sort)");
//        foreach(int i in ints)
//            Console.WriteLine(i);
//    }
//}
////Question06
////Lambda : اقصر واسهل في القراءه 
////Anonymous function : اطول وكانت بتستخدم زمان

#endregion
#region problem07
//class SortingAlgorithm<T>
//{
//    public static void Swap<T>(ref T a, ref T b)
//    {
//        T temp = a;
//        a = b;
//        b = temp;
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        int x = 10;
//        int y = 20;
//        Console.WriteLine($"Before Swap : x = {x}, y = {y}");

//        SortingAlgorithm<int>.Swap( ref x, ref y );
//        Console.WriteLine($"After Swap : x = {x}, y = {y}");
//    }
//}
////Question07
//// اسهل و أمن و تقلل التكرار

#endregion
#region problem08
//class Employee
//{
//    public string Name { get; set; }
//    public decimal Salary { get; set; }
//    public override string ToString()
//    {
//        return $"Name = {Name}, Salary = {Salary}";
//    }
//}
//class SortingTwo<T>
//{
//    public static void Sort(T[] array, Comparison<T> compare)
//    { 
//        Array.Sort(array, compare);
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        Employee[] employee =
//        {   new Employee {Name = "Ahmed", Salary = 8600 },
//            new Employee {Name = "Mazen", Salary = 8600 },
//            new Employee {Name = "Abdo", Salary = 7600 },
//        };
//        SortingTwo<Employee>.Sort(employee, (e1, e2) =>
//        {
//            int result = e1.Salary.CompareTo(e2.Salary);
//            if (result == 0)
//                return e1.Name.CompareTo(e2.Name);
//            return result;
//        });
//        foreach (Employee emp in employee)
//            Console.WriteLine($"{emp.Name},{emp.Salary}");
//    }
//}
////Question08
////Benfits : ترتيب ادق وتقدر تعمل اكتر من خاصيه
////challenges : بيبقى اعقد شويه وبيبقى محتاج توضح كل حاجه 
#endregion
#region problem09
//class Utils
//{
//    public static T GetDefault<T>()
//    { 
//        return default(T);
//    }
//}
//class Program
//{
//    static void Main()
//    { 
//        int num = Utils.GetDefault<int>();
//        string text = Utils.GetDefault<string>();
//        bool flag = Utils.GetDefault<bool>();
//        Console.WriteLine("int = " + num);
//        Console.WriteLine("string = " + text);
//        Console.WriteLine("bool = " + flag);
//    }
//}
////Question09
////default<T> : مهم علشان بيتعامل تلقائي مع كل الانواع 
////value type : بيرجع قيمه
////ref type : بيرجع null 
#endregion
#region problem11
//delegate string StringTransformer(string input);
//class Program
//{
//    static List<string> TransformList(List<string> list, StringTransformer transformer)
//    { 
//        List<string> result = new List<string>();
//        foreach (string input in list)
//        { 
//            result.Add(transformer(input));
//        }
//        return result;
//    }
//    static void Main()
//    {
//        List<string> names = new List<string> { "Mazen", "ALI", "Ahmed" };
//        List<string> upper = TransformList(names, s => s.ToUpper());
//        List<string> reverse = TransformList(names, s =>
//        {
//            char[] arr = s.ToCharArray();
//            Array.Reverse(arr); return new string(arr);
//        });
//        foreach (string input in upper) 
//            Console.WriteLine(input);
//        foreach (string input in reverse)
//            Console.WriteLine(input);
//    }
//}
//Question11
// بتخلي الكود مرن وبتقلل التكرار في الكود 
#endregion
#region problem12
//delegate int Opration(int a, int b);
//class Program
//{
//    static int Calculate(int a, int b, Opration op)
//    {
//        return op(a, b);
//    }
//    static void Main()
//    {
//        Opration add = (a, b) => a + b;
//        Opration sub = (a, b) => a - b;
//        Opration mul = (a, b) => a * b;
//        Opration div = (a, b) => a / b;

//        Console.WriteLine(Calculate(10, 5, add));
//        Console.WriteLine(Calculate(10, 5, sub));
//        Console.WriteLine(Calculate(10, 5, mul));
//        Console.WriteLine(Calculate(10, 5, div));
//    }
//}
////Question12
////علشان بنكتب ميثود واحده وبتغير في الدوال براحتك

#endregion
#region problem13
//delegate R Transfomation<T, R>(T input);
//class Program
//{
//    static List<R> TransformList<T, R>(List<T> list, Transfomation<T, R> tran)
//    { 
//        List<R> result = new List<R>();
//        foreach (var item in list)
//        { 
//            result.Add(tran(item));
//        }
//        return result;
//    }
//    static void Main()
//    {
//        List<int> numbers = new List<int> { 1, 2, 3, 4 };
//        List<string> strings = TransformList<int, string>(numbers,n => n.ToString());
//        foreach (var item in strings)
//        {
//            Console.WriteLine(item);
//        }
//    }
//}
////Question13
////اعاده استخدام الكود لاي نوع
////type safety 
#endregion
#region problem14
//class Program
//{
//    static List<int> ApplyFunction(List<int> list, Func<int, int> func)
//    { 
//        List<int> result = new List<int>();
//        foreach (int i in list)
//        {
//            result.Add(func(i));
//        }
//        return result;
//    }
//    static void Main()
//    {
//        List<int> numbers = new List<int> {2, 4, 6 };
//        Func<int, int> Square = x => x * x;
//        List<int> squared = ApplyFunction(numbers, Square);
//        foreach (int i in squared)
//        {
//            Console.WriteLine(i);
//        }
//    }
//}
////Question14
////Func : بتوفر delegate جاهزه بدل ما نقعد نعمل واحده جديده كل مره

#endregion
#region problem15
//class Program
//{
//    static void ApplyAction(List<string> list, Action<string> ac)
//    {
//        foreach (var item in list)
//        {
//            ac(item);
//        }
//    }
//    static void Main()
//    {
//        List<string> list = new List<string> { "Mazen", "Ali", "Ahmed" };
//        Action<string> print = (s) => Console.WriteLine(s);
//        ApplyAction(list, print);
//    }
//}
////QUESTION15
////Action : هو مخصص لل void وبيحلي الكود اوضح 
#endregion
#region problem16
//class Program
//{
//    static List<int> Filter(List<int> list, Predicate<int> p)
//    {
//        List<int> result = new List<int>();
//        foreach (int i in list)
//        {
//            if (p(i))
//            {
//                result.Add(i);
//            }
//        }
//        return result;
//    }
//    static void Main()
//    {
//        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
//        Predicate<int> isEven = x => x % 2 == 0;
//        List<int> even = Filter(numbers, isEven);
//        foreach (int i in even)
//        {
//            Console.WriteLine(i);
//        }
//    }
//}
////Question16
////predicates : بنستخدمها كدوال شرطيه نفلتر بيها البيانات 
#endregion
#region problem17
//class Program
//{
//    static List<string> Filter(List<string> list, Func<string, bool> condition)
//    { 
//        List<string> result = new List<string>();
//        foreach (string s in list)
//        {
//            if (condition(s))
//            {
//                result.Add(s);
//            }
//        }
//        return result;
//    }
//    static void Main()
//    {
//        List<string> words = new List<string> { "mazen", "cat", "apple", "abdo", "dog" };
//        var startswithA = Filter(words, delegate (string s) { return s.StartsWith("a"); });
//        foreach (var w in startswithA)
//        {
//            Console.WriteLine(w);
//        }
//    }
//}
////Question17
//// الدوال المجهوله بتحلي الكود مرن وقابل للتخصيص 
#endregion
#region problem18
//class Program
//{
//    static int Calculate(int a, int b, Func<int, int, int> func)
//    { 
//        return func(a, b);
//    }
//    static void Main()
//    {
//        int add = Calculate(5, 3, delegate (int a, int b) { return a + b; });
//        int sub = Calculate(5, 3, delegate (int a, int b) { return a - b; });
//        int mul = Calculate(5, 3, delegate (int a, int b) { return a * b; });

//        Console.WriteLine(add);
//        Console.WriteLine(sub);
//        Console.WriteLine(mul);
//    }
//}
////Question18
////anonymous function : بنستخدمها لما تكون الدالخ بسيطه وقصيره ومش هنستخدمها في مكان تاني 
#endregion
#region problem19
//class Program
//{
//    static List<string> Filter(List<string> list, Func<string, bool> condition)
//    { 
//        List<string> result = new List<string>();
//        foreach (string s in list)
//        {
//            if (condition(s))
//            {
//                result.Add(s);
//            }
//        }
//        return result;
//    }
//    static void Main()
//    {
//        List<string> words = new List<string> { "Mazen", "hi", "apple", "Abdo", "tree" };
//        var containWithE = Filter(words, s => s.Length > 3 || s.Contains("e"));
//        foreach (string s in containWithE)
//        {
//            Console.WriteLine(s);
//        }
//    }
//}
////Question19
////Lambda expression : بتخلي الكود اوضح واقصر واسهل في القراءه 
#endregion
#region problem20
//class Program
//{
//    static double Calculate(double a, double b, Func<double, double, double> func)
//    { 
//        return func(a, b);
//    }
//    static void Main()
//    {
//        double div = Calculate(10, 2, (a, b) => a / b);
//        double mul = Calculate(10, 2, (a, b) => a * b);

//        Console.WriteLine(div);
//        Console.WriteLine(mul);
//    }
//}
////question20
////Lambda expression : بتسمح بكتابه العمليات الحسابيه بشكل مباشر وسريع

#endregion