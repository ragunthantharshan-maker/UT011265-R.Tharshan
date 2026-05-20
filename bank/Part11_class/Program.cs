using System;
using System.Collections.Generic;

namespace Part11_class
{
    public class Program
    {
        static void Main(string[] args)
        {
            BankAccount WithDet = new BankAccount();

            WithDet.Deposit(12000);

            WithDet.Withdrawal(500);

            WithDet.transactionHistory();

            Console.ReadLine();
        }
    }

    public class BankAccount
    {
        //public string AccountNumber;
        public decimal Balance;
        public DateTime Date;

        public List<string> transactions = new List<string>();


        public void Deposit(decimal amount)
        {
            Balance = Balance + amount;

            string message = "Deposited amount: Rs" + amount +
                             " | Balance: Rs" + Balance +
                             " | Date:" + DateTime.Now;

            transactions.Add(message);
            Console.WriteLine(" You Deposited Successfully!");

        }

        public void Withdrawal(decimal amount)
        {

            if (Balance < amount || amount < 0)
            {
                Console.WriteLine(" invalid Amount!");
            }
            else
            {
                Balance = Balance - amount;

                string message = "Withdrawal amount: Rs" + amount +
                                 " | Balance: Rs" + Balance +
                                 " | Date:" + DateTime.Now;

                transactions.Add(message);
                Console.WriteLine("You Withdrawaled successfully!");

            }
        }

        public void transactionHistory()
        {
           Console.WriteLine("=====Transaction History=====");
            

            if (transactions.Count == 0)
            { 
               Console.WriteLine(" No Transactions. ");
            }else 
            {
                  foreach (string item in transactions)
                  {
                     Console.WriteLine(item);
                  }
            }

        }
    }
}

     
 
























