Imports MySql.Data.MySqlClient

Public Class Dosen

    Private Sub Dosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LabelHeader.Text = "Nama: " & UserSession.Nama & vbCrLf & "NIP: " & UserSession.Username & vbCrLf & "Peran: Dosen Pengampu"
    End Sub

    Private Sub ButtonTampilkan_Click(sender As Object, e As EventArgs) Handles ButtonTampilkan.Click

    End Sub

    Private Sub ButtonLogout_Click(sender As Object, e As EventArgs) Handles ButtonLogout.Click, LogOutToolStripMenuItem.Click
        UserSession.Clear()

        Dim formLogin As New Login()
        formLogin.Show()
        Me.Close()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub ButtonAkun_Click(sender As Object, e As EventArgs) Handles ButtonAkun.Click, AkunSayaToolStripMenuItem.Click
        Dim formAkun As New AkunSaya()
        formAkun.ShowDialog()
    End Sub

End Class
