using System;

public class PatientMenu : Pages
{
    MenuOption[] menuoptions;

    private Menu menu;
	public PatientMenu(Member loginMember) : base(loginMember)
    {
        // set up the menu
        menuoptions = new MenuOption[7]
        {
            new MenuOption
            {
                Name = "List patient details",
                Callback = () => {
                    nextPage = new MemberDetailsPage(loginMember);
                    isActive = false;
                },
                isHovered = true,
            },
            new MenuOption
            {
                Name = "List my doctor details",
                Callback = () => {
                    nextPage = new MyDoctorDetailsPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "List all appointments",
                Callback = () => {
                    nextPage = new MyAppointmentsPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Book appointment",
                Callback = () => {
                    nextPage = new BookAppointmentPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Change password",
                Callback = () => {
                    nextPage = new ChangePasswordPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Exit to login",
                Callback = () => {
                    nextPage = new LoginPage(null);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Exit System",
                Callback = () => {
                    isExit = true;
                    isActive = false;
                },
                isHovered = false,
            },
        };
        Title = "Patient Menu";
        menu = new Menu(menuoptions, Render);
    }

    public override void Render()
    {
        Console.CursorVisible = false;
        int boxAreaHeight = renderHeaderBox();

        // print the welcome in the middle of the page
        string welcome = "Welcome, " + loginMember.name + "!";
        new Greet(welcome).greet();

        menu.renderMenu();
    }
}
