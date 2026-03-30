Public Class FrmAIView
    Public Sub SetText(msg As String)
        RichTextBox1.Text = msg.Replace("\n", vbCrLf)
        RichTextBox1.Font = New Font("Pyidaungsu", 11)
    End Sub
End Class