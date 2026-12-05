// Do While Loop
Console.WriteLine("Try to find the lucky number!");
int luckyNumber = 7;
int loopFlag = 0;
do
{
    Console.Write("Make a guess (between 1 and 10): ");
    string? guessText = Console.ReadLine();
    bool isValid = int.TryParse(guessText, out int guess);
    if (!isValid)
    {
        Console.WriteLine("Please enter a valid number.");
        continue;
    }
    else
    {
        loopFlag = guess;
    }
}
while (loopFlag != luckyNumber);
Console.WriteLine("You guessed the lucky number!");

// While Loop
while (loopFlag != luckyNumber)
{
    Console.Write("Enter password: ");
    string? password = Console.ReadLine();
    if (password == "secret")
    {
        Console.WriteLine("Access granted.");
        break;
    }
    else
    {
        Console.WriteLine("Incorrect password. Try again.");
    }
}