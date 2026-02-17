
Console.WriteLine("Company Name [Version]");
Console.WriteLine("(c) Company Name.\n");

// Take User Profile Path
string User_Profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
while(true) {

    Console.Write($"{User_Profile}>");
    string Command = Console.ReadLine()!;
    if (!string.IsNullOrWhiteSpace(Command)) {

        // Here you can run your own custom code; for example, "Echo" is shown below.

        if (Command.Contains(' ')) {
            if (Command.StartsWith("echo"))
                Echo(Command);
        }
    }
}
void Echo(string Text) {
    Console.WriteLine(Text.Substring(Text.IndexOf(' ') + 1));
}
