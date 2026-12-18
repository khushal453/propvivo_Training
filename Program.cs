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