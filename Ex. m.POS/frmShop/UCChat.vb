Imports System.Data.SqlClient
Imports System.IO

Public Class UCChat
    Public Shared U As UCChat
    Private ChatCount As Integer
    Private myImg As Image
    Private CImg As Image
    Private Chat_Table As DataTable = Nothing
    Private _toolTip As New ToolTip()
    Private Delegate Sub UICallback()

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        Dim Sf_name As String = Application.StartupPath & "\xData\ChatLogo.jpg"
        If File.Exists(Sf_name) Then
            myImg = Image.FromFile(Sf_name)
        Else
            myImg = Image.FromFile(Application.StartupPath & "\xData\NonChat.jpg")
        End If

        Dim cf_name As String = Application.StartupPath & "\xData\chatcom.jpg"
        If File.Exists(cf_name) Then
            CImg = Image.FromFile(cf_name)
        End If

        ToolTpLoad()
        LoadChatAID()
        Dim RCount As Integer = txtMsg.Lines.Count
        If RCount = 0 Then
            BackgroundWorker1.RunWorkerAsync(RCount)

        End If
        StartChecking()

    End Sub
    Private Sub ToolTpLoad()
        Dim Info1 As String = "ENTER (Next Line),SHIFT + ENTER (Send Message)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtMsg, Info1)
    End Sub
    Private Sub UCChat_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        myImg.Dispose()
        myImg = Nothing
        CImg.Dispose()
        CImg = Nothing
        'Timer1.Stop()
        StopChecking()
    End Sub
    Private Sub UCChat_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub rtb_AppendText(ByVal selfont As Font, ByVal color As Color, ByVal bcolor As Color, ByVal text As String, ByVal l_f As Boolean, ByVal img As Boolean) ', ByVal box As RichTextBox)
        If img = True Then
            If l_f = False Then
                Clipboard.SetImage(myImg)
                txtMsg.Paste()
            End If
        End If

        Dim start As Integer = txtMsg.TextLength
        txtMsg.AppendText(" " & text)
        If img = True Then
            If l_f = True Then
                Clipboard.SetImage(CImg)
                txtMsg.Paste()
            End If
        End If
        Dim [end] As Integer = txtMsg.TextLength
        txtMsg.[Select](start, [end] - start)
        txtMsg.SelectionColor = color
        txtMsg.SelectionFont = selfont
        If l_f = 0 Then
            txtMsg.SelectionAlignment = HorizontalAlignment.Left
        Else
            txtMsg.SelectionAlignment = HorizontalAlignment.Right
        End If
        txtMsg.[Select]([end], 0)
        txtMsg.ScrollToCaret()
    End Sub
    Public Sub LoadSMS() 'ByVal Ct_ As Integer)
        Try
            Dim Sq_ As String = "Select AID,mTile,mBody,fUser,tUser,fPhNo,fSrvAdd,fDbName,IDate,ITime From TblMessage Where (fUser = '" & RegPhNo & "' or tUser = '" & RegPhNo & "' or tUser = N'AllUser') and AID > '" & ChatCount & "' and rKey = '" & RegKey & "' order by AID ASC"
            If ChatCount = 0 Then
                Sq_ = "Select AID,mTile,mBody,fUser,tUser,fPhNo,fSrvAdd,fDbName,IDate,ITime From TblMessage Where (fUser = '" & RegPhNo & "' or tUser = '" & RegPhNo & "' or tUser = N'AllUser') and rKey = '" & RegKey & "' order by AID ASC"
            End If
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(Sq_, LoginConn)
            da.Fill(ds, "E")
            Chat_Table = ds.Tables("E")
        Catch ex As Exception

        End Try
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            If Chat_Table.Rows.Count > 0 Then
                For i As Integer = 0 To Chat_Table.Rows.Count - 1
                    If Chat_Table.Rows(i).Item("fUser").ToString = "" Then
                        rtb_AppendText(Ft11b, Color.Blue, SystemColors.Control, "", False, True)
                        rtb_AppendText(Ft11, Color.Black, SystemColors.Control, Chat_Table.Rows(i).Item("mBody").ToString + vbCrLf, False, False)
                        rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, Chat_Table.Rows(i).Item("IDate") & " " & Chat_Table.Rows(i).Item("ITime") + vbCrLf, False, False)
                    Else
                        rtb_AppendText(Ft11b, Color.Red, SystemColors.Control, "", True, True)
                        rtb_AppendText(Ft11, Color.Black, SystemColors.Control, Chat_Table.Rows(i).Item("mBody").ToString + vbCrLf, True, False)
                        rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, Chat_Table.Rows(i).Item("IDate") & " " & Chat_Table.Rows(i).Item("ITime") + vbCrLf, True, False)
                    End If
                Next
                ChatCount = Chat_Table.Rows(Chat_Table.Rows.Count - 1).Item("AID")
                UpdSrKey()
            End If
            Chat_Table = Nothing
        Catch ex As Exception

        End Try
        'Timer1.Start()
    End Sub
    Private Sub UpdSrKey()
        'GrantAccess(Application.StartupPath & "\Config.ini")
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        'IniFileConfig.SetKeyValue("CONFIG", "ChatCount", ChatCount)
        'IniFileConfig.Save(Application.StartupPath & "\Config.ini")
    End Sub
    Private Sub LoadChatAID()
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        'ChatCount = IniFileConfig.GetSection("CONFIG").GetKey("ChatCount").Value
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SendMsg()
    End Sub
    Private Sub SendMsg()
        Dim UpdSql As String = "Insert into TblMessage (mTile,mBody,fUser,tUser,fSrvAdd,fDbName,IDate,ITime,OwRstd,HoRstd,rKey) values (N'" & x_SName & "',N'" & txtSend.Text & "',N'" & RegPhNo
        UpdSql = UpdSql & "','',N'" & SrvAddress & "',N'" & DbName & "','" & Today.Date & "','" & TimeOfDay() & "','1','0','" & RegKey & "')"
        If CreateTBL_LogIn(UpdSql) = True Then
            'ChatCount += 1
            txtSend.Text = ""
        End If
    End Sub

    Private Sub txtSend_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSend.KeyDown
        Select Case e.KeyData
            Case Keys.Enter And Keys.Shift
                SendMsg()
        End Select
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        LoadSMS() 'e.Argument)
    End Sub

    Private Sub StartChecking()
        Dim cn As SqlClient.SqlConnection = Nothing
        cn = New SqlClient.SqlConnection(connDeclare)
        Dim dad As New SqlClient.SqlDataAdapter("SELECT mTile FROM dbo.TblMessage WHERE rKey = '" & RegKey & "'", cn)
        Dim dependency As New SqlClient.SqlDependency(dad.SelectCommand)
        AddHandler dependency.OnChange, AddressOf Me.OnNotificationChange
        SqlClient.SqlDependency.Start(connDeclare)
        Dim ds As New DataSet
        dad.Fill(ds)
    End Sub
    Private Sub StopChecking()
        Try
            Dim dad As New SqlClient.SqlDataAdapter("SELECT mTile FROM dbo.TblMessage WHERE rKey = '" & RegKey & "'", conn)
            Dim dependency As New SqlClient.SqlDependency(dad.SelectCommand)
            SqlClient.SqlDependency.Stop(connDeclare)
        Catch ex As Exception

        End Try
    End Sub
    Private Sub OnNotificationChange(ByVal sender As Object, ByVal e As SqlClient.SqlNotificationEventArgs)
        Me.Invoke(New UICallback(AddressOf BackgroundWorker1.RunWorkerAsync))
        StartChecking()
    End Sub
End Class
