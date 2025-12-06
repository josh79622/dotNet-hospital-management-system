using System;
using System.Net.Mail;
using System.Net;
using System.Diagnostics;

public class Email
{
    private string smtpServer = "smtp.gmail.com";
    private int smtpPort = 587;
    private string smtpUsername = "chengentsai.netassignment@gmail.com";
    private string smtpPassword = "bgrz xzyj cmbc hpwc";
    private bool enableSsl = true;

    // Constructor to initialize the SMTP server and credentials
    public Email(string smtpServer, int smtpPort, string smtpUsername, string smtpPassword, bool enableSsl = true)
    {
        this.smtpServer = smtpServer;
        this.smtpPort = smtpPort;
        this.smtpUsername = smtpUsername;
        this.smtpPassword = smtpPassword;
        this.enableSsl = enableSsl;
    }

    public Email ()
    {

    }

    // Method to send email
    public void SendEmail(string from, string to, string subject, string body, bool isHtml = false)
    {
        try
        {
            // Create a new MailMessage object
            MailMessage mail = new MailMessage();

            // Set the sender's address
            mail.From = new MailAddress(from);

            // Set the recipient's address
            mail.To.Add(to);

            // Set the subject and body of the email
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = isHtml;  // Specify if the email body is HTML

            // Create an SmtpClient object
            SmtpClient smtp = new SmtpClient(smtpServer, smtpPort);

            // Set the credentials for SMTP authentication
            smtp.Credentials = new NetworkCredential(smtpUsername, smtpPassword);

            // Enable SSL for secure communication if specified
            smtp.EnableSsl = enableSsl;

            // Send the email
            smtp.Send(mail);

            Debug.WriteLine("Email sent successfully!");
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Debug.WriteLine("Error sending email: " + ex.Message);
        }
    }
}

