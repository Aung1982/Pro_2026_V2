Imports System.Data.SqlClient

Public Class FrmAddCAccount
    Private Sub FrmAddCAccount_Load(sender As Object, e As EventArgs) Handles Me.Load

        DgvDesign2(DgvRow)

        Dim bTable As DataTable = Get_CashAccountDataTable(LoginStore) ' Get_BankCADataTable(1, LoginCashAccount, False)
        cboCAccount.DataSource = bTable
        cboCAccount.DisplayMember = "CashAccount"

        cboCAccount.SelectedIndex = 0

        If cboCAccount.Text <> "" Then
            Find_BankAmount(cboCAccount.Text)
            Find_CashAmount(cboCAccount.Text)
        Else
            DgvRow.Rows.Clear()
            txtCash.Text = ""
            AID.Text = ""
        End If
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

    Private Sub txtClrs()
        txtCash.Text = "0"
        AID.Text = ""
    End Sub
    Private Sub SaveUpdate()

        Dim sq As String = ""
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        If AID.Text = "" Then
            sq = "INSERT INTO TblBalance (VNo,InAmt,Abt,rKey,Store,bankName,CashAccount) values (" &
 "N'Cash Account Opening','" & Cash_ & "',N'Cash Account Opening','" & RegKey & "',N'" & LoginStore & "','CASH',N'" & cboCAccount.Text & "');"
        Else
            If txtCash.Enabled = True Then sq = "Update TblBalance Set InAmt = '" & Cash_ & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        End If
        If DgvRow.Rows.Count > 0 Then
            For i As Integer = 0 To DgvRow.Rows.Count - 1
                Dim bAmt As Double = ChangeNumber(DgvRow.Rows(i).Cells(1).Value.ToString)
                If bAmt > 0 Then
                    Dim bName As String = DgvRow.Rows(i).Cells(0).Value.ToString
                    Dim aid_ As Integer = ChangeNumber(DgvRow.Rows(i).Cells(2).Value.ToString)
                    If aid_ > 0 Then
                        sq = sq & "Update TblBalance Set InAmt_b = '" & bAmt & "' Where AID = '" & aid_ & "' and rKey = '" & RegKey & "' and bankName = N'" & bName & "' and CashAccount = N'" & cboCAccount.Text & "';"
                    Else
                        sq = sq & "INSERT INTO TblBalance (VNo,InAmt_b,Abt,rKey,Store,bankName,CashAccount) values (" &
                                 "N'Cash Account Opening','" & bAmt & "',N'Cash Account Opening','" & RegKey & "',N'" & LoginStore & "',N'" & bName & "',N'" & cboCAccount.Text & "');"
                    End If
                End If
            Next
        End If
        'VNo =  "N'Cash Account Opening' bankName  ='CASH'
        'VNo =  "N'Cash Account Opening' bankName  <> 'CASH'
        If CreateTBL(sq) Then
            DgvRow.Rows.Clear()
            txtCash.Text = ""
            AID.Text = ""
            MsgBox("Complete!")
            Me.Close()
        End If

    End Sub

    Private Sub Find_BankAmount(ByVal ca As String)
        Try
            DgvRow.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            'TblCashAccount        TOP (200) AID, Store, CashAccount, rKey
            'TblCA_Account AID, CA_AID, Account, isBank, rKey
            'Dim amt_ As String = "ISNULL((SELECT     TOP (1) InAmt    FROM   TblBalance AS D
            '                     WHERE   (rKey = S.rKey) AND (D.bankName = S.Account) AND (Abt = N'Cash Account Opening') AND D.CashAccount = N'" & ca & "'
            '                     ORDER BY AID DESC),0) AS bAmt,"

            'Dim aid_ As String = "ISNULL((SELECT     TOP (1) AID    FROM   TblBalance AS D
            '                     WHERE   (rKey = S.rKey) AND (D.bankName = S.Account) AND (Abt = N'Cash Account Opening') AND D.CashAccount = N'" & ca & "'
            '                     ORDER BY AID DESC),0) AS AID,"
            'Dim date_ As String = "ISNULL((SELECT     TOP (1) convert(varchar,IDate,103)    FROM   TblBalance AS D
            '                     WHERE   (rKey = S.rKey) AND (D.bankName = S.Account) AND (Abt = N'Cash Account Opening') AND D.CashAccount = N'" & ca & "'
            '                     ORDER BY AID DESC),0) AS IDate"

            'Dim q As String = " and CA_AID = (Select Top(1) AID From TblCashAccount Where rKey = '" & RegKey & "' and CashAccount = N'" & ca & "')"
            'Dim b As String = "Select Account," & amt_ & aid_ & date_ & "   From TblCA_Account  as S Where rKey = '" & RegKey & "' and isBank = 1 " & q

            Dim Optmz As String = "SELECT S.Account,D.InAmt_b AS bAmt,D.AID AS AID,ISNULL(convert(varchar,IDate,103),'') AS IDate
