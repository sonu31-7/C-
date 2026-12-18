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
Console.Write("Enter your name: ");
string?name = Console.ReadLine();

Console.Write("Enter your birthyear: ");
int.TryParse(Console.ReadLine(), out int birthYear);

//String interpolation
Console.WriteLine($"Hi {name}, you are roughly {2026-birthYear} years old");