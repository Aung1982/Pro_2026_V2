Imports System.Data.SQLite
Imports System.Windows.Forms
Public Class Form1

    Dim UC_Purchase As UC_P2 = New UC_P2
    Dim UC_PurchaseOut As UC_POut2 = New UC_POut2

    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut

    Dim UC_SettingOut As UCSettingOutLine = New UCSettingOutLine
    Dim UC_SetAdding As UCSet_Adding = New UCSet_Adding

    Dim UC_RtnOut As UCRtnOut = New UCRtnOut
    Dim UC_RtnEdit As UCRtnEdit = New UCRtnEdit

    Dim UC_RptOut As UCRptOut = New UCRptOut
    Dim UC_RptPSale As UCRpt_PS = New UCRpt_PS

    Dim UC_IOIn As UCOthIn = New UCOthIn
    Dim UC_IOUnder As UCIOOut = New UCIOOut

    Dim UC_Shop As UCShop = New UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut

    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer

    Public Sub UCFormPanel(ByVal v1 As Object, ByVal pnl As Panel)
        If pnl.Controls.Count > 0 Then
            pnl.Controls.RemoveAt(0)
        End If
        pnl.Controls.Clear()
        Dim UC As UserControl = TryCast(v1, UserControl)
        UC.Dock = DockStyle.Fill
        UC.AutoSize = True

        pnl.Controls.Add(UC)
        UC.Show()
    End Sub
    Public Function Ctrl_Check(ByVal pnl As Panel, ByVal pnlName As String) As Boolean
        If pnl.Controls.Count > 0 Then
            If pnl.Controls(0).Name = pnlName Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If IsConnectedToInternet() = False Then
            MsgBox("Internet မရပါ!")
            Exit Sub
        End If
        If ChkLoginUserStd() = False Then
            MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            Exit Sub
        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub

        SetClr()
        UCFormPanel(UC_Purchase, Panel_Main)
        UCFormPanel(UC_PurchaseOut, Panel_Out)
        UC_PurchaseOut.OthClick(True)
        Button2.BackColor = Sl_ClrM
        UC_Purchase.LoadIni()
        UC_PurchaseOut.InClr()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ChkLoginUserStd() = False Then
            MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            Exit Sub
        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        UC_SaleOut.InClr()
        UCFormPanel(UC_Sale, Panel_Main)
        UCFormPanel(UC_SaleOut, Panel_Out)
        UC_SaleOut.OthClick(True)
        UC_SaleOut.PnlTran.Visible = False
        UC_Sale.LoadSaleSetting()
        Button1.BackColor = Sl_ClrM
    End Sub
    Public Sub SetClr()
        Button14.BackColor = N_Clr
        Button1.BackColor = N_Clr
        Button2.BackColor = N_Clr
        Button4.BackColor = N_Clr
        Button5.BackColor = N_Clr
        Button6.BackColor = N_Clr
        Button7.BackColor = N_Clr
        Button8.BackColor = N_Clr
    End Sub
    Private Function ChkData_Purchase() As Boolean
        If UC_P2.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    UC_P2.U.SaveDraft()
                    Return True
                Case DialogResult.No
                    UC_P2.dt_Src.Rows.Clear()
                    UC_P2.Dgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function
    Private Function ChkData_Sale() As Boolean
        If UCSale.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    With FrmSaleSdraftCName
                        .ShowDialog()
                        UC_Sale.SaveDraft(.txtSearch.Text)
                    End With
                    'UCSale.U.SaveDraft()
                    Return True
                Case DialogResult.No
                    UCSale.dt_Src.Rows.Clear()
                    UCSale.SDgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function
    Private Sub Load_Counter()
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select Counter From TblCounter", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Counter") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        UC_Shop.cboCounter.DataSource = ds.Tables("A")
        UC_Shop.cboCounter.DisplayMember = "Counter"
    End Sub
    Private Sub Load_User()
        '"Select DISTINCT UserName from TblLogin As S Where rKey = '" & RegKey & "'"
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select UserName From TblLogin", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UserName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        UC_Shop.CboUName.DataSource = ds.Tables("A")
        UC_Shop.CboUName.DisplayMember = "UserName"
    End Sub
    Private Sub AddDtRow()
        Dim tableStyle As DataTable = New DataTable()
        Dim idColumn As DataColumn = New DataColumn("ID", GetType(Integer))
        tableStyle.Columns.Add(idColumn)
        About_Table = tableStyle
        AboutOut_Table = tableStyle
        Sup_Table = tableStyle
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        AddDtRow()
        LoadIniPrintXml()
        GetAppSetting()
        Load_Counter()
        Load_User()
        UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        UCSaleOut.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        If Std_Currency <> "" Then
            Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency LIMIT 1") ' ds.Tables("Cat").Rows(0).Item("Amt").ToString
            Currency_AID = GetString_to_Double_off("Select AID From TblCurrency  LIMIT 1") 'ds.Tables("Cat").Rows(0).Item("AID").ToString
        End If

        ReadXmlPSetUp("PageSetup")
        AllStoreLoad()
        AllLoadCust()

        SetClr()
        UCFormPanel(UC_Shop, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        UC_Shop.loadIni()
        Button14.BackColor = Sl_ClrM
        GetPrinters(FrmSelectVrSetup.cboPrinterName)
        lblShop.Text = ""

        CreateDGV_2(5)
        CreateDGV(5)
        lblNet.Text = ""
        Timer2.Start()
        Timer1.Start()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If IsConnectedToInternet() = False Then
            MsgBox("Internet မရပါ!")
            Exit Sub
        End If
        If ChkLoginUserStd() = False Then
            MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            Exit Sub
        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub

        SetClr()

        Button7.BackColor = Sl_ClrM
        UCFormPanel(UC_SetAdding, Panel_Main)
        UCFormPanel(UC_SettingOut, Panel_Out)
        UC_SetAdding.LoadIni()
        UC_SettingOut.InClr()
        UC_SettingOut.lblAdding.ForeColor = Sl_ClrM
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        Dim Ct_msg As String = "(" & LoginCounter & ") မှထွက်ပြီးဖြစ်ပါသည်။"
        Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
        Sq = Sq & "Update TblAccount Set LogInStd = '0' Where UserName = '" & RegAcNo & "' and rKey = '" & RegKey & "';"
        Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Logout Counter','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "," & LoginCounter & "','" & RegKey & "');"

        Dim result As DialogResult = MessageBox.Show("ဆိုင်ပိတ်ရန်အတွက် (Yes), ကောင်တာမှထွက်ရန်အတွက် (No), ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
        Select Case result
            Case DialogResult.Yes
                Dim ShpOpStd As Integer = GetString_to_ID("Select Top(1) StoreStd From TblStore Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'")
                If ShpOpStd = 1 Then
                    Dim d2 As Integer = MessageBox.Show("ဆိုင်ပိတ်ရန်အတွက် (Yes) || ကောင်တာမှထွက်ရန်အတွက် (No)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        Sq = Sq & "Update TblStore Set StoreStd = 0 where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"
                        Dim Ck_ID As String = GetID_to_String("Select StName From TblSOpening Where IDate = N'" & LoginDate & "' and Store = N'" & LoginStore & "' and rKey = '" & RegKey & "'")
                        If Ck_ID = "" Then
                            Ins_op(LoginStore)
                        End If
                        Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
                    End If
                Else
                    MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
                End If
            Case DialogResult.No

            Case DialogResult.Cancel
                Exit Sub
        End Select
        If CreateTBL(Sq) = True Then
            If Ct_msg <> "" Then
                MsgBox(Ct_msg)
            End If
            End
        End If
    End Sub
    Public Sub Ins_op(ByVal St As String)
        Dim Dt As String = "(Select Sum(D.Qty * D.Price) From TblPurchasePrice As D WHERE D.SName = S.Barcode and D.Store = S.Store and rKey = '" & RegKey & "') As Amt,"
        Dim Dta As String = "(Select Top(1) StoreDate From TblStore As D where D.rKey = '" & RegKey & "' and D.Store = S.Store) as IDate"
        Dim Sq_ As String = "Select " & Dta & ",Barcode As StName,(Qty) As Qty," & Dt & "Store,'" & RegKey & "' as rKey  from TblStock As S Where Store = N'" & St & "' and rKey = '" & RegKey & "'"
        If CreateTBL("INSERT INTO TblSOpening (IDate,StName,Qty,Amt,Store,rKey)  " & Sq_) = False Then
            MsgBox("Error, input opening stock error!")
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If IsConnectedToInternet() = False Then
            MsgBox("Internet မရပါ!")
            Exit Sub
        End If
        If ChkLoginUserStd() = False Then
            MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            Exit Sub
        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
            End
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        UC_RtnOut.InClr()
        UCFormPanel(UC_RtnEdit, Panel_Main)
        UCFormPanel(UC_RtnOut, Panel_Out)
        UC_RtnOut.btnEdit.BackColor = Sl_Clr
        UC_RtnOut.btnEdit.ForeColor = Sl_Clr
        UC_RtnEdit.LoadIni()
        Button4.BackColor = Sl_ClrM
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If IsConnectedToInternet() = False Then
            MsgBox("Internet မရပါ!")
            Exit Sub
        End If
        If ChkLoginUserStd() = False Then
            MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            Exit Sub
        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub

        If Sup_Table.Rows.Count = 0 Then
            Get_Supllier()
        End If

        SetClr()
        UC_RptOut.InClr()
        UCFormPanel(UC_RptPSale, Panel_Main)
        UCFormPanel(UC_RptOut, Panel_Out)
        UC_RptOut.btnBuySale.BackColor = Sl_Clr
        UC_RptOut.btnBuySale.ForeColor = Sl_Clr
        UC_RptPSale.IniClr()
        UC_RptPSale.btnSale.BackColor = Sl_ClrM
        UC_RptPSale.btnSale.ForeColor = Color.White
        UC_RptPSale.AddCombo()
        UC_RptPSale.LoadIni()
        UC_RptPSale.DGVSale.Visible = True
        UC_RptOut.LoadIni()
        UC_RptPSale.DoSle = "Sale"
        Button5.BackColor = Sl_ClrM
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If IsConnectedToInternet() = False Then
            MsgBox("Internet မရပါ!")
            Exit Sub
        End If
        If ChkLoginUserStd() = False Then
            MsgBox(LoginUser & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            Exit Sub
        End If
        If LoginStore = "" Then
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        UCFormPanel(UC_IOIn, Panel_Main)
        UCFormPanel(UC_IOUnder, Panel_Out)
        Button6.BackColor = Sl_ClrM
        UC_IOUnder.InClr()
        UC_IOUnder.LoadIni()
        UC_IOIn.LoadIni()
        UC_IOIn.IniClr()

        UC_IOIn.cboName.DataSource = Cust_Table
        UC_IOIn.cboName.DisplayMember = "CName"
        UC_IOUnder.btnIn.BackColor = Sl_Clr
        UC_IOUnder.btnIn.ForeColor = Sl_Clr
        UC_IOIn.DoSle = "Customer"
        UC_IOIn.btnCust.BackColor = Sl_ClrM
        UC_IOIn.btnCust.ForeColor = Color.White

        UC_IOIn.txtDis.Text = "0"
        UC_IOIn.txtDis.Enabled = True
    End Sub
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If LoginStore <> "" Then
            If ChkData_Purchase() = False Then Exit Sub
            If ChkData_Sale() = False Then Exit Sub
        End If
        SetClr()
        UCFormPanel(UC_Shop, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        UC_Shop.loadIni()
        Button14.BackColor = Sl_ClrM
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If IsConnectedToInternet() = True Then
            lblConnection.Text = ""
        Else
            lblConnection.Text = "No internet connection."
        End If
    End Sub
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale LIMIT 1")
        If Chk <> 0 Then
            If IsConnectedToInternet() = True Then
                Timer2.Stop()
                BackgroundWorker1.RunWorkerAsync(Chk)
            End If
            lblNet.Text = "HAVE OFFLINE SALE DATA"
        Else
            lblNet.Text = ""
        End If
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If lblNet.Text <> "" Then
            Timer2.Start()
        Else
            Timer2.Stop()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        OfflineSaleOnline(e.Argument)
    End Sub
End Class
