Public Class Form1

    Private Sub btnlogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnlogin.Click
        Dim AccNo As Integer = 123456
        Dim password As Integer = 1234



        If txtAccNo.Text = AccNo AndAlso TxtPass.Text = password Then
            MsgBox("Logged in Successfully!", MsgBoxStyle.Exclamation, "ADMIN ACCOUNT")

            Form2.Show()
            Me.Hide()
        Else
            MsgBox("Incorrect Log in information, Please make sure your Account no. and password is correct.", MsgBoxStyle.Exclamation, "Incorrect Account No. And/Or Password")
        End If
    End Sub


    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
      

    End Sub

    Private Sub txtAccNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAccNo.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            MsgBox("Please use numbers 0-9 only", MsgBoxStyle.Exclamation, "Incorrect Input")

            e.Handled = True

        End If
    End Sub

    Private Sub TxtPass_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TxtPass.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            MsgBox("Please use numbers 0-9 only", MsgBoxStyle.Exclamation, "Incorrect Input")


            e.Handled = True
        End If

    End Sub

   
    
   
End Class