FROM TblCA_Account AS S OUTER APPLY (SELECT TOP (1) InAmt_b,AID,IDate  FROM TblBalance AS D   WHERE D.rKey = S.rKey 
      AND D.bankName = S.Account AND D.Abt = N'Cash Account Opening' AND D.CashAccount = N'" & ca & "'  ORDER BY D.AID DESC) D
WHERE S.rKey = '" & RegKey & "' AND S.isBank = 1  AND S.CA_AID = (SELECT TOP(1) AID FROM TblCashAccount    WHERE rKey = '" & RegKey & "' AND CashAccount = N'" & ca & "');"

            da = New SqlDataAdapter(Optmz, conn)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    With DgvRow
                        .Rows.Add()
                        .Rows(j).Cells(0).Value = ds.Tables("A").Rows(j).Item("Account")
                        .Rows(j).Cells(1).Value = ds.Tables("A").Rows(j).Item("bAmt")
                        .Rows(j).Cells(2).Value = ds.Tables("A").Rows(j).Item("AID")
                        .Rows(j).Cells(3).Value = ds.Tables("A").Rows(j).Item("IDate")
                        .Rows(j).Height = 38
                        .Rows(j).Cells(0).ReadOnly = True

                        If ds.Tables("A").Rows(j).Item("IDate").ToString <> "" Then
                            Dim gDate As String = ds.Tables("A").Rows(j).Item("IDate").ToString
                            Dim dateFormat As String = "dd/MM/yyyy"
                            Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
                            If convertedDate <> LoginDate Then
                                .Rows(j).Cells(1).ReadOnly = True
                            Else
                                .Rows(j).Cells(1).ReadOnly = False
                            End If
                        Else
                            .Rows(j).Cells(1).ReadOnly = False
                        End If


                    End With
                Next
            Else
                DgvRow.Rows.Clear()
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub

    Private Sub Find_CashAmount(ByVal ca As String)
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            Dim sq As String = "SELECT TOP (1) InAmt as amt,AID,convert(varchar,IDate,103) as IDate FROM TblBalance  WHERE  rKey = '" & RegKey & "' AND CashAccount = N'" & ca & "'" &
                " AND Abt = N'Cash Account Opening'  Order By AID DESC"
            da = New SqlDataAdapter(sq, conn)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                txtCash.Text = Tp(ds.Tables("A").Rows(0).Item("amt"))
                AID.Text = ds.Tables("A").Rows(0).Item("AID")
                txtCashOpDate.Text = ds.Tables("A").Rows(0).Item("IDate").ToString

                Dim gDate As String = txtCashOpDate.Text
                Dim dateFormat As String = "dd/MM/yyyy"
                Dim convertedDate As DateTime = DateTime.ParseExact(gDate, dateFormat, System.Globalization.CultureInfo.InvariantCulture)
                If convertedDate <> LoginDate Then
                    txtCash.Enabled = False
                    'MsgBox("တနေ့တာအတွင်း ကျော်လွန်၍ ပြင်မရပါ။")
                    'Exit Sub
                Else
                    txtCash.Enabled = True
                End If
            Else
                txtCash.Enabled = True
                txtCash.Text = "0"
                AID.Text = ""
                txtCashOpDate.Text = ""
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub cboCAccount_DropDownClosed(sender As Object, e As EventArgs) Handles cboCAccount.DropDownClosed
        If cboCAccount.Text <> "" Then
            Find_BankAmount(cboCAccount.Text)
            Find_CashAmount(cboCAccount.Text)
        Else
            DgvRow.Rows.Clear()
            txtCash.Text = ""
            AID.Text = ""
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SaveUpdate()
    End Sub
End Class