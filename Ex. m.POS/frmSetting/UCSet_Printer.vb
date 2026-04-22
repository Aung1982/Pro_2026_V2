Imports System.Data.SqlClient
Imports System.IO
Imports Newtonsoft.Json.Linq
Imports System.Threading
Public Class UCSet_Printer
    Dim U As UCSet_Printer
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCSet_Printer_Load(sender As Object, e As EventArgs) Handles Me.Load
    End Sub
    Public Sub loadIni()
        cbocPort.Items.Clear()
        For Each sp As String In My.Computer.Ports.SerialPortNames
            cbocPort.Items.Add(sp)
        Next
        'GetPrinters(cboPrinterName)
        cboWeb.Text = l_Browser
        cboComPort.Text = x_ComPort
        cboComBRate.Text = x_BuadRate
        cbocPort.Text = x_cPort
        'cboPrinterName.Text = x_PrinterName
        'CboPVrSize.Text = x_CrPrintVrSize
        'ChkPrintPrv.Checked = x_CrPrintPreview
        'ChkVrMyanmar.Checked = x_VrMyanmar
        'CboPVrStyle.Text = x_CrPrintStyle
        'If x_A5Middle = 1 Then
        '    chkPrinterMiddle.Checked = True
        '    chkPrinterLeft.Checked = False
        'Else
        '    chkPrinterMiddle.Checked = False
        '    chkPrinterLeft.Checked = True
        'End If
        Select Case x_SlipAllign
            Case "", "L"
                radSlipL.Checked = True
            Case "M"
                radSlipM.Checked = True
            Case "R"
                radSlipR.Checked = True
        End Select
        If A4img_vrStd Then LoadImgA4(Application.StartupPath & "\xData\A4Logo.jpg")
        If A5img_vrStd Then LoadImgA5(Application.StartupPath & "\xData\A5Logo.jpg")
        If Slipimg_vrStd Then LoadImgSlip(Application.StartupPath & "\xData\SlipLogo.jpg")

        If DbName = "ExcellentOfflinePOS_PRO" Then
            grpDatabase.Visible = True
        Else
            grpDatabase.Visible = False
        End If

        chkOffUpd.Visible = False
    End Sub
    Private Sub LoadImgSlip(ByVal loc_ As String)
        If File.Exists(loc_) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
            Dim bmp As New Bitmap(fs)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 100 Then
                PicSlip.Width = bmp.Width
            Else
                PicSlip.Width = 100
            End If
            If iHeight < 100 Then
                PicA5.Height = bmp.Height
            Else
                PicA5.Height = 100
            End If

            'GroupBox3.Width = PicA4.Width + 20
            'GroupBox3.Height = PicA4.Height + 30
            PicSlip.BackgroundImage = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
    End Sub
    Private Sub LoadImgA5(ByVal loc_ As String)
        If File.Exists(loc_) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
            Dim bmp As New Bitmap(fs)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 535 Then
                PicA5.Width = bmp.Width
            Else
                PicA5.Width = 535
            End If
            If iHeight < 130 Then
                PicA5.Height = bmp.Height
            Else
                PicA5.Height = 130
            End If

            GroupBox3.Width = PicA4.Width + 20
            GroupBox3.Height = PicA4.Height + 30
            PicA5.BackgroundImage = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
    End Sub
    Private Sub LoadImgA4(ByVal loc_ As String)
        If File.Exists(loc_) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
            Dim bmp As New Bitmap(fs)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 760 Then
                PicA4.Width = bmp.Width
            Else
                PicA4.Width = 760
            End If
            If iHeight < 143 Then
                PicA4.Height = bmp.Height
            Else
                PicA4.Height = 143
            End If

            GroupBox3.Width = PicA4.Width + 20
            GroupBox3.Height = PicA4.Height + 30
            PicA4.BackgroundImage = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
    End Sub
    Private Sub SaveSetting()
        x_ComPort = cboComPort.Text
        x_BuadRate = cboComBRate.Text
        x_cPort = cbocPort.Text
        'x_PrinterName = cboPrinterName.Text
        'x_CrPrintVrSize = CboPVrSize.Text
        'x_CrPrintPreview = ChkPrintPrv.Checked
        'x_VrMyanmar = ChkVrMyanmar.Checked
        'x_CrPrintStyle = CboPVrStyle.Text
        l_Browser = cboWeb.Text

        Select Case True
            Case radSlipL.Checked
                x_SlipAllign = "L"
            Case radSlipM.Checked
                x_SlipAllign = "M"
            Case radSlipR.Checked
                x_SlipAllign = "R"
            Case Else
                x_SlipAllign = "L"
        End Select
        ConfigUpdate()

        VrLanCheck()
    End Sub

    Public Sub SaveToPurchase()
        'x_VrMyanmar = ChkVrMyanmar.Checked
        'If CboPVrSize.Text = "" Or cboPrinterName.Text = "" Then
        '    MsgBox("Fill Vr. Size and Printer Name!")
        '    Exit Sub
        'End If
        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal ' "စုစုပေါင်း"
        Lbl_P(1) = Vr_Footer_Dis ' "လျော့ငွေ"
        Lbl_P(2) = "လျော့ငွေ"
        Lbl_P(3) = "အခွန်"
        Lbl_P(4) = Vr_Footer_Total ' "သင့်ငွေ"
        Lbl_P(5) = Vr_Footer_Crd_Cash ' "စရံ / ပေးချေငွေ"
        Lbl_P(6) = Vr_Footer_Crd_Rem ' "ကျန်ငွေ"
        Lbl_P(7) = "ယခင်ကျန်ငွေ"
        Lbl_P(8) = "စုစုပေါင်းကျန်ငွေ"
        Lbl_P(9) = Vr_Footer_Change

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tp2(50000), False))
        VouFooterList.Add(Tuple.Create("လျော့ငွေ", Tp2(5000), False))
        VouFooterList.Add(Tuple.Create("FOC", Tp2(5000), False))
        VouFooterList.Add(Tuple.Create("အခွန်", Tp2(5000), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp2(60000), True))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_Cash, Tp2(60000), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_Rem, Tp2(0), False))

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp2(50000)
        Lbl_Dta(1) = Tp2(5000)
        Lbl_Dta(2) = Tp2(5000)
        Lbl_Dta(3) = Tp2(10000)
        Lbl_Dta(4) = Tp2(60000)
        Lbl_Dta(5) = Tp2(60000)
        Lbl_Dta(6) = Tp2(0)
        Lbl_Dta(7) = Tp2(0)
        Lbl_Dta(8) = Tp2(0)
        Lbl_Dta(9) = Tp2(40000)

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = "U Aung Aung"
        V_lbl(1) = "Pyin Oo Lwin"
        V_lbl(2) = "09966668888"
        V_lbl(3) = "No. 1"
        V_lbl(4) = Today.Date & ": " & TimeOfDay()
        V_lbl(5) = "Zin Zin"
        V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = "Mandalay"
        V_lbl(10) = "Pyin Oo Lwin"
        'Dim i As Integer = 0
        CreateDGV_2(8)

        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = 1 ' "1"
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = "Icons  and  Stickers for your projects.  Resources made by and for designers."
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "1 set"
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = Tp2(12500)
        Prt_Vr_DGV_2.Rows(0).Cells(4).Value = Tp2(50000)
        Prt_Vr_DGV_2.Rows(0).Cells(5).Value = Tp2(1000)
        Prt_Vr_DGV_2.Rows(0).Cells(6).Value = ""
        Prt_Vr_DGV_2.Rows(0).Cells(7).Value = ""

        For i As Integer = 1 To 2
            Prt_Vr_DGV_2.Rows.Add()
            Prt_Vr_DGV_2.Rows(i).Cells(0).Value = i + 1 ' "1"
            Prt_Vr_DGV_2.Rows(i).Cells(1).Value = "ယိုးတယား ပန်းပွင့်ရိုက်"
            Prt_Vr_DGV_2.Rows(i).Cells(2).Value = "၄ ကိုက်"
            Prt_Vr_DGV_2.Rows(i).Cells(3).Value = Tp2(12500)
            Prt_Vr_DGV_2.Rows(i).Cells(4).Value = Tp2(50000)
            Prt_Vr_DGV_2.Rows(i).Cells(5).Value = Tp2(1000)
            Prt_Vr_DGV_2.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV_2.Rows(i).Cells(7).Value = ""
        Next
        'Prt_Vr_DGV_2.Rows.Clear()
        'For i As Integer = 0 To 15
        '    Prt_Vr_DGV_2.Rows.Add()
        '    Prt_Vr_DGV_2.Rows(i).Cells(0).Value = i + 1 ' "1"
        '    Prt_Vr_DGV_2.Rows(i).Cells(1).Value = "ABCD1021457"
        '    Prt_Vr_DGV_2.Rows(i).Cells(2).Value = "Icons  and  Stickers for your projects.  Resources made by and for designers. by and for designers."
        '    Prt_Vr_DGV_2.Rows(i).Cells(3).Value = "12 pcs"
        '    Prt_Vr_DGV_2.Rows(i).Cells(4).Value = Tp2(50000)
        '    Prt_Vr_DGV_2.Rows(i).Cells(5).Value = Tp2(1000)
        '    Prt_Vr_DGV_2.Rows(i).Cells(6).Value = ""
        '    Prt_Vr_DGV_2.Rows(i).Cells(7).Value = ""
        'Next

        'x_CrPrintStyle = CboPVrStyle.Text
        'Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, "U Aung Aung", False, x_CrPrintStyle, x_VrInDis)
        Global_Print(Lbl_P, Lbl_Dta, V_lbl, True, x_PrinterName, x_CrPrintVrSize, "U Aung Aung", 2, x_CrPrintStyle, x_VrInDis)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim str As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A5LeftMergin' LIMIT 1")
        If str = "" Then
            Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A5LeftMergin','0');"
            CreateTBL_Off(d)
        End If
        Dim strA4 As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A4RightMergin' LIMIT 1")
        If strA4 = "" Then
            Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A4RightMergin','40');"
            CreateTBL_Off(d)
        End If

        Select Case True
            Case radSlipL.Checked
                x_SlipAllign = "L"
            Case radSlipM.Checked
                x_SlipAllign = "M"
            Case radSlipR.Checked
                x_SlipAllign = "R"
            Case Else
                x_SlipAllign = "L"
        End Select
        SaveToPurchase()
    End Sub

    Private Sub UCSet_Printer_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        SaveSetting()
    End Sub

    Private Sub ChkVrMyanmar_CheckedChanged(sender As Object, e As EventArgs)
        VrLanCheck()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PicA4.Click
        A4img_vrStd = False
        Try
            PicA4.BackgroundImage.Dispose()
            PicA4.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        UploadPhoto()
    End Sub
    Private Sub UploadPhoto()
        OpenFileDialog1.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Dim bmp As New Bitmap(OpenFileDialog1.FileName)
            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            'Dim dWdth As Integer = 0
            'Dim 
            If iWith < 760 Then
                PicA4.Width = bmp.Width
            Else
                PicA4.Width = 760
            End If
            If iHeight < 143 Then
                PicA4.Height = bmp.Height
            Else
                PicA4.Height = 143
            End If

            GroupBox3.Width = PicA4.Width + 20
            GroupBox3.Height = PicA4.Height + 30
            PicA4.BackgroundImage = bmp
            SaveLocal(OpenFileDialog1.FileName)
        End If
    End Sub
    Private Sub SaveLocal(ByVal InFld As String)
        If InFld = "" Then
            MsgBox("Browse file location!")
            Exit Sub
        End If
        Dim file_name As String = Application.StartupPath & "\xData\A4Logo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If

        PicA4.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PicA4.BackgroundImage

        Dim bmp As New Bitmap(bm.Width, bm.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bm.Width, bm.Height)
            bmp.Save(file_name)
            A4img_vr = bmp
            A4img_vrStd = True
        End Using
    End Sub

    Private Sub PicA5_Click(sender As Object, e As EventArgs) Handles PicA5.Click
        A5img_vrStd = False
        Try
            PicA5.BackgroundImage.Dispose()
            PicA5.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        UploadPhotoA5()
    End Sub
    Private Sub UploadPhotoA5()
        OpenFileDialog2.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog2.ShowDialog() = DialogResult.OK Then
            Dim bmp As New Bitmap(OpenFileDialog2.FileName)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 535 Then
                PicA5.Width = bmp.Width
            Else
                PicA5.Width = 535
            End If
            If iHeight < 130 Then
                PicA5.Height = bmp.Height
            Else
                PicA5.Height = 130
            End If

            GroupBox4.Width = PicA5.Width + 20
            GroupBox4.Height = PicA5.Height + 30
            PicA5.BackgroundImage = bmp
            SaveLocalA5(OpenFileDialog2.FileName)
        End If
    End Sub
    Private Sub SaveLocalA5(ByVal InFld As String)
        If InFld = "" Then
            MsgBox("Browse file location!")
            Exit Sub
        End If
        Dim file_name As String = Application.StartupPath & "\xData\A5Logo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If

        PicA5.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PicA5.BackgroundImage
        Dim bmp As New Bitmap(bm.Width, bm.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
            A5img_vr = bmp
            A5img_vrStd = True
        End Using
    End Sub

    'Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '    If l_SetVr <> "" Then NavigateWebURL(l_SetVr, l_Browser)
    'End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            With FrmOwnerPwd
                .ShowDialog()
                If .OwnerPwd = True Then

                    Dim d2 As Integer = MessageBox.Show("Restore Database?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        OpenFileDialog3.Filter = "Dbase files(*.bak)|*.bak"
                        If OpenFileDialog3.ShowDialog() = Windows.Forms.DialogResult.OK Then
                            Dim BkCon As String = "DATA SOURCE=OPTI_EXTREME; Initial Catalog=Master; User Id =sa; Password =excellentsupermark;"
                            Dim conn_Bk As New SqlConnection(BkCon)
                            Dim sqlcmd As New SqlCommand("Alter DATABASE ExcellentOfflinePOS_OS Set SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE ExcellentOfflinePOS_OS FROM Disk='" + OpenFileDialog3.FileName + "' WITH REPLACE; ALTER DATABASE ExcellentOfflinePOS_OS Set MULTI_USER ", conn_Bk)
                            conn_Bk.Open()
                            sqlcmd.ExecuteNonQuery()
                            SqlConnection.ClearAllPools()
                            conn_Bk.Close()
                            MsgBox("Restore Complete!")
                        End If
                    End If
                Else
                    MsgBox("Wrong owner password!")
                End If
            End With

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnWeb_Click(sender As Object, e As EventArgs) Handles btnWeb.Click
        'Dim d2 As Integer = MessageBox.Show("Backup database?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        'If d2 = 6 Then
        '    SaveFileDialog1.CreatePrompt = True
        '    SaveFileDialog1.FileName = Today.Day & "-" & Today.Month & "-" & Today.Year & "Offline_POS_OS"
        '    SaveFileDialog1.Filter = "DatabaseBackUp (*.bak)|*.bak"
        '    If SaveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
        '        Dim sqlcmd As New SqlCommand("BACKUP DATABASE ExcellentOfflinePOS_OS TO DISK = '" & SaveFileDialog1.FileName & "'", conn) 'C:\PathtoBackup\testing.bak
        '        conn.Open()
        '        sqlcmd.ExecuteNonQuery()
        '        conn.Close()

        '        MsgBox("Backup Complete!")
        '    End If
        'End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        With FrmOwnerPwd
            .ShowDialog()
            If .OwnerPwd = True Then
                Dim d2 As Integer = MessageBox.Show("Reset Database?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then

                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("LoginUser") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/ReSetDb", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End If
            Else
                MsgBox("Wrong owner password!")
            End If
        End With
    End Sub
    'Private Function DbReSet(ByVal rKey As String) As Boolean
    '    'Dim SrvConn As String = "DATA SOURCE=" & sv & ",1433;Initial Catalog = " & db & ";User Id =sa; Password = " & SrvPwd & ";"
    '    'Dim SConn As New SqlConnection(conn)
    '    Dim Sq_ As String = "Delete From TblBalance Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCatg Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCProfile Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCurrency Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblPSaveDraft Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblPurchase Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblPurchasePrice Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSale Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblServices Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSProfile Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSSaveDraft Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblStock Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblStockTranfer Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblUnit Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblUsgDmg Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblLog Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblRePrint Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSaleUnit Where rKey = '" & rKey & "';"
    '    '    UpdSql = UpdSql & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Login Account','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & txtUName.Text & "','" & RegKey & "');"
    '    Sq_ = Sq_ & "INSERT INTO TblLog (Action,Usr,rKey) values (N'Database RESET',N'" & LoginUser & "," & LoginCashAccount & "','" & rKey & "');"
    '    Return CreateTBL(Sq_)
    'End Function

    'Private Sub chkOffUpd_Click(sender As Object, e As EventArgs) Handles chkOffUpd.Click
    '    Dim SConnString As String = ReadConn("ExConn.dll")
    '    LoginConn.ConnectionString = SConnString
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    Dim url As String = ""
    '    Dim vDetails As String = ""
    '    Dim Sq_ As String = "Select Top(1) IDate,url,vDetails,Version,Server From TblVersion where Server = 'Offline' order by aid desc"
    '    'CName,CPh,CTown,OTP
    '    da = New SqlDataAdapter(Sq_, LoginConn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        sf_versionNew = ds.Tables("E").Rows(0).Item("Version").ToString
    '        url = ds.Tables("E").Rows(0).Item("url").ToString
    '        vDetails = ds.Tables("E").Rows(0).Item("vDetails").ToString
    '    End If

    '    If sf_version <> sf_versionNew Then
    '        Dim result As DialogResult = MessageBox.Show("Excellent mPOS version. " & sf_versionNew & " Update လုပ်မည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '        Select Case result
    '            Case DialogResult.OK
    '                Dim Dtl() As String = vDetails.Split("£")
    '                '"ftp://150.95.88.225:21/Ex.m.POS(1-2-2022).zip£Ex.m.POS(1-2-2022).zip£Administrator£uGefx&dk;qmAm2021£1.0.0.3"
    '                '   "ftp://150.95.88.201:21/Ex.m.POS(31-1-2022).zip£Ex.m.POS(31-1-2022).zip£1.0.0.3£ExcellentUpd£tdwfZJvefhjrefrm@2021"
    '                Dim l_app As String = url & "£" & Dtl(0) & "£" & sf_versionNew & "£" & Dtl(1) & "£" & Dtl(2)
    '                If System.IO.File.Exists(Application.StartupPath & "\Ex.m.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\Ex.m.POS.Updater.exe", l_app)
    '                End
    '        End Select
    '    End If
    'End Sub
    Private Sub PicSlip_Click(sender As Object, e As EventArgs) Handles PicSlip.Click
        Slipimg_vrStd = False
        Try
            PicSlip.BackgroundImage.Dispose()
            PicSlip.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        UploadPhotoSlip()
    End Sub
    Private Sub UploadPhotoSlip()
        OpenFileDialog4.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog4.ShowDialog() = DialogResult.OK Then
            Dim bmp As New Bitmap(OpenFileDialog4.FileName)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 100 Then
                PicSlip.Width = bmp.Width
            Else
                PicSlip.Width = 100
            End If
            If iHeight < 100 Then
                PicSlip.Height = bmp.Height
            Else
                PicSlip.Height = 100
            End If

            'GroupBox4.Width = PicA5.Width + 20
            'GroupBox4.Height = PicA5.Height + 30
            PicSlip.BackgroundImage = bmp
            SaveLocalSlip(OpenFileDialog4.FileName)
        End If
    End Sub
    Private Sub SaveLocalSlip(ByVal InFld As String)
        If InFld = "" Then
            MsgBox("Browse file location!")
            Exit Sub
        End If
        Dim file_name As String = Application.StartupPath & "\xData\SlipLogo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If

        PicSlip.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PicSlip.BackgroundImage
        Dim bmp As New Bitmap(bm.Width, bm.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
            Slipimg_vr = bmp
            Slipimg_vrStd = True
        End Using
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        FrmSetShopData.ShowDialog()
    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmSelectVrSetup.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        FrmJobAgient.ShowDialog()
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Slipimg_vrStd = False
        Dim file_name As String = Application.StartupPath & "\xData\SlipLogo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If
        Try
            PicSlip.BackgroundImage.Dispose()
            PicSlip.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        MsgBox("Complete!")
    End Sub

    Private Sub LinkLabel3_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        A5img_vrStd = False
        Dim file_name As String = Application.StartupPath & "\xData\A5Logo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If
        Try
            PicA5.BackgroundImage.Dispose()
            PicA5.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        MsgBox("Complete!")
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        A4img_vrStd = False
        Dim file_name As String = Application.StartupPath & "\xData\A4Logo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If
        Try
            PicA4.BackgroundImage.Dispose()
            PicA4.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        MsgBox("Complete!")
    End Sub

    Private Sub chkOffUpd_Click(sender As Object, e As EventArgs) Handles chkOffUpd.Click

    End Sub
End Class
