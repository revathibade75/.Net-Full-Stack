
using System;
using System.Collections.Generic;
using System.Globalization;

class BankAccount
{
    // INSTANCE VARIABLES
    public long accountNumber;
    public string accountHolderName = "";
    public decimal balance;
    public string accountType = "";
    public int age;
    public char gender;
    public bool isActive;

    // STATIC VARIABLES
    public static string bankName = "ABC Bank";
    public static int totalAccounts = 0;
    public static int totalTransactions = 0;

    // CONSTANT AND READONLY FIELDS
    public const decimal MINIMUM_BALANCE = 500m;
    public const decimal MAXIMUM_WITHDRAWAL = 25000m;

    public readonly DateTime accountCreatedDate = DateTime.Now;

    private string accountPin = "";
    private bool isLocked = false;

    private List<string> transactions = new List<string>();

    // CREATE ACCOUNT METHOD
    public void CreateAccount()
    {
        Console.WriteLine("\n--- CREATE BANK ACCOUNT ---");

        accountNumber = ReadLong("Enter Account Number: ");

        while (!ValidateAccountNumber(accountNumber))
        {
            Console.WriteLine("Invalid or duplicate account number.");
            accountNumber = ReadLong("Enter another account number: ");
        }

        Console.Write("Enter Account Holder Name: ");
        accountHolderName = ReadText();

        age = ReadInt("Enter Age: ");

        Console.Write("Enter Gender (M/F): ");
        string genderInput = ReadText();
        gender = genderInput.Length > 0
            ? char.ToUpper(genderInput[0])
            : 'O';

        Console.WriteLine("\nSelect Account Type:");
        Console.WriteLine("1. Savings Account");
        Console.WriteLine("2. Current Account");
        Console.WriteLine("3. Salary Account");

        int choice = ReadInt("Enter your choice: ");

        switch (choice)
        {
            case 1:
                accountType = "Savings";
                break;

            case 2:
                accountType = "Current";
                break;

            case 3:
                accountType = "Salary";
                break;

            default:
                Console.WriteLine("Invalid choice! Savings Account selected.");
                accountType = "Savings";
                break;
        }

        balance = ReadDecimal("Enter Opening Balance: ");

        while (balance < MINIMUM_BALANCE)
        {
            Console.WriteLine("Minimum opening balance is Rs. 500.");
            balance = ReadDecimal("Enter Opening Balance: ");
        }

        accountPin = ReadText("Create a 4-digit PIN: ");

        while (accountPin.Length != 4 ||
               !int.TryParse(accountPin, out _))
        {
            accountPin = ReadText("Enter a valid 4-digit PIN: ");
        }

        isActive = true;
        totalAccounts++;

        Console.WriteLine("\nAccount Created Successfully!");
    }

