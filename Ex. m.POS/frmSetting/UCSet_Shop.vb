Imports System.Data.SqlClient
Imports System.Threading
Imports Newtonsoft.Json.Linq
Imports Spire.Xls.Core.Spreadsheet.ConditionalFormatting
Public Class UCSet_Shop
    Dim U As UCSet_Shop

    Dim St_SaleD, SalePPrice, StockPM, is_Expired, is_Imei, is_Consig, is_Deli, is_Tax, is_SaleDuDt, is_SaleFoc, is_PurchaseFoc, is_Open, is_SaleGp As Boolean
    Dim St_NumSP, St_Gp As Integer
    Dim cury_ As String

    Private Sub UCSet_Shop_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmSalePerson.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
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

    Public Sub LoadIni()
        'cboGPCalculate.Index = 0 က အရင်က Last Price လို့ပေးခဲ့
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
        is_Open = is_Opening
        is_SaleGp = is_SaleRptInGp
        If is_SaleRptInGp Then
            RadSaleRptGp.BackgroundImage = My.Resources.radio_yes
            RadSaleRptGp.Tag = "1"
        Else
            RadSaleRptGp.BackgroundImage = My.Resources.radio_no
            RadSaleRptGp.Tag = "0"
        End If

        If is_Opening Then
            RadOpening.BackgroundImage = My.Resources.radio_yes
            RadOpening.Tag = "1"
        Else
            RadOpening.BackgroundImage = My.Resources.radio_no
            RadOpening.Tag = "0"
        End If

        If is_ImeiUsed Then
            RadIMEI.BackgroundImage = My.Resources.radio_yes
            RadIMEI.Tag = "1"
        Else
            RadIMEI.BackgroundImage = My.Resources.radio_no
            RadIMEI.Tag = "0"
        End If

        If is_SaleInDis Then
            RadDis.BackgroundImage = My.Resources.radio_yes
            RadDis.Tag = "1"
        Else
            RadDis.BackgroundImage = My.Resources.radio_no
            RadDis.Tag = "0"
        End If

        If is_SalePPrice Then
            RadSalePPrice.BackgroundImage = My.Resources.radio_yes
            RadSalePPrice.Tag = "1"
        Else
            RadSalePPrice.BackgroundImage = My.Resources.radio_no
            RadSalePPrice.Tag = "0"
        End If

        If is_StockQtyNoSale Then
            RadStockMinus.BackgroundImage = My.Resources.radio_yes
            RadStockMinus.Tag = "1"
        Else
            RadStockMinus.BackgroundImage = My.Resources.radio_no
            RadStockMinus.Tag = "0"
        End If

        If is_ExpiredUsed Then
            RadExpDate.BackgroundImage = My.Resources.radio_yes
            RadExpDate.Tag = "1"
        Else
            RadExpDate.BackgroundImage = My.Resources.radio_no
            RadExpDate.Tag = "0"
        End If

        If is_Consigment Then
            RadConsign.BackgroundImage = My.Resources.radio_yes
            RadConsign.Tag = "1"
        Else
            RadConsign.BackgroundImage = My.Resources.radio_no
            RadConsign.Tag = "0"
        End If

        BtnDelivery.Enabled = is_Delivery
        If is_Delivery Then
            RadDelivery.BackgroundImage = My.Resources.radio_yes
            RadDelivery.Tag = "1"
        Else
            RadDelivery.BackgroundImage = My.Resources.radio_no
            RadDelivery.Tag = "0"
        End If

        txtTaxPer.Enabled = is_TaxInclude
        If is_TaxInclude Then
            RadTax.BackgroundImage = My.Resources.radio_yes
            RadTax.Tag = "1"
            txtTaxPer.Text = get_TaxPer
        Else
            RadTax.BackgroundImage = My.Resources.radio_no
            RadTax.Tag = "0"
            txtTaxPer.Text = "0"
        End If

        If is_SaleDueDate Then
            RadDueDate.BackgroundImage = My.Resources.radio_yes
            RadDueDate.Tag = "1"
        Else
            RadDueDate.BackgroundImage = My.Resources.radio_no
            RadDueDate.Tag = "0"
        End If

        If is_SaleFocUsed Then
            RadSaleFOC.BackgroundImage = My.Resources.radio_yes
            RadSaleFOC.Tag = "1"
        Else
            RadSaleFOC.BackgroundImage = My.Resources.radio_no
            RadSaleFOC.Tag = "0"
        End If

        If is_PurchaseFocUsed Then
            RadFOCPurchase.BackgroundImage = My.Resources.radio_yes
            RadFOCPurchase.Tag = "1"
        Else
            RadFOCPurchase.BackgroundImage = My.Resources.radio_no
            RadFOCPurchase.Tag = "0"
        End If
        'chkDis.Checked = is_SaleInDis
        'chkSalePPrice.Checked = is_SalePPrice
        'chkStockPM.Checked = is_StockQtyNoSale
        'chkExpDate.Checked = is_ExpiredUsed
        'chkIMEI.Checked = is_ImeiUsed
        'ChkConsign.Checked = is_Consigment
        'chkDeliUsed.Checked = is_Delivery
        'chkTax.Checked = is_TaxInclude
        'If chkTax.Checked Then
        '    txtTaxPer.Text = get_TaxPer
        'End If
        'chkDueDate.Checked = is_SaleDueDate
        'ChkFOC.Checked = is_SaleFocUsed
        'ChkFOCPurchase.Checked = is_PurchaseFocUsed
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

        cboBgMonth.SelectedIndex = St_AppRegDate.Month - 1
        'txtBgDay.Text = St_AppRegDate.Day.ToString()
        'txtBgMonth.Text = St_AppRegDate.Month.ToString()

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
        'cboGPCalculate.Items.Add("Last Price")
        cboGPCalculate.Items.Add("") ' 0
        cboGPCalculate.Items.Add("Average") '1
        cboGPCalculate.Items.Add("FIFO") '2
        cboGPCalculate.Items.Add("LIFO") '3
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
        If cboGPCalculate.SelectedIndex = 0 Then
            MsgBox("ကုန်အရင်းတန်ဖိုးပုံစံ ရွေးချယ်ပါ။")
            cboGPCalculate.Enabled = True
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

        is_SaleGp = sToB(RadSaleRptGp.Tag) ' chkDis.Checked
        If is_SaleRptInGp <> is_SaleGp Then
            If sToB(RadSaleRptGp.Tag) = True Then
                lg = lg & Label9.Text & "  (On),"
            Else
                lg = lg & Label9.Text & " (Off),"
            End If
        End If

        is_Open = sToB(RadOpening.Tag)
        If is_Opening <> is_Open Then
            If sToB(RadOpening.Tag) = True Then
                lg = lg & Label23.Text & "  (On),"
            Else
                lg = lg & Label23.Text & " (Off),"
            End If
        End If

        St_SaleD = sToB(RadDis.Tag) ' chkDis.Checked
        If is_SaleInDis <> St_SaleD Then
            If sToB(RadDis.Tag) = True Then
                lg = lg & "အရောင်းတွင် Item တစ်ခုချင်းအား Discount ပေးမည် (On),"
            Else
                lg = lg & "အရောင်းတွင် Item တစ်ခုချင်းအား Discount ပေးမည် (Off),"
            End If
        End If
        SalePPrice = sToB(RadSalePPrice.Tag) ' chkSalePPrice.Checked
        If is_SalePPrice <> SalePPrice Then
            If sToB(RadSalePPrice.Tag) = True Then
                lg = lg & "အရောင်း ပစ္စည်းရှာခြင်းတွင် ဝယ်ဈေးဖေါ်ပြမည် (On),"
            Else
                lg = lg & "အရောင်း ပစ္စည်းရှာခြင်းတွင် ဝယ်ဈေးဖေါ်ပြမည် (Off),"
            End If
        End If

        StockPM = sToB(RadStockMinus.Tag) ' chkStockPM.Checked
        If StockPM <> is_StockQtyNoSale Then
            If sToB(RadStockMinus.Tag) = True Then
                lg = lg & "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (On),"
            Else
                lg = lg & "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (Off),"
            End If
        End If

        is_Expired = sToB(RadExpDate.Tag) ' chkExpDate.Checked
        If is_Expired <> is_ExpiredUsed Then
            If sToB(RadExpDate.Tag) = True Then
                lg = lg & "Expired Date အသုံးပြုမည် (On),"
            Else
                lg = lg & "Expired Date အသုံးပြုမည် (Off),"
            End If
        End If

        is_Imei = sToB(RadIMEI.Tag) ' chkIMEI.Checked
        If is_Imei <> is_ImeiUsed Then
            If sToB(RadIMEI.Tag) = True Then
                lg = lg & "IMEI အသုံးပြုမည် (On),"
            Else
                lg = lg & "IMEI အသုံးပြုမည် (Off),"
            End If
        End If

        is_Consig = sToB(RadConsign.Tag) 'ChkConsign.Checked
        If is_Consig <> is_Consigment Then
            If sToB(RadConsign.Tag) = True Then
                lg = lg & "Consigment အဝယ် အသုံးပြုမည် (On),"
            Else
                lg = lg & "Consigment အဝယ် အသုံးပြုမည် (Off),"
            End If
        End If

        is_Deli = sToB(RadDelivery.Tag) 'chkDeliUsed.Checked
        If is_Deli <> is_Delivery Then
            If sToB(RadDelivery.Tag) = True Then
                lg = lg & "Deli Setting (On),"
            Else
                lg = lg & "Deli Setting (Off),"
            End If
        End If

        is_Tax = sToB(RadTax.Tag) ' chkTax.Checked
        If is_Tax <> is_TaxInclude Then
            If sToB(RadTax.Tag) = True Then
                lg = lg & "အရောင်းတွင် Tax အသုံးပြုမည် (On), "
                lg = lg & "Tax(" & ChangeNumber(txtTaxPer.Text) & "),"
            Else
                lg = lg & "အရောင်းတွင် Tax အသုံးပြုမည် (Off),"
            End If
        End If

        is_SaleDuDt = sToB(RadDueDate.Tag) ' chkDueDate.Checked
        If is_SaleDuDt <> is_SaleDueDate Then
            If sToB(RadDueDate.Tag) = True Then
                lg = lg & "အရောင်း Due Date အသုံးပြုမည် (On),"
            Else
                lg = lg & "အရောင်း Due Date အသုံးပြုမည် (Off),"
            End If
        End If

        is_SaleFoc = sToB(RadSaleFOC.Tag) ' ChkFOC.Checked
        If is_SaleFoc <> is_SaleFocUsed Then
            If sToB(RadSaleFOC.Tag) = True Then
                lg = lg & "အရောင်း FOC အသုံးပြုမည် (On),"
            Else
                lg = lg & "အရောင်း FOC အသုံးပြုမည် (Off),"
            End If
        End If

        is_PurchaseFoc = sToB(RadFOCPurchase.Tag)  'ChkFOCPurchase.Checked
        If is_PurchaseFoc <> is_PurchaseFocUsed Then
            If sToB(RadFOCPurchase.Tag) = True Then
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
        jsonObjectnew("is_Opening") = rv(is_Open)
        jsonObjectnew("is_SaleRptInGp") = rv(is_SaleGp)
        Dim NewDate As String = "" ' St_AppRegDate.Year.ToString & "-" & txtBgMonth.Text & "-" & txtBgDay.Text
        Try
            Dim endOfMonth As Date = DateSerial(Today.Year, cboBgMonth.SelectedIndex + 2, 0) '#1/31/2026 12:00:00 AM#
            NewDate = endOfMonth.ToString("yyyy-MM-dd")
            'St_AppRegDate = Date.ParseExact(endOfMonth, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
            'NewDate = Date.ParseExact(endOfMonth, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture).ToString
        Catch ex As Exception
            MsgBox(ex.Message & " ရက်/လ ဂဏန်း ၂ လုံးဖြစ်ရမည်။")
            Exit Sub
        End Try
        jsonObjectnew("NewDate") = NewDate
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdAddingData", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                St_GpCalculationType = St_Gp
                Std_Currency = cboCurrency.Text
                St_NumSalePrice = St_NumSP
                is_SaleInDis = sToB(RadDis.Tag) ' chkDis.Checked
                is_SalePPrice = sToB(RadSalePPrice.Tag) '  chkSalePPrice.Checked
                is_StockQtyNoSale = sToB(RadStockMinus.Tag) ' chkStockPM.Checked
                is_ExpiredUsed = sToB(RadExpDate.Tag) ' chkExpDate.Checked
                is_ImeiUsed = sToB(RadIMEI.Tag) ' chkIMEI.Checked
                is_Consigment = sToB(RadConsign.Tag) '  ChkConsign.Checked
                is_Delivery = sToB(RadDelivery.Tag) ' chkDeliUsed.Checked
                is_TaxInclude = sToB(RadTax.Tag) '  chkTax.Checked
                is_SaleDueDate = sToB(RadDueDate.Tag) ' chkDueDate.Checked
                is_SaleFocUsed = sToB(RadSaleFOC.Tag) ' ChkFOC.Checked
                is_PurchaseFocUsed = sToB(RadFOCPurchase.Tag) ' ChkFOCPurchase.Checked
                is_Opening = sToB(RadOpening.Tag)
                is_SaleRptInGp = sToB(RadSaleRptGp.Tag)
                St_AppRegDate = NewDate
                get_TaxPer = 0
                If is_TaxInclude Then get_TaxPer = ChangeNumber(txtTaxPer.Text)
                VrLanCheck()
                With FrmDeshboard
                    If Std_Currency <> "" Then
                        .lblCurrency.Visible = True
                        .lblExRate.Visible = True
                    Else
                        .lblCurrency.Visible = False
                        .lblExRate.Visible = False
                    End If
                End With

            End If
            MsgBox(responseDictnew("message").ToString)

        End If
    End Sub
    'Private Sub PictureBox2_Click(sender As Object, e As EventArgs)
    '    Dim jsonObjectnew As New JObject()
    '    Dim NewDate As String = St_AppRegDate.Year.ToString & "-" & txtBgMonth.Text & "-" & txtBgDay.Text
    '    Try
    '        St_AppRegDate = Date.ParseExact(NewDate, "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
    '    Catch ex As Exception
    '        MsgBox(ex.Message & " ရက်/လ ဂဏန်း ၂ လုံးဖြစ်ရမည်။")
    '        Exit Sub
    '    End Try
    '    jsonObjectnew("NewDate") = NewDate
    '    jsonObjectnew("RegKey") = RegKey
    '    jsonObjectnew("RegAcNo") = RegAcNo
    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdAddingData_Bgd", jsonToSendnew)
    '    If responseDictnew.ContainsKey("message") Then
    '        'If responseDictnew("std") = 0 Then

    '        'End If
    '        MsgBox(responseDictnew("message").ToString)
    '    End If
    'End Sub

    Private Function sToB(ByVal ck As String) As Integer
        If ck = "1" Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function rv(ByVal ck As Boolean) As Integer
        If ck Then
            Return 1
        Else
            Return 0
        End If
    End Function

    'Private Sub chkStockPM_MouseClick(sender As Object, e As MouseEventArgs)
    '    If chkStockPM.Checked = True Then
    '        MsgBox("stock လက်ကျန်မရှိပဲ (-)အနုတ်ဖြင့်ရောင်းလျင် အရှုံးအမြတ်နှင့်စာရင်းချုပ် မမှန်နိုင်ပါ။")
    '    End If
    'End Sub

    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        FrmStore.ShowDialog()
    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        FrmServicesSetting.ShowDialog()
    End Sub

    Private Sub btnDeli_Click(sender As Object, e As EventArgs) Handles BtnDelivery.Click
        FrmDeli.ShowDialog()
    End Sub

    'Private Sub chkExpDate_CheckedChanged(sender As Object, e As EventArgs)
    '    If chkExpDate.Checked Then
    '        If chkIMEI.Checked Then chkIMEI.Checked = False
    '    End If
    'End Sub

    'Private Sub chkIMEI_CheckedChanged(sender As Object, e As EventArgs)
    '    If chkIMEI.Checked Then
    '        If chkExpDate.Checked Then chkExpDate.Checked = False
    '    End If
    'End Sub

    Private Sub RadIMEI_Click(sender As Object, e As EventArgs) Handles RadIMEI.Click
        RadIMEI.Focus()
        If RadIMEI.Tag Is Nothing OrElse RadIMEI.Tag.ToString() = "0" Then
            RadIMEI.Tag = "1"
            RadIMEI.BackgroundImage = My.Resources.radio_yes

            RadExpDate.Tag = "0"
            RadExpDate.BackgroundImage = My.Resources.radio_no
        Else
            RadIMEI.Tag = "0"
            RadIMEI.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadExpDate_Click(sender As Object, e As EventArgs) Handles RadExpDate.Click
        RadExpDate.Focus()
        If RadExpDate.Tag Is Nothing OrElse RadExpDate.Tag.ToString() = "0" Then
            RadExpDate.Tag = "1"
            RadExpDate.BackgroundImage = My.Resources.radio_yes

            RadIMEI.Tag = "0"
            RadIMEI.BackgroundImage = My.Resources.radio_no
        Else
            RadExpDate.Tag = "0"
            RadExpDate.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadTax_Click(sender As Object, e As EventArgs) Handles RadTax.Click
        RadTax.Focus()
        If RadTax.Tag Is Nothing OrElse RadTax.Tag.ToString() = "0" Then
            RadTax.Tag = "1"
            RadTax.BackgroundImage = My.Resources.radio_yes
            txtTaxPer.Enabled = True
        Else
            txtTaxPer.Enabled = False
            txtTaxPer.Text = 0
            RadTax.Tag = "0"
            RadTax.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadDis_Click(sender As Object, e As EventArgs) Handles RadDis.Click
        RadDis.Focus()
        If RadDis.Tag Is Nothing OrElse RadDis.Tag.ToString() = "0" Then
            RadDis.Tag = "1"
            RadDis.BackgroundImage = My.Resources.radio_yes
        Else
            RadDis.Tag = "0"
            RadDis.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadSaleFOC_Click(sender As Object, e As EventArgs) Handles RadSaleFOC.Click
        RadSaleFOC.Focus()
        If RadSaleFOC.Tag Is Nothing OrElse RadSaleFOC.Tag.ToString() = "0" Then
            RadSaleFOC.Tag = "1"
            RadSaleFOC.BackgroundImage = My.Resources.radio_yes
        Else
            RadSaleFOC.Tag = "0"
            RadSaleFOC.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadDueDate_Click(sender As Object, e As EventArgs) Handles RadDueDate.Click
        RadDueDate.Focus()
        If RadDueDate.Tag Is Nothing OrElse RadDueDate.Tag.ToString() = "0" Then
            RadDueDate.Tag = "1"
            RadDueDate.BackgroundImage = My.Resources.radio_yes
        Else
            RadDueDate.Tag = "0"
            RadDueDate.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadFOCPurchase_Click(sender As Object, e As EventArgs) Handles RadFOCPurchase.Click
        RadFOCPurchase.Focus()
        If RadFOCPurchase.Tag Is Nothing OrElse RadFOCPurchase.Tag.ToString() = "0" Then
            RadFOCPurchase.Tag = "1"
            RadFOCPurchase.BackgroundImage = My.Resources.radio_yes
        Else
            RadFOCPurchase.Tag = "0"
            RadFOCPurchase.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadConsign_Click(sender As Object, e As EventArgs) Handles RadConsign.Click
        RadConsign.Focus()
        If RadConsign.Tag Is Nothing OrElse RadConsign.Tag.ToString() = "0" Then
            RadConsign.Tag = "1"
            RadConsign.BackgroundImage = My.Resources.radio_yes
        Else
            RadConsign.Tag = "0"
            RadConsign.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadSalePPrice_Click(sender As Object, e As EventArgs) Handles RadSalePPrice.Click
        RadSalePPrice.Focus()
        If RadSalePPrice.Tag Is Nothing OrElse RadSalePPrice.Tag.ToString() = "0" Then
            RadSalePPrice.Tag = "1"
            RadSalePPrice.BackgroundImage = My.Resources.radio_yes
        Else
            RadSalePPrice.Tag = "0"
            RadSalePPrice.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadStockMinus_Click(sender As Object, e As EventArgs) Handles RadStockMinus.Click
        RadStockMinus.Focus()
        If RadStockMinus.Tag Is Nothing OrElse RadStockMinus.Tag.ToString() = "0" Then
            RadStockMinus.Tag = "1"
            RadStockMinus.BackgroundImage = My.Resources.radio_yes
        Else
            RadStockMinus.Tag = "0"
            RadStockMinus.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadOpening_Click(sender As Object, e As EventArgs) Handles RadOpening.Click
        RadOpening.Focus()
        If RadOpening.Tag Is Nothing OrElse RadOpening.Tag.ToString() = "0" Then
            RadOpening.Tag = "1"
            RadOpening.BackgroundImage = My.Resources.radio_yes
        Else
            RadOpening.Tag = "0"
            RadOpening.BackgroundImage = My.Resources.radio_no
        End If
    End Sub
    Private Sub RadSaleRptGp_Click(sender As Object, e As EventArgs) Handles RadSaleRptGp.Click
        RadSaleRptGp.Focus()
        If RadSaleRptGp.Tag Is Nothing OrElse RadSaleRptGp.Tag.ToString() = "0" Then
            RadSaleRptGp.Tag = "1"
            RadSaleRptGp.BackgroundImage = My.Resources.radio_yes
        Else
            RadSaleRptGp.Tag = "0"
            RadSaleRptGp.BackgroundImage = My.Resources.radio_no
        End If
    End Sub

    Private Sub RadDelivery_Click(sender As Object, e As EventArgs) Handles RadDelivery.Click
        RadDelivery.Focus()
        If RadDelivery.Tag Is Nothing OrElse RadDelivery.Tag.ToString() = "0" Then
            RadDelivery.Tag = "1"
            RadDelivery.BackgroundImage = My.Resources.radio_yes
            BtnDelivery.Enabled = True
        Else
            RadDelivery.Tag = "0"
            RadDelivery.BackgroundImage = My.Resources.radio_no
            BtnDelivery.Enabled = False
        End If
    End Sub
End Class
