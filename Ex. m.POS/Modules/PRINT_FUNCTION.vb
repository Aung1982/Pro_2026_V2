Imports Excel = Microsoft.Office.Interop.Excel
Module PRINT_FUNCTION
    Public BillType As Boolean
    Dim objApp As Excel.Application
    Dim objBook As Excel._Workbook
    Public Sub DGTOEXEL(ByVal DGView1 As DataGridView, ByVal About1 As String, ByVal About2 As String, ByVal About3 As String)
        Dim objBooks As Excel.Workbooks
        Dim objSheets As Excel.Sheets
        Dim objSheet As Excel._Worksheet
        Dim range As Excel.Range

        objApp = New Excel.Application()
        objBooks = objApp.Workbooks
        objBook = objBooks.Add
        objSheets = objBook.Worksheets
        objSheet = objSheets(1)

        range = objSheet.Range("A1", Reflection.Missing.Value)
        range = range.Resize(DGView1.RowCount + 4, DGView1.ColumnCount + 1)

        'If chkLng = 2 Then
        range.Font.Name = "Pyidaungsu"
            'Else
            '    range.Font.Name = "Zawgyi-One"
            'End If
            range.Font.Size = 8
        range.Font.FontStyle = "Regular"
        range.WrapText = True

        Dim saRet(DGView1.RowCount + 4, DGView1.ColumnCount + 2) As String

        '++++++++++++++
        saRet(0, 1) = About1
        Dim St As String = "B1:" & Ra(DGView1.ColumnCount - 1) & "1"
        objSheet.Range(St).MergeCells = True
        objSheet.Range(St).Font.Size = 14
        objSheet.Range(St).Font.FontStyle = "Bold"
        '+++++++++++
        saRet(1, 1) = About2
        Dim St2 As String = "B2:" & Ra(DGView1.ColumnCount - 1) & "2"
        objSheet.Range(St2).MergeCells = True
        objSheet.Range(St2).Font.Size = 12
        objSheet.Range(St2).Font.FontStyle = "Bold"
        '++++++++++++
        saRet(2, 1) = About3
        Dim St3 As String = "B3:" & Ra(DGView1.ColumnCount - 1) & "3"
        objSheet.Range(St3).MergeCells = True
        objSheet.Range(St3).Font.Size = 10
        objSheet.Range(St3).Font.FontStyle = "Bold"
        ' ++++++++++++

        Dim Ht As Integer
        For Ht = 0 To DGView1.ColumnCount - 1
            If DGView1.Columns(Ht).Visible = True Then
                saRet(3, Ht + 1) = DGView1.Columns(Ht).HeaderText
                Dim df As String = Ra(Ht + 1) & "4"
                objSheet.Range(df).Font.Size = 10
                objSheet.Range(df).Font.FontStyle = "Bold"
            End If
        Next Ht

        Dim iRow As Integer
        Dim iCol As Integer

        For iRow = 3 To DGView1.RowCount + 2
            For iCol = 0 To DGView1.ColumnCount - 1
                If DGView1.Columns(iCol).Visible = True Then
                    If Not IsDBNull(DGView1.Rows(iRow - 3).Cells(iCol).Value) Then
                        saRet(iRow + 1, iCol + 1) = DGView1.Rows(iRow - 3).Cells(iCol).Value
                    Else
                        saRet(iRow + 1, iCol + 1) = ""
                    End If
                End If
            Next iCol
        Next iRow

        objSheet.Columns.AutoFit()
        range.Value = saRet
        objApp.Visible = True
        objApp.UserControl = True
        'Clean up a little.
        range = Nothing
        objSheet = Nothing
        objSheets = Nothing
        objBooks = Nothing
    End Sub
    Private Function Ra(ByVal v1 As Integer) As String
        Dim t As String = ""
        Select Case v1
            Case 1
                t = "A"
            Case 2
                t = "B"
            Case 3
                t = "C"
            Case 4
                t = "D"
            Case 5
                t = "E"
            Case 6
                t = "F"
            Case 7
                t = "G"
            Case 8
                t = "H"
            Case 9
                t = "I"
            Case 10
                t = "J"
            Case 11
                t = "K"
            Case 12
                t = "L"
            Case 13
                t = "M"
            Case 14
                t = "N"
            Case 15
                t = "O"
            Case 16
                t = "P"
            Case 17
                t = "Q"
            Case 18
                t = "R"
            Case 19
                t = "S"
            Case 20
                t = "T"
            Case 21
                t = "U"
            Case 22
                t = "V"
            Case 23
                t = "W"
            Case 24
                t = "X"
            Case 25
                t = "Y"
            Case 26
                t = "Z"
            Case 27
                t = "AA"
            Case 28
                t = "BB"
        End Select
        Return t
    End Function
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

