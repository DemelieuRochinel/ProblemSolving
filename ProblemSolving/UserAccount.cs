using System.Globalization;
using System.Threading.Channels;

namespace ProblemSolving
{
    public class UserAccount
    {
        private int NationalId { get; set; }
        private string FirstName { get; set; }
        private string LastName { get; set; }
        private DateTime DateOfBirth { get; set; }
        private decimal _Balance { get; set; } = 0;

        private  List<Transaction> transactions = new List<Transaction>();




    
        public void SetID()
        {
            Console.Write("please enter your Id number :");
            string userId = Console.ReadLine();
            NationalId = Convert.ToInt32(userId);

            if (NationalId == null)
            {
                Console.Write("please enter a valid natoinal Id:");
            }
            else
                Console.WriteLine("the Id is valid: " + NationalId);
        }
        public void SetFirstName()
        {
            try
            {
                Console.Write("Please enter you First Name: ");
                FirstName = Console.ReadLine();
                Console.WriteLine("the first name of your Account will be: " + FirstName);
            }

            catch(Exception ex) 
            {
                Console.WriteLine("Sorry Invalid Input "+ ex.Message );
            }
        }
        public void SetLastName()
        {
            try
            {
                Console.Write("Please enter last your name: ");
                LastName = Console.ReadLine();
                Console.WriteLine("and this will be your last name:" + LastName);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Sorry Invalid Input " + ex.Message);
            }
        }
        public void SetDate()
        {
            try
            {
                Console.Write("please enter you Birthday date(example: YYYY/MM/DD):  ");
                string UserInput = Console.ReadLine();

                var userDate = DateTime.TryParse(UserInput, out DateTime DateOfBirth);
                    Console.WriteLine("the user Birthdate is " + userDate);

            }catch(Exception ex)
            {
                Console.WriteLine("Heay this is not how is have to be : " + ex.Message);

            }
        }
        public int GetId()
        {
            return NationalId;
        }
        public string GetFirstName()
        {
            return FirstName;
        }
        public string GetLastName()
        {
            return LastName;
        }
    }

    }