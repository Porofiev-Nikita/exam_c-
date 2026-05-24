// using System;
// namespace project
// {
//   class Progrma()
//   {
//     static void Main()
//     {

//       Account account = new Account(100);
//       account.Notify += SendMessage;
//       account.Put(100);
//       account.Take(200);
//       account.Take(300);
//       account.Notify -= SendMessage;
//       account.Put(1000);
//       System.Console.WriteLine(account.Sum);
//       void SendMessage(string mes) => System.Console.WriteLine(mes);

//     }
//     class Account
//     {
//       public delegate void AccountMessage(string message);
//       public event AccountMessage? Notify;
//       public Account(int sum) => Sum = sum;
//       public int Sum { get; private set; }
//       public void Put(int sum)
//       {
//         Sum += sum;
//         Notify?.Invoke($"Пополнено на {sum}");
//         System.Console.WriteLine("отрабатало пополнение");
//       }
//       public void Take(int sum)
//       {
//         if (Sum >= sum)
//         {
//           Sum -= sum;
//           Notify?.Invoke($"Со счета снято {sum}");
//           // System.Console.WriteLine("отрабатало списание");

//         }
//         else
//         {

//           System.Console.WriteLine("Недостаточно средств, теккущая сумма: {0}", Sum);
//         }
//       }
//     }
//   }
// }