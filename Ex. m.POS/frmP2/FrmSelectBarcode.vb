Imports Spire.Xls
Imports System.Data.SQLite

Public Class FrmSelectBarcode
    Dim UCPOut2 As UC_POut2 = New UC_POut2
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        FrmRegisterBCode.ShowDialog()
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click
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
    Private Function GetPUnit(ByVal sUnit As String, ByVal u1 As Double, ByVal u2 As Double, ByVal u3 As Double, ByVal u4 As Double) As Double
        Dim Rtn As Double = 0
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim sQy As String = "Select D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D Where sUName = '" & sUnit & "'"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sQy, con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    Dim Ou1 As Double = ChangeNumber(.Item("u1Qty").ToString)
                    Dim Ou2 As Double = ChangeNumber(.Item("u2Qty").ToString)
                    Dim Ou3 As Double = ChangeNumber(.Item("u3Qty").ToString)
                    Dim Ou4 As Double = ChangeNumber(.Item("u4Qty").ToString)

                    Dim u1TotalQ As Double = 0
                    'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
                    If Ou1 > 0 And u1 > 0 Then u1TotalQ += u1
                    If Ou2 > 0 And u2 > 0 Then u1TotalQ += (u2 / Ou2)
                    If Ou3 > 0 And u3 > 0 Then u1TotalQ += (u3 / (Ou2 * Ou3))
                    If Ou4 > 0 And u4 > 0 Then u1TotalQ += (u4 / (Ou2 * Ou3 * Ou4))
                    Rtn = u1TotalQ / Ou1

                End With
            End If

        Catch ex As Exception

        End Try
        Return Rtn
    End Function
    Private Sub AddDGV()
        Dim Qury As String = ""
        Dim PCur As Boolean = UCPOut2.U.Chk_PurByCury.Checked
        For i As Integer = 1 To DataGridView2.RowCount - 2
            If DataGridView2.Rows(i).Cells(0).Value.ToString <> "" Then 'And DataGridView2.Rows(i).Cells(1).Value.ToString <> "" And DataGridView2.Rows(i).Cells(2).Value.ToString <> "" Then
                With DataGridView2.Rows(i)
                    Dim ckStk As String = GetID_to_String_off("Select Barcode From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                    If ckStk = "" Then
                        MsgBox("Barcode: " & DataGridView2.Rows(i).Cells(0).Value.ToString & "  ကို register လုပ်မရပါ။")
                    Else
                        Dim pUnit As String = GetID_to_String_off("Select UName From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim SUnit As String = GetID_to_String_off("Select sUName From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim SCatg As String = GetID_to_String_off("Select Catg From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim CrStd As Integer = 0
                        Dim Rdr As Double = ChangeNumber(.Cells(2).Value.ToString)
                        Dim Q1U As Double = ChangeNumber(.Cells(3).Value.ToString)
                        Dim Q2U As Double = ChangeNumber(.Cells(4).Value.ToString)
                        Dim Q3U As Double = ChangeNumber(.Cells(5).Value.ToString)
                        Dim Q4U As Double = ChangeNumber(.Cells(6).Value.ToString)
                        Dim Qty As Double = 0
                        If Q1U > 0 Or Q2U > 0 Or Q3U > 0 Or Q4U > 0 Then
                            'Do Here
                            Qty = GetPUnit(SUnit, Q1U, Q2U, Q3U, Q4U)
                        Else
                            Qty = ChangeNumber(.Cells(3 + 4).Value.ToString)
                        End If
                        ' Dim Qty As Double = ChangeNumber(.Cells(3 + 4).Value.ToString)
                        Dim BPrice As Double = ChangeNumber(.Cells(4 + 4).Value.ToString)

                        Dim U1_1 As Double = ChangeNumber(.Cells(5 + 4).Value.ToString)
                        Dim U1_2 As Double = ChangeNumber(.Cells(6 + 4).Value.ToString)
                        Dim U1_3 As Double = ChangeNumber(.Cells(7 + 4).Value.ToString)

                        Dim U2_1 As Double = ChangeNumber(.Cells(8 + 4).Value.ToString)
                        Dim U2_2 As Double = ChangeNumber(.Cells(9 + 4).Value.ToString)
                        Dim U2_3 As Double = ChangeNumber(.Cells(10 + 4).Value.ToString)

                        Dim U3_1 As Double = ChangeNumber(.Cells(11 + 4).Value.ToString)
                        Dim U3_2 As Double = ChangeNumber(.Cells(12 + 4).Value.ToString)
                        Dim U3_3 As Double = ChangeNumber(.Cells(13 + 4).Value.ToString)

                        Dim U4_1 As Double = ChangeNumber(.Cells(14 + 4).Value.ToString)
                        Dim U4_2 As Double = ChangeNumber(.Cells(15 + 4).Value.ToString)
                        Dim U4_3 As Double = ChangeNumber(.Cells(16 + 4).Value.ToString)
                        'Currency 
                        Dim U1_1_f As Double = ChangeNumber(.Cells(17 + 4).Value.ToString)
                        Dim U1_2_f As Double = ChangeNumber(.Cells(18 + 4).Value.ToString)
                        Dim U1_3_f As Double = ChangeNumber(.Cells(19 + 4).Value.ToString)

                        Dim U2_1_f As Double = ChangeNumber(.Cells(20 + 4).Value.ToString)
                        Dim U2_2_f As Double = ChangeNumber(.Cells(21 + 4).Value.ToString)
                        Dim U2_3_f As Double = ChangeNumber(.Cells(22 + 4).Value.ToString)

                        Dim U3_1_f As Double = ChangeNumber(.Cells(23 + 4).Value.ToString)
                        Dim U3_2_f As Double = ChangeNumber(.Cells(24).Value.ToString)
                        Dim U3_3_f As Double = ChangeNumber(.Cells(25 + 4).Value.ToString)

                        Dim U4_1_f As Double = ChangeNumber(.Cells(26 + 4).Value.ToString)
                        Dim U4_2_f As Double = ChangeNumber(.Cells(27 + 4).Value.ToString)
                        Dim U4_3_f As Double = ChangeNumber(.Cells(28 + 4).Value.ToString)
                        'End
                        Dim s1 As Double = U1_1_f
                        Dim s2 As Double = U1_2_f
                        Dim s3 As Double = U1_3_f

                        Dim s4 As Double = U2_1_f
                        Dim s5 As Double = U2_2_f
                        Dim s6 As Double = U2_3_f

                        Dim s7 As Double = U3_1_f
                        Dim s8 As Double = U3_2_f
                        Dim s9 As Double = U3_3_f

                        Dim s10 As Double = U4_1_f
                        Dim s11 As Double = U4_2_f
                        Dim s12 As Double = U4_3_f

                        If U1_1 > 0 Then s1 = U1_1
                        If U1_2 > 0 Then s2 = U1_2
                        If U1_3 > 0 Then s3 = U1_3

                        If U2_1 > 0 Then s4 = U2_1
                        If U2_2 > 0 Then s5 = U2_2
                        If U2_3 > 0 Then s6 = U2_3

                        If U3_1 > 0 Then s7 = U3_1
                        If U3_2 > 0 Then s8 = U3_2
                        If U3_3 > 0 Then s9 = U3_3

                        If U4_1 > 0 Then s10 = U4_1
                        If U4_2 > 0 Then s11 = U4_2
                        If U4_3 > 0 Then s12 = U4_3
                        'New

                        If U1_1 = 0 And U1_2 = 0 And U1_3 = 0 And U2_1 = 0 And U2_2 = 0 And U2_2 = 0 And U3_1 = 0 And U3_2 = 0 And U3_3 = 0 And U4_1 = 0 And U4_2 = 0 And U4_3 = 0 And
                            U1_1_f = 0 And U1_2_f = 0 And U1_3_f = 0 And U2_1_f = 0 And U2_2_f = 0 And U2_3_f = 0 And U3_1_f = 0 And U3_2_f = 0 And U3_3_f = 0 And U4_1_f = 0 And U4_2_f = 0 And U4_3_f = 0 Then
                            If PCur = False Then
                                CrStd = 0
                            Else
                                CrStd = 1
                            End If
                        Else
                            If (U1_1_f > 0 Or U1_2_f > 0 Or U1_3_f > 0 Or U2_1_f > 0 Or U2_2_f > 0 Or U2_3_f > 0 Or U3_1_f > 0 Or U3_2_f > 0 Or U3_3_f > 0 Or U4_1_f > 0 Or U4_2_f > 0 Or U4_3_f > 0) And PCur = True Then
                                CrStd = 1
                                If PCur = False Then
                                    MsgBox("အဝယ်စာရင်းအား Currency နှင့် သတ်မှတ်ထားပါမှ အရောင်းကို Currency တန်ဘိုးနှင့်သတ်မှတ်နိုင်သည်။ Line No. " & i + 1)
                                    Exit Sub
                                End If
                            Else
                                CrStd = 0
                            End If
                        End If

                        Dim BDisPer As Double = 0
                        Dim BDis As Double = 0
                        Dim SName As String = .Cells(1).Value.ToString
                        SName = SName.Replace(vbCrLf, " ")
                        SName = SName.Replace("'", "")
                        SName = SName.Replace("""", "")

                        'Dim SCatg As String = .Cells(2).Value.ToString
                        'SCatg = SCatg.Replace(vbCrLf, " ")
                        'SCatg = SCatg.Replace("'", "")
                        'SCatg = SCatg.Replace("""", "")

                        Dim bCode As String = .Cells(0).Value.ToString
                        bCode = bCode.Replace(vbCrLf, " ")
                        bCode = bCode.Replace("'", "")
                        bCode = bCode.Replace("""", "")
                        'Check 
                        Dim ds As New DataSet
                        ds = New DataSet()
                        Dim da As SQLiteDataAdapter
                        Dim strQuery As String = " UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
                        da = New SQLiteDataAdapter("Select CrStd From TblStock Where " & strQuery & " LIMIT 1", con_off)
                        da.Fill(ds, "A")
                        If ds.Tables("A").Rows().Count > 0 Then
                            With ds.Tables("A").Rows(0)
                                If .Item("CrStd") <> CrStd Then
                                    MsgBox("Barcode: " & bCode & " ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။ Line No. " & i + 1)
                                    Exit Sub
                                End If
                            End With
                        End If
                        'end
                        Dim St_Dt As String = ""
                        If is_ExpiredUsed = True Then
                            Try
                                Dim eDay As Integer = ChangeNumber(.Cells(29 + 4).Value.ToString)
                                Dim eMonth As Integer = ChangeNumber(.Cells(30 + 4).Value.ToString)
                                Dim eYear As Integer = ChangeNumber(.Cells(31 + 4).Value.ToString)
                                If DateCheck(eDay, eMonth, eYear) = True Then
                                    St_Dt = New Date(eYear, eMonth, eDay)
                                End If
                            Catch ex As Exception
                                St_Dt = ""
                            End Try
                        End If
                        Dim _SubCatg As String = GetID_to_String_off("Select SubCatg From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim _BrdName As String = GetID_to_String_off("Select BrdnName From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")

                        Dim PrvImei As String = ""
                        'If is_ImeiUsed = True Then
                        '    PrvImei = PurchasedIMEI
                        'End If
                        UC_P2.dt_Src.Rows.Add(New Object() {UC_P2.dt_Src.Rows.Count + 1, bCode, SName,
                    SCatg, Rdr, pUnit, BPrice, 0, 0, s1, s2, s3, s4, s5, s6,
                    s7, s8, s9, s10, s11, s12, Qty, "", LoginStore,
                    CrStd, (BPrice - BDis) * Qty, SUnit, St_Dt, _SubCatg, _BrdName, PrvImei, 0, 0})

                        '      dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, txtBCode.Text.Trim, cboItemName.Text,
                        '_Catg, 0, _PUnit, BPrice, 0, 0, SPrice1, SPrice2, SPrice3, Spk1, Spk2, Spk3,
                        'u3Spk1, u3Spk2, u3Spk3, u4Spk1, u4Spk2, u4Spk3, Qty, "", LoginStore,
                        'CrySaleItem, (BPrice - BDis) * Qty, _SUnit, St_Dt, _SubCatg, _BrdName, PrvImei, isImei_, isFoc_})
                    End If
                End With
                'Else
                '    MsgBox("Wrong Format at Row No. " & i)
                '    Exit Sub
            End If

        Next
        For j As Integer = 0 To DataGridView2.RowCount - 2
            DataGridView2.Rows.RemoveAt(0)
        Next
        DataGridView2.DataSource = Nothing
        If UC_P2.dt_Src.Rows.Count > 0 Then
            UC_P2.U.AddingToDgv()
            UC_P2.U.Cal_Total()
        End If
        Me.Close()
    End Sub

    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnHome.Click

    End Sub
End Class