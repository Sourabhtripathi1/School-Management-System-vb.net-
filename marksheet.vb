Public Class marksheet
    Private Sub marksheet_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        Dim cr As New CrystalReport2
        dt = obj.sele("select * from exam  where Student_id=" + ComboBox1.SelectedItem + "")
        cr.SetDataSource(dt)
        CrystalReportViewer1.ReportSource = cr

    End Sub
End Class