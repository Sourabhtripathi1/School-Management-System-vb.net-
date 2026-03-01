Public Class Fees
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select * from fees where Student_id=" + ComboBox1.SelectedItem + "")
        TextBox2.Text = dt.Rows(0)(1)
        TextBox3.Text = dt.Rows(0)(4)
        TextBox4.Text = dt.Rows(0)(6)
        TextBox6.Text = dt.Rows(0)(7)

    End Sub

    Private Sub Fees_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.combo("select* from fees")
        Dim i As Integer
        For i = 0 To dt.Rows.Count - 1 Step 1
            ComboBox1.Items.Add(dt.Rows(i)(0).ToString)

        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1

        Dim re As Integer = Convert.ToInt16(TextBox6.Text)
        Dim dep As Integer = Convert.ToInt16(TextBox5.Text)

        re = re - dep
        TextBox6.Text = re


        obj.upd("update fees set rem_fee=" + TextBox6.Text + " where Student_id=" + ComboBox1.SelectedItem + "")
        MessageBox.Show("paid " + TextBox5.Text)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        MainForm.Show()

    End Sub
End Class