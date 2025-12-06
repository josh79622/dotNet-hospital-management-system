using System;
using System.Diagnostics;

public class Pages
{
	protected int currentWidth;
	protected string SystemName = "DOTNET Hospital Management System";
    protected string Title = "";
    public bool isActive = false;
    public Pages nextPage;
    public bool isExit = false;

    public string HintMessage = "";
    public string HintMessage2 = "";
    public string ErrorMessage = "";
    //protected Boolean isFinished = false;
    protected Thread gobackThread;


    protected Member loginMember;
    public Pages(Member loginMember)
	{
        // almost every page needs the login member's info
        this.loginMember = loginMember;
    }

    public void ActivatePage ()
    {
        // To activate the current page
        isActive = true;
        currentWidth = Console.WindowWidth;
        Thread monitorTread = new Thread(MonitorConsoleWidth);
        monitorTread.IsBackground = true;
        monitorTread.Start();
    }

    public void DeactivatePage()
    {
        isActive = false;
    }

    protected int renderHeaderBox()
    {
        /* Calculate the position, width and length of the header box */
        int boxWidth = (int)Math.Floor(currentWidth * 0.90);
        int boxHeight = 9;
        int boxPositionX = (int)Math.Floor((currentWidth - boxWidth) * 0.5);
        int boxPositionY = 0;

        /* To render the header box */
        DrawBox box1 = new DrawBox(boxPositionX, boxPositionY, boxWidth, boxHeight); // using the DrawBox class
        int SystemNamePosition = (int)Math.Floor((currentWidth - SystemName.Length) * 0.5); // to put the system name in the middle
        int TitlePosition = (int)Math.Floor((currentWidth - Title.Length) * 0.5); // to put the page title in the middle
        box1.insertWords(SystemName, SystemNamePosition, 2);
        box1.addALine(4);
        box1.insertWords(Title, TitlePosition, 6);
        box1.print();

        if (HintMessage != "")
        { // print HintMessage
            int messagePositionX = (currentWidth - HintMessage.Length) / 2;
            messagePositionX = messagePositionX < 0 ? 0 : messagePositionX;
            Console.SetCursorPosition(messagePositionX, Console.CursorTop);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(HintMessage);
            Console.ForegroundColor = ConsoleColor.White;
        }

        if (HintMessage2 != "")
        { // print HintMessage2
            int messagePositionX = (currentWidth - HintMessage2.Length) / 2;
            messagePositionX = messagePositionX < 0 ? 0 : messagePositionX;
            Console.WriteLine();
            Console.SetCursorPosition(messagePositionX, Console.CursorTop);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(HintMessage2);
            Console.ForegroundColor = ConsoleColor.White;
        }

        if (ErrorMessage != "")
        { // print ErrorMessage
            int messagePositionX = (currentWidth - ErrorMessage.Length) / 2;
            messagePositionX = messagePositionX < 0 ? 0 : messagePositionX;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine();
            Console.SetCursorPosition(messagePositionX, Console.CursorTop);
            Console.WriteLine(ErrorMessage);
            Console.ForegroundColor = ConsoleColor.White;
        }
        return boxPositionY + boxHeight;
    }

    public virtual void Render ()
	{
    }


	public void MonitorConsoleWidth()
	{
		while (isActive)
		{
            
            // re-render the page every time the window width has been changed
            int width = Console.WindowWidth;
            if (width != currentWidth)
            {
                currentWidth = width;
                Console.Clear();
                Render();
            }
            

            
			Thread.Sleep(100);
		}
	}

    protected void ReadKeyToGoBack(Pages page)
    { // assign a page to go after the user presses any key
        Console.CursorVisible = false;
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(true);
            if (key != null)
            {
                nextPage = page;
                isActive = false;
                break;
            }
            Thread.Sleep (10);
        } while (true);
        Console.CursorVisible = true;
    }

    protected void AddThreadForBackTo (Pages page)
    { // add a thread to handle this, in case it blocks the rerendering
        if (gobackThread == null)
        {
            gobackThread = new Thread(() => ReadKeyToGoBack(page));
            gobackThread.Start();
        }
    }

    protected void AddThreadForBackToMenu ()
    { // add a thread to handle this, in case it blocks the rerendering
        if (gobackThread == null)
        {
            if (loginMember.role == LoginRole.Patient)
            { // assume patient going back to the patient menu
                gobackThread = new Thread(() => ReadKeyToGoBack(new PatientMenu(loginMember)));
                gobackThread.Start();
            }
            else if (loginMember.role == LoginRole.Doctor)
            { // assume doctor going back to the doctor menu
                gobackThread = new Thread(() => ReadKeyToGoBack(new DoctorMenuPage(loginMember)));
                gobackThread.Start();
            }
            else if (loginMember.role == LoginRole.Administrator)
            { // assume administrator going back to the admin menu
                gobackThread = new Thread(() => ReadKeyToGoBack(new AdministratorMenuPage(loginMember)));
                gobackThread.Start();
            }
            else if (loginMember.role == LoginRole.Receptionist)
            { // assume administrator going back to the admin menu
                gobackThread = new Thread(() => ReadKeyToGoBack(new ReceptionistMenuPage(loginMember)));
                gobackThread.Start();
            }
        }
    }

    public void GoBackToMenu()
    {
        if (loginMember.role == LoginRole.Patient)
        {
            nextPage = new PatientMenu(loginMember);
            isActive = false;
        }
        else if (loginMember.role == LoginRole.Doctor)
        {
            nextPage = new DoctorMenuPage(loginMember);
            isActive = false;
        }
        else if (loginMember.role == LoginRole.Administrator)
        {
            nextPage = new AdministratorMenuPage(loginMember);
            isActive = false;
        }
        else if (loginMember.role == LoginRole.Receptionist)
        {
            nextPage = new ReceptionistMenuPage(loginMember);
            isActive = false;
        }
    }

    ~Pages ()
    {
        Debug.WriteLine("CLEAN!!!");
        Debug.WriteLine("CLEAN!!!");
        Debug.WriteLine("CLEAN!!!");
    }
}
