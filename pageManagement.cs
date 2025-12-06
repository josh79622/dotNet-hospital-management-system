using System;
using System.Diagnostics;

public class PageManagement
{
	static Member loginMember;

    protected dynamic currentPage;
	public PageManagement()
	{
        // the enter page is login page
        currentPage = new LoginPage(loginMember);
    }

	public void Render ()
	{
        while (true)
        {
            // start to activate and render the current page
            currentPage.ActivatePage();
            currentPage.Render();

            while (true)
            { // while the current page is active, do not go to the next step
                if (!currentPage.isActive)
                {
                    Console.Clear();
                    break;
                }
                Thread.Sleep(100); // in case the while loop burns out the cpu
            }
            if (currentPage.isExit)
            { // if the variable isExit is true, just leave the while loop to exit
                break;
            }
            Console.Clear(); // clean up the previous page
            currentPage = currentPage.nextPage; // reset the current page

            Debug.WriteLine("Forcing garbage collection...");
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Debug.WriteLine("GC complete!!!");

        }
    }
}

public static class intEntensions
{
    public static bool IsEven(this int number)
    {
        return number % 2 == 0;
    }
}
