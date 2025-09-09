using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BankingApplicationDI.Models.Entities
{
    public class AccountHolderDetails
    {
           // private static int accountNumber = 1000;
        // private int _accountNumber;

            [Key]
            public int  AccountNumber { get; set; }

            public required string accountHolderName { get; set; }
            public required double accountBalance { get; set; }

            
           

           public static AccountHolderDetails Create(string name, double balance)
            {
            return new AccountHolderDetails
            {
                
                //  AccountNumber = ++accountNumber,
                //  AccountNumber = Guid.NewGuid(),
                accountHolderName = name,
                accountBalance = balance
            };

            }

        }
    }

