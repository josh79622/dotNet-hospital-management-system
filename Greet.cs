using System;

public class Greet
{
	string message;
	public Greet(string value)
	{
        message = value;
    }

	public void greet()
    {
        int messagePositionX = (Console.WindowWidth - message.Length) / 2;
        messagePositionX = messagePositionX < 0 ? 0 : messagePositionX;
        Console.SetCursorPosition(messagePositionX, Console.CursorTop);
        Console.ForegroundColor = ConsoleColor.Green;
        HiddenTypeBox<string> stringHiddenTypeBox = new HiddenTypeBox<string>(message);
        Console.WriteLine(stringHiddenTypeBox.GetValue());
        Console.ForegroundColor = ConsoleColor.White;
    }
}

public class HiddenTypeBox<T>
{
    private T value;
    public HiddenTypeBox(T value)
    {
        this.value = value;
    }
    public T GetValue()
    {
        return value;
    }
}