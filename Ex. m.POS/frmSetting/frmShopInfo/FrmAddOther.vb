Public Class FrmAddOther
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtName.Text = "" Then
            MsgBox("Fill Data Complete!")
        End If
        Dim TblName As String = ""
        'Dim ShKey As String = ""
        Dim Rnt As String = ""
        '   Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"
        Select Case FrmSpEdit.DoAction
            Case "Store"
                If AID.Text = "" Then
                    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
                    TblName = TblName & " WHERE Store = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'" & txtName.Text & "','" & RegKey & "') End;"
                Else
                    TblName = "Update TblStore Set Store = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
                End If
                'ShKey = "Store"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
                'TblCatg AID, Catg, rKey
            Case "Counter"
                '      Select Case Top(200) Counter, AID, rKey From TblCounter
                If AID.Text = "" Then
                    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter"
                    TblName = TblName & " WHERE Counter = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCounter (Counter,rKey) values (N'" & txtName.Text & "','" & RegKey & "') End;"
                Else
                    TblName = "Update TblCounter Set Counter = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
                End If
                'ShKey = "Catg"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"
            Case "Catg"
                If AID.Text = "" Then
                    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg"
                    TblName = TblName & " WHERE Catg = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" & txtName.Text & "','" & RegKey & "') End;"
                Else
                    TblName = "Update TblCatg Set Catg = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
                End If
                'ShKey = "Catg"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Catg As gName,AID,rKey From TblCatg Where rKey = '" & RegKey & "'"

            Case "Unit" 'Unit
                If AID.Text = "" Then
                    TblName = TblName & "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit"
                    TblName = TblName & " WHERE UName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblUnit (UName,rKey) values (N'" & txtName.Text & "','" & RegKey & "') End;"
                Else
                    TblName = "Update TblUnit Set UName = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
                End If

                'ShKey = "Unit"
                'TblUnit AID, UName, rKey
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "'"

        End Select
        If TblName <> "" Then
            If CreateTBL(TblName) = True Then
                txtName.Text = ""
                FrmSpEdit.ReportSellByDate(Rnt, FrmSpEdit.DoAction)
                If AID.Text <> "" Then
                    Me.Close()
                End If
            End If
        End If
    End Sub
End Class