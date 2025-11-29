
Console.WriteLine("welcome to islam carpent");
Console.WriteLine("enter number of small");
int nOfSmall=Convert.ToInt32(Console.ReadLine());
Console.WriteLine("enter number of large");
int nOfLarge = Convert.ToInt32(Console.ReadLine());
int amountoOfSmall = 25 * nOfSmall;
int amountoOfLarge = 35 * nOfLarge;
double taxesValue = .06 * (amountoOfSmall + amountoOfLarge);
Console.WriteLine($"amount of small ={amountoOfSmall}");
Console.WriteLine($"amount of large ={amountoOfLarge}");
Console.WriteLine($"6% taxes  ={taxesValue} ");
Console.WriteLine($"total ={taxesValue + amountoOfSmall+ amountoOfLarge} ");
Console.WriteLine("this ofer is available per 30 dayes ,thanks for every one");
