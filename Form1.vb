Public Class Form1
    Dim i As Integer
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select* from login where username='" + textbox1.Text + "'")
        If i > 3 Then
            Button1.Enabled = False
            textbox1.Enabled = False
            Password.Enabled = False
        End If


        If dt.Rows.Count > 0 Then
            If textbox1.Text = dt.Rows(0)(0) And Password.Text = dt.Rows(0)(1) Then
                MessageBox.Show("LOGIN SUCCESFULL")
                Me.Hide()
                MainForm.Show()
            Else
                MessageBox.Show("LOGIN FAILED")
                i = i + 1
            End If
        Else
            MessageBox.Show("INVALID USER")
            Application.Exit()
        End If




    End Sub




End Class
