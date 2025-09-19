Public Class Comlab1or2
    Dim comlab As String
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        comlab = "2"
        GlobalDataModule.computerlab = comlab
        Me.Hide()
        ComlabSched.Show()

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        comlab = "1"
        GlobalDataModule.computerlab = comlab
        Me.Hide()
        ComlabSched.Show()

    End Sub

    Private Sub Guna2Panel2_Click(sender As Object, e As EventArgs) Handles Guna2Panel2.Click
        comlab = "2"
        GlobalDataModule.computerlab = comlab
        Me.Hide()
        ComlabSched.Show()

    End Sub

    Private Sub Guna2Panel1_Click(sender As Object, e As EventArgs) Handles Guna2Panel1.Click
        comlab = "1"
        GlobalDataModule.computerlab = comlab
        Me.Hide()
        ComlabSched.Show()

    End Sub

    Private Sub Comlab1or2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class