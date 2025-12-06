using System;

public class CheckDoctorDetailsPage : Pages
{
    private Form form;
    private InputHandler[] inputHandlers;
    MemberDataHandler memberDataHandler = new MemberDataHandler();
    Member doctor;

    /* Set up the header of the table */
    string[] columns =
    {
        "Name", "Email Address", "Phone", "Address"
    };
    Table table;

    List<string[]> datas = new List<string[]>();
    public CheckDoctorDetailsPage(Member loginMember) : base(loginMember)
    {
        Title = "Doctor Details";
        HintMessage = "Press ESC to return to menu";
        table = new Table(columns);

        /* Set up the form */
        inputHandlers = new InputHandler[] {
            new InputHandler(GoBackToMenu) {
                Name = "Enter the ID of the doctor whose details you want to check",
                Max = 9
            }
        };
        form = new Form(inputHandlers, Callback);
        form.ratioOfWidth = 0.1f;
    }

    private void Callback()
    {
        string doctorId = inputHandlers[0].inputValue;
        doctor = memberDataHandler.GetDoctorById(doctorId);
        if (doctor == null)
        { // re-type for searching the correct doctor
            nextPage = new CheckDoctorDetailsPage(loginMember);
            nextPage.ErrorMessage = "Wrong patient ID!";
            isActive = false;
        }
        else
        { // put the doctor's info into the table
            datas.Add(new string[] { doctor.name, doctor.email, doctor.phone, doctor.address });
            HintMessage = "Press any key to return to menu";
            ErrorMessage = "";
            Console.Clear();
            Render();
        }
    }

    public override void Render()
    {
        if (doctor != null)
        { // if the doctor has found, show its info
            AddThreadForBackToMenu();
            Console.CursorVisible = false;
            renderHeaderBox();

            table.SetData(datas);
            Console.WriteLine("ID of the patient: " + doctor.id);
            Console.WriteLine();
            Console.WriteLine("Details for " + doctor.name);
            Console.WriteLine();
            table.MakeATable();
            table.renderTable();
        }
        else
        { // if not, show the form
            renderHeaderBox();
            form.MakeAForm(currentWidth);
        }
    }
}
