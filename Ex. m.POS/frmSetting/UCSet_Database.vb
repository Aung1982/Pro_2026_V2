Public Class UCSet_Database
    Public Shared U As UCSet_Database
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ReSetDb()
        Dim d2 As Integer = MessageBox.Show("You want to Reset Database (Delete All Data) press (Yes)?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 = 6 Then
            Dim d1 As Integer = MessageBox.Show("You want to Reset Database (Delete All Data) press (No)?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d1 <> 6 Then
                Dim d3 As Integer = MessageBox.Show("You want to Reset Database (Delete All Data) press (Yes)?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d3 = 6 Then
                    Dim Sq_ As String = "Delete From TblBalance Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblCatg Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblCProfile Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblCurrency Where rKey = '" & RegKey & "';"
                    'Sq_ = Sq_ & "Delete From TblDamage Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblPSaveDraft Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblPurchase Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblPurchasePrice Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblSale Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblServices Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblSProfile Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblSSaveDraft Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblStfData Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblStfProfile Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblStock Where rKey = '" & RegKey & "';"

                    Sq_ = Sq_ & "Delete From TblStockTranfer Where rKey = '" & RegKey & "';"
                    'Sq_ = Sq_ & "Delete From TblStore Where rKey = '" & RegKey & "';"
                    'Sq_ = Sq_ & "Delete From TblTransfer Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblUnit Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblUsgDmg Where rKey = '" & RegKey & "';"
                    'TblLog
                    'TblSOpening
                    'TblRePrint
                    Sq_ = Sq_ & "Delete From TblLog Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblSOpening Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "Delete From TblRePrint Where rKey = '" & RegKey & "';"
                    Sq_ = Sq_ & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Database RESET','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey & "');"
                    If CreateTBL(Sq_) = True Then
                        Dim Del_SqLite As String = "Delete From TblServices;"
                        Del_SqLite = Del_SqLite & "Delete From TblCurrency;"
                        Del_SqLite = Del_SqLite & "Delete From TblStore;"
                        Del_SqLite = Del_SqLite & "Delete From TblCProfile;"
                        Del_SqLite = Del_SqLite & "Delete From TblStock;"
                        CreateTBL_Off(Del_SqLite)
                        'Lite_Stock_Table.Rows.Clear()
                        MsgBox("Database Reset Complete!")
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ReSetDb()
    End Sub
End Class
