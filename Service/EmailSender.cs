
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace decanet.Service;

public class EmailSender
{
    private readonly IConfiguration _configuration;

    public EmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendLoginLinkAsync(string email, string link)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress("DeCA", "suzdalenko.dev@gmail.com"));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "Acceso a DeCA";

        message.Body = new BodyBuilder
        {
            HtmlBody = $"""
                <div style="
                    font-family:Arial,Helvetica,sans-serif;
                    background-color:#f7f7f8;
                    padding:40px 15px;
                    color:#212121;
                    text-align:center;
                ">
                    <div style="
                        max-width:440px;
                        margin:0 auto;
                        padding:32px 24px;
                        background-color:#ffffff;
                        border:1px solid #e5e5e5;
                        border-radius:12px;
                        text-align:center;
                    ">
                        <h1 style="
                            margin:0 0 28px;
                            font-size:26px;
                            font-weight:700;
                            color:#171717;
                            text-align:center;
                        ">
                            DeCA
                        </h1>

                        <div style="
                            border-top:1px solid #eeeeee;
                            margin-bottom:28px;
                        "></div>

                        <h2 style="
                            margin:0 0 12px;
                            font-size:20px;
                            font-weight:600;
                            color:#212121;
                            text-align:center;
                        ">
                            Accede a tu cuenta
                        </h2>

                        <p style="
                            margin:0 0 26px;
                            font-size:14px;
                            line-height:1.6;
                            color:#666666;
                            text-align:center;
                        ">
                            Has solicitado acceder a tu cuenta de DeCA.
                        </p>

                        <a href="{link}" style="
                            display:inline-block;
                            padding:13px 26px;
                            background-color:#212121;
                            border-radius:7px;
                            color:#ffffff;
                            text-decoration:none;
                            font-size:14px;
                            font-weight:600;
                        ">
                            Acceder a DeCA
                        </a>

                        <p style="
                            margin:26px 0 0;
                            font-size:12px;
                            line-height:1.6;
                            color:#777777;
                            text-align:center;
                        ">
                            Este enlace es válido durante 22 minutos
                            y solo puede utilizarse una vez. {email} {link}
                        </p>

                        <div style="
                            border-top:1px solid #eeeeee;
                            margin-top:26px;
                            padding-top:20px;
                        ">
                            <p style="
                                margin:0;
                                font-size:12px;
                                line-height:1.6;
                                color:#999999;
                                text-align:center;
                            ">
                                Si no has solicitado este acceso,
                                puedes ignorar este correo.
                            </p>
                        </div>
                    </div>

                    <p style="
                        margin:20px 0 0;
                        font-size:11px;
                        color:#999999;
                        text-align:center;
                    ">
                        DeCA · Acceso seguro
                    </p>
                </div>
                """
        }.ToMessageBody();

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            "smtp.gmail.com",
            587,
            SecureSocketOptions.StartTls
        );


        var password = _configuration["Email:Password"] ?? throw new Exception("Falta configurar Email:Password");
        await smtp.AuthenticateAsync("suzdalenko.dev@gmail.com", password);

        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }
}
