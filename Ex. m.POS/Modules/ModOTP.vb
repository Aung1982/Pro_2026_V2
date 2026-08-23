Imports System.Data.SqlClient
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Threading.Tasks
Imports System.Net
Imports System.IO
Imports System.Net.Mail

Module ModOTP
    'Public Function SendToOTP(ByVal TNum As String, ByVal Smsbdy As String) As Boolean
    '    If SMSPoh(TNum, Smsbdy) = False Then
    '        Return False ' D7Network("95" & TNum, Smsbdy)
    '    Else
    '        Return True
    '    End If
    'End Function
    'Public Function SendOTP_Mail(ByVal tomail As String, ByVal Otp As String) As Boolean
    '    Try
    '        Dim mail As New MailMessage()
    '        Dim SmtpServer As New SmtpClient("smtp.gmail.com")
    '        mail.From = New MailAddress("aungzawlatt.vps@gmail.com") 'txtid.Text)
    '        mail.[To].Add(tomail)
    '        mail.Subject = "Excellent OTP" ' txtSbj.Text
    '        mail.Body = Otp 'txtBdy.Text
    '        'mail.Attachments.Add(New Attachment(OpenFileDialog1.FileName))
    '        SmtpServer.Port = 587
    '        SmtpServer.UseDefaultCredentials = False
    '        ' SmtpServer.Credentials = New System.Net.NetworkCredential("aungzawlatt.vps@gmail.com", "bkagxpjpyyjwiczf") 'txtGmail.Text, txtPwd.Text)
    '        SmtpServer.Credentials = New System.Net.NetworkCredential("excellentposcloud@gmail.com", "zbnhxgarnqihcvas") 'txtGmail.Text, txtPwd.Text)
    '        SmtpServer.EnableSsl = True
    '        SmtpServer.Send(mail)
    '        Return True
    '    Catch ex As Exception
    '        MsgBox("error. " & ex.Message)
    '        Return False
    '    End Try
    'End Function
    Public Function GenerateOTPLogin(Length As Integer) As String
        'Dim _allowedChars As String = "#@$&*abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789"
        Dim _allowedChars As String = "0123456789"
        Dim randNum As New Random()
        Dim chars As Char() = New Char(Length - 1) {}

        For i As Integer = 0 To Length - 1
            chars(i) = _allowedChars(Convert.ToInt32((_allowedChars.Length - 1) * randNum.NextDouble()))
        Next
        Return New String(chars)
    End Function
    Public Function GenerateOTP(Length As Integer) As String
        'Dim _allowedChars As String = "#@$&*abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789"
        Dim _allowedChars As String = "0123456789" ' "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789"
        Dim randNum As New Random()
        Dim chars As Char() = New Char(Length - 1) {}

        For i As Integer = 0 To Length - 1
            chars(i) = _allowedChars(Convert.ToInt32((_allowedChars.Length - 1) * randNum.NextDouble()))
        Next
        Return New String(chars)
    End Function
    Public Function ValidPhNo(ByVal PhNo As String) As String
        'If PhNo.Substring(1, 1) = "0" Then
        '    Return "ရှေဆုံး ဂဏန်းတွင် '0' ထည့်ရန်မလိုပါ"
        'End If
        If PhNo.Count < 9 Then
            Return "ဖုန်းနံပါတ် အရေအတွက်နည်းနေသည်"
        End If
        If PhNo.Count > 12 Then
            Return "ဖုန်းနံပါတ် အရေအတွက်များနေသည်"
        End If
        Return ""
    End Function
    'Public Function SMSPoh(ByVal ToNum As String, ByVal Sms As String) As Boolean 'ByVal email As String, ByVal password As String) As String
    '    Dim requestUrl As String = "https://smspoh.com/api/http/send?key=76MsEc1WiSZ4XyOSXJGM3rNym2CPNHDdwACMlhG7toLOUIv844ds8HvTQCsG45pg&message=" & Sms & "&recipients=0" & ToNum
    '    Dim request As HttpWebRequest = TryCast(WebRequest.Create(requestUrl), HttpWebRequest)
    '    Dim response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
    '    Dim dataStream As Stream = response.GetResponseStream()
    '    Dim reader As New StreamReader(dataStream)
    '    Dim responseFromServer As String = reader.ReadToEnd()
    '    Dim result = responseFromServer
    '    reader.Close()
    '    response.Close()
    '    If result = "1" Then
    '        Return True
    '    Else
    '        Return False
    '    End If
    'End Function

    Public Function DeCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Decrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function
    Public Function EnCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Encrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function
End Module
