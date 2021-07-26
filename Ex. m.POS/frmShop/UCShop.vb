Imports System.Data.SqlClient
Imports System.Management
Imports System.IO
Public Class UCShop
    Public Shared U As UCShop
    Public Shared lblStd As Label
    Dim InAmt As Double
    Dim WdAmt As Double
    Dim upload_img As String
    Dim photobyte As Byte()
    Dim cmd As SqlCommand
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub loadIni()
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        lblStd = Me.lblLoginStd
        lblShopName.Text = x_ShpName
        lblOther.Text = x_Shpinfo
        lblAcNo.Text = RegAcNo
        lblExpDate.Text = LoginExpDate
        If LoginStore = "" Or LoginUser = "" Or LoginCounter = "" Then
            lblStd.Text = "အသုံးပြုသူ ဝင်ရောက်ထားခြင်းမရှိပါ"
            lblStd.ForeColor = Color.Red
        Else
            lblStd.Text = "အသုံးပြုသူ ဝင်ရောက်ပြီးဖြစ်ပါသည်။"
            lblStd.ForeColor = Color.DarkGreen
            cboStore.Text = LoginStore
            CboUName.Text = LoginStore
            cboCounter.Text = LoginCounter
        End If
        WdAmt = 0
        InAmt = 0
        LoadImg()
    End Sub

    Private Sub LoadImg()
        Dim fileLoc As String = Application.StartupPath & "\xData\ShopLogo.jpg"
        If File.Exists(fileLoc) Then
            Dim img As Image = Image.FromFile(fileLoc)
            PictureBox1.BackgroundImage = img
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cboStore.Text = "" Or CboUName.Text = "" Or cboStore.Text = "" Then
            MsgBox("အချက်အလက်ပြည့်စုံစွာထည့်ပါ")
            Exit Sub
        End If
        Dim St_Sql As String = "Select Top(1)  ISNULL(StoreStd,0) As StoreStd,StoreDate,ISNULL(StartVrNo,'') As StartVrNo From TblStore where rKey = '" & RegKey & "' and Store = N'" & cboStore.Text & "'"
        Dim ds As New DataSet
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(St_Sql, conn)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            If ds.Tables("E").Rows(0).Item("StoreStd") = 0 Then
                With FrmCashierPwd
                    .St_ = cboStore.Text
                    .Ctr_ = cboCounter.Text
                    .Usr_ = CboUName.Text
                    .ShowDialog()
                    Form1.lblShop.Text = cboStore.Text
                    txtSDate.Text = LoginDate
                    If .loginStd = True Then CtAmtSet()
                End With
            End If
            With FrmCPwd
                txtSDate.Text = LoginDate
                LoginDate = ds.Tables("E").Rows(0).Item("StoreDate")
                LoginStVrNo = ds.Tables("E").Rows(0).Item("StartVrNo").ToString
                .St_ = cboStore.Text
                .Ctr_ = cboCounter.Text
                .Usr_ = CboUName.Text
                .ShowDialog()
                txtSDate.Text = LoginDate
                Form1.lblShop.Text = cboStore.Text
                If .loginStd = True Then CtAmtSet()
            End With
        Else
            MsgBox("Empty store!")
        End If
    End Sub
    Private Sub txtopAmt_TextChanged(sender As Object, e As EventArgs) Handles txtOpAmt.TextChanged
        Dim BAmt As Double = ChangeNumber(txtBlc.Text)
        Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        If BAmt = OAmt Then
            WdAmt = 0
            InAmt = 0
        Else
            If BAmt > OAmt Then
                WdAmt = BAmt - OAmt
                InAmt = 0
            Else
                InAmt = OAmt - BAmt
                WdAmt = 0
            End If
        End If
    End Sub
    Private Sub CtAmtSet()
        Dim M_ As String = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Login','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey & "');"
        Dim BAmt As Double = ChangeNumber(txtBlc.Text)
        Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        'If BAmt = OAmt Then
        '    If CtrClose = True Then
        '        ClosingCounter()
        '    End If
        '    'Me.Close()
        '    Exit Sub
        'End If
        'Dim outAmt As Double = ChangeNumber(txtWtdraw.Text)
        'Dim inAmt As Double = ChangeNumber(txtInAmt.Text)

        'TblCounterInOut AID,IDate,CtrAID,InAmt,OutAmt,Abt,Remark,rKey
        Dim Abt As String = "ကောင်တာဖွင့်ငွေ"
        Dim CetAID As String = "(Select Top(1) AID From TblCounter Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "')"
        M_ = M_ & "INSERT INTO TblCounterInOut (IDate,CtrAID,InAmt,OutAmt,Abt,Remark,Usr,rKey) values ('"
        If WdAmt > 0 Then
            M_ = M_ & LoginDate & "'," & CetAID & ",'0','" & WdAmt & "',N'" & Abt & "',N'',N'" & LoginUser & "','" & RegKey & "');"
        Else
            M_ = M_ & LoginDate & "'," & CetAID & ",'" & InAmt & "','0',N'" & Abt & "',N'',N'" & LoginUser & "','" & RegKey & "');"
        End If

        If CreateTBL(M_) = True Then
            'If CtrClose = True Then
            '    ClosingCounter()
            'End If
            'Me.Close()
        Else
            MsgBox("Faill Counter opening!")
        End If
    End Sub
    'Private Sub ClosingCounter()
    '    Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
    '    Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Logout','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey & "');"
    '    If CreateTBL(Sq) = True Then
    '        'MsgBox("User Logout!")
    '        Dim d2 As Integer = MessageBox.Show("ဆိုင်ပိတ်ရန်အတွက် Press (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Me.Close()
    '            FrmCloseCounter.ShowDialog()
    '        Else
    '            Me.Close()
    '            FrmMainForm.Close()
    '            FrmLogin.Show()
    '            Exit Sub
    '        End If
    '    End If
    'End Sub

    'Private Sub cboCounter_TextChanged(sender As Object, e As EventArgs) Handles cboCounter.TextChanged
    '    GetCtAmt()
    '    'txtOpAmt.Text = Tp(FrmCloseCounter.LoadOpening(" and IDate >= '" & LoginDate & "'", txtStore.Text))
    'End Sub
    'Private Sub GetCtAmt()
    '    Dim CetAID As String = "(Select Top(1) AID From TblCounter Where Counter = N'" & cboCounter.Text & "' and rKey = '" & RegKey & "')"
    '    Dim C_Purchase As String = "Select ISNULL((Sum(ISNULL(InAmt,0)) - Sum(ISNULL(OutAmt,0))),0) As Blc"
    '    C_Purchase = C_Purchase & " from TblCounterInOut  As S Where rKey = '" & RegKey & "' and IDate = '" & txtSDate.Text & "' and CtrAID = " & CetAID
    '    Dim OpAmt As Double = GetString_to_Double(C_Purchase)
    '    txtBlc.Text = OpAmt
    '    txtOpAmt.Text = OpAmt
    'End Sub

    'Private Sub cboStore_TextChanged(sender As Object, e As EventArgs) Handles cboStore.TextChanged
    '    If cboStore.Text <> "" Then
    '        Dim St_Sql As String = "Select Top(1)  ISNULL(StoreStd,0) As StoreStd,StoreDate,StartVrNo From TblStore where rKey = '" & RegKey & "' and Store = N'" & cboStore.Text & "'"
    '        Dim ds As New DataSet
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter(St_Sql, conn)
    '        da.Fill(ds, "E")
    '        If ds.Tables("E").Rows.Count > 0 Then
    '            If ds.Tables("E").Rows(0).Item("StoreStd") = 1 Then
    '                txtSDate.Text = ds.Tables("E").Rows(0).Item("StoreDate")
    '            End If
    '        End If
    '    End If
    'End Sub

    'Private Sub txtSDate_ValueChanged(sender As Object, e As EventArgs) Handles txtSDate.ValueChanged
    '    If cboCounter.Text <> "" Then
    '        GetCtAmt()
    '    End If
    'End Sub
    Private Sub UploadPhoto()
        OpenFileDialog1.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            PictureBox1.Image = System.Drawing.Image.FromFile(OpenFileDialog1.FileName)
            SaveLocal()
        End If
    End Sub
    Private Sub SaveLocal()
        Dim file_name As String = Application.StartupPath & "\xData\ShopLogo.jpg"
        If File.Exists(file_name) Then
            PictureBox1.Image.Dispose()
            PictureBox1.Image = Nothing
            PictureBox1.ImageLocation = ""
            IO.File.Delete(file_name)
        End If
        Dim bm As Bitmap = PictureBox1.Image
        bm.Save(file_name, System.Drawing.Imaging.ImageFormat.Jpeg)
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        UploadPhoto()
    End Sub
    Private Sub UCShop_Load(sender As Object, e As EventArgs) Handles Me.Load
        'cbo_Store = Me.cboStore
    End Sub
End Class
