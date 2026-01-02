// See https://aka.ms/new-console-template for more information
using MethodSubmission;
//instantiate the class
MathClass math = new MathClass();
//prompt the user to input two numbers
Console.WriteLine("please input your first number: ");
//convert the user input to an integer
int inputOne = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("please input your second number, this is optional: ");
//not converintg here to int yet to allow for empty input

string inputTwo = Console.ReadLine();
//initializing result variable
int result;
//conditional statement to check if the second input is empty with the IsNullOrEmpty built in string method. If empty, call the AddNumbers method with only one parameter. If not empty, convert the second input to an integer and call the AddNumbers method with both parameters.
if (string.IsNullOrEmpty(inputTwo))
{
    result = math.AddNumbers(inputOne);
}
else
{
    int secondNumber = Convert.ToInt32(inputTwo);
    result = math.AddNumbers(inputOne, secondNumber);
}
    Console.WriteLine(result);
