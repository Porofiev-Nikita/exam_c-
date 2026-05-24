// using System;
// using System.Security.Cryptography.X509Certificates;
// namespace project
// {
//   class Progrma()
//   {
//     static void Main()
//     {
//       Person teacher = new Teacher("Tosha");
//       teacher.Print();
//       Person student = new Student("Maxim");
//       student.Print();
//     }
//     abstract class Person
//     {
//       private string? name;
//       public string? Name { get; set; }
//       public Person(string name)
//       {
//         Name = name;
//       }
//       public abstract void Print();
//     }
//     class Teacher : Person
//     {
//       public Teacher(string name) : base(name)
//       {
//       }
//       public override void Print() => System.Console.WriteLine("Добро пожаловаать в аудиторию, {0}", Name);
//     }
//     class Student : Person
//     {
//       public Student(string name) : base(name) { }
//       public override void Print() => System.Console.WriteLine("Вы опоздали на пару, {0}", Name);

//     }
//   }
// }
