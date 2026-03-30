Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json

Public Class FrmAiChatBot

    '    Private Async Function AiSet(ByVal msg As String) As Task(Of String)
    '        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
    '        Dim apiKey As String = "c50462e0-e392-4e2c-ab31-dadc50fab03e"
    '        Dim url As String = "https://www.chatbase.co/api/v1/chat"
    '        Dim data = New With {
    '    .messages = {
    '        New With {
    '            .role = "user",
    '            .content = msg
    '        }
    '    },
    '    .chatbotId = "Oc-DI6jqhebp1h_S8WnRf"
    '}
    '        Dim jsonBody = JsonConvert.SerializeObject(data)
    '        Dim client As New HttpClient()
    '        client.DefaultRequestHeaders.Clear()
    '        client.DefaultRequestHeaders.Authorization =
    '    New Headers.AuthenticationHeaderValue("Bearer", apiKey)
    '        Dim content = New StringContent(jsonBody, Encoding.UTF8, "application/json")
    '        Try
    '            Dim response = Await client.PostAsync(url, content)
    '            Dim result = Await response.Content.ReadAsStringAsync()
    '            Return result
    '        Catch ex As Exception
    '            MsgBox(ex.ToString())
    '            Return ""
    '        End Try
    '    End Function
    Private Async Function AiSet(ByVal msg As String) As Task(Of String)

        Dim apiKey As String = "c50462e0-e392-4e2c-ab31-dadc50fab03e"
            'Dim url As String = "https://www.chatbase.co/api/v1/chat"
            'Dim url As String = "https://api.chatbase.co/v1/chat"
            Dim url As String = "https://www.chatbase.co/api/v1/chat"
            Dim jsonBody As String = "{
            ""messages"": [
                { ""role"": ""user"", ""content"": """ & msg & """ }
            ],
            ""chatbotId"": ""Oc-DI6jqhebp1h_S8WnRf""
        }"
            'ဉနတ
            '        Dim data = New With {
            '.messages = {
            '    New With {
            '        .role = "user",
            '        .content = msg
            '    }
            '},
            '.chatbotId = "Oc-DI6jqhebp1h_S8WnRf"}
            '        Dim jsonBody = JsonConvert.SerializeObject(data)
            '        Dim content = New StringContent(jsonBody, Encoding.UTF8, "application/json")
            'End
            Dim client As New HttpClient()
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " & apiKey)
        Dim content As New StringContent(jsonBody, Encoding.UTF8, "application/json")
        Try
            Dim response = Await client.PostAsync(url, content)
            Dim result As String = Await response.Content.ReadAsStringAsync()
            Return result
        Catch ex As Exception
            MsgBox(ex.Message)
            Return ""

        End Try
    End Function

    Private Sub AddAIMessage(msg As String)
        Dim pnl As New Panel()
        pnl.AutoSize = True
        pnl.MaximumSize = New Size(300, 0)
        pnl.BackColor = Color.LightGray
        pnl.Padding = New Padding(10)
        pnl.Margin = New Padding(5)

        'Dim path = GetRoundedRect(New Rectangle(0, 0, 300, 100), 15)
        'pnl.Region = New Region(path)

        Dim lbl As New Label()
        lbl.AutoSize = True
        lbl.MaximumSize = New Size(280, 0)
        lbl.Text = msg.Replace("\n", vbCrLf)
        lbl.Font = New Font("Pyidaungsu", 10)
        pnl.Controls.Add(lbl)
        flpChat.Controls.Add(pnl)
        flpChat.ScrollControlIntoView(pnl)

    End Sub
    Private Function GetRoundedRect(rect As Rectangle, radius As Integer) As Drawing2D.GraphicsPath
        Dim path As New Drawing2D.GraphicsPath()
        path.StartFigure()
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()
        Return path
    End Function
    'Private Sub AddAIMessage(msg As String)

    '    Dim pnl As New Panel()
    '    pnl.AutoSize = True

    '    ' 👉 Rounded corner here
    '    Dim path = GetRoundedRect(New Rectangle(0, 0, 300, 100), 15)
    '    pnl.Region = New Region(path)

    '    Dim lbl As New Label()
    '    lbl.Text = msg

    '    pnl.Controls.Add(lbl)
    '    flpChat.Controls.Add(pnl)

    'End Sub
    Private Sub AddUserMessage(msg As String)
        Dim pnl As New Panel()
        pnl.AutoSize = True
        pnl.MaximumSize = New Size(300, 0)
        pnl.BackColor = Color.DodgerBlue
        pnl.Padding = New Padding(10)
        pnl.Margin = New Padding(5)
        pnl.Anchor = AnchorStyles.Right
        Dim lbl As New Label()
        lbl.AutoSize = True
        lbl.MaximumSize = New Size(280, 0)
        lbl.Text = msg
        lbl.ForeColor = Color.White
        lbl.Font = New Font("Pyidaungsu", 10)
        pnl.Controls.Add(lbl)
        flpChat.Controls.Add(pnl)
        'flpChat.SetFlowBreak(pnl, True)
        flpChat.SetFlowBreak(pnl, True)
        flpChat.ScrollControlIntoView(pnl)
    End Sub
    Private Async Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        Dim userMsg As String = txtMessage.Text.Trim()
        If userMsg = "" Then Exit Sub
        ' 👉 먼저 add question (optional)
        'AddQACard(userMsg, "...loading")
        txtMessage.Clear()
        Dim reply As String = Await AiSet(userMsg)
        AddQACard(userMsg, reply)
        'Dim userMsg = txtMessage.Text.Trim()
        'If userMsg = "" Then Exit Sub
        'AddUserMessage(userMsg)
        'txtMessage.Clear()
        'Dim reply As String = Await AiSet(userMsg)
        'AddAIMessage(reply)
    End Sub

    Private Sub FrmAiChatBot_Load(sender As Object, e As EventArgs) Handles Me.Load
        flpChat.FlowDirection = FlowDirection.TopDown
        flpChat.WrapContents = False
    End Sub
    'Private Sub AddQACard(question As String, answer As String)
    '    ' 👉 Short text only
    '    Dim shortQ As String = question
    '    Dim shortA As String = answer.Replace(vbCrLf, " ").Replace("\n", " ")

    '    If shortA.Length > 80 Then
    '        shortA = shortA.Substring(0, 80) & "..."
    '    End If

    '    ' ===== Card Panel =====
    '    Dim pnl As New Panel()
    '    pnl.Width = flpChat.Width - 25
    '    pnl.Height = 60
    '    pnl.BackColor = Color.White
    '    pnl.Margin = New Padding(8)
    '    pnl.Padding = New Padding(10)

    '    ' Border style
    '    pnl.BorderStyle = BorderStyle.FixedSingle

    '    ' ===== Question =====
    '    Dim lblQ As New Label()
    '    lblQ.Text = "Q: " & shortQ
    '    lblQ.Font = New Font("Pyidaungsu", 10, FontStyle.Bold)
    '    lblQ.AutoSize = False
    '    lblQ.Width = pnl.Width - 20
    '    lblQ.Height = 20
    '    lblQ.Top = 5

    '    ' ===== Answer =====
    '    Dim lblA As New Label()
    '    lblA.Text = "A: " & shortA
    '    lblA.Font = New Font("Pyidaungsu", 10)
    '    lblA.ForeColor = Color.DimGray
    '    lblA.AutoSize = False
    '    lblA.Width = pnl.Width - 20
    '    lblA.Height = 20
    '    lblA.Top = 28

    '    pnl.Controls.Add(lblQ)
    '    pnl.Controls.Add(lblA)
    '    ' 👉 full answer store
    '    pnl.Tag = answer

    '    ' 👉 click → full popup
    '    AddHandler pnl.Click, AddressOf Card_Click
    '    AddHandler lblQ.Click, AddressOf Card_Click
    '    AddHandler lblA.Click, AddressOf Card_Click
    '    flpChat.Controls.Add(pnl)

    'End Sub
    Private Sub AddQACard(question As String, answer As String)
        ' ===== Panel =====
        ' ===== JSON clean =====
        answer = answer.Replace("\n", vbCrLf)
        answer = answer.Replace("""}", "") ' remove trailing
        answer = answer.Replace("""text"":", "") ' remove key

        ' ===== Main Card =====
        Dim pnl As New Panel()
        pnl.Width = flpChat.Width - 30
        pnl.BackColor = Color.White
        pnl.Padding = New Padding(10)
        pnl.Margin = New Padding(10)
        pnl.BorderStyle = BorderStyle.FixedSingle
        pnl.AutoSize = True

        ' ===== Inner layout (IMPORTANT) =====
        Dim inner As New FlowLayoutPanel()
        inner.FlowDirection = FlowDirection.TopDown
        inner.WrapContents = False
        inner.AutoSize = True
        inner.Dock = DockStyle.Fill

        ' ===== Question =====
        Dim lblQ As New Label()
        lblQ.Text = "Q: " & question
        lblQ.Font = New Font("Pyidaungsu", 10, FontStyle.Bold)
        lblQ.ForeColor = Color.FromArgb(0, 120, 215)
        lblQ.AutoSize = True
        lblQ.MaximumSize = New Size(pnl.Width - 30, 0)

        ' ===== Answer =====
        Dim lblA As New Label()
        lblA.Text = "A: " & answer
        lblA.Font = New Font("Pyidaungsu", 10)
        lblA.ForeColor = Color.DimGray
        lblA.AutoSize = True
        lblA.MaximumSize = New Size(pnl.Width - 30, 0)

        ' ===== Add =====
        inner.Controls.Add(lblQ)
        inner.Controls.Add(lblA)

        pnl.Controls.Add(inner)
        flpChat.Controls.Add(pnl)

        'Dim shortA As String = answer.Replace(vbCrLf, " ").Replace("\n", " ")

        ''If shortA.Length > 80 Then
        ''    shortA = shortA.Substring(0, 80) & "..."
        ''End If

        'Dim pnl As New Panel()
        'pnl.Width = flpChat.Width - 25
        'pnl.Height = 70
        'pnl.BackColor = Color.White
        'pnl.Padding = New Padding(10)
        'pnl.Margin = New Padding(8)
        'pnl.BorderStyle = BorderStyle.FixedSingle

        'Dim lblQ As New Label()
        'lblQ.Text = "Q: " & question
        'lblQ.Font = New Font("Pyidaungsu", 10, FontStyle.Bold)
        'lblQ.AutoSize = True
        'lblQ.Top = 5

        'Dim lblA As New Label()
        'lblA.Text = "A: " & shortA
        'lblA.Font = New Font("Pyidaungsu", 10)
        'lblA.ForeColor = Color.DimGray
        'lblA.AutoSize = True
        'lblA.Top = 30

        'pnl.Controls.Add(lblQ)
        'pnl.Controls.Add(lblA)

        'flpChat.Controls.Add(pnl)

    End Sub
    Private Sub Card_Click(sender As Object, e As EventArgs)
        Dim ctrl As Control = CType(sender, Control)
        Dim pnl As Panel
        If TypeOf ctrl Is Panel Then
            pnl = CType(ctrl, Panel)
        Else
            pnl = CType(ctrl.Parent, Panel)
        End If
        Dim fullText As String = pnl.Tag.ToString()
        Dim frm As New FrmAIView()
        frm.SetText(fullText)
        frm.ShowDialog()
    End Sub
End Class