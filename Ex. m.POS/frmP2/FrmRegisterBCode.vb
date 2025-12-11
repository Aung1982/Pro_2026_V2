Imports Newtonsoft.Json.Linq
Imports Spire.Xls
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography.X509Certificates
Imports System.Web.Services.Description

Public Class FrmRegisterBCode
    Private PUDtSet As DataTable
    Private SUDtSet As DataTable
    Private SubCDtSet As DataTable
    Private BrdNDtSet As DataTable
    Private Sub DgvIni()
        With DGVSell
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmRegisterBCode_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvIni()
        LoadSaleUnit()
        LoadUnit()
        LoadSubCatg()
        LoadBrdnName()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim OpenFileDialog1 As New OpenFileDialog
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim FileName As String = OpenFileDialog1.FileName.ToUpper
            Dim workbook As Workbook = New Workbook
            workbook.LoadFromFile(FileName)
            Dim sheet As Worksheet = workbook.Worksheets(0)
            Dim dt As DataTable = sheet.ExportDataTable
            DataGridView2.DataSource = sheet.ExportDataTable

            AddDGV()
        End If
    End Sub
    Private Sub AddDGV()
        Try
            DGVSell.Rows.Clear()
            Try
                For i As Integer = 6 To DGVSell.Columns.Count - 1
                    DGVSell.Columns.RemoveAt(6)
                Next
                'If DGVSell.Columns.Count >= 4 Then DGVSell.Columns.RemoveAt(4)
                'If DGVSell.Columns.Count >= 4 Then DGVSell.Columns.RemoveAt(4)
            Catch ex As Exception

            End Try
            For i As Integer = 0 To DataGridView2.RowCount - 2
                If DataGridView2.Rows(i).Cells(0).Value.ToString <> "" And DataGridView2.Rows(i).Cells(1).Value.ToString <> "" And DataGridView2.Rows(i).Cells(2).Value.ToString <> "" Then
                    With DataGridView2.Rows(i)
                        DGVSell.Rows.Add()
                        DGVSell.Rows(i).Cells(0).Value = i + 1
                        DGVSell.Rows(i).Cells(1).Value = DataGridView2.Rows(i).Cells(0).Value.ToString
                        DGVSell.Rows(i).Cells(2).Value = DataGridView2.Rows(i).Cells(1).Value.ToString
                        DGVSell.Rows(i).Cells(3).Value = DataGridView2.Rows(i).Cells(2).Value.ToString

                        DGVSell.Rows(i).Cells(4).Value = DataGridView2.Rows(i).Cells(3).Value.ToString
                        DGVSell.Rows(i).Cells(5).Value = DataGridView2.Rows(i).Cells(4).Value.ToString
                    End With
                End If
            Next

            Dim cbColumn As New DataGridViewComboBoxColumn
            cbColumn.Name = "Purchase Unit"
            cbColumn.Width = 150
            For g As Integer = 0 To PUDtSet.Rows.Count - 1
                cbColumn.Items.Add(PUDtSet.Rows(g).Item(0).ToString)
            Next
            DGVSell.Columns.Add(cbColumn)

            Dim ScbColumn As New DataGridViewComboBoxColumn
            ScbColumn.Name = "Sale Unit"
            ScbColumn.Width = 250
            For g As Integer = 0 To SUDtSet.Rows.Count - 1
                ScbColumn.Items.Add(SUDtSet.Rows(g).Item(0).ToString)
            Next
            DGVSell.Columns.Add(ScbColumn)
            'Sub Catg
            'Dim subCatgColumn As New DataGridViewComboBoxColumn
            'subCatgColumn.Name = "အမျိုးအစားခွဲ"
            'subCatgColumn.Width = 120
            'For g As Integer = 0 To SubCDtSet.Rows.Count - 1
            '    subCatgColumn.Items.Add(SubCDtSet.Rows(g).Item(0).ToString)
            'Next
            'DGVSell.Columns.Add(subCatgColumn)
            ''End

            ''BrdnName
            'Dim BrndColumn As New DataGridViewComboBoxColumn
            'BrndColumn.Name = "Brand Name"
            'BrndColumn.Width = 120
            'For g As Integer = 0 To BrdNDtSet.Rows.Count - 1
            '    BrndColumn.Items.Add(BrdNDtSet.Rows(g).Item(0).ToString)
            'Next
            'DGVSell.Columns.Add(BrndColumn)
            'End
            DGVSell.EditMode = DataGridViewEditMode.EditOnEnter
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        PUDtSet = ds.Tables("A")
    End Sub
    Private Sub LoadSaleUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select sUName From TblSaleUnit", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("sUName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        SUDtSet = ds.Tables("A")
    End Sub
    '
    Private Sub LoadBrdnName()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select BrdnName From TblBrdnName", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("BrdnName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        BrdNDtSet = ds.Tables("A")
    End Sub
    Private Sub LoadSubCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select SubCatg From TblSubCatg", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SubCatg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        SubCDtSet = ds.Tables("A")
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        For i As Integer = 0 To DGVSell.RowCount - 1
            Dim U1 As String = ""
            Dim U2 As String = ""
            Try
                U1 = DGVSell.Rows(i).Cells(6).Value.ToString
                U2 = DGVSell.Rows(i).Cells(7).Value.ToString
            Catch ex As Exception
            End Try
            If U1 = "" Or U2 = "" Then
                MsgBox("Fill Unit Line no. " & i + 1)
                Exit Sub
            End If
        Next
        Save()
    End Sub
    Private Sub Save()
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim Cur As Integer = 0
            If ChkPurByCury.Checked = True Then Cur = 1
            Dim M_ As String = ""
            Dim SqLite_Sq As String = ""
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            For i As Integer = 0 To DGVSell.Rows.Count - 1
                'Next
                'For Each row As DataRow In DGVSell.Rows
                Dim map As New Dictionary(Of String, String)()
                Dim SName As String = DGVSell.Rows(i).Cells(2).Value.ToString
                SName = UnUsedRemove(SName)
                'SName.Replace(vbCrLf, " ")
                'SName = SName.Replace("'", "")
                'SName = SName.Replace("""", "")

                Dim SCatg As String = DGVSell.Rows(i).Cells(3).Value.ToString
                SCatg = UnUsedRemove(SCatg) '.Replace(vbCrLf, " ")
                'SCatg = SCatg.Replace("'", "")
                'SCatg = SCatg.Replace("""", "")

                Dim SubCatg As String = DGVSell.Rows(i).Cells(4).Value.ToString
                SubCatg = UnUsedRemove(SubCatg)
                Dim BrdnName As String = DGVSell.Rows(i).Cells(5).Value.ToString
                BrdnName = UnUsedRemove(BrdnName)

                Dim UName As String = DGVSell.Rows(i).Cells(6).Value.ToString
                Dim sUName As String = DGVSell.Rows(i).Cells(7).Value.ToString

                Dim bCode As String = DGVSell.Rows(i).Cells(1).Value.ToString
                bCode = UnUsedRemove(bCode)

                map("SName") = SName
                map("SCatg") = SCatg
                map("bCode") = bCode
                map("UName") = UName
                map("sUName") = sUName
                map("SubCatg") = SubCatg
                map("BrdnName") = BrdnName
                orderListnew.Add(map)

                Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,sUName,D1,D2,D3," &
                "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3," &
               "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1," &
               "FSu4Price2,FSu4Price3,SubCatg,BrdnName,SrtSName,isConsign) values ('" & bCode & "','" & SName &
                "','" & SCatg & "','0','0','" & LoginStore & "','" & UName & "','" & Cur & "','" &
                 sUName & "','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0','0'," &
               "'0','0','0','0','0','0','" & SubCatg & "','" & BrdnName & "','" & MMWords(SName) & "','0')«"

                If GetID_to_String_off("Select Barcode From TblStock  WHERE UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "')") = "" Then
                    SqLite_Sq = SqLite_Sq & StQry_Syn
                End If
                'Adding
                Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & SCatg & "' LIMIT 1")
                If StdCatg = "" Then
                    CreateTBL_Off("INSERT INTO TblCatg (Catg) values ('" & SCatg & "');")
                End If
            Next

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("Cur") = Cur
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/RegisterBCode", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If SqLite_Sq <> "" Then
                        CreateTBL_Off(SqLite_Sq)
                        SendNoti("", SqLite_Sq) 'ဒီနေရာပြန်စည်စားရန်
                    End If
                    'New 
                    For i As Integer = 0 To DGVSell.Rows.Count - 1
                        'Next
                        Dim ExcuteSLite As String = ""
                        Dim SCatg As String = DGVSell.Rows(i).Cells(3).Value.ToString
                        SCatg = UnUsedRemove(SCatg)

                        Dim SubCatg As String = DGVSell.Rows(i).Cells(4).Value.ToString
                        SubCatg = UnUsedRemove(SubCatg)

                        Dim BrdnName As String = DGVSell.Rows(i).Cells(5).Value.ToString
                        BrdnName = UnUsedRemove(BrdnName)
                        Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & SCatg & "' LIMIT 1")
                        If StdCatg = "" Then
                            ExcuteSLite = ExcuteSLite & "INSERT INTO TblCatg (Catg) values ('" & SCatg & "');"
                        End If
                        Dim StdSubCatg As String = GetID_to_String_off("SELECT SubCatg FROM TblSubCatg  WHERE SubCatg = '" & SubCatg & "' LIMIT 1")
                        If StdSubCatg = "" Then
                            ExcuteSLite = ExcuteSLite & "INSERT INTO TblSubCatg (SubCatg) values ('" & SubCatg & "');"
                        End If
                        Dim StdBrdName As String = GetID_to_String_off("SELECT BrdnName FROM TblBrdnName  WHERE BrdnName = '" & BrdnName & "' LIMIT 1")
                        If StdBrdName = "" Then
                            ExcuteSLite = ExcuteSLite & "INSERT INTO TblBrdnName (BrdnName) values ('" & BrdnName & "');"
                        End If
                        CreateTBL_Off(ExcuteSLite)
                    Next

                    'End
                    DGVSell.Rows.Clear()
                    Me.Cursor = Cursors.Arrow
                    Me.Close()
                End If
                MsgBox(responseDictnew("message"))
            Else
                MsgBox("Internet connection is slow!")
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
    End Sub
    'For i As Integer = 0 To DGVSell.RowCount - 1
    '    With DGVSell.Rows(i)
    '        Dim SName As String = .Cells(2).Value.ToString
    '        SName = SName.Replace(vbCrLf, " ")
    '        SName = SName.Replace("'", "")
    '        SName = SName.Replace("""", "")

    '        Dim SCatg As String = .Cells(3).Value.ToString
    '        SCatg = SCatg.Replace(vbCrLf, " ")
    '        SCatg = SCatg.Replace("'", "")
    '        SCatg = SCatg.Replace("""", "")

    '        Dim bCode As String = .Cells(1).Value.ToString
    '        bCode = bCode.Replace(vbCrLf, " ")
    '        bCode = bCode.Replace("'", "")
    '        bCode = bCode.Replace("""", "")

    '        Dim StQry As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,rKey,sUName,D1,D2,D3,"
    '        StQry = StQry & "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3,"
    '        StQry = StQry & "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3) values (N'"
    '        StQry = StQry & bCode & "',N'" & SName & "',N'" & SCatg & "','0','0"
    '        StQry = StQry & "',N'" & LoginStore & "',N'" & .Cells(4).Value.ToString & "','" & Cur & "','" & RegKey & "',N'" & .Cells(5).Value.ToString & "','0','0','0','"
    '        StQry = StQry & "0','0','0','0','0','0','"
    '        StQry = StQry & "0','0','0','0','0','0"
    '        StQry = StQry & "','0','0','0','0','0','0','0','0','0','0','0','0')"

    '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) StockName FROM TblStock"
    '        M_ = M_ & " WHERE Barcode = N'" & bCode & "' AND rKey= '" & RegKey & "' and Store = N'" & LoginStore & "') BEGIN "
    '        M_ = M_ & StQry & "  End;"
    '        ' M_ = M_ & StUpd & " Where Barcode = N'" & BCode & "' and rKey = '" & RegKey & "' and Store = N'" & .Item("Station").ToString & "';"

    '        Dim StQry_Syn As String = "INSERT INTO TblStock (Barcode,StockName,Catg,Qty,Reorder,Store,UName,CrStd,"
    '        StQry_Syn = StQry_Syn & "D1,D2,D3,Price,FPrice,sUName,"
    '        StQry_Syn = StQry_Syn & "FSPrice1,FSPrice2,FSPrice3,FSu2Price1,FSu2Price2,FSu2Price3,FSu3Price1,FSu3Price2,FSu3Price3,FSu4Price1,FSu4Price2,FSu4Price3,"
    '        StQry_Syn = StQry_Syn & "SPrice1,SPrice2,SPrice3,Su2Price1,Su2Price2,Su2Price3,Su3Price1,Su3Price2,Su3Price3,Su4Price1,Su4Price2,Su4Price3,SrtSName) values ('"
    '        StQry_Syn = StQry_Syn & bCode & "','" & SName & "','" & SCatg & "','0','0"
    '        StQry_Syn = StQry_Syn & "','" & LoginStore & "','" & .Cells(4).Value.ToString & "','" & Cur & "','0','0','0','0','0','" & .Cells(5).Value.ToString & "','0"
    '        StQry_Syn = StQry_Syn & "','0','0','0','0','0','0"
    '        StQry_Syn = StQry_Syn & "','0','0','0','0','0"
    '        StQry_Syn = StQry_Syn & "','0','0','0','0','0','0','0','0','0','0','0','0','" & MMWords(SName) & "');"
    '        If GetID_to_String_off("Select Barcode From TblStock  WHERE UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "')") = "" Then
    '            SqLite_Sq = SqLite_Sq & StQry_Syn
    '        End If
    '        'Adding
    '        Dim StdCatg As String = GetID_to_String_off("SELECT Catg FROM TblCatg  WHERE Catg = '" & SCatg & "' LIMIT 1")
    '        If StdCatg = "" Then
    '            CreateTBL_Off("INSERT INTO TblCatg (Catg) values ('" & SCatg & "');")
    '        End If
    '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg"
    '        M_ = M_ & " WHERE Catg = N'" & SCatg & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" & SCatg & "','" & RegKey & "') End;"
    '        'End
    '    End With
    'Next

    'If M_ <> "" Then
    '    If CreateTBL(M_) = True Then
    '        If SqLite_Sq <> "" Then CreateTBL_Off(SqLite_Sq)
    '        DGVSell.Rows.Clear()
    '        Me.Cursor = Cursors.Arrow
    '        Me.Close()
    '    End If
    'End If
    'Else
    '        MsgBox("Internet မရပါ။")
    'End If

End Class