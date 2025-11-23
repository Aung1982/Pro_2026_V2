Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCItemSetPrice
    Public Shared U As UCItemSetPrice
    Dim UC_ItemOut As UCItemOut
    Dim Dgv_Row As DataGridView
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub DgvDesign(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft10
            .ColumnHeadersDefaultCellStyle.Font = Ft10

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Public Sub LoadIni()
        Dgv_Row = Me.DgvRow
        AddHandler Dgv_Row.CellContentClick, AddressOf DataGridView1_CellContentClick
        Visi_Std()
    End Sub
    Public Sub Visi_Std()
        With DgvRow
            .Columns(7).Visible = True
            .Columns(8).Visible = True

            .Columns(13).Visible = True
            .Columns(14).Visible = True
            .Columns(15).Visible = True
            .Columns(16).Visible = True

            .Columns(17).Visible = True
            .Columns(18).Visible = True
            .Columns(19).Visible = True
            .Columns(20).Visible = True
        End With
        With DgvRow
            Select Case St_NumSalePrice
                Case 2
                    .Columns(8).Visible = False

                    .Columns(17).Visible = False
                    .Columns(18).Visible = False
                    .Columns(19).Visible = False
                    .Columns(20).Visible = False
                Case 1
                    .Columns(7).Visible = False
                    .Columns(8).Visible = False

                    .Columns(13).Visible = False
                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
                    .Columns(16).Visible = False

                    .Columns(17).Visible = False
                    .Columns(18).Visible = False
                    .Columns(19).Visible = False
                    .Columns(20).Visible = False
                    'For i = 14 + 1 To 23 + 1
                    '    .Columns(i).Visible = False
                    'Next
            End Select
        End With
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        FrmFindStockItem.SearchFrom = "2"
        FrmFindStockItem.ShowDialog()
    End Sub
    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select StockName,CrStd," &
    '            "Store,Barcode,UName,sUName,SubCatg,Reorder,AID,D1,D2,D3,SPrice1,Su2Price1,Su3Price1," &
    '            "Su4Price1,SPrice2,Su2Price2,Su3Price2,Su4Price2,SPrice3,Su2Price3,Su3Price3,Su4Price3 from TblStock " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")

    '        If ds.Tables("E").Rows().Count > 0 Then
    '            Dgv_Row.Rows.Clear()
    '            For i As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '                Dgv_Row.Rows.Add()
    '                With Dgv_Row.Rows(i)
    '                    .Cells(0).Value = i + 1
    '                    .Cells(1).Value = ds.Tables("E").Rows(i).Item("Store").ToString
    '                    .Cells(2).Value = ds.Tables("E").Rows(i).Item("Barcode").ToString
    '                    .Cells(3).Value = ds.Tables("E").Rows(i).Item("StockName").ToString
    '                    .Cells(4).Value = "Update"
    '                    .Cells(4).Style.ForeColor = Color.Black
    '                    If ds.Tables("E").Rows(i).Item("CrStd") = 0 Then
    '                        .Cells(5).Value = "Ks"
    '                    Else
    '                        .Cells(5).Value = Std_Currency
    '                    End If

    '                    .Cells(5 + 1).Value = ds.Tables("E").Rows(i).Item("D1") ' "D1"
    '                    .Cells(6 + 1).Value = ds.Tables("E").Rows(i).Item("D2") ' "D2"
    '                    .Cells(7 + 1).Value = ds.Tables("E").Rows(i).Item("D3") '"D3"
    '                    'D1,D2,D3,SPrice1,Su2Price1,Su3Price1,Su4Price1,SPrice2,Su2Price2,Su3Price2,Su4Price2,SPrice3,Su2Price3,Su3Price3,Su4Price3
    '                    .Cells(8 + 1).Value = ds.Tables("E").Rows(i).Item("SPrice1") ' "SPrice1"
    '                    .Cells(9 + 1).Value = ds.Tables("E").Rows(i).Item("Su2Price1") ' "Su2Price1"
    '                    .Cells(10 + 1).Value = ds.Tables("E").Rows(i).Item("Su3Price1") ' "Su3Price1"
    '                    .Cells(11 + 1).Value = ds.Tables("E").Rows(i).Item("Su4Price1") '"Su4Price1"
    '                    'SPrice2,Su2Price2,Su3Price2,Su4Price2,SPrice3,Su2Price3,Su3Price3,Su4Price3
    '                    .Cells(12 + 1).Value = ds.Tables("E").Rows(i).Item("SPrice2") ' "SPrice2"
    '                    .Cells(13 + 1).Value = ds.Tables("E").Rows(i).Item("Su2Price2") '"Su2Price2"
    '                    .Cells(14 + 1).Value = ds.Tables("E").Rows(i).Item("Su3Price2") '"Su3Price2"
    '                    .Cells(15 + 1).Value = ds.Tables("E").Rows(i).Item("Su4Price2") '"Su4Price2"
    '                    'SPrice3,Su2Price3,Su3Price3,Su4Price3
    '                    .Cells(16 + 1).Value = ds.Tables("E").Rows(i).Item("SPrice3") '"SPrice3"
    '                    .Cells(17 + 1).Value = ds.Tables("E").Rows(i).Item("Su2Price3") ' "Su2Price3"
    '                    .Cells(18 + 1).Value = ds.Tables("E").Rows(i).Item("Su3Price3") '"Su3Price3"
    '                    .Cells(19 + 1).Value = ds.Tables("E").Rows(i).Item("Su4Price3") ' "Su4Price3"

    '                    .Cells(20 + 1).Value = ds.Tables("E").Rows(i).Item("Reorder") '"Reorder"
    '                    .Cells(21 + 1).Value = ds.Tables("E").Rows(i).Item("AID")

    '                    .Cells(0).ReadOnly = True
    '                    .Cells(1).ReadOnly = True
    '                    .Cells(2).ReadOnly = True
    '                    .Cells(3).ReadOnly = True
    '                    .Cells(4).ReadOnly = True
    '                    .Cells(5).ReadOnly = True
    '                    .Cells(6).ReadOnly = False
    '                    .Cells(7).ReadOnly = False
    '                    .Cells(8).ReadOnly = False
    '                    .Cells(9).ReadOnly = False
    '                    .Cells(10).ReadOnly = False
    '                    .Cells(11).ReadOnly = False
    '                    .Cells(12).ReadOnly = False
    '                    .Cells(13).ReadOnly = False
    '                    .Cells(14).ReadOnly = False
    '                    .Cells(15).ReadOnly = False
    '                    .Cells(16).ReadOnly = False
    '                    .Cells(17).ReadOnly = False
    '                    .Cells(18).ReadOnly = False
    '                    .Cells(19).ReadOnly = False
    '                    .Cells(20).ReadOnly = False
    '                    .Cells(21).ReadOnly = False
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") ' "FSPrice1"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") ' "FSu2Price1"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") '"FSu3Price1"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") ' "FSu4Price1"

    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") ' "FSPrice2"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") '"FSu2Price2"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") '"FSu3Price2"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") ' "FSu4Price2"

    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") '"FSPrice3"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") '"FSu2Price3"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") '"FSu3Price3"
    '                    '.Cells(4).Value = ds.Tables("E").Rows(i).Item("StockName") ' "FSu4Price3"
    '                    'If ds.Tables("E").Rows(i).Item("Cost") = 0 Then
    '                    '    .Cells(11).Style.BackColor = Color.FromArgb(255, 255, 0)
    '                    'End If
    '                    'If ds.Tables("E").Rows(i).Item("Qt") <= 0 Then
    '                    '    .Cells(5).Style.BackColor = Color.FromArgb(255, 255, 0)
    '                    'End If
    '                    '.Cells(12).Value = ds.Tables("E").Rows(i).Item("TradeMark").ToString
    '                    .Height = 38
    '                End With
    '            Next
    '        End If
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub ReportSellByDate(ByVal cboDoType As String, ByVal CboSerch As String)
        Try

            'Dim dt As System.Data.DataTable
            'dt = Api_DtTable("http://" & ApiUrl & "/api/Stock/ReportSellByDateSetPrice/" & DbName & "/" & RegKey & "/" & LoginStore & "/" & cboDoType & "/" & CboSerch)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            jsonObject("cboDoType") = cboDoType
            jsonObject("CboBlcSerch") = CboSerch
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Stock/ReportSellByDateSetPrice_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dgv_Row.Rows.Clear()
                For i As Integer = 0 To dt.Rows().Count - 1
                    Dgv_Row.Rows.Add()
                    With Dgv_Row.Rows(i)
                        .Cells(0).Value = i + 1
                        .Cells(1).Value = dt.Rows(i).Item("Store").ToString
                        .Cells(2).Value = dt.Rows(i).Item("Barcode").ToString
                        .Cells(3).Value = dt.Rows(i).Item("StockName").ToString
                        .Cells(4).Value = "Update"
                        .Cells(4).Style.ForeColor = Color.Black
                        If dt.Rows(i).Item("CrStd") = 0 Then
                            .Cells(5).Value = "Ks"
                        Else
                            .Cells(5).Value = Std_Currency
                        End If

                        .Cells(5 + 1).Value = dt.Rows(i).Item("D1") ' "D1"
                        .Cells(6 + 1).Value = dt.Rows(i).Item("D2") ' "D2"
                        .Cells(7 + 1).Value = dt.Rows(i).Item("D3") '"D3"
                        'D1,D2,D3,SPrice1,Su2Price1,Su3Price1,Su4Price1,SPrice2,Su2Price2,Su3Price2,Su4Price2,SPrice3,Su2Price3,Su3Price3,Su4Price3
                        .Cells(8 + 1).Value = dt.Rows(i).Item("SPrice1") ' "SPrice1"
                        .Cells(9 + 1).Value = dt.Rows(i).Item("Su2Price1") ' "Su2Price1"
                        .Cells(10 + 1).Value = dt.Rows(i).Item("Su3Price1") ' "Su3Price1"
                        .Cells(11 + 1).Value = dt.Rows(i).Item("Su4Price1") '"Su4Price1"
                        'SPrice2,Su2Price2,Su3Price2,Su4Price2,SPrice3,Su2Price3,Su3Price3,Su4Price3
                        .Cells(12 + 1).Value = dt.Rows(i).Item("SPrice2") ' "SPrice2"
                        .Cells(13 + 1).Value = dt.Rows(i).Item("Su2Price2") '"Su2Price2"
                        .Cells(14 + 1).Value = dt.Rows(i).Item("Su3Price2") '"Su3Price2"
                        .Cells(15 + 1).Value = dt.Rows(i).Item("Su4Price2") '"Su4Price2"
                        'SPrice3,Su2Price3,Su3Price3,Su4Price3
                        .Cells(16 + 1).Value = dt.Rows(i).Item("SPrice3") '"SPrice3"
                        .Cells(17 + 1).Value = dt.Rows(i).Item("Su2Price3") ' "Su2Price3"
                        .Cells(18 + 1).Value = dt.Rows(i).Item("Su3Price3") '"Su3Price3"
                        .Cells(19 + 1).Value = dt.Rows(i).Item("Su4Price3") ' "Su4Price3"

                        .Cells(20 + 1).Value = dt.Rows(i).Item("Reorder") '"Reorder"
                        .Cells(21 + 1).Value = dt.Rows(i).Item("AID")

                        .Cells(0).ReadOnly = True
                        .Cells(1).ReadOnly = True
                        .Cells(2).ReadOnly = True
                        .Cells(3).ReadOnly = True
                        .Cells(4).ReadOnly = True
                        .Cells(5).ReadOnly = True
                        .Cells(6).ReadOnly = False
                        .Cells(7).ReadOnly = False
                        .Cells(8).ReadOnly = False
                        .Cells(9).ReadOnly = False
                        .Cells(10).ReadOnly = False
                        .Cells(11).ReadOnly = False
                        .Cells(12).ReadOnly = False
                        .Cells(13).ReadOnly = False
                        .Cells(14).ReadOnly = False
                        .Cells(15).ReadOnly = False
                        .Cells(16).ReadOnly = False
                        .Cells(17).ReadOnly = False
                        .Cells(18).ReadOnly = False
                        .Cells(19).ReadOnly = False
                        .Cells(20).ReadOnly = False
                        .Cells(21).ReadOnly = False

                        .Height = 38
                    End With
                Next
                Rpt_Print_Label = "Sale Price"
                Rpt_Print_Dgv = Dgv_Row
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) ' Handles DataGridView1.CellContentClick
        Dim senderGrid = DirectCast(sender, DataGridView)
        If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso
