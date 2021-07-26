Imports System.Data
Imports System.Data.Common
Imports System.IO
Imports System.Drawing.Drawing2D
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports System.Drawing.Printing
Imports System.Xml
Imports System.Net.NetworkInformation
Module ConnModules
    Public conn As New SqlConnection()

    Public connDeclare As String = ReadConn("ExConn.dll")
    Public LoginConn As New SqlConnection(connDeclare)
    Public Color1 As Color = Color.FromArgb(179, 212, 255) 'Color.White
    Public Color2 As Color = Color.FromArgb(179, 212, 255) '(191, 219, 255)

    'Public Sub LoadComboxJanus(ByVal v1 As Janus.Windows.EditControls.UIComboBox, ByVal v2 As String)
    '    'conn.ConnectionString = ""
    '    v1.Items.Clear()
    '    v1.Items.Add("")
    '    Dim sqladp As SqlDataAdapter = New SqlDataAdapter(v2, conn)
    '    Dim ds As New DataSet
    '    sqladp.Fill(ds, "Table")
    '    Dim Count As Integer = ds.Tables("Table").Rows.Count
    '    For i As Integer = 0 To Count - 1
    '        v1.Items.Add(ds.Tables("Table").Rows(i).Item(0).ToString())
    '    Next
    'End Sub
    Public Sub LoadComboxAID(ByVal v1 As ComboBox, ByVal v2 As String)
        v1.Items.Clear()
        v1.Items.Add("")
        Dim sqladp As SqlDataAdapter = New SqlDataAdapter(v2, conn)
        Dim ds As New DataSet
        sqladp.Fill(ds, "Table")
        Dim Count As Integer = ds.Tables("Table").Rows.Count
        For i As Integer = 0 To Count - 1
            v1.Items.Add(ds.Tables("Table").Rows(i).Item(0).ToString())
        Next
    End Sub
    Public Function ReadConn(ByVal v1 As String) As String
        Dim fileLoc As String = Application.StartupPath & "\" & v1
        Dim fs As FileStream = Nothing
        If File.Exists(fileLoc) Then
            Dim strContents As String
            Dim objReader As StreamReader
            Try
                objReader = New StreamReader(fileLoc)
                strContents = objReader.ReadToEnd()
                objReader.Close()
                Return strContents
            Catch Ex As Exception
                MsgBox("Error_" & Ex.Message)
                Return ""
            End Try
        Else
            MsgBox("Connection is Missing!")
            End
            Return ""
        End If
    End Function
    Public Function ChangeNumberToMyanDate(ByVal k As String) As String
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "0"
                        t = t & "၀"
                    Case "1"
                        t = t & "၁"
                    Case "2"
                        t = t & "၂"
                    Case "3"
                        t = t & "၃"
                    Case "4"
                        t = t & "၄"
                    Case "5"
                        t = t & "၅"
                    Case "6"
                        t = t & "၆"
                    Case "7"
                        t = t & "၇"
                    Case "8"
                        t = t & "၈"
                    Case "9"
                        t = t & "၉"
                        ' ENG
                    Case "၀"
                        t = t & "၀"
                    Case "၁"
                        t = t & "၁"
                    Case "၂"
                        t = t & "၂"
                    Case "၃"
                        t = t & "၃"
                    Case "၄"
                        t = t & "၄"
                    Case "၅"
                        t = t & "၅"
                    Case "၆"
                        t = t & "၆"
                    Case "၇"
                        t = t & "၇"
                    Case "၈"
                        t = t & "၈"
                    Case "၉"
                        t = t & "၉"
                    Case "."
                        t = t & "."
                    Case "-"
                        t = t & "-"
                    Case ":"
                        t = t & ":"
                    Case "/"
                        t = t & "/"
                    Case "\"
                        t = t & "\"
                        '  t = t & "/"
                End Select
            Next i
            If t <> "" Then
                If t = "." Then
                    ChangeNumberToMyanDate = "၀"
                Else
                    ChangeNumberToMyanDate = t
                End If
                ChangeNumberToMyanDate = t
            Else
                ChangeNumberToMyanDate = "၀"
            End If
        Catch ex As Exception
            ChangeNumberToMyanDate = "၀"
        End Try
    End Function

    Public Sub Form_Gradient(ByVal sender As Control, ByVal e As PaintEventArgs, ByVal color1 As Color, ByVal color2 As Color, ByVal Lgm As LinearGradientMode)
        Try
            Dim Oops As LinearGradientBrush
            Dim rec As Rectangle = New Rectangle(0, 0, sender.Width, sender.Height)
            Oops = New System.Drawing.Drawing2D.LinearGradientBrush(rec, color1, color2, Lgm)
            e.Graphics.FillRectangle(Oops, rec)
        Catch ex As Exception

        End Try
    End Sub
    Public Function Tp(ByVal v1 As String) As String
        '     v1.Text = 
        If v1 <> "" Then
            Return Format(Double.Parse(v1), "###,###,###,###,##0.00")
        Else
            Return 0.0
        End If
    End Function
    Public Function Tp2(ByVal v1 As String) As String
        '     v1.Text = 
        If v1 <> "" Then
            Return Format(Double.Parse(v1), "###,###,###,###,##0")
        Else
            Return 0.0
        End If
    End Function

