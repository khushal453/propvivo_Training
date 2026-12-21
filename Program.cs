<<<<<<< HEAD
﻿    // Character c1= new Character();
    // Warrior w1= new Warrior();
    // Mage m1= new Mage ();


    // c1.Attack();
    // w1.Attack();
    // m1.Attack();
    // m1.Fly();

    // interface Iflyable {public void Fly ();}
    //  class Character
    //   {
    //     public virtual void Attack()
    //     {Console.WriteLine("Character attack");}
    //  }
    //  class Warrior : Character
    //  {
    //     public override void Attack()
    //    { Console.WriteLine ("Warrior Attack");}
     
    //  }
    //  class Mage:Character ,Iflyable
    //  {
    //         public override void Attack ()
    //       { Console.WriteLine (" Mage Attack");}
    //     public void Fly ()
    //    { Console.WriteLine("Mage can Fly" );}
    //  }
     
    // //
    // int[] marks = new int [4];
    // marks[0] = 60;
    // marks [1] = 70;
    // marks [2] = 80;
    // marks [3] =90;
     
    //  Console.WriteLine($" first student marks : { marks {0}}");
    //  Console.WriteLine ( $ "total student : marks {marks.length}");
    //  simplying the starting 5 lines 
    // int [] marks1 = new int [1,2,3,4];
    // Console.WriteLine($ first student marks : { marks1 [0]});
    // string [] days = { "monday" ,"tuesday" }
  
//  "   {
//         Console.Write($"{price},");
//     }
//         Console.WriteLine($" the highest price is : {prices[0]}");
// "
//  var cities = new List<string> {"jaipur", "delhi","mumbai"};
// Console.WriteLine($"Total cities : {cities.Count}") ;

// foreach ( string city in cities)
// {
//         Console.WriteLine($"-{city}");
// }
// cities.Add("surat");
// cities.Remove("delhi");

// dictories 
// var studentScores = new Dictionary<string, int>
// {
//     { " Aarav", 88},                                                                                                                                                                         
//     { "priya", 94},
//     { " Aarav", 88}
// };
// foreach ( var entry in studentScores)
// {
//     Console.WriteLine($"{entry.Key}: {entry.Value }");

// }

// // no duplication of keys are allowed 
// DEBUGGING IN C#
int tempCount = 10;
tempCount++;
Console.WriteLine ( "hello worls ");
=======
﻿  int attendance =78;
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

    

>>>>>>> 2c6b1fdbcff44e6a00295bf557c6d977e91dfb40
