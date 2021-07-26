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
Imports RestSharp

Module ModOTP
    Public Function SendToOTP(ByVal TNum As String, ByVal Smsbdy As String) As Boolean
        If SMSPoh(TNum, Smsbdy) = False Then
            Return False ' D7Network("95" & TNum, Smsbdy)
        Else
            Return True
        End If
    End Function
    'Public Function D7Network(ByVal ToNum As String, ByVal Sms As String) As Boolean
    '    Try
    '        Dim client = New RestClient("https://rest-api.d7networks.com/secure/send")
    '        client.Timeout = -1
    '        Dim request = New RestRequest(Method.POST)
    '        request.AddHeader("Content-Type", "application/x-www-form-urlencoded")
    '        request.AddHeader("Authorization", "Basic cml4aDMwNzU6YjZWbm1SY1U=")
    '        request.AddParameter("application/x-www-form-urlencoded", "{" & vbLf & vbTab & """to"":""" & ToNum & """," & vbLf & vbTab & """content"":""" & Sms & """," & vbLf & vbTab & """from"":""Ex POS""," & vbLf & vbTab & """dlr"":""yes""," & vbLf & vbTab & """dlr-method"":""GET"", " & vbLf & vbTab & """dlr-level"":""2"", " & vbLf & vbTab & """dlr-url"":""http://yourcustompostbackurl.com""" & vbLf & "}", ParameterType.RequestBody)
    '        'request.AddParameter("application/x-www-form-urlencoded", "{" & vbLf & vbTab & """to"":""959961116111""," & vbLf & vbTab & """content"":""Login OTP: 124356""," & vbLf & vbTab & """from"":""Ex POS""," & vbLf & vbTab & """dlr"":""yes""," & vbLf & vbTab & """dlr-method"":""GET"", " & vbLf & vbTab & """dlr-level"":""2"", " & vbLf & vbTab & """dlr-url"":""http://yourcustompostbackurl.com""" & vbLf & "}", ParameterType.RequestBody)
    '        Dim response As IRestResponse = client.Execute(request)
    '        If response.ResponseStatus = ResponseStatus.Completed Then
    '            Return True
    '        Else
    '            Return False
    '        End If

    '    Catch ex As Exception
    '        MsgBox("Error. " & ex.Message)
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
        Dim _allowedChars As String = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789"
        Dim randNum As New Random()
        Dim chars As Char() = New Char(Length - 1) {}

        For i As Integer = 0 To Length - 1
            chars(i) = _allowedChars(Convert.ToInt32((_allowedChars.Length - 1) * randNum.NextDouble()))
        Next
        Return New String(chars)
    End Function
    Public Function ValidPhNo(ByVal PhNo As String) As String
        If PhNo.Substring(1, 1) = "0" Then
            Return "ရှေဆုံး ဂဏန်းတွင် '0' ထည့်ရန်မလိုပါ"
        End If
        If PhNo.Count < 8 Then
            Return "ဖုန်းနံပါတ် အရေအတွက်နည်းနေသည်"
        End If
        If PhNo.Count > 11 Then
            Return "ဖုန်းနံပါတ် အရေအတွက်များနေသည်"
        End If
        Return ""
    End Function
    Public Function SMSPoh(ByVal ToNum As String, ByVal Sms As String) As Boolean 'ByVal email As String, ByVal password As String) As String
        Dim requestUrl As String = "https://smspoh.com/api/http/send?key=76MsEc1WiSZ4XyOSXJGM3rNym2CPNHDdwACMlhG7toLOUIv844ds8HvTQCsG45pg&message=" & Sms & "&recipients=0" & ToNum
        Dim request As HttpWebRequest = TryCast(WebRequest.Create(requestUrl), HttpWebRequest)
        Dim response As HttpWebResponse = TryCast(request.GetResponse(), HttpWebResponse)
        Dim dataStream As Stream = response.GetResponseStream()
        Dim reader As New StreamReader(dataStream)
        Dim responseFromServer As String = reader.ReadToEnd()
        Dim result = responseFromServer
        reader.Close()
        response.Close()
        If result = "1" Then
            Return True
        Else
            Return False
        End If
    End Function
    'Const accountSid = "ACaccbfc577935e4404adc8a43b6c51e2d"
    'Const authToken = "e88946e77840425cc003345503d1c00b"
    '    TwilioClient.Init(accountSid, authToken)
    '    '+15042010052
    '    Dim toNumber = New PhoneNumber("+959961116111")
    'Dim message = MessageResource.Create(
    '    toNumber, from:=New PhoneNumber("+19096772439"),
    '    body:="BC 36047 MM")

    Public Function DeCer(ByVal v1 As String) As String
        '  Dim plainText As String
        '  Dim cipherText As String

        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        '   plainText = "Hello, World!"    ' original plaintext
        passPhrase = "Pas5pr@se"        ' can be any string
        saltValue = "s@1tValue"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 256                ' can be 192 or 128
        Return RijndaelSimple.Decrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
    End Function
    Public Function EnCer(ByVal v1 As String) As String

        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "Pas5pr@se"        ' can be any string
        saltValue = "s@1tValue"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 256                ' can be 192 or 128

        Return RijndaelSimple.Encrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)

    End Function
End Module
