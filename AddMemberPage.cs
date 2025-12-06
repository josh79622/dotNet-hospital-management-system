using System;

public class AddMemberPage:Pages
{
    protected string role;

    MemberDataHandler memberDataHandler = new MemberDataHandler();

    public AddMemberPage(Member loginMember) : base(loginMember)
    {
	}

    protected void AddMemberForm ()
    {
    }

    public void AddMember (InputHandler[] inputHandlers)
    {
        Member member = memberDataHandler.AddMember(
            inputHandlers[0].inputValue,
            inputHandlers[1].inputValue,
            inputHandlers[2].inputValue,
            inputHandlers[3].inputValue,
            role,
            true
        );

        Thread emailThread = new Thread(() =>
        {
            Email emailSender = new Email();
            emailSender.SendEmail(
                from: "chengentsai.netassignment@gmail.com",
                to: member.email,
                subject: "Welcom! " + member.name,
                body: "<h2>Welcome to .NET Hospital. Here is your member information:</h2><br/>" +
                "<p><span style=\"color:blue\">ID:</span> " + member.id + "<br/>" +
                "<span style=\"color:blue\">Name:</span> " + member.name + "<br/>" +
                "<span style=\"color:blue\">Phone Number:</span> " + member.phone + "<br/>" +
                "<span style=\"color:blue\">Email:</span> " + member.id + "<br/>" +
                "<span style=\"color:blue\">Address:</span> " + member.address + "<br/>" +
                "<span style=\"color:blue\">Role:</span> " + member.role + "<br/>" +
                "<span style=\"color:blue\">Default Password:</span> " + member.password + "<br/>" +
                "<h3 color=\"red\"><b>Please change your password after your first login!</b></h3></p>",
                isHtml: true  // Set to true if the body contains HTML
            );
        });
        emailThread.Start();
    }
}
