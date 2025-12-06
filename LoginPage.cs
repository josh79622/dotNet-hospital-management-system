using System;
using System.Diagnostics;

public class LoginPage:Pages
{
    private InputHandler IDInput;
    private InputHandler PasswordInput;

    private InputHandler[] inputHandlers;
    private Form form;

    public Member member;
    private MemberDataHandler memberDataHandler = new MemberDataHandler();

    public LoginPage(Member loginMember) : base(loginMember)
    {
        Title = "Login";

        inputHandlers = new InputHandler[] {
            new InputHandler() { Name = "ID", Max = 9 },
            new InputHandler() { Name = "Password", IsPassword = true}
        };
        form = new Form(inputHandlers, Callback);
    }

    public override void Render()
    {
        int boxAreaHeight = renderHeaderBox();

        /* To render the login form */

        form.MakeAForm(currentWidth);

    }

    public void Callback()
    {

        string id = inputHandlers[0].inputValue;
        string password = inputHandlers[1].inputValue;
        if (id == "admin" && password == "password")
        { // if this is the special id and password, log in as a administrator
            loginMember = new Member()
            {
                name = "admin",
                email = "",
                phone = "",
                address = "",
                role = LoginRole.Administrator,
                password = "",
                isActive = true
            };
            nextPage = new AdministratorMenuPage(loginMember);
        } 
        else if (memberDataHandler.isValid(id, password))
        { // if there is a member info matching what the user types
            loginMember = memberDataHandler.GetMemberByID(id);
            // Check the role and assign which menu they should go to
            if (loginMember.role == LoginRole.Patient)
            {
                nextPage = new PatientMenu(loginMember);
            } 
            else if (loginMember.role == LoginRole.Doctor)
            {
                nextPage = new DoctorMenuPage(loginMember);
            } 
            else if (loginMember.role == LoginRole.Administrator)
            {
                nextPage = new AdministratorMenuPage(loginMember);
            }
            else if (loginMember.role == LoginRole.Receptionist)
            {
                nextPage = new ReceptionistMenuPage(loginMember);
            }
        } else
        { // if they type incorrect id or password
            nextPage = new LoginPage(loginMember);
            nextPage.ErrorMessage = "Invalid!!"; 
        }
        isActive = false;
    }
}
