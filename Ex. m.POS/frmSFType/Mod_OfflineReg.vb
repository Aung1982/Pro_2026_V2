
Imports System.Management

Module Mod_OfflineReg

    Public Function GenerateKey() As String
        Dim cpuInfo As String = String.Empty
        Dim mc As New ManagementClass("win32_processor")
        Dim moc As ManagementObjectCollection = mc.GetInstances()
        For Each mo As ManagementObject In moc
            cpuInfo = mo.Properties("processorID").Value.ToString()
            Exit For
        Next
        Dim K As String = cpuInfo
        Return PWDFMB(K)
    End Function
    Public Function PWDFMB(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case " "
                    t = t & "8"
                Case Else
                    t = t & Microsoft.VisualBasic.Mid(CStr(j), i, 1)
            End Select
        Next i
        PWDFMB = t
    End Function
End Module
