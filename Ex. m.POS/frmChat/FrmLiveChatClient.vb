
Imports System.IO
Imports System.Net
Imports System.Text
Imports Microsoft.AspNetCore.SignalR.Client
Imports Newtonsoft.Json
Imports Seagull.BarTender.Print.LabelFormat

Public Class FrmLiveChatClient
    Dim connection As HubConnection
    ' Dim img_chat As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Other\mychat.png")
    Dim ex_pos_std As String = ""
    Dim ur_shop As String = ""
    Public u_chat_to As String = ""
    Private api_srv As String = "http://150.95.91.28:8010/api/RptData/"
    'Private join_chat As Boolean
    Private _toolTip As New ToolTip()
    'Private G_rrow As Integer = 0
    'Private api_srv As String = "http://localhost:61554/api/RptData/"
    'Private myExits As New List(Of String)()
    Private msg_body As String
    Private msg_time As String
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtSendMsg, "Enter (Send Message!),Shift + Enter (New Line).")
        _toolTip.SetToolTip(Button4, "Enter (Send Message!),Shift + Enter (New Line).")
    End Sub
    Public Function Api_DtTable(ByVal url As String) As DataTable
        Try
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            Dim tClient As WebClient = New WebClient()
            Dim Str = tClient.DownloadData(url)
            Dim get_ As String = Encoding.UTF8.GetString(Str)
            Dim dt As DataTable = CType(JsonConvert.DeserializeObject(get_, (GetType(DataTable))), DataTable)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function load_user() As String
        Try
            '' Dim rtn As String = ""
            Dim dt As DataTable = New DataTable()
            Dim api_ As String = api_srv + "Ex_Pos_Std/" + txtGrpName.Text
            dt = Api_DtTable(api_)
            If dt.Rows.Count > 0 Then
                ex_pos_std = dt.Rows(0)(0).ToString()
                ur_shop = dt.Rows(0)(1).ToString()
                u_chat_to = dt.Rows(0)(2).ToString()
            End If
            Return u_chat_to
        Catch ex As Exception
            MsgBox(ex.Message)
            Return ""
        End Try
    End Function
    Private Function load_msg_count(ByVal sdr As String, ByVal rec As String) As Integer
        Try
            Dim rtn As Integer = 0
            Dim dt As DataTable = New DataTable()
            Dim api_ As String = api_srv + "load_msg_for_client/" + sdr + "/" + rec
            dt = Api_DtTable(api_)
            If dt.Rows.Count > 0 Then
                rtn = ChangeNumber(dt.Rows(0)(0).ToString())
            End If
            Return rtn
        Catch ex As Exception
            MsgBox(ex.Message)
            Return Nothing
        End Try
    End Function

    Private Sub FrmDeshboard_Load(sender As Object, e As EventArgs) Handles Me.Load
        '  Button4.BackgroundImage = img_chat
        msg_body = ""
        msg_time = ""
        txtUName.Text = RegAcNo ' ChkOwner()
        If txtUName.Text = "" Then
            MsgBox("Invalid User Name!")
            End
        End If
        ToolTpLoad()


        'join_chat = False
        Dim x As Integer
        Dim y As Integer
        x = Screen.PrimaryScreen.WorkingArea.Width
        y = Screen.PrimaryScreen.WorkingArea.Height - Me.Height

        Do Until x = Screen.PrimaryScreen.WorkingArea.Width - Me.Width
            x = x - 1
            Me.Location = New Point(x, y)
        Loop

        txtSendMsg.Enabled = False
        Button4.Enabled = False
        lblStatus.Text = "you are offline....."
        lblStatus.ForeColor = Color.Red

        LoadRegXml()
        lblAllMsg.Hide()
        'BackgroundWorker1.RunWorkerAsync()
        Join_and_Load()
    End Sub
    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA ''"A09961116111"
    End Function
    Public Sub LoadRegXml()
        Try
            Dim fileLoc As String = Application.StartupPath
            txtGrpName.Text = RegPhNo
            'Dim l_ As String = fileLoc.Replace("\LiveChatClient", "")
            'Dim cnfg As String = l_ + "\RegConfig.ini"
            'If File.Exists(cnfg) Then
            '    Dim IniFileConfig As New IniFile
            '    IniFileConfig.Load(cnfg)
            '    txtGrpName.Text = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo").Value)
            'Else
            '    MsgBox("Not Register, wrong file location!")
            '    End
            'End If
        Catch ex As Exception

            'MsgBox("error:" & ex.Message & ", Software ပြန်ဖွင့်ပါ။")
        End Try

    End Sub
    Private Sub rtb_AppendText(ByVal selfont As Font, ByVal color As Color, ByVal bcolor As Color, ByVal text As String, ByVal l_f As Boolean, ByVal img As Boolean)
        If img = True Then
            If l_f = False Then
                'Clipboard.SetImage(CImg)
                'txtMsg.Paste()
            End If
        End If
        Dim start As Integer = txtMsg.TextLength
        txtMsg.AppendText(" " & text)
        If img = True Then
            If l_f = True Then
                'Clipboard.SetImage(myImg)
                'txtMsg.Paste()
            End If
        End If
        Dim [end] As Integer = txtMsg.TextLength
        txtMsg.[Select](start, [end] - start)
        txtMsg.SelectionColor = color
        txtMsg.SelectionFont = selfont
        If l_f = False Then
            txtMsg.SelectionAlignment = HorizontalAlignment.Left
        Else
            txtMsg.SelectionAlignment = HorizontalAlignment.Right
        End If
        txtMsg.[Select]([end], 0)
        txtMsg.ScrollToCaret()
    End Sub

    Private Sub usr_Word(ByVal usr As String, ByVal msg As String, ByVal dtime As String)
        rtb_AppendText(Ft11b, Color.Red, SystemColors.Control, usr, False, True)
        rtb_AppendText(Ft11, Color.Black, SystemColors.Control, msg & vbCrLf, False, False)
        rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, dtime & vbCrLf, False, False)
    End Sub

    Private Sub me_Word(ByVal usr As String, ByVal msg As String, ByVal dtime As String)
        rtb_AppendText(Ft11b, Color.Blue, SystemColors.Control, usr, True, True)
        rtb_AppendText(Ft11, Color.Black, SystemColors.Control, msg, True, False)
        rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, dtime & vbCrLf, True, False)
    End Sub

    Private Sub load_()
        Try
            If connection IsNot Nothing Then
                connection.[On](Of String, String, String, String)("ReceiveMessage", Function(ByVal senderGrpName As String, ByVal message As String, ByVal recvName As String, ByVal SenderDpyName As String)
                                                                                         Dim getdate As DateTime = DateTime.Now
                                                                                         If txtMsg.InvokeRequired Then
                                                                                             txtMsg.Invoke(CType(Function()
                                                                                                                     If txtGrpName.Text = recvName Then
                                                                                                                         'msg_body = message
                                                                                                                         Dim tmp_time As String = CStr(Now.Year) & CStr(Now.Month) & CStr(Now.Day) & CStr(Now.Hour) & CStr(Now.Minute) & CStr(Now.Second)
                                                                                                                         If msg_body <> message And msg_time <> tmp_time Then
                                                                                                                             usr_Word(SenderDpyName, message, getdate.ToString("yyyyy/MMM/dd hh:mm:ss tt"))
                                                                                                                             msg_body = message
                                                                                                                             msg_time = tmp_time
                                                                                                                         End If
                                                                                                                         If File.Exists(Application.StartupPath & "\noti.wav") Then My.Computer.Audio.Play(Application.StartupPath & "\noti.wav", AudioPlayMode.Background)
                                                                                                                         If "Me -> has join chat" = message Then
                                                                                                                             txtGrpName.Enabled = False
                                                                                                                         End If
                                                                                                                     End If
                                                                                                                 End Function, MethodInvoker))
                                                                                         End If
                                                                                     End Function)
            Else
                Dim getdate As DateTime = DateTime.Now
                usr_Word("System", "Discounted!", getdate.ToString("yyyyy/MMM/dd hh:mm:ss tt"))
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadUser_PackupExcellent()
        Try
            connection.[On](Of String, String)("UserUpdate", Function(ByVal user As String, ByVal message As String)
                                                                 Dim getdate As DateTime = DateTime.Now
                                                                 load_user()
                                                             End Function)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Function resort(ByVal dt As DataTable, ByVal colName As String, ByVal direction As String) As DataTable
        dt.DefaultView.Sort = colName & " " & direction
        dt = dt.DefaultView.ToTable()
        Return dt
    End Function
    Private Async Sub load_PrvMsg(ByVal sdr As String, ByVal rcv As String, ByVal m_line As String)
        Try
            Dim dt_o As DataTable = New DataTable()
            Dim api_ As String = api_srv + "load_PrvMsg/" & sdr & "/" & rcv & "/" & m_line
            dt_o = Api_DtTable(api_)
            txtMsg.Clear()
            If dt_o.Rows.Count > 0 Then
                Dim dt As DataTable = resort(dt_o, "Date_Time", "ASC")
                For Each row As DataRow In dt.Rows
                    If row("Message").ToString() <> "" Then me_Word("Me", row("Message").ToString(), row("Date_Time").ToString())
                    If row("eMessage").ToString() <> "" Then
                        usr_Word(row("DisplayName").ToString(), row("eMessage").ToString(), row("Date_Time").ToString())
                        'myExits.Add(CStr(Now.Hour) & CStr(Now.Minute) & CStr(Now.Second) & CStr(Now.Millisecond))
                    End If

                Next
            End If
            Await connection.InvokeCoreAsync("UpdateMsgClient", New Object() {txtGrpName.Text, u_chat_to})
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If connection.ConnectionId <> "" Then
            Send_Message()
        Else
            MsgBox("You are offline, reconnecting........")
        End If

    End Sub
    Private Async Sub Send_Message()
        Try
            If txtGrpName.Text = "" Then
                MsgBox("Select Customer!")
                Exit Sub
            End If
            If connection.ConnectionId Is Nothing Then
                txtGrpName.Enabled = True
                MsgBox("Not Connected, Press the join button!")
                Exit Sub
            End If
            'txtSendMsg.Text = txtSendMsg.Text.Replace(vbCrLf, "")
            If txtSendMsg.Text = "" Then
                MsgBox("Message is empty!")
                Exit Sub
            End If
            ''string senderName, string recvName, string cMessage, string eMessage,int eRead,int cRead)
            Await connection.InvokeCoreAsync("SendMessage", New Object() {txtGrpName.Text, u_chat_to, txtSendMsg.Text.Replace(vbCrLf, ""), "", 0, txtUName.Text})
            Dim getdate As DateTime = DateTime.Now
            me_Word("Me", txtSendMsg.Text.Replace(vbCrLf, ""), getdate.ToString("yyyyy/MMM/dd hh:mm:ss tt"))
            txtSendMsg.Text = ""
        Catch ex As Exception
            MsgBox("Connection error from chat server: " + ex.Message)
        End Try
    End Sub
    Private Async Function join_() As Task
        connection = New HubConnectionBuilder().WithUrl("http://150.95.91.28:8040/chatHub?token=" & txtGrpName.Text).WithAutomaticReconnect().Build()
        Await connection.StartAsync()
    End Function
    'Private Async Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
    '    Try
    '        If txtUserName.Text = "" Then
    '            MessageBox.Show("Fill User Name")
    '        Else
    '            Await join_()
    '            If connection.ConnectionId <> "" Then
    '                load_()
    '                load_user()

    '                'If ex_pos_std = "1" Then
    '                '    Me.Text = "Excellent POS is online!"
    '                'Else
    '                '    Me.Text = "Excellent POS is offline!"
    '                'End If
    '                txtChatTo.Text = u_chat_to
    '                If ur_shop = "" Then
    '                    With FrmShopName
    '                        .ShowDialog()
    '                        ur_shop = .txtShopName.Text
    '                    End With
    '                End If
    '                Dim userConnection As UserConnection = New UserConnection()
    '                userConnection.ConnectionID = connection.ConnectionId
    '                userConnection.UserName = txtUserName.Text
    '                userConnection.ShopName = ur_shop
    '                Await connection.InvokeCoreAsync("JoinChat", New Object() {userConnection})
    '                '' load_PrvMsg(u_chat_to, txtUserName.Text, "Top(60)")
    '                G_rrow = prv_msg_count(u_chat_to, txtUserName.Text)

    '                ''   If lblUser.Text <> "" And u_Name <> "Excellent POS" Then 'Chat room ထဲမှာ ရှိတဲ့ Message တွေကို ဖတ်ပြီးကြောင်း Update လုပ် နောက် user တစ်ခု မပြောင်းခင်
    '                Await connection.InvokeCoreAsync("UpdateMsgClient", New Object() {txtUserName.Text, u_chat_to}) '' User ကို pickup လုပ်လိုက်ပြီး အခြား admin တွင် user Load ပြန်လုပ်ရန်
    '                'join_chat = True
    '                Dim m_ct As Integer = load_msg_count(u_chat_to, txtUserName.Text)
    '            Else
    '                'join_chat = False
    '            End If
    '        End If

    '    Catch ex As Exception
    '        'join_chat = False
    '        MsgBox("Connection error from chat server: " + ex.Message)
    '    End Try
    'End Sub
    Private Function prv_msg_count(ByVal sdr As String, ByVal rcv As String) As Integer
        Try
            Dim rtn As Integer = 0
            Dim dt_o As DataTable = New DataTable()
            Dim api_ As String = api_srv + "load_PrvMsg_count_Ex/" & sdr & "/" & rcv
            dt_o = Api_DtTable(api_)
            If dt_o.Rows.Count > 0 Then
                rtn = ChangeNumber(dt_o.Rows(0)(0).ToString())
            End If
            Return rtn
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        End Try

    End Function
    Public Sub WriteToDLL(ByVal FileName As String, ByVal TxtBody As String)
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

    Private Async Sub FrmDeshboard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Try
            Await connection.InvokeCoreAsync("UpdateMsgClient", New Object() {txtGrpName.Text, u_chat_to})
        Catch ex As Exception

        End Try

        WriteToDLL("UserName", txtGrpName.Text)
        'End
    End Sub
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

    Private Sub lblAllMsg_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblAllMsg.LinkClicked
        'myExits.Clear()
        load_PrvMsg(u_chat_to, txtGrpName.Text, "")
        lblAllMsg.Hide()
    End Sub

    Private Sub txtSendMsg_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSendMsg.KeyDown
        'txtSendMsg.AppendText(" " & Text)
        Select Case e.KeyData
           '' Case Keys.Enter + Keys.Shift
                'txtSendMsg.AppendText(vbCrLf)
                'txtSend.Text = vbCrLf + txtSend.Text'' Environment.NewLine
            Case Keys.Enter
                ''    MsgBox("ok")
                'If join_chat = False Then
                If connection.ConnectionId <> "" Then
                    Send_Message()
                Else
                    MsgBox("You are offline, reconnecting........")
                End If
        End Select
    End Sub

    Private Async Sub Join_and_Load()
        Try
            Timer1.Stop()
            Dim G_rrow As Integer = 0
            If txtGrpName.Text = "" Then
                MessageBox.Show("Fill User Name")
            Else
                Dim f_time As Boolean ''= False
                Try
                    If connection.ConnectionId = "" Then
                        Await join_()
                        f_time = False
                    End If
                Catch ex As Exception
                    f_time = True
                End Try
                If f_time = True Then
                    Await join_()
                End If
                If connection.ConnectionId <> "" Then
                    load_()
                    If load_user() <> "" Then
                        txtChatTo.Text = u_chat_to
                        If ur_shop = "" Then
                            With FrmShopName
                                .ShowDialog()
                                ur_shop = .txtShopName.Text
                            End With
                        End If
                        If u_chat_to = "Excellent POS" Then
                            LoadUser_PackupExcellent()
                        End If
                        Dim userConnection As UserConnection = New UserConnection()
                        userConnection.ConnectionID = connection.ConnectionId
                        userConnection.UserName = txtGrpName.Text
                        userConnection.ShopName = ur_shop
                        Await connection.InvokeCoreAsync("JoinChat", New Object() {userConnection})
                        G_rrow = prv_msg_count(u_chat_to, txtGrpName.Text)
                        Await connection.InvokeCoreAsync("UpdateMsgClient", New Object() {txtGrpName.Text, u_chat_to}) '' User ကို pickup လုပ်လိုက်ပြီး အခြား admin တွင် user Load ပြန်လုပ်ရန်
                        'myExits.Clear()
                        load_PrvMsg(u_chat_to, txtGrpName.Text, "Top(60)")
                    End If
                End If
            End If
            If connection.ConnectionId = "" Then
                txtSendMsg.Enabled = False
                Button4.Enabled = False
                lblStatus.Text = "you are offline....."
                lblStatus.ForeColor = Color.Red
            Else
                txtSendMsg.Enabled = True
                Button4.Enabled = True
                lblStatus.Text = "you are online....."
                lblStatus.ForeColor = Color.Green
                If G_rrow > 60 Then
                    lblAllMsg.Show()
                Else
                    lblAllMsg.Hide()
                End If
            End If

            Timer1.Start()
        Catch ex As Exception
            'join_chat = False
            MsgBox("Connection error from chat server: " + ex.Message)
            Timer1.Start()
        End Try
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        If connection.ConnectionId = "" Then
            Join_and_Load()
        End If
    End Sub


End Class
Public Class UserConnection
    Public Property UserName As String
    Public Property ConnectionID As String
    Public Property ShopName As String
End Class
