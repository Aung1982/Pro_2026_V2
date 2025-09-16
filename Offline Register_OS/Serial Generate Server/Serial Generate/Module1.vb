Imports System.Data
'Imports System.Data.SqlClient
Imports System.Data.Common
Imports System.IO
Imports Excel = Microsoft.Office.Interop.Excel
Module Module1
    'Public connDeclare As String = "Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\KeyDataBase\KeyDB.mdf;Integrated Security=True;User Instance=True"
    'Public conn As New SqlConnection(connDeclare)
    Dim objApp As Excel.Application
    Dim objBook As Excel._Workbook
    Public Sub DGTOEXEL(ByVal DGView1 As DataGridView)
        Dim objBooks As Excel.Workbooks
        Dim objSheets As Excel.Sheets
        Dim objSheet As Excel._Worksheet
        Dim range As Excel.Range

        ' Create a new instance of Excel and start a new workbook.
        objApp = New Excel.Application()
        objBooks = objApp.Workbooks
        objBook = objBooks.Add
        objSheets = objBook.Worksheets
        objSheet = objSheets(1)

        'Get the range where the starting cell has the address
        'm_sStartingCell and its dimensions are m_iNumRows x m_iNumCols.
        range = objSheet.Range("A1", Reflection.Missing.Value)
        range = range.Resize(DGView1.RowCount + 3, DGView1.ColumnCount + 1)


        Dim saRet(DGView1.RowCount + 3, DGView1.ColumnCount + 1) As String

        'Fill the array.
        Dim iRow As Integer
        Dim iCol As Integer
        For iRow = 3 To DGView1.RowCount + 1
            For iCol = 0 To DGView1.ColumnCount - 1

                'Put a counter in the cell.
                saRet(iRow, 0) = iRow - 2
                saRet(iRow, iCol + 1) = DGView1.Rows(iRow - 3).Cells(iCol).Value
            Next iCol
        Next iRow

        'Set the range value to the array.
        range.Value = saRet

        objApp.Visible = True
        objApp.UserControl = True

        'Clean up a little.
        range = Nothing
        objSheet = Nothing
        objSheets = Nothing
        objBooks = Nothing

    End Sub

    Private Sub releaseObject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub
End Module
