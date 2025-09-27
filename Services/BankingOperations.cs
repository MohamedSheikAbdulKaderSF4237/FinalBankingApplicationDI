using BankingApplicationDI.Data;
using BankingApplicationDI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Eventing.Reader;

namespace BankingApplicationDI.Services
{
    public class BankingOperations : IBankingoperations
    {
        public static List<AccountHolderDetails> accountHolderslist = new List<AccountHolderDetails>();

        private readonly ApplicationDbContext _dbContext;

        public BankingOperations(ApplicationDbContext dbContext)
        {
            
            _dbContext = dbContext;
            if (!_dbContext.AccountHolderDetails.Any())
            {
                _dbContext.AccountHolderDetails.Add(AccountHolderDetails.Create("Alice", 5000));
                _dbContext.AccountHolderDetails.Add(AccountHolderDetails.Create("Bob", 3000));
                _dbContext.AccountHolderDetails.Add(AccountHolderDetails.Create("Charlie", 7000));
                try
                {
                    _dbContext.SaveChanges();
                }
                catch (DbUpdateException ex)
                {
                    throw new Exception(ex.InnerException?.Message);
                    // optionally rethrow to see full stack trace
                }
            }

            //  _dbContext.SaveChanges();
        }
        /*public BankingOperations()
      {
        if (!accountHolderslist.Any())
          {

              accountHolderslist.Add(AccountHolderDetails.Create("Alice", 5000));
              accountHolderslist.Add(AccountHolderDetails.Create("Bob", 3000));
              accountHolderslist.Add(AccountHolderDetails.Create("Charlie", 7000));

          }
        }*/

        /* public double ViewBalance(int _accountNumber)
         {
             foreach (var account in accountHolderslist)
             {
                 if (account.AccountNumber.Equals( _accountNumber))
                 {
                     return account.accountBalance;
                 }
             }
             return -1;

         }*/

        /* public AccountHolderDetails AddAccountHolder(string name, double balance)
             {
                accountHolderslist.Add(AccountHolderDetails.Create(name, balance));
             foreach (var account in accountHolderslist)
                 {
                     if (account.accountHolderName == name && account.accountBalance == balance)
                     {
                         return account;
                     }
                 }
                 return null;
             }*/

        /*public AccountHolderDetails Deposit(int accountNumber, double amount)
           {
               foreach (var account in accountHolderslist)
               {
                   if (account.AccountNumber.Equals(accountNumber))
                   {
                       account.accountBalance += amount;
                       return account;
                   }
               }
               return null;
           }*/

        /*public AccountHolderDetails Withdraw(int accountNumber, double amount)
            {
                foreach (var account in accountHolderslist)
                {
                    if (account.AccountNumber.Equals(accountNumber))
                    {
                        if (account.accountBalance >= amount)
                        {
                            account.accountBalance -= amount;
                            return account;
                        }
                        else
                        {
                            return null; // Insufficient funds
                        }
                    }
                }
                return null; // Account not found
            }*/
        /* public AccountHolderDetails TransferMoney(int fromAccountNumber, int toAccountNumber, double amount)
            {
                AccountHolderDetails fromAccount = null;
                AccountHolderDetails toAccount = null;
                foreach (var account in accountHolderslist)
                {
                    if (account.AccountNumber.Equals(fromAccountNumber))
                    {
                        fromAccount = account;
                    }
                    else if (account.AccountNumber.Equals(toAccountNumber))
                    {
                        toAccount = account;
                    }
                }
                if (fromAccount != null && toAccount != null && fromAccount.accountBalance >= amount)
                {
                    fromAccount.accountBalance -= amount;
                    toAccount.accountBalance += amount;
                    return fromAccount; // Return the updated from account
                }

                if (fromAccount.accountBalance < amount)
                {
                    fromAccount.accountBalance = -1; // Indicate insufficient funds
                    return fromAccount;
                }
                return null;
                // Transfer failed
            }*/

        /* public AccountHolderDetails DeleteAccount(int accountNumber)
           {
               for (int i = 0; i < accountHolderslist.Count; i++)
               {
                   if (accountHolderslist[i].AccountNumber.Equals(accountNumber))
                   {
                       var deletedAccount = accountHolderslist[i];
                       accountHolderslist.RemoveAt(i);
                       return deletedAccount;
                   }
               }
               return null; // Account not found
           }*/

        public List<AccountHolderDetails> ViewAllaccounts()
        {
            //   return accountHolderslist;
            return _dbContext.AccountHolderDetails.ToList();
        }

        public double ViewBalance(int accountNumber)
        {
            foreach (var account in _dbContext.AccountHolderDetails)
            {
                if (account.AccountNumber.Equals(accountNumber))
                {
                    return account.accountBalance;
                }
            }
            return -1;
        }
        public AccountHolderDetails AddAccountHolder(string name, double balance)
        {
            try
            {
                var newAccount = AccountHolderDetails.Create(name, balance);
                _dbContext.AccountHolderDetails.Add(newAccount);
                _dbContext.SaveChanges();
                return newAccount;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception(ex.InnerException?.Message);
            }
        }

        public AccountHolderDetails Deposit(int accountNumber, double amount)
        {
            try
            {
                var account = _dbContext.AccountHolderDetails
                .FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (account != null)
                {
                    account.accountBalance += amount;
                    _dbContext.SaveChanges();
                    return account;
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message);
            }
        }



        public AccountHolderDetails Withdraw(int accountNumber, double amount)
        {
            var account = _dbContext.AccountHolderDetails
            .FirstOrDefault(a => a.AccountNumber == accountNumber);
            if (account != null)
            {
                if (account.accountBalance >= amount)
                {
                    account.accountBalance -= amount;
                    _dbContext.SaveChanges();
                    return account;
                }
                else
                {
                    account.accountBalance = -1; // Indicate insufficient funds
                    return account;
                }
            }
            return null; // Account not found
        }



        public AccountHolderDetails TransferMoney(int fromAccountNumber, int toAccountNumber, double amount)
        {
            var fromAccount = _dbContext.AccountHolderDetails
                .FirstOrDefault(a => a.AccountNumber == fromAccountNumber);
            var toAccount = _dbContext.AccountHolderDetails
                .FirstOrDefault(a => a.AccountNumber == toAccountNumber);
            //if (fromAccount != null && toAccount != null)
            //     {
            if (fromAccount == null)
                throw new Exception("From Account not found");
            if (toAccount == null)
                throw new Exception("To Account not found");

            if (fromAccount.accountBalance >= amount)
            {
                fromAccount.accountBalance -= amount;
                toAccount.accountBalance += amount;
                _dbContext.SaveChanges();
                return fromAccount; // Return the updated from account
            }
            else
            {
                fromAccount.accountBalance = -1; // Indicate insufficient funds
                return fromAccount;
            }
            // }   
            // Transfer failed
        }




        public AccountHolderDetails DeleteAccount(int accountNumber)
        {
                var account = _dbContext.AccountHolderDetails
                .FirstOrDefault(a => a.AccountNumber == accountNumber);

                if (account != null)
                {
                    _dbContext.AccountHolderDetails.Remove(account);
                    _dbContext.SaveChanges();
                    return account;
                }
                // Account not found
            throw new Exception("Account not found");

        }
    }

    }

