using System;

public class DoctorMenuPage : Pages
{
    MenuOption[] menuoptions;

    private Menu menu;
    public DoctorMenuPage(Member loginMember) : base(loginMember)
    {
        /* Set up the doctor menu*/
        menuoptions = new MenuOption[8]
        {
            new MenuOption
            {
                Name = "List doctor details",
                Callback = () => {
                    nextPage = new MemberDetailsPage(loginMember);
                    isActive = false;
                },
                isHovered = true,
            },
            new MenuOption
            {
                Name = "List patients",
                Callback = () => {
                    nextPage = new MyPatientsPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "List appointments",
                Callback = () => {
                    nextPage = new DoctorAppointmentsPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Check particular patient",
                Callback = () => {
                    nextPage = new CheckParticularPatientPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "List appointments with patient",
                Callback = () => {
                    nextPage = new ListAppointmentWithPatientPage(loginMember);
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
        Title = "Doctor Menu";
        menu = new Menu(menuoptions, Render);
    }

    public override void Render()
    {
        Console.CursorVisible = false;
        int boxAreaHeight = renderHeaderBox();

        string welcome = "Welcome, " + loginMember.name + "!";
        new Greet(welcome).greet();

        // render the munu
        menu.renderMenu();
    }
}
