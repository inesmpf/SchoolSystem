namespace SchoolSystem.Helpers
{
    public interface IMailHelper
    {
        /// <summary>
        /// Sends an email
        /// </summary>
        /// <param name="to">Recipient email address</param>
        /// <param name="subject">Email subject</param>
        /// <param name="body">Email body</param>
        /// <returns>The email sending response</returns>
        Response SendEmail(string to, string subject, string body);
    }
}