Imports MySql.Data.MySqlClient
Imports Mysqlx.XDevAPI.Relational

Public Class ComlabSched
    Dim selectedDate As DateTime
    Dim selectedTime As DateTime
    Dim lastSelectedTime As Integer

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        Dashboard.Show()
    End Sub

    Private Sub ComlabSched_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RadDateTimePicker1.Value = Date.Today()
        RadDateTimePicker1.MinDate = Date.Today()
    End Sub

    Private Sub loadReservation()
        Dim selectedDate As Date = RadDateTimePicker1.Value
        Dim combinedStartTime As DateTime
        Dim combinedEndTime As DateTime

        ' Check if the ComboBox has a valid selection
        If cmbTime.SelectedIndex > 0 Then
            Dim selectedTimeRange As String = cmbTime.SelectedItem.ToString()
            Dim timeParts() As String = selectedTimeRange.Split("-"c)
            Dim startTimeStr As String = timeParts(0).Trim()
            Dim endTimeStr As String = timeParts(1).Trim()

            Dim startTime As DateTime = Convert.ToDateTime(startTimeStr)
            Dim endTime As DateTime = Convert.ToDateTime(endTimeStr)

            combinedStartTime = selectedDate.Add(startTime.TimeOfDay)
            combinedEndTime = selectedDate.Add(endTime.TimeOfDay)

            cmbTime.SelectedIndex = lastSelectedTime
        Else
            ' Use a default time range if no valid selection and no previous selection
            combinedStartTime = selectedDate.Add(New TimeSpan(0, 0, 0)) ' Default to 00:00:00
            combinedEndTime = selectedDate.Add(New TimeSpan(23, 59, 59)) ' Default to 23:59:59

        End If

        openCon()

        Try
            Dim query As String = "SELECT r.reservation_id, cl.pcSlot, s.lastName, s.firstName, s.studentNo
                                   FROM reservation r
                                   INNER JOIN computerlab cl ON r.comlab_id = cl.comlab_id
                                   INNER JOIN students s ON r.student_id = s.student_id
                                   WHERE cl.comlab = @comlab
                                   AND r.startTime >= @startDateTime
                                   AND r.endTime <= @endDateTime
                                   ORDER BY r.startTime;"
            cmd.Connection = con
            cmd.CommandText = query
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@comlab", GlobalDataModule.computerlab)
            cmd.Parameters.AddWithValue("@startDateTime", combinedStartTime)
            cmd.Parameters.AddWithValue("@endDateTime", combinedEndTime)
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

    Private Sub populateDataGridView(table As DataTable)
        DataGridView1.Rows.Clear()
        DataGridView1.Columns.Clear()
        DataGridView1.Columns.Add("reservation_id", "Reservation ID")
        DataGridView1.Columns.Add("studentNo", "Student No.")
        DataGridView1.Columns.Add("lastName", "Last Name")
        DataGridView1.Columns.Add("firstName", "First Name")
        DataGridView1.Columns.Add("pcSlot", "PC Slot")
        For Each row As DataRow In table.Rows
            DataGridView1.Rows.Add(row("reservation_id"), row("studentNo"), row("lastName"), row("firstName"), row("pcSlot"))
        Next
    End Sub

    Private Sub btnDisplaySched_Click(sender As Object, e As EventArgs) Handles btnDisplaySched.Click
        If cmbTime.SelectedIndex = 0 Then
            MessageBox.Show("Please Select a Valid Time Range")
            Return
        Else
            loadReservation()
        End If
    End Sub

    Private Sub ComlabSched_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        cmbTime.SelectedIndex = 0
        lblHeader.Text = "CDM COMPUTER LABORATORY " + GlobalDataModule.computerlab + " SCHEDULE"
    End Sub

    Private Sub btnCancelSched_Click(sender As Object, e As EventArgs) Handles btnCancelSched.Click
        Dim result As DialogResult = MessageBox.Show("Do you want to cancel this reservation?", "Reservation Cancellation", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            If DataGridView1.SelectedRows.Count > 0 Then
                Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
                Dim reservationId As Integer = CInt(selectedRow.Cells("reservation_id").Value)
                Dim studentNo As String = selectedRow.Cells("studentNo").Value.ToString()

                ' Extract reservation details into GlobalDataModule
                getReservationDetails(reservationId)

                ' Delete reservation
                deleteReservation(reservationId)

                ' Reload reservations
                loadReservation()

                SendEmail()

                ' Prompt to cancel another reservation
                Dim result1 As DialogResult = MessageBox.Show("Do you want to cancel another reservation?", "Reservation Cancellation", MessageBoxButtons.YesNo)
                If result1 = DialogResult.Yes Then
                    cmbTime.SelectedIndex = lastSelectedTime
                Else
                    Me.Hide()
                    Dashboard.Show()
                End If
            Else
                MsgBox("Please select a reservation to delete.")
            End If
        End If
    End Sub

    Private Sub getReservationDetails(reservationId As Integer)
        openCon()

        Try
            Dim query As String = "SELECT s.email, s.firstName, s.lastName, r.startTime, r.endTime, cl.pcSlot, cl.comlab
                               FROM reservation r
                               INNER JOIN computerlab cl ON r.comlab_id = cl.comlab_id
                               INNER JOIN students s ON r.student_id = s.student_id
                               WHERE r.reservation_id = @reservationId"
            cmd.Connection = con
            cmd.CommandText = query
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@reservationId", reservationId)

            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                GlobalDataModule.email = reader("email").ToString()
                GlobalDataModule.FirstName = reader("firstName").ToString()
                GlobalDataModule.LastName = reader("lastName").ToString()
                GlobalDataModule.startTime = Convert.ToDateTime(reader("startTime"))
                GlobalDataModule.endTime = Convert.ToDateTime(reader("endTime"))
                GlobalDataModule.pcSlot = reader("pcSlot").ToString()
                GlobalDataModule.computerlab = reader("comlab").ToString()
            End If

            reader.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub deleteReservation(reservationId As Integer)
        openCon()

        Try
            Dim deleteQuery As String = "DELETE FROM reservation WHERE reservation_id = @reservationId"
            cmd.Connection = con
            cmd.CommandText = deleteQuery
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@reservationId", reservationId)
            cmd.ExecuteNonQuery()
            MsgBox("Reservation deleted successfully.")
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub cmbTime_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTime.SelectedIndexChanged
        lastSelectedTime = cmbTime.SelectedIndex
    End Sub
End Class