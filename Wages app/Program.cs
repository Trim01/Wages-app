namespace Wages_app
{
    public class Program
    {
        //Global variables
        //Constant
        public const decimal PAYRATE = 22.0m;
        static readonly IReadOnlyCollection<decimal> TAXRATE = new List<decimal> { 0.075m, 0.08m }.AsReadOnly();
        public static readonly int bonus = 5, BONUSCONDITION = 30;


        static void Main(string[] args)
        {
            //display app title screen
            Console.WriteLine("____    __    ____  ___       _______  _______     _______.        ___      .______   .______   \r\n\\   \\  /  \\  /   / /   \\     /  _____||   ____|   /       |       /   \\     |   _  \\  |   _  \\  \r\n \\   \\/    \\/   / /  ^  \\   |  |  __  |  |__     |   (----`      /  ^  \\    |  |_)  | |  |_)  | \r\n  \\            / /  /_\\  \\  |  | |_ | |   __|     \\   \\         /  /_\\  \\   |   ___/  |   ___/  \r\n   \\    /\\    / /  _____  \\ |  |__| | |  |____.----)   |       /  _____  \\  |  |      |  |      \r\n    \\__/  \\__/ /__/     \\__\\ \\______| |_______|_______/       /__/     \\__\\ | _|      | _|      \r\n                                                                                                \r\n");

            Console.WriteLine("\n\nThis program helps the landscaping team ,amger quickly and accurately " ;

        }
    }
}
