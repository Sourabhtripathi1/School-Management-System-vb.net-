Public Class ModifyStudent
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1
        obj.upd("update Students Set S_Name='" + TextBox2.Text + "',Father_Name='" + TextBox3.Text + "',Mother_Name='" + TextBox4.Text + "',Class=" + TextBox5.Text + ",DOB='" + DateTimePicker1.Value.ToShortDateString() + "',Gender='" + TextBox7.Text + "',Address='" + TextBox8.Text + "',City='" + TextBox9.Text + "',State='" + TextBox10.Text + "',Contact=" + TextBox11.Text + "  Where Student_id=" + ComboBox1.SelectedItem + "")
        MessageBox.Show("Record Updated")
        ComboBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""
        TextBox10.Text = ""
        TextBox11.Text = ""

    End Sub

    Private Sub ModifyStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.combo("select* from Students")
        Dim i As Integer
        For i = 0 To dt.Rows.Count - 1 Step 1
            ComboBox1.Items.Add(dt.Rows(i)(0).ToString)

        Next
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select * from Students where Student_id=" + ComboBox1.SelectedItem + "")
        TextBox2.Text = dt.Rows(0)(1).ToString
        TextBox3.Text = dt.Rows(0)(2).ToString
        TextBox4.Text = dt.Rows(0)(3).ToString
        TextBox5.Text = dt.Rows(0)(4).ToString
        TextBox7.Text = dt.Rows(0)(6).ToString
        TextBox8.Text = dt.Rows(0)(7).ToString
        TextBox9.Text = dt.Rows(0)(8).ToString
        TextBox10.Text = dt.Rows(0)(9).ToString
        TextBox11.Text = dt.Rows(0)(10).ToString
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim obj As New Class1
        obj.del("Delete from Students where Student_id=" + ComboBox1.SelectedItem + "")
        MessageBox.Show("Record deleleted")

        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""

        TextBox7.Text = ""
        TextBox8.Text = ""
        ComboBox1.Text = ""
        TextBox9.Text = ""
        TextBox10.Text = ""
        TextBox11.Text = ""
        ComboBox1.Items.Remove(ComboBox1.SelectedItem)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        MainForm.Show()

    End Sub
End Class