using System;
using System.Data;

public class BookAppointment2Page : Pages
{
    private Member doctor;
    private InputHandler[] inputHandlers;
    private Form form;
    private bool isSubmitted = false;
    private AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();
    public BookAppointment2Page(Member loginMember, Member doctor) : base(loginMember)
	{
        Title = "Book Appointment";
        HintMessage = "You are booking a new appointment with " + doctor.name;
        HintMessage2 = "Press ESC to return to menu";
        this.doctor = doctor;

        /* Set up the form */
        inputHandlers = new InputHandler[] {
            new InputHandler(GoBackToMenu) { Name = "Description of the appointment" }
        };
        form = new Form(inputHandlers, () =>
        {
            AddAppointment(inputHandlers);
            HintMessage = "The appointment has been booked successfully! :)";
            HintMessage2 = "Press any key to return to menu";
            isSubmitted = true;
            Console.Clear();
            Render();
            AddThreadForBackToMenu();
        });
        form.ratioOfWidth = 0.1f;
    }

	public override void Render ()
	{
        renderHeaderBox();

        // if submitted, do not show the form
        if (!isSubmitted)
        {
            form.MakeAForm(currentWidth);
        }
    }

    public void AddAppointment(InputHandler[] inputHandlers)
    {
        string description = inputHandlers[0].inputValue;
        Appointment appointment = appointmentDataHandler.AddAppointment(
            loginMember,
            doctor,
            description
        );

        Thread emailThread = new Thread(() =>
        {
            Email emailSender = new Email();
            emailSender.SendEmail(
                from: "chengentsai.netassignment@gmail.com",
                to: loginMember.email,
                subject: "New Appointment!",
                body: "<h2>Welcome to .NET Hospital. Here is your appointment information:</h2><br/>" +
                "<p><span style=\"color:blue\">Patient Name:</span> " + loginMember.name + "<br/>" +
                "<span style=\"color:blue\">Doctor Name:</span> " + doctor.name + "<br/>" +
                "<span style=\"color:blue\">Description:</span> " + description + "<br/></p>",
                isHtml: true  // Set to true if the body contains HTML
            );
        });
        emailThread.Start();
    }
}
