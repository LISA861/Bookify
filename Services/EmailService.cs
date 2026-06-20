namespace Bookify.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IConfiguration config,
            ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        // =====================================================
        // BOOKING CONFIRMATION
        // =====================================================
        public async Task SendBookingConfirmationAsync(
            string toEmail,
            string customerName,
            string businessName,
            string serviceName,
            string date,
            string time,
            decimal amount,
            string reference)
        {
            string subject = $"Booking Confirmed — {serviceName} at {businessName}";

            string body = $"""
                <div style="font-family: sans-serif; max-width: 600px; margin: auto;">
                    <h2 style="color: #6f42c1;"><i class="bi bi-check-circle-fill icon-green"></i> Booking Confirmed!</h2>
                    <p>Hi {customerName},</p>
                    <p>Your appointment has been confirmed. Here are your details:</p>
                    <table style="width:100%; border-collapse:collapse;">
                        <tr>
                            <td style="padding:8px; border-bottom:1px solid #eee; color:#888;">Business</td>
                            <td style="padding:8px; border-bottom:1px solid #eee; font-weight:bold;">{businessName}</td>
                        </tr>
                        <tr>
                            <td style="padding:8px; border-bottom:1px solid #eee; color:#888;">Service</td>
                            <td style="padding:8px; border-bottom:1px solid #eee; font-weight:bold;">{serviceName}</td>
                        </tr>
                        <tr>
                            <td style="padding:8px; border-bottom:1px solid #eee; color:#888;">Date</td>
                            <td style="padding:8px; border-bottom:1px solid #eee; font-weight:bold;">{date}</td>
                        </tr>
                        <tr>
                            <td style="padding:8px; border-bottom:1px solid #eee; color:#888;">Time</td>
                            <td style="padding:8px; border-bottom:1px solid #eee; font-weight:bold;">{time}</td>
                        </tr>
                        <tr>
                            <td style="padding:8px; border-bottom:1px solid #eee; color:#888;">Amount Paid</td>
                            <td style="padding:8px; border-bottom:1px solid #eee; font-weight:bold;">₦{amount:F2}</td>
                        </tr>
                        <tr>
                            <td style="padding:8px; color:#888;">Reference</td>
                            <td style="padding:8px; font-weight:bold; color:#6f42c1;">{reference}</td>
                        </tr>
                    </table>
                    <p style="margin-top:24px; color:#888; font-size:13px;">
                        Thank you for using Bookify.
                    </p>
                </div>
            """;

            await SendAsync(toEmail, subject, body);
        }

        // =====================================================
        // APPOINTMENT CANCELLED
        // =====================================================
        public async Task SendCancellationEmailAsync(
            string toEmail,
            string customerName,
            string businessName,
            string serviceName,
            string date)
        {
            string subject = $"Appointment Cancelled — {serviceName}";

            string body = $"""
                <div style="font-family: sans-serif; max-width: 600px; margin: auto;">
                    <h2 style="color: #dc3545;"><i class="bi bi-x-circle-fill icon-red"></i> Appointment Cancelled</h2>
                    <p>Hi {customerName},</p>
                    <p>Your appointment for <strong>{serviceName}</strong> at 
                       <strong>{businessName}</strong> on <strong>{date}</strong> 
                       has been cancelled.</p>
                    <p>You can rebook anytime on Bookify.</p>
                    <p style="margin-top:24px; color:#888; font-size:13px;">
                        Thank you for using Bookify.
                    </p>
                </div>
            """;

            await SendAsync(toEmail, subject, body);
        }

        // =====================================================
        // APPOINTMENT REMINDER
        // =====================================================
        public async Task SendReminderEmailAsync(
            string toEmail,
            string customerName,
            string businessName,
            string serviceName,
            string date,
            string time)
        {
            string subject = $"Reminder: {serviceName} Tomorrow at {businessName}";

            string body = $"""
                <div style="font-family: sans-serif; max-width: 600px; margin: auto;">
                    <h2 style="color: #6f42c1;"><i class="bi bi-clock"></i> Appointment Reminder</h2>
                    <p>Hi {customerName},</p>
                    <p>This is a reminder for your upcoming appointment:</p>
                    <p>
                        <strong>{serviceName}</strong> at <strong>{businessName}</strong><br/>
                        <i class="bi bi-calendar3 icon-purple icon-purple"></i> {date} &nbsp; <i class="bi bi-alarm-fill icon-blue"></i> {time}
                    </p>
                    <p style="margin-top:24px; color:#888; font-size:13px;">
                        Thank you for using Bookify.
                    </p>
                </div>
            """;

            await SendAsync(toEmail, subject, body);
        }

        // =====================================================
        // CORE SEND METHOD
        // (Plug in SendGrid / SMTP / Mailgun here later)
        // =====================================================
        private async Task SendAsync(
            string toEmail,
            string subject,
            string htmlBody)
        {
            // -----------------------------------------------
            // TO ENABLE REAL EMAIL — replace this block with:
            //
            // SMTP example:
            //   var smtp = new SmtpClient(_config["Email:Host"]);
            //   smtp.Send(message);
            //
            // SendGrid example:
            //   var client = new SendGridClient(_config["SendGrid:ApiKey"]);
            //   await client.SendEmailAsync(message);
            // -----------------------------------------------

            _logger.LogInformation(
                "[EmailService] Email to {Email} | Subject: {Subject}",
                toEmail,
                subject);

            await Task.CompletedTask;
        }
    }
}