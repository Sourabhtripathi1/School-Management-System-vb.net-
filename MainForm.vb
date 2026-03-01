Public Class MainForm
    Private Sub AddNewStudentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddNewStudentToolStripMenuItem.Click
        AddStudentForm.Show()


    End Sub

    Private Sub AddStaffToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles AddStaffToolStripMenuItem1.Click
        AddStaff.Show()
    End Sub

    Private Sub SalaryCalcToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalaryCalcToolStripMenuItem.Click
        ModifyStudent.Show()

    End Sub

    Private Sub EditStaffToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditStaffToolStripMenuItem.Click
        Modify.Show()

    End Sub

    Private Sub AddResultToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddResultToolStripMenuItem.Click
        AddResult.Show()

    End Sub

    Private Sub EditToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditToolStripMenuItem.Click
        ModifyResult.Show()

    End Sub

    Private Sub StudentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StudentToolStripMenuItem.Click
        SearchStudent.Show()

    End Sub

    Private Sub AddRecordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddRecordToolStripMenuItem.Click
        AddRecord.Show()

    End Sub

    Private Sub PayFeesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PayFeesToolStripMenuItem.Click
        Fees.Show()

    End Sub





    Private Sub StaffToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles StaffToolStripMenuItem1.Click
        SearchStaff.Show()
    End Sub

    Private Sub StudentReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StudentReportToolStripMenuItem.Click
        StudentReport.Show()

    End Sub

    Private Sub GenerateMarksheetToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GenerateMarksheetToolStripMenuItem.Click
        marksheet.Show()
    End Sub

    Private Sub FeesToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles FeesToolStripMenuItem1.Click
        SearchFee.Show()

    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        Me.Hide()
        Form1.Show()

    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()

    End Sub
End Class