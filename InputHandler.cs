using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

public class InputHandler
{
    public string Name { set; get; }
    private int StartX, StartY, CursorPosition = 0;
    public string inputValue = "";
    public Thread inputThread;
    public int max = 20;
    public int Max
    { 
        get
        {
            return max;
        }
        set
        {
            max = value;
        }
    }
    public Boolean isActive = false;
    public Boolean isActivated = false;
    public Boolean isFinished = false;
    public Boolean isPassword = false;
    public bool IsPassword { set { this.isPassword = value; } get { return this.isPassword; } }
    public Action Callback;
    Action escapeAction;
    public string Value
    {
        get
        {
            if (isPassword && !isFinished)
            {
                return new string('*', inputValue.Length);
            } else
            {
                return inputValue;
            }
        }
        set
        {
            inputValue = value;
        }
    }
    public InputHandler(string name)
    {
        Name = name;
    }
    public InputHandler(string name, int max)
    {
        Name = name;
        this.max = max;
    }
    public InputHandler(string name, bool isPassword, int max)
    {
        Name = name;
        this.isPassword = isPassword;
        this.max = max;
    }
    public InputHandler()
    {
        StartX = Console.CursorLeft;
        StartY = Console.CursorTop;
    }
    public InputHandler(int startX, int startY)
	{
        StartX = startX;
        StartY = startY;
    }
    public InputHandler(Action escapeAction)
    {
        this.escapeAction = escapeAction;
        StartX = Console.CursorLeft;
        StartY = Console.CursorTop;
    }

    public void ResetPosition (int startX, int startY)
    {
        StartX = startX;
        StartY = startY;
    }

    public void Activate ()
    {
        isActive = true;
        isActivated = true;
        Console.SetCursorPosition(StartX, StartY);
        InputControler();
    }

    public void ReRender (int startX, int startY)
    {
        StartX = startX;
        StartY = startY;
        Console.SetCursorPosition(StartX, StartY);
        Console.Write(Value);
        Console.SetCursorPosition(StartX + CursorPosition, StartY);
    }
    public void ReRender() 
    {
        Console.SetCursorPosition(StartX, StartY);
        Console.Write(Value);
        Console.SetCursorPosition(StartX + CursorPosition, StartY);
    }

    public void InputControler ()
    {
        /* put it in another thread because it won't block the screen monitor */
        inputThread = new Thread(ReadLine);
        inputThread.Start();
    }

    private void ReadLine ()
    {
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(true);
            
            if (key.Key == ConsoleKey.Escape)
            { // press ESC to leave the form
                if (escapeAction != null)
                {
                    escapeAction();
                    break;
                }
            }
            if (key.Key == ConsoleKey.Backspace && CursorPosition > 0)
            {
                // remove the char
                string RemainingValue = (CursorPosition < Value.Length ? Value.Substring(CursorPosition) : "") + " ";
                Value = Value.Remove(CursorPosition - 1, 1);
                CursorPosition--;
                Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
                Console.Write(RemainingValue);
                Console.SetCursorPosition(StartX + CursorPosition, StartY);

            }
            else if (key.Key == ConsoleKey.Delete && CursorPosition < Value.Length)
            {
                // remove the char
                Value = Value.Remove(CursorPosition, 1);

                // update
                Console.Write(Value.Substring(CursorPosition) + " ");
                Console.SetCursorPosition(Console.CursorLeft - Value.Substring(CursorPosition).Length - 1, Console.CursorTop);
            }
            else if (key.Key == ConsoleKey.LeftArrow && CursorPosition > 0)
            {
                // move the cursor to left
                CursorPosition--;
                Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
            }
            else if (key.Key == ConsoleKey.RightArrow && CursorPosition < Value.Length)
            {
                // move the cursor to left
                CursorPosition++;
                Console.SetCursorPosition(Console.CursorLeft + 1, Console.CursorTop);
            }
            else if (key.Key == ConsoleKey.Enter && inputValue != "")
            {  // if the user presses enter, call the callback function and end this input
                isFinished = true;
                isActive = false;
                if (Callback != null)
                {
                    Callback();
                }
                break;
            }
            else if (key.KeyChar != '\u0000' && !char.IsControl(key.KeyChar) && inputValue.Length <= max)
            {
                // insert the char
                inputValue = inputValue.Substring(0, CursorPosition) + key.KeyChar.ToString() + inputValue.Substring(CursorPosition);


                //Value.Insert(CursorPosition, key.KeyChar.ToString());
                Console.SetCursorPosition(StartX, StartY);
                Console.Write(Value);
                CursorPosition++;
                Console.SetCursorPosition(StartX + CursorPosition, StartY);

            }
            
        } while (!(key.Key == ConsoleKey.Enter && inputValue != ""));
    }

    public string GetInputValue ()
    {
        return Value;
    }
}