e.RowIndex >= 0 Then
            Dim g_ As String = Dgv_Row.CurrentRow.Cells(4).Value.ToString
            If g_ <> "Update" Then
                'MsgBox("Already Updated!")
                Exit Sub
            End If
            Try
                If e.ColumnIndex = 4 Then
                    With Dgv_Row.CurrentRow
                        '        Dim upd As String = ""
                        '        If Dgv_Row.CurrentRow.Cells(4).Value.ToString = "Ks" Then
                        '            upd = "Update TblStock Set Reorder ='" & ChangeNumber(.Cells(20 + 1).Value.ToString) &
                        '        "',D1 ='" & ChangeNumber(.Cells(5 + 1).Value.ToString) & "',D2 ='" & ChangeNumber(.Cells(6 + 1).Value.ToString) &
                        '        "',D3 ='" & ChangeNumber(.Cells(7 + 1).Value.ToString) & "',SPrice1 ='" & ChangeNumber(.Cells(8 + 1).Value.ToString) &
                        '        "',Su2Price1 ='" & ChangeNumber(.Cells(9 + 1).Value.ToString) & "',Su3Price1 ='" & ChangeNumber(.Cells(10 + 1).Value.ToString) & "'," &
                        '        "Su4Price1 ='" & ChangeNumber(.Cells(11 + 1).Value.ToString) & "',SPrice2 ='" & ChangeNumber(.Cells(12 + 1).Value.ToString) &
                        '        "',Su2Price2 ='" & ChangeNumber(.Cells(13 + 1).Value.ToString) & "',Su3Price2 ='" & ChangeNumber(.Cells(14 + 1).Value.ToString) &
                        '        "',Su4Price2 ='" & ChangeNumber(.Cells(15 + 1).Value.ToString) & "',SPrice3 ='" & ChangeNumber(.Cells(16 + 1).Value.ToString) &
                        '        "',Su2Price3 ='" & ChangeNumber(.Cells(17 + 1).Value.ToString) & "',Su3Price3 ='" & ChangeNumber(.Cells(18 + 1).Value.ToString) &
                        '        "',Su4Price3 ='" & ChangeNumber(.Cells(19 + 1).Value.ToString) & "'"
                        '        Else
                        '            upd = "Update TblStock Set Reorder ='" & ChangeNumber(.Cells(20 + 1).Value.ToString) &
                        '   "',D1 ='" & ChangeNumber(.Cells(5 + 1).Value.ToString) & "',D2 ='" & ChangeNumber(.Cells(6 + 1).Value.ToString) &
                        '   "',D3 ='" & ChangeNumber(.Cells(7 + 1).Value.ToString) & "',FSPrice1 ='" & ChangeNumber(.Cells(8 + 1).Value.ToString) &
                        '   "',FSu2Price1 ='" & ChangeNumber(.Cells(9 + 1).Value.ToString) & "',FSu3Price1 ='" & ChangeNumber(.Cells(10 + 1).Value.ToString) & "'," &
                        '   "FSu4Price1 ='" & ChangeNumber(.Cells(11 + 1).Value.ToString) & "',FSPrice2 ='" & ChangeNumber(.Cells(12 + 1).Value.ToString) &
                        '   "',FSu2Price2 ='" & ChangeNumber(.Cells(13 + 1).Value.ToString) & "',FSu3Price2 ='" & ChangeNumber(.Cells(14 + 1).Value.ToString) &
                        '   "',FSu4Price2 ='" & ChangeNumber(.Cells(15 + 1).Value.ToString) & "',FSPrice3 ='" & ChangeNumber(.Cells(16 + 1).Value.ToString) &
                        '   "',FSu2Price3 ='" & ChangeNumber(.Cells(17 + 1).Value.ToString) & "',FSu3Price3 ='" & ChangeNumber(.Cells(18 + 1).Value.ToString) &
                        '   "',FSu4Price3 ='" & ChangeNumber(.Cells(19 + 1).Value.ToString) & "'"
                        '        End If

                        '        Dim upd_Sql As String = upd & " Where Barcode = N'" & .Cells(2).Value.ToString &
                        '"' and Store = N'" & .Cells(1).Value.ToString & "' and rKey = '" & RegKey & "';"

                        '            Dim upd_SLite As String = upd & " Where Barcode = '" & .Cells(2).Value.ToString &
                        '"' and Store = '" & .Cells(1).Value.ToString & "';"

                        '            If SrvCloud = "c" Then
                        '            upd_Sql = upd_Sql & SqLiteUpdateStock(upd_SLite, "TblStockUpd")
                        '        End If

                        '        If CreateTBL(upd_Sql) = True Then
                        '            If SrvCloud = "c" Then
                        '                CreateTBL_Off(upd_SLite)
                        '            End If
                        '            .Cells(4).Value = "Updated"
                        '            .Cells(4).Style.ForeColor = Color.Gray
                        '            .Cells(4).Style.Font = Ft11I
                        '        Else
                        '            MsgBox("Update fail!")
                        '        End If
                        Dim upd As String = ""
                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("rkey") = RegKey

                        jsonObjectnew("Cell4") = Dgv_Row.CurrentRow.Cells(5).Value.ToString
                        jsonObjectnew("Reorder") = .Cells(20 + 1).Value.ToString
                        jsonObjectnew("D1") = .Cells(5 + 1).Value.ToString
                        jsonObjectnew("D2") = .Cells(6 + 1).Value.ToString
                        jsonObjectnew("D3") = .Cells(7 + 1).Value.ToString
                        jsonObjectnew("SPrice1") = .Cells(8 + 1).Value.ToString
                        jsonObjectnew("Su2Price1") = .Cells(9 + 1).Value.ToString
                        jsonObjectnew("Su3Price1") = .Cells(10 + 1).Value.ToString

                        jsonObjectnew("Su4Price1") = .Cells(11 + 1).Value.ToString
                        jsonObjectnew("SPrice2") = .Cells(12 + 1).Value.ToString

                        jsonObjectnew("Su2Price2") = .Cells(13 + 1).Value.ToString
                        jsonObjectnew("Su3Price2") = .Cells(14 + 1).Value.ToString

                        jsonObjectnew("Su4Price2") = .Cells(15 + 1).Value.ToString
                        jsonObjectnew("SPrice3") = .Cells(16 + 1).Value.ToString
                        jsonObjectnew("Su2Price3") = .Cells(17 + 1).Value.ToString
                        jsonObjectnew("Su3Price3") = .Cells(18 + 1).Value.ToString
                        jsonObjectnew("Su4Price3") = .Cells(19 + 1).Value.ToString
                        jsonObjectnew("Store") = .Cells(1).Value.ToString
                        jsonObjectnew("Barcode") = .Cells(2).Value.ToString
                        jsonObjectnew("RegAcNo") = RegAcNo
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/UpdatePricePurchase", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then
                            If responseDictnew("std") = 0 Then
                                Dim upd_SLite As String = responseDictnew("upd_SLite").ToString
                                CreateTBL_Off(upd_SLite)
                                .Cells(4).Value = "Updated"
                                .Cells(4).Style.ForeColor = Color.Gray
                                .Cells(4).Style.Font = Ft11I
                            Else

                            End If
                            MsgBox(responseDictnew("message").ToString)
                        End If
                    End With
                ElseIf e.ColumnIndex = 6 Then
                End If
            Catch ex As Exception
                Me.Cursor = Cursors.Arrow
            End Try
            Me.Cursor = Cursors.Arrow
        End If

    End Sub

    Private Sub UCItemSetPrice_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(DgvRow)
    End Sub
End Class
