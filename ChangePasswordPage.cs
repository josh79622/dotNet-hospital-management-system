using System;
using System.Data;
using System.Diagnostics;

public class ChangePasswordPage : Pages
{
    new InputHandler[] inputHandlers;
    private Form form;
    MemberDataHandler memberDataHandler = new MemberDataHandler();
    public ChangePasswordPage(Member loginMember) : base(loginMember)
	{
        Title = "Change Password";
        

        if (loginMember.name == "admin" && loginMember.password == "")
        {
            HintMessage = "Press any key to return to menu";
            ErrorMessage = "This admin account is not allowed to change password!";
        } else
        {
            HintMessage = "Press ESC to return to menu";
        }

        /* Set up the form */
        inputHandlers = new InputHandler[] {
            new InputHandler(GoBackToMenu) { Name = "Current Password", isPassword = true },
            new InputHandler(GoBackToMenu) { Name = "New Password", isPassword = true },
            new InputHandler(GoBackToMenu) { Name = "Confirm new Password", isPassword = true },
        };
        form = new Form(inputHandlers, ResetPassword);
    }

    public override void Render()
    {
        renderHeaderBox();
        
        if (!(loginMember.name == "admin" && loginMember.password == ""))
        {
            form.MakeAForm(currentWidth);
        } else
        {
            AddThreadForBackToMenu(); // So the user can go back to menu.
        }
        
    }

    void ResetPassword ()
    {
        if (inputHandlers[0].inputValue == loginMember.password)
        {// if the current password is correct.
            if (inputHandlers[1].inputValue == inputHandlers[2].inputValue)
            { //  if the new password confirm matches
                memberDataHandler.ChangePassword(loginMember, inputHandlers[1].inputValue);
                nextPage = new LoginPage(null);
                nextPage.HintMessage = "Password changed successfully!";
                isActive = false;
            } 
            else
            {
                nextPage = new ChangePasswordPage(loginMember);
                nextPage.ErrorMessage = "Wrong current password or wrong new password confirmation";
                isActive = false;
            }
        } 
        else
        {
            nextPage = new ChangePasswordPage(loginMember);
            nextPage.ErrorMessage = "Wrong current password or wrong new password confirmation";
            isActive = false;
        }
    }
}