#Region "ChangeMyanmarZawgiToNumber"
    Public Function ChangeNumber(ByVal k As String) As Double
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "၀"
                        t = t & 0
                    Case "၁"
                        t = t & 1
                    Case "၂"
                        t = t & 2
                    Case "၃"
                        t = t & 3
                    Case "၄"
                        t = t & 4
                    Case "၅"
                        t = t & 5
                    Case "၆"
                        t = t & 6
                    Case "၇"
                        t = t & 7
                    Case "၈"
                        t = t & 8
                    Case "၉"
                        t = t & 9
                        ' ENG
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                    Case "."
                        t = t & "."
                    Case "-"
                        t = t & "-"
                End Select
            Next i
            If t <> "" Then
                If t = "." Then
                    ChangeNumber = "0"
                Else
                    ChangeNumber = t
                End If
                ChangeNumber = t
            Else
                ChangeNumber = "0"
            End If
        Catch ex As Exception
            ChangeNumber = "0"
        End Try
    End Function
#End Region
    Public Function ChangePhNoNumber(ByVal k As String) As String
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "၀"
                        t = t & 0
                    Case "၁"
                        t = t & 1
                    Case "၂"
                        t = t & 2
                    Case "၃"
                        t = t & 3
                    Case "၄"
                        t = t & 4
                    Case "၅"
                        t = t & 5
                    Case "၆"
                        t = t & 6
                    Case "၇"
                        t = t & 7
                    Case "၈"
                        t = t & 8
                    Case "၉"
                        t = t & 9
                        ' ENG
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                End Select
            Next i
            Return t
        Catch ex As Exception
            Return "0"
        End Try
    End Function
    Public Sub WriteToDLL(ByVal FileName As String, ByVal TxtBody As String) 'PrintNum
        Dim fileLoc As String = Application.StartupPath & "\" & FileName & ".dll"
        Dim fs As FileStream = Nothing
        If (Not File.Exists(fileLoc)) Then
            fs = File.Create(fileLoc)
            Using fs
            End Using
        End If
        If File.Exists(fileLoc) Then
            Using sw As StreamWriter = New StreamWriter(fileLoc)
                sw.Write(TxtBody)
            End Using
        End If
    End Sub
    Public Function ReadFromDLL(ByVal FileName As String) As String
        Dim fileLoc As String = Application.StartupPath & "\" & FileName & ".dll"
        Dim fs As FileStream = Nothing
        If File.Exists(fileLoc) Then
            Dim strContents As String
            Dim objReader As StreamReader
            Try
                objReader = New StreamReader(fileLoc)
                strContents = objReader.ReadToEnd()
                objReader.Close()
                Return strContents
            Catch Ex As Exception
                Return ""
            End Try
        Else
            Return ""
        End If
    End Function
    Public Function GetString_to_ID(ByVal v1 As String) As Integer
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(v1, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
        Else
            Return 0
        End If
    End Function

    Public Function GetLocalMachineId() As Guid
        Return New Guid(NetworkInterface.GetAllNetworkInterfaces(NetworkInterface.LoopbackInterfaceIndex).Id)
    End Function
    Public Function ChkLoginUserStd() As Boolean
        Dim GuidString As Guid = GetLocalMachineId()
        Dim LoginSql As String = "Select Top(1) Mac From  TblAccount Where UserName = N'" & RegAcNo & "' and LoginType = 'PC' and rKey = '" & RegKey & "'"
        Dim Std As String = GetID_to_String(LoginSql)
        If GuidString.ToString = Std Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Function GetString_to_ID_Login(ByVal v1 As String) As Integer
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(v1, LoginConn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
        Else
            Return 0
        End If
    End Function
    Public Function GetID_to_String_Login(ByVal v1 As String) As Integer
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(v1, LoginConn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
        Else
            Return 0
        End If
    End Function
    Public Function Chk_Db(ByVal v1 As String) As Boolean
        Try
            Dim sqladp As SqlDataAdapter = New SqlDataAdapter(v1, conn)
            Dim ds As New DataSet
            sqladp.Fill(ds, "Table")
            If ds.Tables("Table").Rows.Count > 0 Then
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function CreateTBL(ByVal v1 As String) As Boolean
        Dim cmd As SqlCommand
        Try
            cmd = New SqlCommand(v1, conn)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            Return True
        Catch ex As Exception
            MsgBox("update Er. " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function CreateTBL_LogIn(ByVal v1 As String) As Boolean
        Dim cmd As SqlCommand
        Try
            cmd = New SqlCommand(v1, LoginConn)
            If LoginConn.State = ConnectionState.Closed Then LoginConn.Open()
            cmd.ExecuteNonQuery()
            If LoginConn.State = ConnectionState.Open Then LoginConn.Close()
            Return True
        Catch ex As Exception
            MsgBox("update Er. " & ex.Message)
            If LoginConn.State = ConnectionState.Open Then LoginConn.Close()
            Return False
        End Try
    End Function
    Public Function GetID_to_String(ByVal v1 As String) As String
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(v1, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ds.Tables("E").Rows(0).Item(0).ToString
        Else
            Return ""
        End If
    End Function
    Public Function GetString_to_Double(ByVal v1 As String) As Double
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(v1, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
        Else
            Return 0
        End If
    End Function
    Public Function GetString_to_2Val(ByVal v1 As String) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(v1, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Rtn(0) = ds.Tables("E").Rows(0).Item(0)
            Rtn(1) = ds.Tables("E").Rows(0).Item(1)
            Return Rtn 'ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
        Else
            Rtn(0) = 0
            Rtn(1) = 0
            Return Rtn
        End If
    End Function
    Public Function GetMonth(ByVal val As Integer) As String
        Select Case val
            Case 1
                Return "January"
            Case 2
                Return "February"
            Case 3
                Return "March"
            Case 4
                Return "April"
            Case 5
                Return "May"
            Case 6
                Return "June"
            Case 7
                Return "July"
            Case 8
                Return "August"
            Case 9
                Return "September"
            Case 10
                Return "October"
            Case 11
                Return "November"
            Case 12
                Return "December"
            Case Else
                Return ""
        End Select
    End Function

    Public Sub ReadXmlPSetUp(ByVal FName As String)
        Dim fileLoc As String = Application.StartupPath & "\" & FName & ".xml"
        If File.Exists(fileLoc) = True Then
            Dim Docu As XmlReader = New XmlTextReader(fileLoc)
            While (Docu.Read())
                Dim Type_ = Docu.NodeType
                If (Type_ = XmlNodeType.Element) Then
                    If (Docu.Name = "PaperKind") Then
                        Select Case Docu.ReadInnerXml.ToString
                            Case "A3"
                                Paper_Kind = Printing.PaperKind.A3
                            Case "A4"
                                Paper_Kind = Printing.PaperKind.A4
                            Case "A5"
                                Paper_Kind = Printing.PaperKind.A5
                            Case "B4(JIS)"
                                Paper_Kind = Printing.PaperKind.B4JisRotated
                            Case "B5(JIS)"
                                Paper_Kind = Printing.PaperKind.B5JisRotated
                            Case "Legal"
                                Paper_Kind = Printing.PaperKind.Legal
                            Case "Letter"
                                Paper_Kind = Printing.PaperKind.Letter
                            Case "Statement"
                                Paper_Kind = Printing.PaperKind.Statement
                            Case "Tabloid"
                                Paper_Kind = Printing.PaperKind.Tabloid
                            Case Else
                                Paper_Kind = Printing.PaperKind.A4
                        End Select
                        '     MsgBox("Paper Size: " & Docu.ReadInnerXml.ToString)
                    End If
                    If (Docu.Name = "Landscape") Then
                        If Docu.ReadInnerXml.ToString = "1" Then
                            Paper_Lansc = True
                        Else
                            Paper_Lansc = False
                        End If
                    End If
                    If (Docu.Name = "Left") Then
                        Paper_Left = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                        'MsgBox("Paper Size: " & Docu.ReadInnerXml.ToString)
                    End If
                    If (Docu.Name = "Right") Then
                        Paper_Right = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                    If (Docu.Name = "Top") Then
                        Paper_Top = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                    If (Docu.Name = "Bottom") Then
                        Paper_Bottom = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                End If
            End While
        Else
            Paper_Kind = Printing.PaperKind.A4
            Paper_Lansc = False
            Paper_Left = 50
            Paper_Right = 50
            Paper_Top = 50
            Paper_Bottom = 50
        End If
        '  ReadXml()
    End Sub
    Public Function GetOnlyInt(ByVal k As String) As Integer
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                    Case "."
                        Return CInt(t)
                End Select
            Next i
            Return CInt(t)
        Catch ex As Exception
            Return 0
        End Try
    End Function
End Module
