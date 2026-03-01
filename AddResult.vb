Public Class Addresult
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select * from Students where Student_id=" + ComboBox1.SelectedItem + "")
        TextBox2.Text = dt.Rows(0)(1).ToString

        TextBox3.Text = dt.Rows(0)(4).ToString

    End Sub

    Private Sub Addresult_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.combo("select* from Students")
        Dim i As Integer
        For i = 0 To dt.Rows.Count - 1 Step 1
            ComboBox1.Items.Add(dt.Rows(i)(0).ToString)

        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1


        TextBox1.Text = Convert.ToInt16(TextBox4.Text) + Convert.ToInt16(TextBox5.Text) + Convert.ToInt16(TextBox6.Text) + Convert.ToInt16(TextBox7.Text) + Convert.ToInt16(TextBox8.Text)
        TextBox9.Text = Convert.ToInt16(TextBox1.Text) / 5





        obj.ins("insert into exam values('" + ComboBox2.SelectedItem + "'," + TextBox3.Text + "," + ComboBox1.SelectedItem + ",'" + TextBox2.Text + "'," + TextBox4.Text + "," + TextBox5.Text + "," + TextBox6.Text + "," + TextBox7.Text + "," + TextBox8.Text + "," + TextBox1.Text + "," + TextBox9.Text + ")")
        MessageBox.Show("Record saved")
        ComboBox1.Text = ""
        ComboBox2.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""
        TextBox6.Text = ""

        TextBox1.Text = ""
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        MainForm.Show()

    End Sub
End Class
