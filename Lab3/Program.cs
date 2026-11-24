using ClassLibrary1;
using static System.Console;
string testt = "weeell weeell";

WriteLine(testt.WordCount('e'));
WriteLine(testt.Invert());

int[] test = {3,4,5 };
string[] test2 = { "33", "33", "22" };
double[] test3 = { 3.1, 31.2, 5.3, 3.3 };
WriteLine(test.Countt(3));
WriteLine(test2.Countt("33"));
WriteLine(test3.Countt(3.3));
test2 = test2.Unique();
foreach (var item in test2)
{
    WriteLine(item);
}