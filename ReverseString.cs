namespace My_Awesome_Program
{
    class ReverseString
    {
        static void Main(string[] args)
        {
            String str = "";
            String revStr = "";
            System.Console.WriteLine("Enter String: ");
            str = Console.ReadLine();
            str = str.ToLower();

            //using for loop
            for (int i = str.Length - 1; i > 0; i--)
            {
                revStr = revStr + str[i];
            }
            System.Console.WriteLine("Reverse String is: " + revStr);
            Console.ReadLine();


        }
    }
}