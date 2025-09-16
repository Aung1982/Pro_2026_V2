Imports System.Data.SqlClient
Imports System.Management

Module Mod_OfflineReg
    Public Sub Off_Db_Check()
        'Select Case TOP(200) SerialKey, ProcessorID, RequestCode, ActivateCode, PrintD
        'From TblRegister
        If Chk_Db("SELECT Top(1) AID FROM TblRegister") = False Then
            If CreateTBL("CREATE TABLE TblRegister (AID int IDENTITY,SerialKey nvarchar(200),ProcessorID nvarchar(200),RequestCode nvarchar(200),ActivateCode nvarchar(200))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
    End Sub
    Public Function RegisterCheck() As Boolean
        'Dim Ser As String = ReadW("Data")
        If RegKey <> "" Then
            Dim da As SqlClient.SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter("SELECT * FROM TblRegister", conn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows().Count > 0 Then
                Dim MK As String = GenerateKey()
                For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
                    Dim DBSer As String = DeCer(ds.Tables("E").Rows(i).Item("SerialKey").ToString())
                    If DBSer = RegKey Then
                        Dim Str As String = DeCer(ds.Tables("E").Rows(i).Item("ProcessorID").ToString())
                        If MK = Str Then
                            Db_Updating()
                            Return True
                            Exit Function
                        Else
                            If ds.Tables("E").Rows().Count - 1 = i Then
                                MsgBox("Database ထဲတြင္ကိုက္ညီမႈရွိေသာ Serial no. မေတြ႕ပါ (၁) Request Key: " & MK)
                                Return False
                            End If
                        End If
                        If ds.Tables("E").Rows().Count - 1 = i Then
                            MsgBox("Database ထဲတြင္ကိုက္ညီမႈရွိေသာ Serial no. မေတြ႕ပါ (2) Request Key: " & MK)
                            Return False
                        End If
                    End If
                    If ds.Tables("E").Rows().Count - 1 = i Then
                        MsgBox("Database ထဲတြင္ကိုက္ညီမႈရွိေသာ Serial no. မေတြ႕ပါ (3) Request Key: " & MK)
                        Return False
                    End If
                Next
            Else
                MsgBox("Database ထဲတြင္ Data မရွိပါ။")
                Return False
            End If
        Else
            MsgBox("Data.dat file ထဲတြင္ Serial No. မရွိပါ။")
            Return False
        End If
    End Function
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
End Module
