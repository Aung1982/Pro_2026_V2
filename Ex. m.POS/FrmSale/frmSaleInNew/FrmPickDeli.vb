Imports Newtonsoft.Json.Linq

Public Class FrmPickDeli
    Private Sub DoDeliPick()
        Try
            Dim DAID As Integer = GetString_to_ID_off("Select AID From TblDProfile Where DName = '" & cboDeli.Text & "' LIMIT 1")
            Dim DmAID As Integer = GetString_to_ID_off("Select AID From TblDMenProfile Where MName = '" & cboDeliMen.Text & "' LIMIT 1")
            If DAID = 0 And DmAID = 0 Then
                MsgBox("Invalid Delivery!")
                Exit Sub
            End If
            txtDeliRemark.Text = UnUsedRemove(txtDeliRemark.Text)
            Dim VNo As String = DGVDeliPick.Rows(0).Cells(8).Value.ToString
            Dim CID As String = DGVDeliPick.Rows(0).Cells(3).Value.ToString
            Dim b_Date As String = DGVDeliPick.Rows(0).Cells(15).Value
            Dim ExSq As String = ""
            Dim DliCashType As String = "COD" 'cboDeliCashType.Text
            'If chkCOD.Checked Then DliCashType = "COD"
            Dim orderList As New List(Of Dictionary(Of String, String))()
            Dim jsonObjectnew As New JObject()

            For Each row As DataGridViewRow In DGVDeliPick.Rows
                If Not row.IsNewRow Then
                    Dim map As New Dictionary(Of String, String)()
                    map("AID") = row.Cells(4).Value.ToString()
                    orderList.Add(map)
                End If
            Next

            jsonObjectnew("DAID") = DAID.ToString
            jsonObjectnew("DmAID") = DmAID.ToString
            jsonObjectnew("txtDeliRemark") = txtDeliRemark.Text
            jsonObjectnew("DliCashType") = DliCashType
            jsonObjectnew("VNo") = VNo
            jsonObjectnew("CID") = CID.ToString
            jsonObjectnew("b_Date") = b_Date
            jsonObjectnew("cboDeliText") = cboDeli.Text
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo

            jsonObjectnew("address") = JArray.FromObject(orderList)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/DoDeliPick", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = True Then
                Try
                    'DgvVr.Rows.Remove(DgvVr.CurrentRow)
                Catch ex As Exception
                    'DgvVr.Rows.Clear()
                End Try
                DGVDeliPick.DataSource = Nothing
                MsgBox("Complete!")
            Else
                MsgBox("Error!")

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub cboDeli_DropDownClosed(sender As Object, e As EventArgs) Handles cboDeli.DropDownClosed
        If cboDeli.Text <> "" Then
            Dim bTable As DataTable = Get_DeliManOff(cboDeli.Text)
            Dim R As DataRow = bTable.NewRow
            R("MName") = ""
            bTable.Rows.InsertAt(R, 0)
            cboDeliMen.DataSource = bTable
            cboDeliMen.DisplayMember = "MName"
        Else
            'chkCOD.Checked = False
            cboDeliMen.DataSource = Nothing
        End If
    End Sub

    Private Sub FrmPickDeli_Load(sender As Object, e As EventArgs) Handles Me.Load
        If x_VrInPoint = True Then
            DGVDeliPick.Columns(2).DefaultCellStyle.Format = "N2"
        Else
            DGVDeliPick.Columns(2).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        DoDeliPick()
    End Sub
End Class