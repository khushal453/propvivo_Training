  int attendance =78;
if(attendance >=75)
 {
    Console.WriteLine("eligible for exam");
 }
 else{
     Console.WriteLine("attendance shortage");
 }


// //Ternary shorthand
string status = (attendance >=75)? "pass" : "detained";
Console.WriteLine("you are" + status);


// string interpolation 
var name = "khushal";
Console.WriteLine($"HELLO WORLD{name}");
Console.WriteLine();



// FOR LOOP
for ( int i =1; i<=3; i++)
{
    Console.WriteLine($"Attempt{i}");
}
//while LOOP
var battery = 10;
while (battery > 0)
{
    Console.WriteLine($"your battery percentage is {battery}");
    battery--;
}
// FOR EACH LOOP 
string[]squads = {"quantum compilers"," star stark","binary marvels","vibranium"};

foreach(var squad in squads)
{
    Console.WriteLine(squad);
}
//console I/O
Console.WriteLine("ENTER YOUR NAME:");
string? name12 = Console.ReadLine();
Console.WriteLine("enter your birth year:");
int.TryParse(Console.ReadLine(), out int birthyear);

//string interpolation($"")
Console.WriteLine($"hi {name12},you are roughly {2026- birthyear} years old");

//after applying validation 
var attempt = 3;
start:
Console.Write("enter your name: ");
if (string.IsNullOrEmpty(name12))
{
    attempt--;
    if ( attempt == 0 )
    {
       goto attemptCompleted;

    }
    else
    {
        Console.WriteLine($"You have {attempt} attempt remain.");
    }
    goto start;
}
year:
Console.Write("enter your birth year(yyyy): ");
int.TryParse(Console.ReadLine(), out int birthyear1);

//string interpolation 
Console.WriteLine($"hi {name12}, you roughly {DateTime.Now.Year - birthyear1} years old");
attemptCompleted:
Console.WriteLine($"your all atempts are over please try after sometine. thankyou");

    

