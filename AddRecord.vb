Public Class AddRecord
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select * from Students where Student_id=" + ComboBox1.SelectedItem + "")
        TextBox2.Text = dt.Rows(0)(1)
        ComboBox2.Text = dt.Rows(0)(4)

    End Sub

    Private Sub AddRecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        obj.ins("insert into Fees values(" + ComboBox1.SelectedItem + ",'" + TextBox2.Text + "'," + ComboBox2.SelectedItem + "," + TextBox3.Text + "," + TextBox4.Text + "," + TextBox5.Text + "," + TextBox6.Text + "," + TextBox6.Text + " )")
        MessageBox.Show("Record saved")
        ComboBox1.Text = ""
        ComboBox2.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""


    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        Dim cl As Integer = Convert.ToInt16(ComboBox2.SelectedItem)
        Select Case cl
            Case 1, 2, 3
                TextBox3.Text = 10000.ToString
                TextBox4.Text = 1000.ToString
                TextBox5.Text = 2000.ToString

            Case 4, 5, 6
                TextBox3.Text = 15000.ToString
                TextBox4.Text = 1000.ToString
                TextBox5.Text = 2000.ToString

            Case 7, 8, 9
                TextBox3.Text = 18000.ToString
                TextBox4.Text = 1500.ToString
                TextBox5.Text = 2500.ToString

            Case 10, 11, 12
                TextBox3.Text = 25000.ToString
                TextBox4.Text = 2000.ToString
                TextBox5.Text = 3000.ToString


        End Select
        TextBox6.Text = (Convert.ToInt16(TextBox3.Text) + Convert.ToInt16(TextBox5.Text) + Convert.ToInt16(TextBox4.Text)).ToString

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        MainForm.Show()

    End Sub


End Class