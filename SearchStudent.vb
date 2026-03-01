
Public Class SearchStudent



    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select * from Students where Student_id=" + ComboBox1.SelectedItem + "")
        TextBox2.Text = dt.Rows(0)(1).ToString
        TextBox3.Text = dt.Rows(0)(2).ToString
        TextBox4.Text = dt.Rows(0)(3).ToString
        TextBox5.Text = dt.Rows(0)(4).ToString
        TextBox6.Text = dt.Rows(0)(5).ToString
        TextBox7.Text = dt.Rows(0)(6).ToString
        TextBox8.Text = dt.Rows(0)(7).ToString
        TextBox9.Text = dt.Rows(0)(8).ToString
        TextBox10.Text = dt.Rows(0)(9).ToString
        TextBox11.Text = dt.Rows(0)(10).ToString
    End Sub

    Private Sub SearchStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.combo("select* from Students")
        Dim i As Integer
        For i = 0 To dt.Rows.Count - 1 Step 1
            ComboBox1.Items.Add(dt.Rows(i)(0).ToString)

        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        MainForm.Show()

    End Sub
End Class