// using System;
// namespace project
// {
//   // по хорошему в другом файле должен быть указан
//   interface IDoSomethink
//   {
//     void Move();
//   }
//   class Progrma
//   {
//     static void Main()
//     {
//       Person person = new Person();
//       Car car = new Car();
//       DoAction(person);
//       DoAction(car);
//       void DoAction(IDoSomethink move) => move.Move();
//       // как ниже не стоит писать почему то, но работает :/
//       // person.Move();
//       // car.Move();
//     }
//   }
//   class Person : IDoSomethink
//   {
//     public void Move() => Console.WriteLine("Человек идет");
//   }
//   struct Car : IDoSomethink
//   {
//     public void Move() => Console.WriteLine("Машина едет");
//   }
// }