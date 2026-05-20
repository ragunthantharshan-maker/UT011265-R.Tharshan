namespace BankingApplication
{
    internal static class ProgramHelpers
    {

        static double Withdraw(double balance)
        {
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
    }
}