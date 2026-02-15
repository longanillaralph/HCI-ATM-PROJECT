Public Class Form4

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim deposit As Double = Val(txtdeposit.Text)

        If deposit > 0 Then
            Balance += deposit
            MsgBox("Successful Deposit, your new balance is: " & Balance)

        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Form2.Show()
        Me.Hide()

    End Sub

    Private Sub txtdeposit_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtdeposit.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            MsgBox("Please use numbers 0-9 only", MsgBoxStyle.Exclamation, "Incorrect Input")

            e.Handled = True

        End If
    End Sub

    
End Class