using System;

public class CheckParticularPatientPage : Pages
{
    private Form form;
    private InputHandler[] inputHandlers;
    MemberDataHandler memberDataHandler = new MemberDataHandler();
    Member ParticularPatient;

    // Table header
    string[] columns =
    {
        "Patient", "Doctor", "Email Address", "Phone", "Address"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    public CheckParticularPatientPage(Member loginMember) : base (loginMember)
	{
		Title = "Check Patient Details";
        HintMessage = "Press ESC to return to menu";
        table = new Table(columns);

        /* Set up the form*/
        inputHandlers = new InputHandler[] {
            new InputHandler(GoBackToMenu) { 
                Name = "Enter the ID of the patient to check",
                Max = 9
            }
        };
        form = new Form(inputHandlers, Callback);
        form.ratioOfWidth = 0.1f;
    }

    private void Callback ()
    {
        string patientId = inputHandlers[0].inputValue;
        ParticularPatient = memberDataHandler.GetPatientByID(patientId);
        if (ParticularPatient == null)
        { // re-type for searching the correct patient
            nextPage = new CheckParticularPatientPage(loginMember);
            nextPage.ErrorMessage = "Wrong patient ID!";
            isActive = false;
        }
        else
        { // put the patient's info into the table
            AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();
            Member doctor = appointmentDataHandler.GetAppointmentDoctorByPatientId(ParticularPatient.id);
            datas.Add(new string[] { ParticularPatient.name, doctor?.name ?? "", ParticularPatient.email, ParticularPatient.phone, ParticularPatient.address });
            HintMessage = "Press any key to return to menu";
            ErrorMessage = "";
            Console.Clear();
            Render();
        }
    }

    public override void Render()
    {
        if (ParticularPatient != null)
        { // if the patient has found, show its info
            AddThreadForBackToMenu();
            Console.CursorVisible = false;
            renderHeaderBox();

            table.SetData(datas);
            Console.WriteLine("ID of the patient: "+ ParticularPatient.id);
            Console.WriteLine();
            Console.WriteLine("Details for " + ParticularPatient.name);
            Console.WriteLine();
            table.MakeATable();
            table.renderTable();
        } else
        { // if not, show the form
            renderHeaderBox();
            form.MakeAForm(currentWidth);
        }
    }
}
