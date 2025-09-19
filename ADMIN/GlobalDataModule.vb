Imports MimeKit
Imports MailKit.Net.Smtp
Module GlobalDataModule
    Public StudentNo As String
    Public LastName As String
    Public FirstName As String
    Public Gender As String
    Public Course As String
    Public StudentYear As String
    Public Section As String
    Public computerlab As String
    Public email As String
    Public pcSlot As String
    Public reserveDate As DateTime
    Public startTime As DateTime
    Public endTime As DateTime
    Public startTimeStr As String
    Public endTimeStr As String


    Sub StudentInfoClear()
        StudentNo = ""
        LastName = ""
        FirstName = ""
        Gender = ""
        Course = ""
        StudentYear = ""
        Section = ""
        computerlab = ""
    End Sub
    Public Sub SendEmail()
        reserveDate = startTime.Date()
        Dim timeStart As TimeSpan = startTime.TimeOfDay
        Dim timeEnd As TimeSpan = endTime.TimeOfDay

        ' Format start and end times as "hh:mm tt"
        startTimeStr = startTime.ToString("hh:mm tt")
        endTimeStr = endTime.ToString("hh:mm tt")

        ' Format reserve date as "MMMM dd, yyyy"
        Dim reserveDateStr As String = reserveDate.ToString("MMMM dd, yyyy")

        Try
            ' Create a new MimeMessage
            Dim message As New MimeMessage()
            message.From.Add(New MailboxAddress(GlobalDataModule.FirstName & " " & GlobalDataModule.LastName, "jhanra.ordoviz22@gmail.com"))
            message.To.Add(New MailboxAddress("", GlobalDataModule.email))
            message.Subject = "Reservation Cancellation Notice in CDM Computer Laboratory"

            ' Create the body of the email
            Dim bodyBuilder As New BodyBuilder()
            bodyBuilder.TextBody =
                        $"Dear {GlobalDataModule.FirstName} {GlobalDataModule.LastName},

                        We regret to inform you that your reservation scheduled for {reserveDateStr} at {startTimeStr} - {endTimeStr} has been cancelled.

                        Details of the Cancelled Reservation:

                        Reservation Date: {reserveDateStr}
                        Reservation Time: {startTimeStr} - {endTimeStr}
                        Computer Laboratory: {GlobalDataModule.computerlab}
                        PC Slot: {GlobalDataModule.pcSlot}"

            ' Set the message body
            message.Body = bodyBuilder.ToMessageBody()

            ' Configure the SMTP client and send the email
            Using client As New SmtpClient()
                client.Connect("smtp.gmail.com", 465, MailKit.Security.SecureSocketOptions.SslOnConnect)
                client.Authenticate("jhanra.ordoviz22@gmail.com", "joiv lwak hmyp opry")
                client.Send(message)
                client.Disconnect(True)
            End Using

            MessageBox.Show("Email sent successfully.")
        Catch ex As Exception
            MessageBox.Show("Error sending email: " & ex.Message)
        End Try
    End Sub
End Module
