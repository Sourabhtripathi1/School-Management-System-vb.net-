Public Class ModifyResult


    Private Sub ModifyResult_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.combo("select* from exam")
        Dim i As Integer
        For i = 0 To dt.Rows.Count - 1 Step 1
            ComboBox1.Items.Add(dt.Rows(i)(2).ToString)

        Next
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim obj As New Class1
        obj.del("Delete from Exam where Student_id=" + ComboBox1.SelectedItem + "")
        MessageBox.Show("Record deleleted")
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""
        ComboBox1.Text = ""
        ComboBox1.Items.Remove(ComboBox1.SelectedItem)
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select * from Exam where Student_id=" + ComboBox1.SelectedItem + "")
        TextBox1.Text = dt.Rows(0)(0).ToString
        TextBox2.Text = dt.Rows(0)(3).ToString
        TextBox3.Text = dt.Rows(0)(1).ToString
        TextBox4.Text = dt.Rows(0)(4).ToString
        TextBox5.Text = dt.Rows(0)(5).ToString
        TextBox6.Text = dt.Rows(0)(6).ToString
        TextBox7.Text = dt.Rows(0)(7).ToString
        TextBox8.Text = dt.Rows(0)(8).ToString

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1
        Dim t As Integer = Convert.ToInt16(TextBox4.Text) + Convert.ToInt16(TextBox5.Text) + Convert.ToInt16(TextBox6.Text) + Convert.ToInt16(TextBox7.Text) + Convert.ToInt16(TextBox8.Text)
        Dim per As Decimal = t / 5
        TextBox9.Text = t.ToString
        TextBox10.Text = per.ToString
        obj.upd("update exam Set English_marks=" + TextBox4.Text + ",Hindi_marks=" + TextBox5.Text + ",Maths_marks=" + TextBox6.Text + ",Science_marks=" + TextBox7.Text + ", SocialStudies_marks=" + TextBox8.Text + ",Total=" + TextBox9.Text + ",percentage=" + TextBox10.Text + " Where Student_Id=" + ComboBox1.SelectedItem + "")
        MessageBox.Show("Record Updated")
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""
        ComboBox1.Text = ""
        TextBox9.Text = ""
        TextBox10.Text = ""

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        MainForm.Show()

    End Sub
End Class