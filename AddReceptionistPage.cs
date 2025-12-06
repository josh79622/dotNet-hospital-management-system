using System;
using System.Diagnostics;

public class AddReceptionistPage : AddMemberPage
{
    private InputHandler[] inputHandlers;
    private Form form;
    bool isSubmitted = false;
    public AddReceptionistPage(Member loginMember) : base(loginMember)
    {
        Title = "Add Receptionist";
        HintMessage = "Press ESC to return to menu";
        role = LoginRole.Receptionist;

        /* Set up the form */
        inputHandlers = new InputHandler[] {
            new InputHandler(GoBackToMenu) { Name = "Full name" },
            new InputHandler(GoBackToMenu) { Name = "Email", Max = 40 },
            new InputHandler(GoBackToMenu) { Name = "Phone" },
            new InputHandler(GoBackToMenu) { Name = "Address", Max = 40 }
        };
        form = new Form(inputHandlers, Callback);
    }

    public override void Render()
    {
        int boxAreaHeight = renderHeaderBox();

        /* If submitted, do not render the form again */
        if (!isSubmitted)
        {
            form.MakeAForm(currentWidth);
        }
    }

    /* After finishing the form */
    public void Callback()
    {
        Debug.WriteLine("inputHandlers[2].inputValue: " + inputHandlers[2].inputValue);
        Debug.WriteLine("inputHandlers[2].inputValue.IndexOf('@'): " + inputHandlers[2].inputValue.IndexOf('@'));
        if (inputHandlers[1].inputValue.IndexOf('@') == -1)
        {
            nextPage = new AddReceptionistPage(loginMember);
            nextPage.ErrorMessage = "Wrong email format!";
            isActive = false;
        }
        else if (!inputHandlers[2].inputValue.All(char.IsDigit))
        {
            nextPage = new AddReceptionistPage(loginMember);
            nextPage.ErrorMessage = "Wrong phone format!";
            isActive = false;
        }
        else
        {
            // add new member to the system
            AddMember(inputHandlers);
            isSubmitted = true;
            Console.Clear();
            HintMessage = inputHandlers[0].inputValue + " added to the system!";
            HintMessage2 = "Press any key to return to menu";
            ErrorMessage = "";

            // allow users to press any key to back to menu
            AddThreadForBackToMenu();

            // render again for waiting for users pressing any key to back to menu
            Render();
        }
    }
}
