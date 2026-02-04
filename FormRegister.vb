Imports MySql.Data.MySqlClient

Public Class FormRegister
    Private Sub btnBackLgn_Click(sender As Object, e As EventArgs) Handles btnBackLgn.Click
        Dim frm As New FormLogin
        frm.Show()
        Me.Close()
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If tbRgstUser.Text = "" Or tbRgstPw.Text = "" And tbConfirPw.Text = "" Then
            MessageBox.Show("Isi semua data!")
            Exit Sub
        End If

        If tbRgstPw.Text <> tbConfirPw.Text Then
            MessageBox.Show("Password tidak sama!")
            Exit Sub
        End If


        If Not ConnectionDB() Then Exit Sub


        Dim q = "INSERT INTO users(username,password) VALUES(@u,@p)"

        Dim cmd As New MySqlCommand(q, conn)

        cmd.Parameters.AddWithValue("@u", tbRgstUser.Text.Trim())
        cmd.Parameters.AddWithValue("@p", HashPassword(tbRgstPw.Text.Trim()))

        Try
            cmd.ExecuteNonQuery()

            MessageBox.Show("Registrasi berhasil! Silakan login.")

            Dim frm As New FormLogin
            frm.Show()

            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Username sudah ada!")

        End Try

        conn.Close()

    End Sub
End Class