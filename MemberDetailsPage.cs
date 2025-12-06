using System;

public class MemberDetailsPage : Pages
{
	public MemberDetailsPage(Member loginMember) : base(loginMember)
    {
        Title = "My Details";
        HintMessage = "Press any key to return to menu";
        
    }

    public override void Render()
    {
        AddThreadForBackToMenu();

        Console.CursorVisible = false;
        renderHeaderBox();

        Console.WriteLine();
        string title = loginMember.name + "'s Details";
        int titlePositionX = (currentWidth - title.Length) / 2;
        Console.SetCursorPosition(titlePositionX, Console.CursorTop);
        Console.WriteLine(title);
        Console.WriteLine();
        string line = "----------------------------------------------------";
        int linePositionX = (currentWidth - line.Length) / 2;
        Console.SetCursorPosition(linePositionX, Console.CursorTop);
        Console.WriteLine(line);
        Console.WriteLine();
        int namePositionX = titlePositionX - 3;
        Console.SetCursorPosition(namePositionX, Console.CursorTop);
        Console.WriteLine(loginMember.role + " ID: " + loginMember.id);
        Console.WriteLine();
        Console.SetCursorPosition(namePositionX, Console.CursorTop);
        Console.WriteLine("Full Name: " + loginMember.name);
        Console.WriteLine();
        Console.SetCursorPosition(namePositionX, Console.CursorTop);
        Console.WriteLine("Address: " + loginMember.address);
        Console.WriteLine();
        Console.SetCursorPosition(namePositionX, Console.CursorTop);
        Console.WriteLine("Email: " + loginMember.email);
        Console.WriteLine();
        Console.SetCursorPosition(namePositionX, Console.CursorTop);
        Console.WriteLine("Phone: " + loginMember.phone);
    }
}
