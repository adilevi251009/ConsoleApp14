using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    class Program
    {
        public static void Main(string[] args)
        {
            CheckingAccount acc = new CheckingAccount(10, 123, 55555, "123456789", 1000, 500);

            Console.WriteLine(acc.ToString());

            acc.Deposit(300);
            Console.WriteLine("After deposit: " + acc.GetBalance());

            bool ok = acc.Withdraw(1200);
            Console.WriteLine("Was the attraction successful? " + ok);
            Console.WriteLine("Balance after withdrawal: " + acc.GetBalance());

            bool fail = acc.Withdraw(800);
            Console.WriteLine("Was the attraction successful? " + fail);
            Console.WriteLine("Final balance: " + acc.GetBalance());
        }

    }

    internal class CheckingAccount
    {
        private int bankNumber;
        private int branchNumber;
        private int accountNumber;
        private string ownerId;
        private double balance;
        private double overdraftLimit;

        public CheckingAccount(int bankNumber, int branchNumber, int accountNumber, string ownerId, double balance)
        {
            this.bankNumber = bankNumber;
            this.branchNumber = branchNumber;
            this.accountNumber = accountNumber;
            this.ownerId = ownerId;
            this.balance = balance;
            this.overdraftLimit = 0;
        }

        public CheckingAccount(int bankNumber, int branchNumber, int accountNumber, string ownerId, double balance, double overdraftLimit)
        {
            this.bankNumber = bankNumber;
            this.branchNumber = branchNumber;
            this.accountNumber = accountNumber;
            this.ownerId = ownerId;
            this.balance = balance;
            SetOverdraftLimit(overdraftLimit);
        }

        public int GetBankNumber() { return bankNumber; }
        public int GetBranchNumber() { return branchNumber; }
        public int GetAccountNumber() { return accountNumber; }
        public string GetOwnerId() { return ownerId; }
        public double GetBalance() { return balance; }
        public double GetOverdraftLimit() { return overdraftLimit; }

        public void SetOverdraftLimit(double other)
        {
            if (other >= 0)
                overdraftLimit = other;
        }

        public void Deposit(double other)
        {
            if (other > 0)
                balance += other;
        }

        public bool Withdraw(double other)
        {
            if (other > 0 && balance - other >= -overdraftLimit)
            {
                balance -= other;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"CheckingAccount: Bank={bankNumber}, Branch={branchNumber}, Account={accountNumber}, ID={ownerId}, Balance={balance}, OverdraftLimit={overdraftLimit}";
        }
    }
}