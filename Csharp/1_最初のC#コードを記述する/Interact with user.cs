// ユーザーの名前を聞く
Console.WriteLine("What is your name?");
string name = Console.ReadLine();
// ユーザーの年齢を聞く
Console.WriteLine("How old are you?");
string age = Console.ReadLine();
// 名前と年齢の両方を入れたメッセージを表示する
Console.WriteLine(new string('-', 20));
Console.WriteLine($"Hello, {name}! You are {age} years old.");
Console.WriteLine(new string('-', 20));