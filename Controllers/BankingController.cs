using BankingApplicationDI.Data;
using Microsoft.AspNetCore.Mvc;
using BankingApplicationDI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
namespace BankingApplicationDI.Controllers
{
    [ApiController]
    // [Route("[controller]")]
    [Route("api/[controller]")]
    //[ApiExplorerSettings(IgnoreApi = true)]
    public class BankingController : ControllerBase
    {

        //Dependency Injection of IBankingOperations interface
        private readonly IBankingoperations _bankingOperations;
        private readonly ILogger<BankingController> _logger;

        public BankingController(IBankingoperations bankingOperations, ILogger<BankingController> logger)
        {
            _logger = logger;
            _bankingOperations = bankingOperations;
        }


        [HttpGet("ViewAllAccountDetails")]
        // [Route("ViewAllAccountDetails")]

        //[FromBody] AccountHolderDetails accountHolderDetails
        public ActionResult ViewAllaccountDetails()
        {
            _logger.LogInformation("Fetching all account details");
            // AddAccountHolders();
            return Ok(_bankingOperations.ViewAllaccounts());
        }

        [HttpGet("ViewBalance")]
        public ActionResult ViewBalance(int accountNumber)
        {
            try
            {
                _logger.LogInformation($"Fetching balance for account number: {accountNumber}");
                var accountBalance = _bankingOperations.ViewBalance(accountNumber);
                if (accountBalance != -1)
                {
                    return Ok(accountBalance);
                }
                else
                {
                    _logger.LogWarning($"Account number {accountNumber} not found");
                    return NotFound(new { message = "Account Number not found" });
                }
            }
            catch (FormatException ex)
            {
                _logger.LogError(ex, "Error fetching account balance:{AccountNumber}", accountNumber);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("add")]
        public ActionResult AddAccountHolder([FromBody] string name, double balance)
        {
            try
            {
                _logger.LogInformation($"Adding new account holder: {name} with initial balance: {balance}");
                var account = _bankingOperations.AddAccountHolder(name, balance);
                return Ok(account);
            }
            catch(FormatException ex)
            {
                _logger.LogError(ex, "Error adding account holder: {Name}", name);
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPut("deposit")]
        public ActionResult Deposit(int accountNumber, double amount)
        {
            var account = _bankingOperations.Deposit(accountNumber, amount);
            if (account == null)
            {
                return NotFound(new { message = "Account Number not found" });
            }
            else
            {
                return Ok(account);
            }

        }
        [HttpPut("withdraw")]
        public ActionResult Withdraw(int accountNumber, double amount)
        {
            var account = _bankingOperations.Withdraw(accountNumber, amount);
            if (account == null)
            {
                return NotFound(new { message = "Account Number not found" });
            }
            else
            {
                if (account.accountBalance == -1)
                {
                    return BadRequest(new { message = "Insufficient Balance" });
                }
                return Ok(account);
            }
        }

        [HttpPost("transfer")]
        public ActionResult TransferMoney(int fromAccount, int toAccount, double amount)
        {
                var account = _bankingOperations.TransferMoney(fromAccount, toAccount, amount);

            /* if (account == null)
             {
                 return NotFound(new { message = "Either from_Account Number or to_Account Number not found" });
             }
             else if (account.accountBalance == -1)
             {
                 return BadRequest(new { message = "Insufficient Balance" });
             }
             return Ok(account);  */
            try
            {
                if (account.accountBalance == -1)
                {
                    return BadRequest(new { message = "Insufficient Balance" });
                }
                return Ok(account);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
          
        }

        [HttpDelete("delete")]
        public ActionResult DeleteAccount(int accountNumber)
        {
            var account = _bankingOperations.DeleteAccount(accountNumber);

            /*  if (account == null)
               {
                   return NotFound(new { message = "Account Number not found" });
               }
               return Ok(account);*/
            try
            {
                return Ok(account);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
    }
}

    