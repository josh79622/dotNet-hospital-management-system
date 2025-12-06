using System;

public class AdministratorMenuPage : Pages
{
    MenuOption[] menuoptions;

    private Menu menu;
    public AdministratorMenuPage(Member loginMember) : base(loginMember)
    {
        /* Set up the menu */
        menuoptions = new MenuOption[10]
        {
            new MenuOption
            {
                Name = "List all doctors",
                Callback = () => {
                    nextPage = new ListAllDoctorsPage(loginMember);
                    isActive = false;
                },
                isHovered = true,
            },
            new MenuOption
            {
                Name = "Check doctor details",
                Callback = () => {
                    nextPage = new CheckDoctorDetailsPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "List all patients",
                Callback = () => {
                    nextPage = new ListAllPatientsPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Check patient details",
                Callback = () => {
                    nextPage = new CheckParticularPatientPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Add doctor",
                Callback = () => {
                    nextPage = new AddDoctorPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Add patient",
                Callback = () => {
                    nextPage = new AddPatientPage(loginMember);
                    isActive = false;
                },
                isHovered = false,
            },
            new MenuOption
            {
                Name = "Add receptionist",
                Callback = () => {
                    nextPage = new AddReceptionistPage(loginMember);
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
        Title = "Administrator Menu";
        menu = new Menu(menuoptions, Render);
    }

    public override void Render()
    {
        Console.CursorVisible = false;
        int boxAreaHeight = renderHeaderBox();

        string welcome = "Welcome, " + loginMember?.name + "!";
        new Greet(welcome).greet();

        menu.renderMenu();
    }
}
