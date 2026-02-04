Imports Microsoft.VisualBasic.ApplicationServices
Imports MySql.Data.MySqlClient

Public Class FormLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        ' Konek DB
        If Not ConnectionDB() Then Exit Sub

        Dim q As String = "SELECT * FROM users WHERE username=@u AND password=@p"

        Dim cmd As New MySqlCommand(q, conn)

        ' GANTI sesuai nama TextBox kamu
        cmd.Parameters.AddWithValue("@u", tbUser.Text)
        cmd.Parameters.AddWithValue("@p", HashPassword(tbPw.Text.Trim()))

        Dim rd As MySqlDataReader = cmd.ExecuteReader()

        If rd.HasRows Then
            MessageBox.Show("Login Berhasil!")
            FormMain.Show()
            Me.Hide()
        Else
            MessageBox.Show("Login Gagal!")
        End If

        rd.Close()
        conn.Close()

    End Sub

    Private Sub btnRegist_Click(sender As Object, e As EventArgs) Handles btnRegist.Click
        FormRegister.Show()
        Me.Hide()
    End Sub
End Class
