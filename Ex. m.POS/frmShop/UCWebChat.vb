Imports System.ComponentModel
Imports System.IO
Imports System.Net
Imports Newtonsoft.Json
Public Class UCWebChat
    Public Shared U As UCWebChat
    Private myImg As Image
    Private CImg As Image
    Private buddies_Table As DataTable = Nothing
    Private Log_Table As DataTable = Nothing
    Private _toolTip As New ToolTip()
    Dim DplyCount As Integer
    'Private Sub FrmWebChat_Load(sender As Object, e As EventArgs) Handles Me.Load
    '    InClr()
    'End Sub

    Private Sub ToolTpLoad()
        Dim Info1 As String = "ENTER (Next Line),SHIFT + ENTER (Send Message)."
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtMsg, Info1)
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
        aid.Text = ""
        DplyCount = 0
        txtMsg.Text = ""
        ToolTpLoad()
        'LoadChatAID()
        If BackgroundWorker1.IsBusy = False Then
            BackgroundWorker1.RunWorkerAsync()
        End If
        Timer1.Start()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
        If BackgroundWorker1.IsBusy = False Then
            BackgroundWorker1.RunWorkerAsync()
        Else
            Timer1.Stop()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Timer1.Stop()
        Dim data(1) As String
        data(0) = RegKey
        buddies_Table = buddies_List(data, HostApi & "/chat/shop/get/buddies")
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        buddies_Display()
        Timer1.Start()
    End Sub

    Private Sub buddies_Display()
        If buddies_Table.Rows.Count > 0 Then
            'DataGridView1.Rows.Clear()
            For i As Integer = 0 To buddies_Table.Rows.Count - 1
                DataGridView1.Rows.Add()
                Dim Display As String = buddies_Table.Rows(i).Item("name").ToString & ", " & buddies_Table.Rows(i).Item("phone").ToString
                If buddies_Table.Rows(i).Item("noti_count") > 0 Then
                    Display = Display & " (" & buddies_Table.Rows(i).Item("noti_count").ToString & ")"

                End If
                DataGridView1.Rows(i).Cells(0).Value = Display
                DataGridView1.Rows(i).Cells(1).Value = buddies_Table.Rows(i).Item("name").ToString
                DataGridView1.Rows(i).Cells(2).Value = buddies_Table.Rows(i).Item("phone").ToString
                DataGridView1.Rows(i).Cells(3).Value = buddies_Table.Rows(i).Item("noti_count").ToString
                DataGridView1.Rows(i).Cells(4).Value = buddies_Table.Rows(i).Item("aid").ToString
                DataGridView1.Rows(i).Height = 25
                DataGridView1.Rows(i).DefaultCellStyle.Font = Ft10b
                If buddies_Table.Rows(i).Item("noti_count") > 0 Then
                    DataGridView1.Rows(i).DefaultCellStyle.ForeColor = Color.Red
                Else
                    DataGridView1.Rows(i).DefaultCellStyle.ForeColor = Color.Black
                End If
            Next
        End If
    End Sub
    Public Function buddies_List(ByVal dta() As String, ByVal subUrl As String) As DataTable
        Dim dt As New DataTable
        Dim params = New Dictionary(Of String, String)
        params.Add("rkey", dta(0))
        '"http://www.emarketmm.com/api/chat/shop/get/buddies"
        Dim jsonResult = CallService_Chat(subUrl, params)
        Try
            dt = JsonConvert.DeserializeObject(Of DataTable)(jsonResult.Item("result").ToString)
            Return dt
        Catch ex As Exception
            Return dt
        End Try
    End Function
    'Chat User
    Private Sub DataGridView1_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        Try
            If DataGridView1.CurrentRow.Cells(4).Value.ToString <> "" Then
                DplyCount = 0
                txtMsg.Text = ""
                ' Log_Load(DataGridView1.CurrentRow.Cells(4).Value)
                aid.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString
                txtSend.Enabled = True
                If BackgroundWorker2.IsBusy = False Then BackgroundWorker2.RunWorkerAsync()
                Timer2.Start()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Log_Load(aid.Text)
    End Sub
    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Log_Display()
        Timer2.Start()
    End Sub
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Timer2.Stop()
        If aid.Text <> "" Then
            If BackgroundWorker2.IsBusy = False Then
                BackgroundWorker2.RunWorkerAsync()
            Else
                Timer2.Start()
            End If
        End If
    End Sub
    Private Sub Log_Load(ByVal uid As Integer)
        Timer2.Stop()
        Dim data(1) As String
        data(0) = RegKey
        data(1) = uid
        Log_Table = Log_List(data, HostApi & "/chat/shop/get/log")
    End Sub
    Private Sub Log_Display()
        'Try
        If Log_Table.Rows.Count > 0 Then

            For i As Integer = DplyCount To Log_Table.Rows.Count - 1
                If Log_Table.Rows(i).Item("is_user").ToString <> "0" Then
                    rtb_AppendText(Ft11b, Color.Blue, SystemColors.Control, "", False, True)
                    rtb_AppendText(Ft11, Color.Black, SystemColors.Control, Log_Table.Rows(i).Item("message").ToString + vbCrLf, False, False)
                    rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, Log_Table.Rows(i).Item("date_time") + vbCrLf, False, False)
                Else
                    rtb_AppendText(Ft11b, Color.Red, SystemColors.Control, "", True, True)
                    rtb_AppendText(Ft11, Color.Black, SystemColors.Control, Log_Table.Rows(i).Item("message").ToString + vbCrLf, True, False)
                    rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, Log_Table.Rows(i).Item("date_time") + vbCrLf, True, False)
                End If
            Next
            DplyCount = Log_Table.Rows.Count
        End If
            Log_Table = Nothing
        'Catch ex As Exception

        'End Try
        'Timer1.Start()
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
    Public Function Log_List(ByVal dta() As String, ByVal subUrl As String) As DataTable
        Dim dt As New DataTable
        Dim params = New Dictionary(Of String, String)
        params.Add("rkey", dta(0))
        params.Add("to_id", dta(1))
        Dim jsonResult = CallService_Chat("http://www.emarketmm.com/api/chat/shop/get/log", params)
        Try
            dt = JsonConvert.DeserializeObject(Of DataTable)(jsonResult.Item("result").ToString)
            Return dt
        Catch ex As Exception
            Return dt
        End Try
    End Function
    Public Function CallService_Chat(serviceUrl As String, params As Dictionary(Of String, String)) As Dictionary(Of String, Object)
        Dim request As HttpWebRequest
        Dim writer As StreamWriter
        Dim response As HttpWebResponse = Nothing
        Dim reader As StreamReader
        Dim result As String
        Dim jsonResult As Dictionary(Of String, Object)
        Try
            'SERIALIZE JSON
            Dim jsonData = JsonConvert.SerializeObject(params)

            'POST REQUEST
            request = DirectCast(WebRequest.Create(serviceUrl), HttpWebRequest)
            request.ContentType = "application/json"
            request.Method = "POST"
            writer = New StreamWriter(request.GetRequestStream())
            writer.Write(jsonData)
            writer.Flush()
            writer.Close()

            'RESPONSE
            response = DirectCast(request.GetResponse(), HttpWebResponse)
            reader = New StreamReader(response.GetResponseStream())
            result = reader.ReadToEnd()
            jsonResult = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(result)
        Catch ex As Exception
            jsonResult = New Dictionary(Of String, Object)
            jsonResult.Add("Error", ex.Message)
            'MsgBox("Connection Error : " + ex.Message, MsgBoxStyle.DefaultButton1, "Error")
        End Try
        Return jsonResult
    End Function
    'Send Msg
    Public Function Send_Msg(ByVal dta() As String, ByVal subUrl As String) As String
        Dim params = New Dictionary(Of String, String)
        params.Add("rkey", dta(0))
        params.Add("to_id", dta(1))
        params.Add("msg", dta(2))
        Dim jsonResult = CallService_Chat("http://www.emarketmm.com/api/chat/shop/send/msg", params)
        Try
            Return jsonResult.Item("message").ToString
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtSend.Text <> "" And aid.Text <> "" Then
            Dim data(2) As String
            data(0) = RegKey
            data(1) = aid.Text
            data(2) = txtSend.Text
            If Send_Msg(data, HostApi & "/chat/shop/send/msg") = "Added new record" Then
                rtb_AppendText(Ft11b, Color.Blue, SystemColors.Control, "", True, True)
                rtb_AppendText(Ft11b, Color.Black, SystemColors.Control, txtSend.Text + vbCrLf, True, False)
                rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, Today.Date & " " & TimeOfDay() + vbCrLf, True, False)
                txtSend.Text = ""
                DplyCount += 1
            End If
        End If

    End Sub
    Private Sub UCChat_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        Try
            myImg.Dispose()
            myImg = Nothing
            CImg.Dispose()
            CImg = Nothing
            Timer1.Stop()
            Timer2.Stop()
        Catch ex As Exception

        End Try
    End Sub
End Class
