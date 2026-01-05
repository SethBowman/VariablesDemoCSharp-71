namespace VariablesDemoCSharp_71;

class Program
{
    static void Main(string[] args)
    {
        //this is a comment

        //type - name - value
        //variable names are cameCaseAnyOtherWord

        char middleInitial = 'S';
        
        //declaring a variable (creation of a variable)

        char letter;
        
        //initializing a variable (giving a value)

        letter = 'H';

        string ourClassName = "CSharp-71";

        int year = 2026;

        double average = 98.673;

        decimal accountBalance = 12387.45m;
        
        bool passwordCorrect = false;
        
        //string interpolation

        string ourMessage = $"Our class is called {ourClassName}";

        //take user input
        
        //ask the user for their name

        Console.WriteLine("Please give me your name:");
        
        //take the users name and store it into a variable
        
        string userName = Console.ReadLine();
        
        //respond to the user with their name

        Console.WriteLine($"Hello, {userName}!");
    }
}
