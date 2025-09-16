Imports System.Data.SqlClient
Imports System.ComponentModel
Public Class FrmRegOffline

    Private Sub frmDataTransferMultiPOS_Load(sender As Object, e As EventArgs) Handles Me.Load
        If GetOffDbName("ExcellentOfflinePOS_OS") = False Then
            lblDbInfo.Text = "Sql Server Name: OPTI_EXTREME
Database Name:  ExcellentOfflinePOS_OS
Password:           excellentsupermark
ဖြင့်  configuration database လုပ်ပါ။"
            lblDbInfo.ForeColor = Color.Red
        Else
            lblDbInfo.Text = "configuration database is ok!"
            lblDbInfo.ForeColor = Color.Green
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If GetOffDbName("ExcellentOfflinePOS_OS") = False Then
            MsgBox("Database တည်ဆောက်ပါ")
            End
        Else
            OfflineNewRegister()
        End If
    End Sub

    Private Sub OfflineNewRegister()
        conn.ConnectionString = "DATA SOURCE=OPTI_EXTREME;  Initial Catalog = ExcellentOfflinePOS_OS; User Id =sa; Password = excellentsupermark;MultipleActiveResultSets=true;"
        'Off_Db_Check()

        'GrantAccess(Application.StartupPath & "\RegConfig.ini")
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
        'IniFileConfig.SetKeyValue("CONFIG", "DbName", EnCer("ExcellentOfflinePOS_OS"))
        'IniFileConfig.SetKeyValue("CONFIG", "SrvAddress", EnCer("OPTI_EXTREME"))
        'IniFileConfig.SetKeyValue("CONFIG", "SrvPassword", EnCer("excellentsupermark"))
        'IniFileConfig.Save(Application.StartupPath & "\RegConfig.ini")
        DbName = "ExcellentOfflinePOS_OS"
        SrvAddress = "OPTI_EXTREME"
        SrvPassword = "excellentsupermark"
        SaveReg()
        ConfigUpdate()

        If Chk_Db("SELECT Top(1) AID FROM TblStock") = False Then
            Dim SQL_Comd As String = Readfile("mPOS_Table_Pro.sql")
            If CreateTBL(SQL_Comd) = True Then
                Process.Start(Application.StartupPath & "\Register Offline POS_OS.exe")
                End
            End If
        End If
        Dim q_ As String = "Update TblConfig Set Valx = '" & EnCer("ExcellentOfflinePOS_OS") & "' Where Title = 'DbName';" &
         "Update TblConfig Set Valx = '" & EnCer("OPTI_EXTREME") & "' Where Title = 'SrvAddress';" &
           "Update TblConfig Set Valx = '" & EnCer("excellentsupermark") & "' Where Title = 'SrvPassword';"
        CreateTBL_Off(q_)
        If RegisterCheck() = True Then
            'ReadHelp()
            RegKey = ""
            Intr_Condi = False
            SrvLogin = False
            FrmLogin.Show()
            Me.Width = 1
            Me.Height = 1
            Me.Visible = False
            Me.ShowInTaskbar = False
            Me.Hide()
        Else
            Process.Start(Application.StartupPath & "\Register Offline POS_OS.exe")
            End
        End If
    End Sub
    Public Function GetOffDbName(ByVal DbName As String) As Boolean
        Try
            Dim SrvConn As String = "DATA SOURCE=OPTI_EXTREME; User Id =sa; Password = excellentsupermark;"
            Dim SConn As New SqlConnection(SrvConn)

            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            da = New SqlDataAdapter("SELECT name FROM sys.sysdatabases", SrvConn)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows().Count > 0 Then
                For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
                    If ds.Tables("E").Rows(k).Item("name").ToString() = DbName Then
                        Return True
                    End If
                Next
            Else
                Return False
            End If
            Return False
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class