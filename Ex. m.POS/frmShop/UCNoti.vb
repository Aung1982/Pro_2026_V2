Imports System.Data.SqlClient
Public Class UCNoti
    Public Shared U As UCNoti
    Private myImg As Image
    Private CImg As Image
    Private Chat_Table As DataTable = Nothing
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        LoadSMS()
    End Sub
    Public Sub LoadSMS()
        Try
            Dim Sq_ As String = "Select AID,mTile,mBody,fUser,tUser,fPhNo,fSrvAdd,fDbName,IDate,ITime From TblMessage Where (fUser = '" & RegPhNo & "' or tUser = '" & RegPhNo & "' or tUser = N'AllUser')  order by AID ASC"
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter(Sq_, LoginConn)
            da.Fill(ds, "E")
            For i As Integer = 0 To ds.Tables("E").Rows.Count - 1
                DgvAcc.Rows.Add()
                If ds.Tables("E").Rows(i).Item("fUser").ToString = RegPhNo Then
                    DgvAcc.Rows(i).Cells(0).Value = myImg
                Else
                    DgvAcc.Rows(i).Cells(0).Value = CImg
                End If
                DgvAcc.Rows(i).Cells(1).Value = ds.Tables("E").Rows(i).Item("mBody").ToString
                DgvAcc.Rows(i).Height = 80
            Next
            DgvAcc.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            DgvAcc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        Catch ex As Exception

        End Try
    End Sub
End Class