    // DEPOSIT METHOD
    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
        }
        else
        {
            if (amount > 0)
            {
                decimal previousBalance = balance;

                UpdateBalance(ref balance, amount);

                AddTransaction("Deposit", amount, previousBalance);

                Console.WriteLine("Deposit Successful!");
                Console.WriteLine("Updated Balance: Rs. " + balance);
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }
    }

    // WITHDRAW METHOD
    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
        }
        else
        {
            if (amount > 0)
            {
                if (amount <= MAXIMUM_WITHDRAWAL)
                {
                    if (balance >= amount)
                    {
                        if (balance - amount >= MINIMUM_BALANCE)
                        {
                            decimal previousBalance = balance;

                            balance -= amount;

                            AddTransaction("Withdrawal", amount, previousBalance);

                            Console.WriteLine("Withdrawal Successful!");
                            Console.WriteLine("Remaining Balance: Rs. " + balance);
                        }
                        else
                        {
                            Console.WriteLine("Minimum balance of Rs. 500 must be maintained.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Insufficient Balance.");
                    }
                }
                else
                {
                    Console.WriteLine("Maximum withdrawal limit is Rs. 25000.");
                }
            }
            else
            {
                Console.WriteLine("Enter a valid withdrawal amount.");
            }
        }
    }

    // CHECK BALANCE METHOD
    public decimal CheckBalance()
    {
        return balance;
    }

    // DISPLAY ACCOUNT DETAILS
    public void DisplayAccountDetails()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("       BANK ACCOUNT DETAILS");
        Console.WriteLine("====================================");

        Console.WriteLine("Bank Name       : " + bankName);
        Console.WriteLine("Account Number  : " + accountNumber);
        Console.WriteLine("Account Holder  : " + accountHolderName);
        Console.WriteLine("Account Type    : " + accountType);
        Console.WriteLine("Age             : " + age);
        Console.WriteLine("Gender          : " + gender);
        Console.WriteLine("Balance         : Rs. " + balance);
        Console.WriteLine("Account Status  : " + (isActive ? "Active" : "Inactive"));
        Console.WriteLine("Customer Type   : " + GetCustomerCategory());
        Console.WriteLine("Created Date    : " + accountCreatedDate.ToShortDateString());

        Console.WriteLine("====================================");
    }

    // DISPLAY TRANSACTION HISTORY
    public void DisplayTransactions()
    {
        Console.WriteLine("\n--- TRANSACTION HISTORY ---");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available.");
        }
        else
        {
            foreach (string transaction in transactions)
            {
                Console.WriteLine(transaction);
            }
        }
    }

    // ADD TRANSACTION
    private void AddTransaction(
        string type,
        decimal amount,
        decimal previousBalance,
        bool countTransaction = true)
    {
        string id = Guid.NewGuid().ToString("N").Substring(0, 8);

        string details =
            "Transaction ID: " + id +
            " | Type: " + type +
            " | Amount: Rs. " + amount +
            " | Date: " + DateTime.Now +
            " | Previous Balance: Rs. " + previousBalance +
            " | Remaining Balance: Rs. " + balance;

        transactions.Add(details);

        if (countTransaction)
        {
            totalTransactions++;
        }
    }

    // CALCULATE INTEREST
    public decimal CalculateInterest()
    {
        decimal rate = accountType switch
        {
            "Savings" => 4.0m,
            "Current" => 0.0m,
            "Salary" => 3.5m,
            _ => 0.0m
        };

        decimal originalBalance = balance;

        decimal interest = CalculateAnnualInterest(balance, rate);

        Console.WriteLine("\nInterest Rate: " + rate + "%");
        Console.WriteLine("Interest Amount: Rs. " + interest);
        Console.WriteLine("Original Balance: Rs. " + originalBalance);

        decimal projectedBalance = balance;

        Console.WriteLine("\n--- FIVE YEAR BALANCE PROJECTION ---");

        for (int year = 1; year <= 5; year++)
        {
            projectedBalance += CalculateAnnualInterest(projectedBalance, rate);

            Console.WriteLine(
                "Year " + year + ": Rs. " + projectedBalance);
        }

        return interest;
    }

    // CUSTOMER CATEGORY
    public string GetCustomerCategory()
    {
        if (balance >= 100000)
        {
            return "Platinum";
        }
        else if (balance >= 50000)
        {
            return "Gold";
        }
        else if (balance >= 10000)
        {
            return "Silver";
        }
        else
        {
            return "Regular";
        }
    }

    // FUND TRANSFER
    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive || !receiver.isActive)
        {
            Console.WriteLine("Both accounts must be active.");
        }
        else if (amount <= 0)
        {
            Console.WriteLine("Invalid transfer amount.");
        }
        else if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else
        {
            decimal senderPrevious = balance;
            decimal receiverPrevious = receiver.balance;

            balance -= amount;
            receiver.balance += amount;

            AddTransaction(
                "Transfer to " + receiver.accountNumber,
                amount,
                senderPrevious,
                false);

            receiver.AddTransaction(
                "Transfer from " + accountNumber,
                amount,
                receiverPrevious,
                false);

            totalTransactions++;

            Console.WriteLine("Transfer Successful!");
            Console.WriteLine("Your Balance: Rs. " + balance);
        }
    }

    // PIN VERIFICATION
    public bool VerifyPin()
    {
        if (isLocked)
        {
            Console.WriteLine("Account Temporarily Locked.");
            return false;
        }

        int attempts = 0;

        while (attempts < 3)
        {
            Console.Write("Enter Account PIN: ");
            string enteredPin = ReadText();

            if (enteredPin == accountPin)
            {
                Console.WriteLine("PIN Verified Successfully!");
                break;
            }
            else
            {
                attempts++;
                Console.WriteLine("Incorrect PIN.");
            }
        }

        if (attempts == 3)
        {
            isLocked = true;
            Console.WriteLine("Account Temporarily Locked.");
            return false;
        }

        return true;
    }

    // STATIC METHODS

    public static void DisplayBankName()
    {
        Console.WriteLine("Welcome to " + bankName);
    }

    public static void DisplayBankStatistics()
    {
        Console.WriteLine("\n--- BANK STATISTICS ---");

        Console.WriteLine("Bank Name: " + bankName);
        Console.WriteLine("Total Accounts: " + totalAccounts);
        Console.WriteLine("Total Transactions: " + totalTransactions);
    }

    public static bool ValidateAccountNumber(long number)
    {
        if (number < 1000000000L || number > 9999999999L)
        {
            return false;
        }

        foreach (BankAccount account in Program.Accounts)
        {
            if (account.accountNumber == number)
            {
                return false;
            }
        }

        return true;
    }

    public static void DisplayMenu()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("      BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("====================================");

        Console.WriteLine("1. Create Bank Account");
        Console.WriteLine("2. Deposit Amount");
        Console.WriteLine("3. Withdraw Amount");
        Console.WriteLine("4. Check Balance");
        Console.WriteLine("5. Display Account Details");
        Console.WriteLine("6. Display Transaction History");
        Console.WriteLine("7. Calculate Interest");
        Console.WriteLine("8. Transfer Amount");
        Console.WriteLine("9. Display Bank Statistics");
        Console.WriteLine("10. Calculate Loan Details");
        Console.WriteLine("11. Demonstrate Console.Read()");
        Console.WriteLine("12. Exit");
    }

    // INPUT VALIDATION METHODS

    public static string ReadText(string message = "")
{
    Console.Write(message);
    return (Console.ReadLine() ?? "").Trim();
}

    public static int ReadInt(string message)
    {
        int value;

        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid input. Enter a valid number: ");
        }

        return value;
    }

    public static long ReadLong(string message)
    {
        long value;

        Console.Write(message);

        while (!long.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid number. Try again: ");
        }

        return value;
    }

    public static decimal ReadDecimal(string message)
    {
        decimal value;

        Console.Write(message);

        while (!decimal.TryParse(
            Console.ReadLine(),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out value))
        {
            Console.Write("Invalid amount. Try again: ");
        }

        return value;
    }
    public static void UpdateBalance(ref decimal balance, decimal amount)
{
    balance = balance + amount;
}
public static decimal CalculateAnnualInterest(decimal balance, decimal rate)
{
    decimal interest = balance * rate / 100m;

    return interest;
}
}

