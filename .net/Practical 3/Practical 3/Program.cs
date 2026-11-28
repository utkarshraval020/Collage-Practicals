using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Expense_Tracking_Module
{
    class Expense
    {
        public int ExpenseID;
        public string Category;
        public double Amount;
        public string PaymentMode;
        public DateTime ExpenseDate;

        public bool AddExpense(List<Expense> expenses)
        {
            try
            {
                Console.WriteLine("\n========== Enter Expense Details ==========");
                Console.Write("Expense ID : ");
                ExpenseID = Convert.ToInt32(Console.ReadLine());

                // Check duplicate Expense ID
                foreach (Expense item in expenses)
                {
                    if (item.ExpenseID == ExpenseID)
                    {
                        throw new Exception("Expense ID already exists.");
                    }
                }

                Console.Write("Category : ");
                Category = Console.ReadLine();

                Console.Write("Amount : ");
                Amount = Convert.ToDouble(Console.ReadLine());

                if (Amount < 0)
                {
                    throw new Exception("Amount cannot be negative.");
                }

                Console.Write("Payment Mode\n(UPI/Cash/Cards) : ");
                PaymentMode = Console.ReadLine();

                ExpenseDate = DateTime.Now;

                Console.WriteLine("\nExpense Added Successfully.");
                return true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid Input! Please enter numeric values.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public void DisplayExpense()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Expense ID : " + ExpenseID);
            Console.WriteLine("Category : " + Category);
            Console.WriteLine("Amount : " + Amount);
            Console.WriteLine("Payment Mode : " + PaymentMode);
            Console.WriteLine("Expense Date : " + ExpenseDate);
            Console.WriteLine("----------------------------------------");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;
            List<Expense> expenses = new List<Expense>();

            while (true)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine(" EXPENSE TRACKING MODULE");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Enter New Expense");
                Console.WriteLine("2. Display All Expenses");
                Console.WriteLine("3. Display Total Expense");
                Console.WriteLine("4. Exit");
                Console.Write("Enter Your Choice : ");

                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Expense e = new Expense();
                            if (e.AddExpense(expenses))
                            {
                                expenses.Add(e);
                            }
                            break;

                        case 2:
                            Console.WriteLine("\n========== Expense Records ==========");
                            if (expenses.Count == 0)
                            {
                                Console.WriteLine("No Expense Found.");
                            }
                            else
                            {
                                foreach (Expense item in expenses)
                                {
                                    item.DisplayExpense();
                                }
                            }
                            break;

                        case 3:
                            if (expenses.Count == 0)
                            {
                                Console.WriteLine("\nNo Expense Found.");
                            }
                            else
                            {
                                double total = 0;

                                foreach (Expense item in expenses)
                                {
                                    total += item.Amount;
                                }

                                Console.WriteLine("----------------------------------------");
                                Console.WriteLine("Total Expense : " + total);
                                Console.WriteLine("----------------------------------------");
                            }
                            break;

                        case 4:
                            Console.WriteLine("\nThank You!");
                            return;

                        default:
                            Console.WriteLine("Invalid Choice.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid menu choice.");
                }
            }
        }
    }
}