Imports MySql.Data.MySqlClient

Public Class StudentsDashboard
    Private Sub Guna2Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Guna2Panel1.Paint

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        Dashboard.Show()
    End Sub

    Private Sub loadStudents()
        Try
            Dim query As String = "SELECT lastName, firstName, studentNo FROM students ORDER BY lastName, firstName;"
            openCon()
            cmd.CommandText = query
            adapter.SelectCommand = cmd
            table.Clear()
            adapter.Fill(table)
            populateDataGridView(table)

        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
            con.Close()
        End Try

    End Sub

    Private Sub StudentsDashboard_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        loadStudents()
    End Sub

    Private Sub btnCheckProfile_Click(sender As Object, e As EventArgs) Handles btnCheckProfile.Click
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
            Dim studentNo As String = selectedRow.Cells("studentNo").Value.ToString()
            Dim reservationTable As DataTable = loadStudentProfile(studentNo)
            ' Pass the reservationTable to the StudentsProfile form
            StudentsProfile.LoadReservations(reservationTable)
            Me.Hide()
            StudentsProfile.Show()
        Else
            MsgBox("Please select a student from the list.")
        End If
    End Sub

    Private Function loadStudentProfile(studentNo As String) As DataTable
        Dim reservationTable As New DataTable()
        openCon()
        Try
            ' Fetch student details
            Dim studentInfoQuery As String = "SELECT lastName, firstName, studentNo, gender, course, studentyear, section FROM students WHERE studentNo = @studentNo"
            cmd.Parameters.Clear()
            cmd.CommandText = studentInfoQuery
            cmd.Parameters.AddWithValue("@studentNo", studentNo)

            Dim studentReader As MySqlDataReader = cmd.ExecuteReader()

            If studentReader.Read() Then
                GlobalDataModule.LastName = studentReader("lastName").ToString()
                GlobalDataModule.FirstName = studentReader("firstName").ToString()
                GlobalDataModule.StudentNo = studentReader("studentNo").ToString()
                GlobalDataModule.Gender = studentReader("gender").ToString()
                GlobalDataModule.Course = studentReader("course").ToString()
                GlobalDataModule.StudentYear = studentReader("studentyear").ToString()
                GlobalDataModule.Section = studentReader("section").ToString()
            End If
            studentReader.Close()

            ' Fetch student reservation history
            Dim studentReserveInfoQuery As String = "SELECT cl.comlab, cl.pcSlot, r.subject, r.startTime, r.endTime FROM reservation r " &
                                                    "INNER JOIN computerlab cl ON r.comlab_id = cl.comlab_id " &
                                                    "WHERE r.student_id = (SELECT student_id FROM students WHERE studentNo = @studentNo) " &
                                                    "ORDER BY r.startTime DESC;"
            cmd.CommandText = studentReserveInfoQuery
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@studentNo", studentNo)
            adapter.SelectCommand = cmd
            adapter.Fill(reservationTable)

        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
            con.Close()
        End Try

        Return reservationTable
    End Function

    Private Sub populateDataGridView(table As DataTable)
        DataGridView1.Rows.Clear()
        DataGridView1.Columns.Clear()
        DataGridView1.Columns.Add("studentNo", "Student No.")
        DataGridView1.Columns.Add("lastName", "Last Name")
        DataGridView1.Columns.Add("firstName", "First Name")
        For Each row As DataRow In table.Rows
            DataGridView1.Rows.Add(row("studentNo"), row("lastName"), row("firstName"))
        Next
    End Sub

End Class