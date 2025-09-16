Imports System.Data.SqlClient
Imports System.IO
Public Class UCNotification
    Public Shared U As UCNotification
    Private ChatCount As Integer
    Private Ex_Sq As String

    Private myImg As Image
    Private CImg As Image
    Private Chat_Table As DataTable = Nothing
    Private _toolTip As New ToolTip()
    'Dim UC_Shop As UCShop = New UCShop
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        Dim Sf_name As String = Application.StartupPath & "\xData\NotiLogo.jpg"
        If File.Exists(Sf_name) Then
            myImg = Image.FromFile(Sf_name)
        Else
            myImg = Image.FromFile(Application.StartupPath & "\xData\NonNoti.jpg")
        End If

        Dim cf_name As String = Application.StartupPath & "\xData\Notiom.jpg"
        If File.Exists(cf_name) Then
            CImg = Image.FromFile(cf_name)
        End If
        Ex_Sq = ""
        LoadChatAID()
        Dim RCount As Integer = txtMsg.Lines.Count
        If RCount = 0 Then
            BackgroundWorker1.RunWorkerAsync(RCount)
        End If
        Timer1.Start()

    End Sub
    Private Sub UCChat_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        CImg.Dispose()
        CImg = Nothing
        myImg.Dispose()
        myImg = Nothing
        Timer1.Stop()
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
        'If l_f = 0 Then
        '    txtMsg.SelectionAlignment = HorizontalAlignment.Left
        'Else
        '    txtMsg.SelectionAlignment = HorizontalAlignment.Right
        'End If
        txtMsg.[Select]([end], 0)
        txtMsg.ScrollToCaret()
    End Sub

    Public Sub LoadSMS(ByVal Ct_ As Integer)
        Try
            ''TblNoti AID,IDate,iTime,Title,Body,FrmNoti,SfNoti,RStd
            'Dim Sq_ As String = "Select AID,IDate,iTime,Title,Body,FrmNoti,SfNoti,RStd From TblNoti Where rKey = '" & RegKey & "'  and AID > '" & ChatCount & "' order by AID ASC"
            'If Ct_ = 0 Then
            '    Sq_ = "Select AID,IDate,iTime,Title,Body,FrmNoti,SfNoti,RStd From TblNoti Where rKey = '" & RegKey & "'  order by AID ASC"
            'End If
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            'Chat_Table = ds.Tables("E")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            If Chat_Table.Rows.Count > 0 Then
                '   ''TblNoti AID,IDate,iTime,Title,Body,FrmNoti,SfNoti,RStd
                For i As Integer = 0 To Chat_Table.Rows.Count - 1
                    If Chat_Table.Rows(i).Item("FrmNoti").ToString = "" Then
                        rtb_AppendText(Ft11b, Color.Blue, SystemColors.Control, "", False, True)
                        rtb_AppendText(Ft12b, Color.Blue, SystemColors.Control, Chat_Table.Rows(i).Item("Title").ToString + vbCrLf, False, False)
                        rtb_AppendText(Ft10, Color.Black, SystemColors.Control, Chat_Table.Rows(i).Item("Body").ToString + vbCrLf, False, False)
                        rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, Chat_Table.Rows(i).Item("IDate") & " " & Chat_Table.Rows(i).Item("ITime") + vbCrLf, False, False)
                        rtb_AppendText(Ft8i, Color.Gray, SystemColors.Control, "------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------" + vbCrLf, False, False)
                    Else
                        rtb_AppendText(Ft11b, Color.Red, SystemColors.Control, "", True, True)
                        rtb_AppendText(Ft12b, Color.Red, SystemColors.Control, Chat_Table.Rows(i).Item("Title").ToString + vbCrLf, True, False)
                        rtb_AppendText(Ft10, Color.Black, SystemColors.Control, Chat_Table.Rows(i).Item("Body").ToString + vbCrLf, False, False)
                        rtb_AppendText(Ft7i, Color.Gray, SystemColors.Control, Chat_Table.Rows(i).Item("IDate") & " " & Chat_Table.Rows(i).Item("ITime") + vbCrLf, True, False)
                        rtb_AppendText(Ft8i, Color.Gray, SystemColors.Control, "------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------" + vbCrLf, False, False)
                    End If
                    If Chat_Table.Rows(i).Item("RStd") = 0 Then
                        'Ex_Sq = Ex_Sq & "Update TblNoti Set RStd = '1' Where AID = '" & Chat_Table.Rows(i).Item("AID") & "';"
                    End If
                Next
                ChatCount = Chat_Table.Rows(Chat_Table.Rows.Count - 1).Item("AID")
                UpdSrKey()
            End If
            If Ex_Sq <> "" Then CreateTBL(Ex_Sq)
            'UC_Shop.U.lbl_NotiPlus.Text = ""
            Chat_Table = Nothing
        Catch ex As Exception

        End Try
        Timer1.Start()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
        Dim RCount As Integer = txtMsg.Lines.Count
        BackgroundWorker1.RunWorkerAsync(RCount)
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        LoadSMS(e.Argument)
    End Sub
    Private Sub UpdSrKey()
        Dim q_ As String = "Update TblConfig Set Valx = '" & ChatCount & "' Where Title = 'NotiCount';"
        CreateTBL_Off(q_)
        'GrantAccess(Application.StartupPath & "\Config.ini")
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        'IniFileConfig.SetKeyValue("CONFIG", "NotiCount", ChatCount)
        'IniFileConfig.Save(Application.StartupPath & "\Config.ini")
    End Sub
    Private Sub LoadChatAID()
        ChatCount = GetString_to_ID_off("Select Top(1) Valx From TblConfig Where Title = 'NotiCount'")
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        'ChatCount = IniFileConfig.GetSection("CONFIG").GetKey("NotiCount").Value
    End Sub
End Class
