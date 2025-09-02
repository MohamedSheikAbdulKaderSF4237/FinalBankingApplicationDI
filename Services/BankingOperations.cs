using BankingApplicationDI.Data;
using System.Diagnostics.Eventing.Reader;

namespace BankingApplicationDI.Services
{
    public class BankingOperations : IBankingoperations
    {
        public static List<AccountHolderDetails> accountHolderslist = new List<AccountHolderDetails>();

        public BankingOperations()
        {
            if (!accountHolderslist.Any())
            {

                accountHolderslist.Add(AccountHolderDetails.Create("Alice", 5000));
                accountHolderslist.Add(AccountHolderDetails.Create("Bob", 3000));
                accountHolderslist.Add(AccountHolderDetails.Create("Charlie", 7000));

            }
        }

            public List<AccountHolderDetails> ViewAllaccounts()
            {
                return accountHolderslist;
            }

            public double ViewBalance(int _accountNumber)
            {
                foreach (var account in accountHolderslist)
                {
                    if (account.AccountNumber == _accountNumber)
                    {
                        return account.accountBalance;
                    }
                }
                return -1;

            }

            public AccountHolderDetails AddAccountHolder(string name, double balance)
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
            }
            public AccountHolderDetails Deposit(int accountNumber, double amount)
            {
                foreach (var account in accountHolderslist)
                {
                    if (account.AccountNumber == accountNumber)
                    {
                        account.accountBalance += amount;
                        return account;
                    }
                }
                return null;
            }
            public AccountHolderDetails Withdraw(int accountNumber, double amount)
            {
                foreach (var account in accountHolderslist)
                {
                    if (account.AccountNumber == accountNumber)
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
            }
            public AccountHolderDetails TransferMoney(int fromAccountNumber, int toAccountNumber, double amount)
            {
                AccountHolderDetails fromAccount = null;
                AccountHolderDetails toAccount = null;
                foreach (var account in accountHolderslist)
                {
                    if (account.AccountNumber == fromAccountNumber)
                    {
                        fromAccount = account;
                    }
                    else if (account.AccountNumber == toAccountNumber)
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
            }
            public AccountHolderDetails DeleteAccount(int accountNumber)
            {
                for (int i = 0; i < accountHolderslist.Count; i++)
                {
                    if (accountHolderslist[i].AccountNumber == accountNumber)
                    {
                        var deletedAccount = accountHolderslist[i];
                        accountHolderslist.RemoveAt(i);
                        return deletedAccount;
                    }
                }
                return null; // Account not found
            }
        }
    }

