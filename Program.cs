// int attendance = 78;
// if(attendance >= 75)
// {
//     Console.WriteLine("Enable for exam");
// }
// else{
//     Console.WriteLine("Attendance shortage");
// }

//Ternary shorthand
// string status = (attendance>=75)?"Pass":"Detained";
// Console.WriteLine("you are "+ status);

//String Interpolation($"")
// var name = "Sonu";
// Console.WriteLine($"Hello {name}");

//for loop
// for(int i =1;i<=3;i++){
//     Console.WriteLine($"Attempt {i}");
// }

//while
// var battery = 10;
// while(battery>0)
// {
//     Console.WriteLine($"Your battery percentage is {battery}");
//     battery--;
// }

//for reach
// string[] squads = {"Quantum compilers","Stark Stak", "Binary Marvels", "Vibranium Core"};
// foreach (var squad in squads){
//     Console.WriteLine(squad);
// }

//cONSOLE i/o
// Console.Write("Enter your name: ");
// string?name = Console.ReadLine();

// Console.Write("Enter your birthyear: ");
// int.TryParse(Console.ReadLine(), out int birthYear);

// //String interpolation
// Console.WriteLine($"Hi {name}, you are roughly {2026-birthYear} years old");

var attempt = 3;
start:
Console.WriteLine("Ente you name: ");
string? name = Console.ReadLine();
if(string.IsNullOrEmpty(name))
{
    attempt--;
    if(attempt == 0)
    {
        goto attemptCompleted;
    }
    else{
        Console.WriteLine($"You have {attempt} attempt remain.");
    }
    goto start;
}

year:
Console.Write("Enter your birthyear(yyyy): ");
int.TryParse(Console.ReadLine(), out int birthYear);

//Interpolation
Console.WriteLine($"Hey {name}, you are roughly {DateTime.Now.Year - birthYear} year");

attemptCompleted:
Console.WriteLine($"Your all attempts are over . please try again");