Imports MySql.Data.MySqlClient

Public Class Login
    Private Sub chbShow_CheckedChanged(sender As Object, e As EventArgs) Handles chbShow.CheckedChanged
        If chbShow.Checked = True Then
            txtPass.UseSystemPasswordChar = False
        Else
            txtPass.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim userName As String = txtUsername.Text
        Dim password As String = txtPass.Text

        If String.IsNullOrWhiteSpace(userName) OrElse String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        openCon()
        Try
            cmd.CommandText = "SELECT `username`, `password` FROM `admin` WHERE username = @username"
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@username", userName)

            Dim usernameDB As String = ""
            Dim passwordDB As String = ""

            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                usernameDB = reader.GetString(0)
                passwordDB = reader.GetString(1)
            End If
            reader.Close()

            If Not String.IsNullOrEmpty(usernameDB) Then
                If passwordDB IsNot Nothing Then
                    If password = passwordDB Then
                        MessageBox.Show("Login Successful!")
                        password = ""
                        txtUsername.Clear()
                        txtPass.Clear()
                        Me.Hide()
                        Dashboard.Show()
                    Else
                        MessageBox.Show("Your password is incorrect!")
                    End If
                End If
            Else
                MessageBox.Show("Username not found")
            End If
        Catch ex As Exception
            MsgBox(ex.ToString)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
