
Imports System.Management

Module Mod_OfflineReg

    Public Function GenerateKey() As String
        Dim cpuInfo As String = String.Empty
        Dim mc As New ManagementClass("win32_processor")
        Dim moc As ManagementObjectCollection = mc.GetInstances()
        For Each mo As ManagementObject In moc
            cpuInfo = mo.Properties("processorID").Value.ToString()
            Exit For
        Next
        Dim K As String = cpuInfo
        Return PWDFMB(K)
    End Function
    Public Function PWDFMB(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case " "
                    t = t & "8"
                Case Else
                    t = t & Microsoft.VisualBasic.Mid(CStr(j), i, 1)
            End Select
        Next i
        PWDFMB = t
    End Function
    Public Function RegisterCheck() As Boolean ' Task(Of Boolean)
        Dim dt As DataTable
        dt = Api_DtTable_no_Anyc("http://" & ApiUrl & "/api/OffReg/RegCheckOff")
        If dt.Rows().Count > 0 Then
            Dim MK As String = GenerateKey()
            For i As Integer = 0 To dt.Rows().Count - 1
                Dim DBSer As String = DeCer(dt.Rows(i).Item("SerialKey").ToString())
                If DBSer = OffSerialNo Then 'Serial နဲ့  rKey မတူရဘူး
                    Dim Str As String = DeCer(dt.Rows(i).Item("ProcessorID").ToString())
                    If MK = Str Then
                        'Db_Updating()
                        'dbCheck()
                        Return True
                        Exit Function
                    Else
                        If dt.Rows().Count - 1 = i Then
                            'MsgBox("Database ထဲတွင်ကိုက်ညီမှုရှိသော Serial no. မေတြ႕ပါ (၁) Request Key: " & MK)
                            Return False
                        End If
                    End If
                    If dt.Rows().Count - 1 = i Then
                        'MsgBox("Database ထဲတွင်ကိုက်ညီမှုရှိသော Serial no. မေတြ႕ပါ (2) Request Key: " & MK)
                        Return False
                    End If
                End If
                If dt.Rows().Count - 1 = i Then
                    'MsgBox("Database ထဲတွင်ကိုက်ညီမှုရှိသော Serial no. မေတြ႕ပါ (3) Request Key: " & MK)
                    Return False
                End If
            Next
        Else
            MsgBox("Database ထည်တွင် Data မရှိပါ။")
            Return False
        End If
    End Function

End Module
