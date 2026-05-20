namespace BankingApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine(" Enter your depoisit amount.");
            //double deposit = Convert.ToDouble(Console.ReadLine());

            //double balance = Convert.ToDouble(Console.ReadLine());

            //if (deposit > 0)
            //{
            //    balance = balance + deposit;
            //    Console.WriteLine(balance);
            //}
            //else
            //{
            //    Console.WriteLine("invalid deposit");
            //}

            //Console.WriteLine("Enter your withdrawal amount");
            //double withAmount = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine(balance);

            //if (withAmount > 0)
            //{
            //    balance = balance - withAmount;
            //    Console.WriteLine(balance);
            //}
            //else
            //{
            //    Console.WriteLine("Not enough balance ");
            //}


            //Console.WriteLine("Enter an option.");
            //int choice = Convert.ToInt32(Console.ReadLine());

            //do
            //{
            //    Console.WriteLine("1. Account Details");
            //    Console.WriteLine("2. View Balance ");
            //    Console.WriteLine("3. Deposit ");
            //    Console.WriteLine("4. Withdrawal ");
            //    Console.WriteLine("5. Tranfer money ");
            //    Console.WriteLine("6. Exit ");

            //}
            //while (choice != 6);

            //if (choice == 6)
            //{
            //    Console.WriteLine("Exiting.........");

            //}


            //Console.WriteLine("Press any key to continue...");
            //Console.ReadKey();

            //Console.Clear();


            Welcome();
            Menu();





















        }

        public static void Welcome()
        {
            Console.WriteLine("Welcome to Banking Application");
        }

        public static void Menu()
        {
            Console.WriteLine("1. Account Details");
            Console.WriteLine("2. View Balance ");
            Console.WriteLine("3. Deposit ");
            Console.WriteLine("4. Withdrawal ");
            Console.WriteLine("5. Tranfer money ");
            Console.WriteLine("6. Exit ");
        }

        public static void AccountDetails()
        {
            Console.WriteLine("Account holder: user");
            Console.WriteLine(" Account number:********* ");
        }

        
        public static double Deposit()
        {
            double balance = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter deposit amount: ");

            double deposit = Convert.ToDouble(Console.ReadLine());

            if (deposit > 0)
            {
                balance += deposit;
                Console.WriteLine("Deposit Successful");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }

            return balance;
        }

        public static double Withdraw()


        {

             double balance = Convert.ToDouble(Console.ReadLine());


            Console.Write("Enter withdrawal amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());
            
            if (amount > 0 && amount <= balance)
            {
                
                balance -= amount;
                Console.WriteLine("Withdrawal Successful");
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount!");
            }

            return balance;
        }

        // Easy to understand
        // Can reuse
        // Easy to maintain 
    }



    }
