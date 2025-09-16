Imports System.Data.SqlClient
Public Class Form1

    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'Me.Height = 600
        ListBox1.Items.Clear()
        If txtCount.Text <> "" Then
            'Try
            Dim Count As Integer = txtCount.Text - 1
            ProgressBar1.Minimum = 0
            ' ProBar.MaximumValue = Count
            ProgressBar1.Maximum = Count
            For i As Integer = 0 To Count
AA:             Dim str As String = GenerateKey()
                If ListBox1.Items.Contains(str) = False Then
                    ProgressBar1.Value = i
                    ListBox1.Items.Add(str)
                Else
                    GoTo AA
                End If
            Next
        End If

    End Sub

    Private Sub frmSerialKey_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Me.Height = 100
        ProgressBar1.Value = 0
    End Sub

    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If ListBox1.Items.Count > 0 Then
            ProgressBar2.Minimum = 0
            ' ProBar.MaximumValue = Count
            DataGridView1.Rows.Clear()
            For i As Integer = 0 To ListBox1.Items.Count - 1
                DataGridView1.Rows.Add()
                DataGridView1.Rows(i).Cells(0).Value = i + 1
                DataGridView1.Rows(i).Cells(1).Value = ListBox1.Items(i).ToString
            Next
            '    SaveData()
            ' Print1()
            'ProgressBar2.Value = (ListBox1.Items.Count * 2) + 5
        End If
        'Me.Height = 100
    End Sub

    Private Function GenerateKey() As String
        ' Dim str As String = GenerateDigitFirst() & GenerateCharFirst() & GenerateCharSecond() & GenerateCharSecond() & GenerateCharFirst() & GenerateCharFirstSmall() & GenerateCharFirst() & GenerateDigitFirst() & GenerateCharSecond() & GenerateCharSecondSmall()
        Dim str As String = GenerateDigit() & GenerateDigit2() & GenerateDigit3() & GenerateDigit4() & "-" & GenerateDigit() & GenerateDigit2() & GenerateDigit3() & GenerateDigit4() & "-" & GenerateDigit() & GenerateDigit2() & GenerateDigit3() & GenerateDigit4()
        Return str
    End Function

    Private Function GenerateDigit() As String
        Dim str As String = "0123456789"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function
    Private Function GenerateDigit2() As String
        Dim str As String = "6725801934"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function
    Private Function GenerateDigit3() As String
        Dim str As String = "9876543210"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function
    Private Function GenerateDigit4() As String
        Dim str As String = "4321098765"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function
    Private Function GenerateCharFirstSmall() As String
        Dim str As String = "abcdefghijkmnopqrstuvwxyz"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function
    Private Function GenerateCharFirst() As String
        Dim str As String = "ABCDEFGHJKLM"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function

    Private Function GenerateCharSecond() As String
        Dim str As String = "ABCDEFGHJKLMNPQRSTUVWXYZ"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function
    Private Function GenerateCharSecondSmall() As String
        Dim str As String = "npqrstuvwxyz"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function

    Private Function GenerateDigitFirst() As String
        Dim str As String = "23456789"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function

    Private Function GenerateDigitSecond() As String
        Dim str As String = "56789234"
        Dim rnd As New Random(Date.Now.Millisecond)
        Dim index As Int32 = rnd.Next(0, str.Length - 1)
        Dim rndChar As Char = str(index)
        Return rndChar
    End Function

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

    End Sub
    Public Sub Print1()
        'Dim ds As New DataSet1
        ''     Dim DGView As DataGridView = DataGridView1
        'Dim dt As DataTable = ds.Tables("MySet")
        'Dim dtrow As DataRow
        'Dim root As CrystalDecisions.CrystalReports.Engine.TextObject
        'Dim objRpt As New PrintDay
        ''  ShopDetail(0) 
        'ProgressBar2.Value = ProgressBar2.Value + 1
        'root = CType(objRpt.ReportDefinition.ReportObjects.Item("TxtNum"), CrystalDecisions.CrystalReports.Engine.TextObject)
        'root.Text = "စုစုေပါင္း Serial Number = " & txtCount.Text

        ''root = CType(objRpt.ReportDefinition.ReportObjects.Item("TxtSearchType"), CrystalDecisions.CrystalReports.Engine.TextObject)
        ''root.Text = Report_And_Balance.StockListSInfo.Text
        ''-----------
        'For i As Integer = 0 To ListBox1.Items.Count - 1
        '    dtrow = dt.NewRow()
        '    dtrow.Item("D1") = i + 1
        '    dtrow.Item("D2") = ListBox1.Items(i).ToString()
        '    dtrow.Item("D3") = Today
        '    dtrow.Item("D4") = ""
        '    '      dtrow.Item("C7") = DGView.Rows(i).Cells(6).Value.ToString()
        '    dt.Rows.Add(dtrow)
        '    ProgressBar2.Value = +i
        'Next
        ''root = CType(objRpt.ReportDefinition.ReportObjects.Item("TotAmt"), CrystalDecisions.CrystalReports.Engine.TextObject)
        ''root.Text = TotAmtV & " - က်ပ္"
        'objRpt.SetDataSource(ds.Tables("MySet"))
        'objRpt.PrintToPrinter(CInt(TxtP1.Text), False, 0, 0)
    End Sub
    Public Sub Print2()

        'Dim ds As New DataSet1
        'Dim DGView As DataGridView = DataGridView1
        'Dim dt As DataTable = ds.Tables("MySet")
        'Dim dtrow As DataRow
        'Dim root As CrystalDecisions.CrystalReports.Engine.TextObject
        'Dim objRpt As New PrintDay
        ''  ShopDetail(0) 
        ''root = CType(objRpt.ReportDefinition.ReportObjects.Item("TxtShopName"), CrystalDecisions.CrystalReports.Engine.TextObject)
        ''root.Text = ShopDetail(0)
        ''-----------
        'Dim Num As Integer = 0
        'For i As Integer = 0 To DGView.Rows.Count - 2
        '    dtrow = dt.NewRow()
        '    dtrow.Item("D1") = DGView.Rows(i).Cells(0).Value.ToString()
        '    dtrow.Item("D2") = DGView.Rows(i).Cells(1).Value.ToString()
        '    dtrow.Item("D3") = DGView.Rows(i).Cells(2).Value.ToString()
        '    dtrow.Item("D4") = DGView.Rows(i).Cells(3).Value.ToString()
        '    dt.Rows.Add(dtrow)
        '    Num = Num + 1
        '    ProgressBar3.Value = i
        'Next
        'root = CType(objRpt.ReportDefinition.ReportObjects.Item("TxtNum"), CrystalDecisions.CrystalReports.Engine.TextObject)
        'root.Text = "စုစုေပါင္း Serial Number = " & Num
        'objRpt.SetDataSource(ds.Tables("MySet"))
        'objRpt.PrintToPrinter(CInt(TxtP2.Text), False, 0, 0)
    End Sub

    'Private Sub CheckShowAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckShowAll.CheckedChanged
    '    If CheckShowAll.Checked = True Then
    '        Dim str As String = "Select * From TblKey "
    '        Dim sqladp As SqlDataAdapter = New SqlDataAdapter(str, conn)
    '        Dim ds As New DataSet
    '        sqladp.Fill(ds, "Table")
    '        DataGridView1.Rows.Clear()
    '        Dim Count As Integer = ds.Tables("Table").Rows.Count
    '        If Count > 0 Then
    '            For i As Integer = 0 To ds.Tables("Table").Rows().Count - 1
    '                DataGridView1.Rows.Add()
    '                DataGridView1.Rows(i).Cells(0).Value = ds.Tables("Table").Rows(i).Item("KID").ToString
    '                DataGridView1.Rows(i).Cells(1).Value = ds.Tables("Table").Rows(i).Item("SKey").ToString
    '                DataGridView1.Rows(i).Cells(2).Value = ds.Tables("Table").Rows(i).Item("DateS").ToString
    '                DataGridView1.Rows(i).Cells(3).Value = ""
    '                'Report_And_Balance.EditStock.Rows(i).Cells(4).Value = ds.Tables("Table").Rows(j).Item("Quantity").ToString
    '                'Report_And_Balance.EditStock.Rows(i).Cells(5).Value = ds.Tables("E").Rows(j).Item("Reorder").ToString
    '            Next
    '        End If
    '    Else
    '        DataGridView1.Rows.Clear()
    '    End If
    'End Sub


    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        '    If DataGridView1.Rows.Count > 0 Then
        DataGridView1.Rows.Clear()
        For i As Integer = 0 To ListBox1.Items.Count - 1
            DataGridView1.Rows.Add()
            DataGridView1.Rows(i).Cells(0).Value = i + 1
            DataGridView1.Rows(i).Cells(1).Value = ListBox1.Items(i).ToString()
        Next

        'ProgressBar3.Minimum = 0
        'ProgressBar3.Maximum = DataGridView1.Rows.Count + 20
        'Print2()
        'ProgressBar3.Value = DataGridView1.Rows.Count + 20
        'End If
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        DGTOEXEL(DataGridView1)
    End Sub
End Class
