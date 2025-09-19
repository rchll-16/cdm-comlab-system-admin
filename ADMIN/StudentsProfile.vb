Public Class StudentsProfile
    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        Me.Hide()
        Dashboard.Show()
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles lblStudentNo.Click

    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Hide()
        StudentsDashboard.Show()
    End Sub

    Private Sub StudentsProfile_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        lblStudentNo.Text = GlobalDataModule.StudentNo
        lblName.Text = GlobalDataModule.FirstName + " " + GlobalDataModule.LastName
        lblGender.Text = GlobalDataModule.Gender
        lblCourse.Text = GlobalDataModule.Course
        lblYearSec.Text = GlobalDataModule.StudentYear + GlobalDataModule.Section
    End Sub

    Private Sub StudentsProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub LoadReservations(reservationTable As DataTable)
        populateDataGridView(reservationTable)
    End Sub

    Private Sub populateDataGridView(table As DataTable)
        DataGridViewStudent.Rows.Clear()
        DataGridViewStudent.Columns.Clear()
        DataGridViewStudent.Columns.Add("comlab", "Computer Lab")
        DataGridViewStudent.Columns.Add("pcSlot", "PC Slot")
        DataGridViewStudent.Columns.Add("subject", "Subject")
        DataGridViewStudent.Columns.Add("startTime", "Start Time")
        DataGridViewStudent.Columns.Add("endTime", "End Time")
        For Each row As DataRow In table.Rows
            DataGridViewStudent.Rows.Add(row("comlab"), row("pcSlot"), row("subject"), row("startTime"), row("endTime"))
        Next
    End Sub
End Class