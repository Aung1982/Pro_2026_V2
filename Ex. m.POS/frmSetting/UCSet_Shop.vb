Imports System.Data.SqlClient
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Xls.Core.Spreadsheet.ConditionalFormatting
Public Class UCSet_Shop
    Dim U As UCSet_Shop

    Dim St_SaleD, SalePPrice, StockPM, is_Expired, is_Imei, is_Consig, is_Deli, is_Tax, is_SaleDuDt, is_SaleFoc, is_PurchaseFoc As Boolean
    Dim St_NumSP, St_Gp As Integer
    Dim cury_ As String

    Private Sub UCSet_Shop_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmSalePerson.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MsgBox("အကြမ်းအမြတ်တွက်ချက်သည့်ပုံစံကို ဆိုင်စဖွင့်ချိန်တွင် တစ်ကြိမ်သာ သတ်မှတ်သင့်ပါသည်။ ဆိုင်ဖွင့်ပြီးနောက်ပိုင်း တွက်ချက်သည့်ပုံစံပြောင်းလျင် အကြမ်းအမြတ်မမှန်နိုင်ပါ။")
    End Sub

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub chkTax_CheckedChanged(sender As Object, e As EventArgs) Handles chkTax.CheckedChanged
        txtTaxPer.Text = ""
        txtTaxPer.Enabled = chkTax.Checked
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        FrmDeli.ShowDialog()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim jsonObjectnew As New JObject()
        Dim NewDate As String = St_AppRegDate.Year.ToString & "-" & txtBgMonth.Text & "-" & txtBgDay.Text
        Try
            St_AppRegDate = Date.ParseExact(NewDate, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
        Catch ex As Exception
            MsgBox(ex.Message & " ရက်/လ ဂဏန်း ၂ လုံးဖြစ်ရမည်။")
            Exit Sub
        End Try
        jsonObjectnew("NewDate") = NewDate
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdAddingData_Bgd", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            'If responseDictnew("std") = 0 Then

            'End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        frmServices.ShowDialog()
    End Sub

    Public Sub LoadIni()
        St_NumSP = St_NumSalePrice
        cury_ = Std_Currency
        St_SaleD = is_SaleInDis
        SalePPrice = is_SalePPrice
        StockPM = is_StockQtyNoSale
        'St_StkAdj = St_StockAdj
        is_Expired = is_ExpiredUsed
        is_Imei = is_ImeiUsed
        is_Consig = is_Consigment
        is_Deli = is_Delivery
        is_Tax = is_TaxInclude
        is_SaleDuDt = is_SaleDueDate
        is_SaleFoc = is_SaleFocUsed
        is_PurchaseFoc = is_PurchaseFocUsed

        chkDis.Checked = is_SaleInDis
        chkSalePPrice.Checked = is_SalePPrice
        chkStockPM.Checked = is_StockQtyNoSale

        chkExpDate.Checked = is_ExpiredUsed
        chkIMEI.Checked = is_ImeiUsed
        ChkConsign.Checked = is_Consigment
        chkDeliUsed.Checked = is_Delivery
        chkTax.Checked = is_TaxInclude
        If chkTax.Checked Then
            txtTaxPer.Text = get_TaxPer
        End If
        chkDueDate.Checked = is_SaleDueDate
        ChkFOC.Checked = is_SaleFocUsed
        ChkFOCPurchase.Checked = is_PurchaseFocUsed
        txtTaxPer.Enabled = is_TaxInclude
        'New ############

        Dim Path_ As String = Application.StartupPath & "\xData\xCurrency"
        cboCurrency.Items.Clear()
        cboCurrency.Items.Add("")
        Dim fileEntries As String() = IO.Directory.GetFiles(Path_, "*.png")
        Dim fileName As String
        For Each fileName In fileEntries
            If (System.IO.File.Exists(fileName)) Then
                Dim Of_ As String = fileName.Substring(Path_.Count + 1, 3)
                cboCurrency.Items.Add(Of_)
            End If
        Next

        cboCurrency.Text = Std_Currency
        If St_NumSalePrice = 4 Then
            St_NumSalePrice = 3
        End If
        'Last Purchase Price 0
        'Average 1
        'FIFO 2
        AddComboRptType()
        St_Gp = St_GpCalculationType
        cboGPCalculate.SelectedIndex = St_GpCalculationType
        cboSalePrice.SelectedIndex = St_NumSalePrice - 1

        txtBgDay.Text = St_AppRegDate.Day.ToString()
        txtBgMonth.Text = St_AppRegDate.Month.ToString()

        'If St_GpCalculationType = 0 Then
        '    cboGPCalculate.Enabled = True
        'Else
        '    cboGPCalculate.Enabled = False
        'End If
        If St_GpCalculationType = 3 Or St_GpCalculationType = 2 Then
            cboGPCalculate.Enabled = False
        Else
            cboGPCalculate.Enabled = True
        End If
    End Sub

    Public Sub AddComboRptType()
        cboGPCalculate.Items.Clear()
        cboGPCalculate.Items.Add("Last Price")
        cboGPCalculate.Items.Add("Average")
        cboGPCalculate.Items.Add("FIFO")
        cboGPCalculate.Items.Add("LIFO")

        '    If St_GpCalculationType > 1 Then
    End Sub

    Private Sub UCSet_Adding_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        UpdAddingData()
    End Sub

    Private Sub UpdAddingData()
        If P_Sett_Info = 0 Then
            MsgBox("Not Allowed, can't update data!")
            Exit Sub
        End If

        Dim StrCry As String = ""
        If cboCurrency.Text <> "" Then StrCry = "Select Currency(" & cboCurrency.Text & "),"
        Dim lg As String = ""

        cury_ = cboCurrency.Text
        If cury_ <> Std_Currency Then
            If StrCry <> "" Then
                lg = lg & StrCry
            Else
                lg = lg & Std_Currency & "  (Off),"
            End If
        End If

        St_SaleD = chkDis.Checked
        If is_SaleInDis <> St_SaleD Then
            If chkDis.Checked = True Then
                lg = lg & "အရောင်းတွင် Item တစ်ခုချင်းအား Discount ပေးမည် (On),"
            Else
                lg = lg & "အရောင်းတွင် Item တစ်ခုချင်းအား Discount ပေးမည် (Off),"
            End If
        End If
        SalePPrice = chkSalePPrice.Checked
        If is_SalePPrice <> SalePPrice Then
            If chkSalePPrice.Checked = True Then
                lg = lg & "အရောင်း ပစ္စည်းရှာခြင်းတွင် ဝယ်ဈေးဖေါ်ပြမည် (On),"
            Else
                lg = lg & "အရောင်း ပစ္စည်းရှာခြင်းတွင် ဝယ်ဈေးဖေါ်ပြမည် (Off),"
            End If
        End If

        StockPM = chkStockPM.Checked
        If StockPM <> is_StockQtyNoSale Then
            If chkStockPM.Checked = True Then
                lg = lg & "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (On),"
            Else
                lg = lg & "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (Off),"
            End If
        End If

        is_Expired = chkExpDate.Checked
        If is_Expired <> is_ExpiredUsed Then
            If chkExpDate.Checked = True Then
                lg = lg & "Expired Date အသုံးပြုမည် (On),"
            Else
                lg = lg & "Expired Date အသုံးပြုမည် (Off),"
            End If
        End If

        is_Imei = chkIMEI.Checked
        If is_Imei <> is_ImeiUsed Then
            If chkIMEI.Checked = True Then
                lg = lg & "IMEI အသုံးပြုမည် (On),"
            Else
                lg = lg & "IMEI အသုံးပြုမည် (Off),"
            End If
        End If

        is_Consig = ChkConsign.Checked
        If is_Consig <> is_Consigment Then
            If ChkConsign.Checked = True Then
                lg = lg & "Consigment အဝယ် အသုံးပြုမည် (On),"
            Else
                lg = lg & "Consigment အဝယ် အသုံးပြုမည် (Off),"
            End If
        End If

        is_Deli = chkDeliUsed.Checked
        If is_Deli <> is_Delivery Then
            If chkDeliUsed.Checked = True Then
                lg = lg & "Deli Setting (On),"
            Else
                lg = lg & "Deli Setting (Off),"
            End If
        End If

        is_Tax = chkTax.Checked
        If is_Tax <> is_TaxInclude Then
            If chkTax.Checked = True Then
                lg = lg & "အရောင်းတွင် Tax အသုံးပြုမည် (On), "
                lg = lg & "Tax(" & ChangeNumber(txtTaxPer.Text) & "),"
            Else
                lg = lg & "အရောင်းတွင် Tax အသုံးပြုမည် (Off),"
            End If
        End If

        is_SaleDuDt = chkDueDate.Checked
        If is_SaleDuDt <> is_SaleDueDate Then
            If chkDueDate.Checked = True Then
                lg = lg & "အရောင်း Due Date အသုံးပြုမည် (On),"
            Else
                lg = lg & "အရောင်း Due Date အသုံးပြုမည် (Off),"
            End If
        End If

        is_SaleFoc = ChkFOC.Checked
        If is_SaleFoc <> is_SaleFocUsed Then
            If ChkFOC.Checked = True Then
                lg = lg & "အရောင်း FOC အသုံးပြုမည် (On),"
            Else
                lg = lg & "အရောင်း FOC အသုံးပြုမည် (Off),"
            End If
        End If

        is_PurchaseFoc = ChkFOCPurchase.Checked
        If is_PurchaseFoc <> is_PurchaseFocUsed Then
            If ChkFOCPurchase.Checked = True Then
                lg = lg & "အဝယ် FOC အသုံးပြုမည် (On),"
            Else
                lg = lg & "အဝယ် FOC အသုံးပြုမည် (Off),"
            End If
        End If

        St_NumSP = cboSalePrice.SelectedIndex + 1
        Dim StrSp As String = "ရောင်းဈေး(" & St_NumSP & "),"
        If St_NumSP <> St_NumSalePrice Then
            lg = lg & StrSp & " သို့ ပြင်ခြင်း,"
        End If

        St_Gp = cboGPCalculate.SelectedIndex
        Dim StrGp As String = "အကြမ်းအမြတ်တွက်ချက်သည့်ပုံစံ (" & cboGPCalculate.Text & "),"
        If St_Gp <> St_GpCalculationType Then
            lg = lg & StrGp & " သို့ ပြင်ခြင်း,"
        End If

        'cury_ = Std_Currency
        'St_NumSP = St_NumSalePrice
        'St_SaleD = is_SaleInDis
        'SalePPrice = is_SalePPrice
        'StockPM = is_StockQtyNoSale
        'St_StkAdj = St_StockAdj
        'is_Expired = is_ExpiredUsed
        'is_Imei = is_ImeiUsed
        'is_Consig = is_Consigment
        'is_Deli = is_Delivery
        'is_Tax = is_TaxInclude
        'is_SaleDuDt = is_SaleDueDate
        'is_SaleFoc = is_SaleFocUsed
        Dim tx As Double = ChangeNumber(txtTaxPer.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("cboCurrency") = cboCurrency.Text
        jsonObjectnew("St_NumSP") = St_NumSP
        jsonObjectnew("St_SaleD") = rv(St_SaleD)
        jsonObjectnew("SalePPrice") = rv(SalePPrice)
        jsonObjectnew("StockPM") = rv(StockPM)
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("is_Deli") = rv(is_Deli)
        jsonObjectnew("is_Expired") = rv(is_Expired)
        jsonObjectnew("is_Imei") = rv(is_Imei)
        jsonObjectnew("is_Consig") = rv(is_Consig)
        jsonObjectnew("is_SaleDuDt") = rv(is_SaleDuDt)
        jsonObjectnew("is_SaleFoc") = rv(is_SaleFoc)
        jsonObjectnew("is_Tax") = rv(is_Tax)
        jsonObjectnew("tx") = tx
        jsonObjectnew("is_PurchaseFoc") = rv(is_PurchaseFoc)
        jsonObjectnew("St_Gp") = St_Gp
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("lg") = lg
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdAddingData", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                St_GpCalculationType = St_Gp
                Std_Currency = cboCurrency.Text
                St_NumSalePrice = St_NumSP
                is_SaleInDis = chkDis.Checked
                is_SalePPrice = chkSalePPrice.Checked
                is_StockQtyNoSale = chkStockPM.Checked

                'St_TypeOfShop = TypeOfShop
                is_ExpiredUsed = chkExpDate.Checked
                is_ImeiUsed = chkIMEI.Checked
                is_Consigment = ChkConsign.Checked
                is_Delivery = chkDeliUsed.Checked
                is_TaxInclude = chkTax.Checked
                is_SaleDueDate = chkDueDate.Checked
                is_SaleFocUsed = ChkFOC.Checked
                is_PurchaseFocUsed = ChkFOCPurchase.Checked
                get_TaxPer = 0
                If is_TaxInclude Then get_TaxPer = ChangeNumber(txtTaxPer.Text)
            End If
            MsgBox(responseDictnew("message").ToString)

        End If
    End Sub
    'Dim M_ As String = ""
    'M_ = M_ & "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett" &
    '" WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblAppSett (Currency,NumSale,St_SaleInDis," &
    '"St_SalePPrice,St_StockQtyNoSale,rKey,St_Delivery,St_ExpiredUsed,St_ImeiUsed,St_Consigment,St_SaleDueDate," &
    '"St_SaleFocUsed,St_TaxInclude,get_TaxPer,St_PurchaseFocUsed,St_GpCalculationType) values (N'" & cboCurrency.Text & "','" & St_NumSP & "','" & rv(St_SaleD) & "','" &
    'rv(SalePPrice) & "','" & rv(StockPM) & "','" & RegKey & "','" & rv(is_Deli) & "','" & rv(is_Expired) & "','" & rv(is_Imei) & "','" &
    'rv(is_Consig) & "','" & rv(is_SaleDuDt) & "','" & rv(is_SaleFoc) & "','" & rv(is_Tax) & "','" & tx & "','" & rv(is_PurchaseFoc) & "','" & St_Gp &
    '"') End ELSE Update TblAppSett Set Currency = N'" & cboCurrency.Text & "',NumSale = '" & St_NumSP & "',St_SaleInDis = '" & rv(St_SaleD) & "',St_SalePPrice = '" & rv(SalePPrice) &
    '"',St_StockQtyNoSale = '" & rv(StockPM) & "',St_Delivery = '" & rv(is_Deli) & "',St_ExpiredUsed = '" & rv(is_Expired) &
    '"',St_ImeiUsed = '" & rv(is_Imei) & "',St_Consigment = '" & rv(is_Consig) & "',St_SaleDueDate = '" & rv(is_SaleDuDt) & "',St_SaleFocUsed = '" & rv(is_SaleFoc) &
    '"',St_TaxInclude = '" & rv(is_Tax) & "',get_TaxPer = '" & tx & "',St_PurchaseFocUsed = '" & rv(is_PurchaseFoc) & "',St_GpCalculationType = '" & St_Gp & "' Where rKey = '" & RegKey & "';"

    'Dim Act As String = "ဖြည့်စွတ်အသုံးပြုရန်"
    'M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark) values (N'" & Act & "',N'" & LoginUser & "','" & RegKey & "',N'" & lg & "');"

    'If CreateTBL(M_) = True Then
    '    St_GpCalculationType = St_Gp
    '    Std_Currency = cboCurrency.Text
    '    St_NumSalePrice = St_NumSP
    '    is_SaleInDis = chkDis.Checked
    '    is_SalePPrice = chkSalePPrice.Checked
    '    is_StockQtyNoSale = chkStockPM.Checked

    '    'St_TypeOfShop = TypeOfShop
    '    is_ExpiredUsed = chkExpDate.Checked
    '    is_ImeiUsed = chkIMEI.Checked
    '    is_Consigment = ChkConsign.Checked
    '    is_Delivery = chkDeliUsed.Checked
    '    is_TaxInclude = chkTax.Checked
    '    is_SaleDueDate = chkDueDate.Checked
    '    is_SaleFocUsed = ChkFOC.Checked
    '    is_PurchaseFocUsed = ChkFOCPurchase.Checked
    '    get_TaxPer = 0
    '    If is_TaxInclude Then get_TaxPer = ChangeNumber(txtTaxPer.Text)
    '    'St_SaleInSP = StSaleInSP
    'End If

    Private Function rv(ByVal ck As Boolean) As Integer
        If ck Then
            Return 1
        Else
            Return 0
        End If
    End Function

    Private Sub chkStockPM_MouseClick(sender As Object, e As MouseEventArgs) Handles chkStockPM.MouseClick
        If chkStockPM.Checked = True Then
            MsgBox("stock လက်ကျန်မရှိပဲ (-)အနုတ်ဖြင့်ရောင်းလျင် အရှုံးအမြတ်နှင့်စာရင်းချုပ် မမှန်နိုင်ပါ။")
        End If
    End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        FrmStore.ShowDialog()
    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        FrmServicesSetting.ShowDialog()
    End Sub

    Private Sub btnDeli_Click(sender As Object, e As EventArgs) Handles btnDeli.Click
        FrmDeli.ShowDialog()
    End Sub

    Private Sub chkExpDate_CheckedChanged(sender As Object, e As EventArgs) Handles chkExpDate.CheckedChanged
        If chkExpDate.Checked Then
            If chkIMEI.Checked Then chkIMEI.Checked = False
        End If
    End Sub

    Private Sub chkIMEI_CheckedChanged(sender As Object, e As EventArgs) Handles chkIMEI.CheckedChanged
        If chkIMEI.Checked Then
            If chkExpDate.Checked Then chkExpDate.Checked = False
        End If
    End Sub
End Class
