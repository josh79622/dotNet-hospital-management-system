using System;

public class ListAppointmentWithPatientPage : Pages
{
    private Form form;
    private InputHandler[] inputHandlers;
    MemberDataHandler memberDataHandler = new MemberDataHandler();
    AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();

    Member ParticularPatient;
    List<PatientAppointment> patientAppointments;

    string[] columns =
    {
        "Doctor", "Patient", "Description"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    public ListAppointmentWithPatientPage(Member loginMember) : base(loginMember)
    {
        Title = "Appointments With";
        HintMessage = "Press ESC to return to menu";
        table = new Table(columns);

        // set up a form to key ID
        inputHandlers = new InputHandler[] {
            new InputHandler(GoBackToMenu) { 
                Name = "Enter the ID of the patient you would like to view appointments for",
                Max = 9
            }
        };
        form = new Form(inputHandlers, Callback);
        form.ratioOfWidth = 0.1f;
    }

    private void Callback()
    {
        // check if the patient id is valid
        string patientId = inputHandlers[0].inputValue;
        ParticularPatient = memberDataHandler.GetPatientByID(patientId);
        if (ParticularPatient == null)
        { // if not, restart it
            nextPage = new ListAppointmentWithPatientPage(loginMember);
            nextPage.ErrorMessage = "Wrong patient ID!";
            isActive = false;
        }
        else
        { // if it is valid, get the patient's all appointments
            ErrorMessage = "";
            patientAppointments = appointmentDataHandler.GetAllAppointmentsByPatient(patientId);

            // put the appointments into the table data
            foreach (PatientAppointment appointment in patientAppointments)
            {
                datas.Add(new string[] { appointment.DoctorName, ParticularPatient.name, appointment.Description });
            }
            HintMessage = "Press any key to return to menu";
            Console.Clear();
            Render();
        }
    }

    public override void Render()
    {
        if (ParticularPatient != null)
        { // if the patient has found, show the info
            AddThreadForBackToMenu();
            Console.CursorVisible = false;
            renderHeaderBox();
            
            table.SetData(datas, "This patient doesn't have any appointment.");
            Console.WriteLine("ID of the patient: " + ParticularPatient.id);
            
            Console.WriteLine();
            table.MakeATable();
            table.renderTable();
        }
        else
        { // if not, show the form to key in patient id
            renderHeaderBox();
            form.MakeAForm(currentWidth);
        }
    }
}
