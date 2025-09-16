Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class FrmTestApi
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim sq As String = "name=Mg Aung;email=aungzawlatt.vps@gmail.com;"
        Dim get_ As Object = SetToApi_Text(sq, "https://localhost:44392/api/MyPro/insert", "")
        If (TypeOf get_ Is Object) Then
            Dim msg As String = get_.Item("message")
            Dim status As String = get_.Item("status")
            Dim val1 As String = get_.Item("val1")
            Dim val2 As String = get_.Item("val2")
            MsgBox(msg)
        Else
            MsgBox(get_)
        End If


        'Dim jsonResult = CallWebService(HostApi & subUrl, params)
        'Dim status = 1
        'Try
        '    status = jsonResult.Item("status")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        '          "name" "John",
        '  "age": 30,
        '  "address": [
        '    {
        '      "id": 1,
        '      "homeNo": "12A",
        '      "street": "Main St",
        '      "township": "Downtown"
        '    },
        '    {
        '      "id": 2,
        '      "homeNo": "34B",
        '      "street": "Second St",
        '      "township": "Uptown"
        '    }
        '  ]
        '}

        Dim sq As String = "name=Mg Aung;age=၃၀;address = [
    {
      id: 1,
      homeNo: 12,
      street: Main St,
      township: Downtown
    },
    {
      id: 2,
      homeNo: 34B,
      street: Second St,
      township: Uptown
    }
  ]"
        Dim get_ As Object = SetToApi_Text(sq, "https://localhost:44392/api/MyPro/Insert_subArr", "")
        If (TypeOf get_ Is Object) Then
            Dim msg As String = get_.Item("message")
            'Dim status As String = get_.Item("address")
            'Dim val1 As String = get_.Item("val1")
            'Dim val2 As String = get_.Item("val2")
            MsgBox(msg)
        Else
            MsgBox(get_)
        End If
    End Sub
End Class