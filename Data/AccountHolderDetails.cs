using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BankingApplicationDI.Data
{
    public class AccountHolderDetails
    {
            private static int accountNumber = 1000;
            // private int _accountNumber;

            public int AccountNumber { get; set; }

            public string accountHolderName { get; set; }
            public double accountBalance { get; set; }

            
           

           public static AccountHolderDetails Create(string name, double balance)
            {
            return new AccountHolderDetails
            {
                AccountNumber = ++accountNumber,
                accountHolderName = name,
                accountBalance = balance
            };

            }

        }
    }

