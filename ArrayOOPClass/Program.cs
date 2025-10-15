using System;

namespace ArrayOOPClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers1 = { 5, 4, 2, 1 };

            int[] numbers2 = new int[6];
            numbers2[0] = 22;
            numbers2[1] = 93;
            numbers2[2] = 51;
            numbers2[3] = 77;
            numbers2[4] = 5;
            numbers2[5] = 100;

            Array.Resize(ref numbers2, 8);
            numbers2[7] = 99;

            for (int i = 0; i < numbers2.Length; i++)
            {
                Console.WriteLine(numbers2[i]);
            }

            int[,] numbers3 =
            {
                {2,4,6},
                {1,3,5},
                {0,1,2},
            };

            Console.WriteLine();
            Console.WriteLine(numbers3[1, 1]);

            int[,] a = new int[3, 4]
            {
                { 3, 2, 1, 0},
                { 9, 8, 7, 6},
                { 5, 6, 1, 4},
            };

            Console.WriteLine();
            Console.WriteLine(a[2, 1]);

            var obj = new
            {
                name = "Saiq",
                surname = "Mahmudov",
                age = 19,
                adress = "Sumqayit"
            };

            Console.WriteLine($"name:{obj.name}, surname:{obj.surname}, age:{obj.age}, adress:{obj.adress}");

            Student student = new();  // ✅ Works now because of default constructor

            student.name = "Saiq";
            student.surname = "Mahmudov";
            student.age = 19;
            student.adress = "Sumqayit";

            Console.WriteLine(student.name + " " + student.surname);

            Student student1 = new("Raul");
            Console.WriteLine(student.name + " " + student.age);
        }
    }

    class Student
    {
        public string name;
        public string surname;
        public byte age;
        public string adress;

        public void GetFullData()
        {
            Console.WriteLine(name + " " + surname + " " + age + " " + adress);
        }

        public Student() { }

        public Student(string name, string surname, byte age, string adress)
        {
            this.name = name;
            this.surname = surname;
            this.age = age;
            this.adress = adress;
        } 
        public Student(byte stuAge)
        {
            age = stuAge;
        }
        public Student(string stuName) : this(19)
        { 
            name = stuName;
        }
    }
}
