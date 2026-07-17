namespace dotnetfandamentalDaryafteEtelaat.ConsoleApp95
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name , lastName , phoneNumber , codemeli , bankcard;
            Console.WriteLine("Hello");
            Console.WriteLine("please enter your name?");
            name = Console.ReadLine();
            Console.WriteLine("please enter your last name?");
            lastName = Console.ReadLine();
            Console.WriteLine("please enter your phonenumber?");
            phoneNumber = Console.ReadLine();
            Console.WriteLine("please enter your code meli?");
            codemeli =Console.ReadLine();
            Console.WriteLine("please enter your bankcard?");
            bankcard =Console.ReadLine();
            Console.WriteLine("well your name is " + name + " and your lastname is " + lastName + " your phone number is " + phoneNumber + "your code meli is " + codemeli + "your bank number is" + bankcard);

        }
    }
}
