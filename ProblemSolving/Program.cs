// now let start the samll MVP
using System;

namespace ProblemSolving 
{
  
    internal class Program
    {

        public static void Main(string[] args)
        {

            Console.WriteLine("Please if you are a new user please Create you account First:");

            var account = new UserAccount();
            var tarnsac = new Transaction();
            account.SetFirstName();
            account.SetLastName();
            account.SetID();
            account.GetFirstName();
            account.GetLastName();
            account.GetId();
           var accountt =  account.Transac;
            Console.WriteLine();


           



        }
    }


}