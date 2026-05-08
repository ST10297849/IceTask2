using System;
using System.Collections.Generic;
using System.Text;

namespace IceTask2
{
    class IceTask2
    {
        static void Main()
        {
            var acc1 = new BankAccount("User1", 1);
            var acc2 = new BankAccount("User2", 2);

            acc1.Deposit(500);
            acc1.Withdraw(200);

            acc2.Deposit(1000);
            acc2.Withdraw(300);

            acc1.DisplayAccountInformation();
            acc2.DisplayAccountInformation();

            Console.ReadLine();

        }
    }
}
