using System.Net;
using TABIBK.Application.Interfaces;

namespace TABIBK.Infrastructure.Services;

public class EmailTemplateService : IEmailTemplateService
{
    public string GenerateOtpEmail(
        string fullName,
        string otp,
        string purpose,
        int expiryMinutes = 10)
    {
        var safeName = WebUtility.HtmlEncode(fullName);
        var safePurpose = WebUtility.HtmlEncode(purpose);
        var safeOtp = WebUtility.HtmlEncode(otp);

        return $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="utf-8">
            <meta name="viewport"
                  content="width=device-width, initial-scale=1">
        </head>

        <body style="
            margin:0;
            padding:0;
            background-color:#f4f7fb;
            font-family:Arial,sans-serif;">

            <table width="100%"
                   cellpadding="0"
                   cellspacing="0"
                   style="background-color:#f4f7fb;padding:30px 0;">

                <tr>
                    <td align="center">

                        <table width="600"
                               cellpadding="0"
                               cellspacing="0"
                               style="
                                   width:100%;
                                   max-width:600px;
                                   background:#ffffff;
                                   border-radius:12px;
                                   overflow:hidden;">

                            <!-- Header -->
                            <tr>
                                <td align="center"
                                    style="
                                        background:#0077B6;
                                        padding:30px;">

                                    <h1 style="
                                        color:#ffffff;
                                        margin:0;">
                                        TABIBK
                                    </h1>

                                    <p style="
                                        color:#eaf6ff;
                                        margin-top:10px;">
                                        {safePurpose}
                                    </p>

                                </td>
                            </tr>

                            <!-- Body -->
                            <tr>
                                <td style="padding:40px;">

                                    <h2 style="color:#333333;">
                                        Welcome {safeName}
                                    </h2>

                                    <p style="
                                        color:#555555;
                                        line-height:1.8;">

                                        Please use the verification
                                        code below to complete
                                        your request on TABIBK.

                                    </p>

                                    <!-- OTP -->
                                    <div style="
                                        text-align:center;
                                        margin:35px 0;">

                                        <div style="
                                            display:inline-block;
                                            background:#f1f5f9;
                                            border:2px dashed #0077B6;
                                            padding:20px 40px;
                                            border-radius:10px;">

                                            <span style="
                                                font-size:32px;
                                                letter-spacing:8px;
                                                font-weight:bold;
                                                color:#0077B6;">

                                                {safeOtp}

                                            </span>

                                        </div>

                                    </div>

                                    <p style="color:#555555;">
                                        This verification code
                                        will expire in
                                        <strong>
                                            {expiryMinutes} minutes
                                        </strong>.
                                    </p>

                                    <p style="color:#555555;">
                                        If you did not request this,
                                        please ignore this email.
                                    </p>

                                </td>
                            </tr>

                            <!-- Footer -->
                            <tr>
                                <td style="
                                    background:#f8fafc;
                                    padding:20px;
                                    text-align:center;
                                    color:#888888;
                                    font-size:12px;">

                                    &copy; TABIBK Healthcare Platform

                                </td>
                            </tr>

                        </table>

                    </td>
                </tr>

            </table>

        </body>
        </html>
        """;
    }
}