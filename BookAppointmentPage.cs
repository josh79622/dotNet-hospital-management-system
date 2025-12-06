using System;
using System.Diagnostics;
using System.Numerics;

public class BookAppointmentPage : Pages
{
	MemberDataHandler memberDataHandler = new MemberDataHandler();
    AppointmentDataHandler appointmentDataHandler = new AppointmentDataHandler();
    List<Member> doctors;
    MenuOption[] menuoptions;
    private Menu menu;
    Member bookedDoctor;
    public BookAppointmentPage(Member loginMember) : base(loginMember)
    {
        // to find if the patient has registerred with any doctor
        bookedDoctor = appointmentDataHandler.GetAppointmentDoctorByPatientId(loginMember.id);
        
        /* If there is no doctor linked to the patient, set up a menu for the patient to pick */
        if (bookedDoctor == null)
        {
            Title = "Book Appointment";
            HintMessage = "You are not regiestered with any doctor! Please choose which doctor you would like to register with.";
            HintMessage2 = "Press ESC to return to menu";
            
            // Get all doctors
            doctors = memberDataHandler.GetDoctors();
            menuoptions = new MenuOption[doctors.Count];

            // put all doctors into the menu options
            for (int i = 0; i < doctors.Count; i++)
            {
                Member doctor = doctors[i];
                menuoptions[i] = new MenuOption
                {
                    Name = doctor.name,
                    Callback = () =>
                    {
                        nextPage = new BookAppointment2Page(loginMember, doctor);
                        isActive = false;
                    },
                    isHovered = (i == 0),
                };
            }
            menu = new Menu(menuoptions, Render, GoBackToMenu);
        }
    }

    public override void Render ()
	{
        // if there is no doctor linked to the patient yet, shoe the menu
        // else, go to the next page
        if (bookedDoctor == null)
        {
            Console.CursorVisible = false;
            renderHeaderBox();

            menu.renderMenu();
        } else
        {
            nextPage = new BookAppointment2Page(loginMember, bookedDoctor);
            isActive = false;
        }
        

    }
}