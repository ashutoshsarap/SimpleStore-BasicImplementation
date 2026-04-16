using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace SimpleStore.Dummies
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Implement your email sending logic here using an email service provider (e.g., SMTP, SendGrid, etc.)
            // For demonstration purposes, we'll just return a completed task.
            //Console.WriteLine($"Sending email to: {email}");
            //Console.WriteLine($"Subject: {subject}");
            //Console.WriteLine($"Message: {htmlMessage}");
            return Task.CompletedTask;
        }
    }
}
