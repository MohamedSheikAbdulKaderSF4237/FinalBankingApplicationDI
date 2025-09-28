using BankingApplicationDI.Services;
using Microsoft.AspNetCore.Mvc;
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
            _logger.LogInformation("{@Log}","Fetching all account details");
            // AddAccountHolders();
            return Ok(_bankingOperations.ViewAllaccounts());
        }

        [HttpGet("ViewBalance")]
        public ActionResult ViewBalance(int accountNumber)
        {
            
            
               var RequestMessage = "View Balance Request: "+accountNumber.ToString();
                
                var accountBalance = _bankingOperations.ViewBalance(accountNumber);
                if (accountBalance != -1)
                {
                var ResponseMessage = "View Balance Response: " + accountNumber.ToString();

                _logger.LogInformation("{@Log}", ResponseMessage);
                     return Ok(accountBalance);
                   
                }
                else
                {
                    _logger.LogError("{@Log}",RequestMessage);
                    return NotFound(new { message = "Account Number not found" });
                }
            
           /* catch (FormatException ex)
            {
                _logger.LogError("Error fetching account balance:{@Log}",accountNumber);
                return BadRequest(new { message = ex.Message });
            }*/
        }

        [HttpPost("add")]
        public ActionResult AddAccountHolder([FromBody] string name, double balance)
        {
            try
            {
                var ResponseMessage = "Add Account Holder Request: " + name + ", Initial Balance: " + balance.ToString();
                _logger.LogInformation("{@Log}", ResponseMessage);
                var account = _bankingOperations.AddAccountHolder(name, balance);
                return Ok(account);
            }
            catch (FormatException ex)
            {
                _logger.LogError("{@Log }", "Error adding account holder" + name.ToString());
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPut("deposit")]
        public ActionResult Deposit(int accountNumber, double amount)
        {
            var ResponseMessage="Deposit Request: "+accountNumber.ToString()+", Amount: "+amount.ToString();
            var account = _bankingOperations.Deposit(accountNumber, amount);
            if (account == null)
            {
               _logger.LogError("{@Log}", "Account Number not found");
                return NotFound(new { message = "Account Number not found" });
            }
            else
            {
                _logger.LogInformation("{@Log}", ResponseMessage);
                return Ok(account);
            }

        }
        [HttpPut("withdraw")]
        public ActionResult Withdraw(int accountNumber, double amount)
        {
            var ResponseMessage = "Withdraw Request: " + accountNumber.ToString() + ", Amount: " + amount.ToString();
            var account = _bankingOperations.Withdraw(accountNumber, amount);
            if (account == null)
            {
                _logger.LogError("{@Log}", "Account Number not found");
                return NotFound(new { message = "Account Number not found" });
            }
            else
            {
                if (account.accountBalance == -1)
                {
                    _logger.LogError("{@Log}", "Insufficient Balance");
                    return BadRequest(new { message = "Insufficient Balance" });
                }
                _logger.LogInformation("{@Log}", ResponseMessage);
                return Ok(account);
            }
        }

        [HttpPost("transfer")]
        public ActionResult TransferMoney(int fromAccount, int toAccount, double amount)
        {
                var account = _bankingOperations.TransferMoney(fromAccount, toAccount, amount);
                var ResponseMessage = "Transfer Money Request: From Account " + fromAccount.ToString() + " To Account " + toAccount.ToString() + ", Amount: " + amount.ToString();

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
                    _logger.LogError("{@Log}", "Insufficient Balance");
                    return BadRequest(new { message = "Insufficient Balance" });
                }
                _logger.LogInformation("{@Log}", ResponseMessage);
                return Ok(account);
            }
            catch (Exception ex)
            {
                _logger.LogError("{@Log}", "Error transferring money from account " + fromAccount.ToString() + " to account " + toAccount.ToString());
                return NotFound(new { message = ex.Message });
            }
          
        }

        [HttpDelete("delete")]
        public ActionResult DeleteAccount(int accountNumber)
        {
            var ResponseMessage = "Delete Account Request: " + accountNumber.ToString();
            var account = _bankingOperations.DeleteAccount(accountNumber);

            /*  if (account == null)
               {
                   return NotFound(new { message = "Account Number not found" });
               }
               return Ok(account);*/
            try
            {
                _logger.LogInformation("{@Log}", ResponseMessage);
                return Ok(account);
            }
            catch (Exception ex)
            {
                _logger.LogError("{@Log}", "Error deleting account: " + accountNumber.ToString());
                return NotFound(new { message = ex.Message });
            }

        }
    }
}

    