class Program
{
    public static List<BankAccount> Accounts =
        new List<BankAccount>();

    static void Main(string[] args)
    {
        BankAccount.DisplayBankName();

        Console.WriteLine("\nCreate at least two bank accounts.");

        while (Accounts.Count < 2)
        {
            CreateNewAccount();
        }

        // DEMONSTRATE INSTANCE AND STATIC VARIABLES

        Console.WriteLine("\n--- OBJECT DEMONSTRATION ---");

        Console.WriteLine(
            "First Account Holder: " + Accounts[0].accountHolderName);

        Console.WriteLine(
            "Second Account Holder: " + Accounts[1].accountHolderName);

        Console.WriteLine(
            "Shared Bank Name: " + BankAccount.bankName);

        Console.WriteLine(
            "Total Accounts: " + BankAccount.totalAccounts);

        int choice;

        // DO-WHILE LOOP
        do
        {
            BankAccount.DisplayMenu();

            choice = BankAccount.ReadInt("\nEnter your choice: ");

            switch (choice)
            {
                case 1:
                    CreateNewAccount();
                    break;

                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:

                    BankAccount selected = SelectAccount();

                    if (selected == null)
                    {
                        break;
                    }

                    if (!selected.VerifyPin())
                    {
                        break;
                    }

                    if (choice == 2)
                    {
                        int count = BankAccount.ReadInt(
                            "How many deposit amounts? ");

                        for (int i = 1; i <= count; i++)
                        {
                            decimal amount = BankAccount.ReadDecimal(
                                "Enter deposit amount: ");

                            // CONTINUE STATEMENT
                            if (amount <= 0)
                            {
                                Console.WriteLine("Invalid amount skipped.");
                                continue;
                            }

                            selected.Deposit(amount);
                        }
                    }
                    else if (choice == 3)
                    {
                        decimal amount = BankAccount.ReadDecimal(
                            "Enter withdrawal amount: ");

                        selected.Withdraw(amount);
                    }
                    else if (choice == 4)
                    {
                        Console.WriteLine(
                            "Available Balance: Rs. " +
                            selected.CheckBalance());
                    }
                    else if (choice == 5)
                    {
                        selected.DisplayAccountDetails();
                    }
                    else if (choice == 6)
                    {
                        selected.DisplayTransactions();
                    }
                    else if (choice == 7)
                    {
                        selected.CalculateInterest();
                    }
                    else if (choice == 8)
                    {
                        BankAccount receiver = SelectReceiver(selected);

                        if (receiver != null)
                        {
                            decimal amount = BankAccount.ReadDecimal(
                                "Enter transfer amount: ");

                            selected.TransferAmount(receiver, amount);
                        }
                    }

                    break;

                case 9:
                    BankAccount.DisplayBankStatistics();
                    break;

                case 10:
                    CalculateLoanDetails();
                    break;

                case 11:
                    DemonstrateConsoleRead();
                    break;

                case 12:
                    Console.WriteLine(
                        "Thank you for using ABC Bank!");

                    break;

                default:
                    Console.WriteLine("Invalid menu option.");
                    break;
            }

            if (choice != 12)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey(true);
                Console.Clear();
            }

        } while (choice != 12);
    }

    // CREATE NEW ACCOUNT
    static void CreateNewAccount()
    {
        BankAccount account = new BankAccount();

        account.CreateAccount();

        Accounts.Add(account);
    }

    // SELECT ACCOUNT
    static BankAccount SelectAccount()
    {
        Console.WriteLine("\n--- AVAILABLE ACCOUNTS ---");

        foreach (BankAccount account in Accounts)
        {
            Console.WriteLine(
                account.accountNumber + " - " +
                account.accountHolderName);
        }

        long number = BankAccount.ReadLong(
            "Enter Account Number: ");

        foreach (BankAccount account in Accounts)
        {
            if (account.accountNumber == number)
            {
                return account;
            }
        }

        Console.WriteLine("Account Not Found.");

        return null;
    }

    // SELECT RECEIVER ACCOUNT
    static BankAccount SelectReceiver(BankAccount sender)
    {
        Console.WriteLine("\n--- RECEIVER ACCOUNTS ---");

        foreach (BankAccount account in Accounts)
        {
            if (account != sender)
            {
                Console.WriteLine(
                    account.accountNumber + " - " +
                    account.accountHolderName);
            }
        }

        long number = BankAccount.ReadLong(
            "Enter Receiver Account Number: ");

        foreach (BankAccount account in Accounts)
        {
            if (account.accountNumber == number &&
                account != sender)
            {
                return account;
            }
        }

        Console.WriteLine("Receiver Account Not Found.");

        return null;
    }

    // PASS BY VALUE
    static decimal CalculateAnnualInterest(
        decimal balance,
        decimal rate)
    {
        decimal interest = balance * rate / 100m;

        return interest;
    }

    // REF PARAMETER
    static void UpdateBalance(
        ref decimal balance,
        decimal amount)
    {
        balance = balance + amount;
    }

    // OUT PARAMETER
    static void CalculateLoanDetails(
        decimal loanAmount,
        decimal rate,
        int years,
        out decimal totalInterest,
        out decimal totalRepayment,
        out decimal monthlyInstallment)
    {
        totalInterest =
            (loanAmount * rate * years) / 100m;

        totalRepayment =
            loanAmount + totalInterest;

        monthlyInstallment =
            totalRepayment / (years * 12m);
    }

    // LOAN DETAILS
    static void CalculateLoanDetails()
    {
        Console.WriteLine("\n--- LOAN CALCULATION ---");

        decimal loanAmount =
            BankAccount.ReadDecimal("Enter Loan Amount: ");

        decimal rate =
            BankAccount.ReadDecimal("Enter Annual Interest Rate: ");

        int years =
            BankAccount.ReadInt("Enter Loan Duration in Years: ");

        if (loanAmount <= 0 || rate < 0 || years <= 0)
        {
            Console.WriteLine("Invalid loan details.");
            return;
        }

        CalculateLoanDetails(
            loanAmount,
            rate,
            years,
            out decimal interest,
            out decimal repayment,
            out decimal monthly);

        Console.WriteLine("Total Interest: Rs. " + interest);

        Console.WriteLine("Total Repayment: Rs. " + repayment);

        Console.WriteLine("Monthly Installment: Rs. " + monthly);
    }

    // CONSOLE.READ DEMONSTRATION
    static void DemonstrateConsoleRead()
    {
        Console.Write("Enter one character: ");

        int value = Console.Read();

        Console.ReadLine();

        Console.WriteLine(
            "Integer value returned by Console.Read(): " + value);
    }
}
