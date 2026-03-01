Public Class StudentReport
    Private Sub StudentReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.sele("select * from Students")

        Dim cr As New CrystalReport1
        cr.SetDataSource(dt)
        CrystalReportViewer1.ReportSource = cr


    End Sub
End Class