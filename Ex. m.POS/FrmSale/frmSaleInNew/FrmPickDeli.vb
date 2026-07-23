Imports Newtonsoft.Json.Linq

Public Class FrmPickDeli
    Dim UCSVr As UC_SVr = New UC_SVr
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
                    UCSVr.Dgv_Vr.Rows.Remove(UCSVr.Dgv_Vr.CurrentRow)
                Catch ex As Exception
                    UCSVr.Dgv_Vr.Rows.Clear()
                End Try
                DGVDeliPick.DataSource = Nothing
                'MsgBox("Complete!")
                With FrmNoData
                    .data_ = ("Complete!")
                    .ShowDialog()
                End With
                Me.Close()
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
        DesignDGV(DGVDeliPick)

        'If x_VrInPoint = True Then
        '    DGVDeliPick.Columns(2).DefaultCellStyle.Format = "N2"
        'Else
        '    DGVDeliPick.Columns(2).DefaultCellStyle.Format = "N0"
        'End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If chkRemoveDeli.Checked Then
            RemoveDeli()
        Else
            DoDeliPick()
        End If

    End Sub
    Private Async Sub RemoveDeli()
        If P_s_RemDeli = 0 Then
            With FrmNoData
                .data_ = ("Not Allowed!")
                .ShowDialog()
            End With
            Me.Close()
        End If
        Try
            UCSVr.Dgv_Refund.Rows.Clear()
            'UCSVr.empty()

            'Dim Vno As String = UCSVr.Dgv_Vr.CurrentRow.Cells(2).Value.ToString
            Dim RtnQty As Double = 0
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VrNo") = UCSVr.SelectedVouNo
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/SRtn_RtnQty_2", jsonToSend)
            If api.Success Then
                RtnQty = ChangeNumber(api.val_1)
            Else
                With FrmNoData
                    .data_ = (api.Message & " (Code: " & api.ErrorCode & ")")
                    .ShowDialog()
                End With
                Exit Sub
            End If

            If RtnQty > 0 Then
                With FrmNoData
                    .data_ = ("ငွေပြန်အမ်းပြီးထားသော ဘောင်ချာ ဖြစ်ပါသည်။ Remove Deli သုံးမရပါ။")
                    .ShowDialog()
                End With
                'MsgBox("ငွေပြန်အမ်းပြီးထားသော ဘောင်ချာ ဖြစ်ပါသည်။ Remove Deli သုံးမရပါ။")
                Exit Sub
            End If

            Dim DelID As Integer = ChangeNumber(UCSVr.SelectDeliID) 'UCSVr.Dgv_Vr.CurrentRow.Cells(10).Value.ToString)
            If DelID = 0 Then
                With FrmNoData
                    .data_ = ("Deli အပ်ထားခြင်းမရှိပါ။")
                    .ShowDialog()
                End With
                Exit Sub
            End If
            GetRemoveDeli(UCSVr.SelectedVouNo, CStr(DelID))
        Catch ex As Exception

        End Try
    End Sub
    Private Sub GetRemoveDeli(ByVal v1 As String, ByVal DAID As String)
        Try
            'SelectedVouNo = ""
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("DAID") = DAID
            jsonObjectnew("VNo") = v1
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/GetRemoveDeli", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = True Then
                Try
                    UCSVr.Dgv_Vr.Rows.Remove(UCSVr.Dgv_Vr.CurrentRow)
                Catch ex As Exception
                    UCSVr.Dgv_Vr.Rows.Clear()
                End Try
                With FrmNoData
                    .data_ = ("Complete!")
                    .ShowDialog()
                End With
            Else
                With FrmNoData
                    .data_ = ("Error!")
                    .ShowDialog()
                End With
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = (ex.Message)
                .ShowDialog()
            End With
        End Try
        Me.Close()
    End Sub

    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 45
        End With
    End Sub
End Class