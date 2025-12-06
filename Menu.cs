using System;
using System.Diagnostics;
using System.Reflection;

public class Menu
{
    private MenuOption[] menuOptions;
    private Thread inputThread;
    private Action reRender;
    Action escapeAction;
    public Menu (MenuOption[] menuOptions, Action Render)
	{
        reRender = Render;
        this.menuOptions = menuOptions;
        inputThread = new Thread(Select);
        inputThread.Start();
    }

    public Menu(MenuOption[] menuOptions, Action Render, Action escapeAction)
    {
        reRender = Render;
        this.escapeAction = escapeAction;
        this.menuOptions = menuOptions;
        inputThread = new Thread(Select);
        inputThread.Start();
    }

    public void renderMenu ()
	{
        Console.SetCursorPosition(Console.CursorLeft, 14);
        int positionX = ((Console.WindowWidth - menuOptions[0].Name.Length) / 2) - 3;
        Debug.WriteLine("positionX: "+ positionX);
        int index = 0;
        foreach (var option in menuOptions)
		{
            Console.SetCursorPosition(positionX, Console.CursorTop);
            if (option.isHovered) {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("> {0}: {1}", index + 1, option.Name);
                Console.ForegroundColor = ConsoleColor.White;
            } else
            {
                Console.WriteLine("  {0}: {1}", index + 1, option.Name);
            }
                index++;
		}
	}

    // This method is for detecting what key the user presses
    private void Select()
    {
        ConsoleKeyInfo key;
        
        do
        {
            key = Console.ReadKey(true);
            Console.CursorVisible = false;
            if (key.Key == ConsoleKey.Escape)
            {
                if (escapeAction != null)
                { // If there is an escapeAction function, call it after pressing the ESC button
                    escapeAction();
                    break;
                }
            }

            int isHoveredIndex = Array.FindIndex(menuOptions, option => option.isHovered);
            if (key.Key == ConsoleKey.UpArrow)
            { // if the user presses the up button, change the hoverred menu option.
                int upIndex = isHoveredIndex - 1;
                if (upIndex >= 0)
                {
                    menuOptions[isHoveredIndex].isHovered = false;
                    menuOptions[upIndex].isHovered = true;
                    Console.Clear();
                    reRender();
                }
            }
            else if (key.Key == ConsoleKey.DownArrow)
            { // if the user presses the down button, change the hoverred menu option.
                int downIndex = isHoveredIndex + 1;
                if (downIndex < menuOptions.Length)
                {
                    menuOptions[isHoveredIndex].isHovered = false;
                    menuOptions[downIndex].isHovered = true;
                    Console.Clear();
                    reRender();
                }
            }
            else if (key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.RightArrow)
            { // if the user presses the Enter button or right button, then it means the user chooses this option
                Console.CursorVisible = true;
                if (menuOptions[isHoveredIndex].Callback != null)
                {
                    menuOptions[isHoveredIndex].Callback();
                }
                break;
            }
            Thread.Sleep(10);
        } while (true);
    }
}
