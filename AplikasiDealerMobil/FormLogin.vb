Public Class FormLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Validasi input kosong
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Username dan Password harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validasi kredensial
        If txtUsername.Text = "Sales" And txtPassword.Text = "dealer123" Then
            MessageBox.Show("Login berhasil! Selamat datang di SISTEM STOK DEALER MOBIL", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Dim formInventaris As New FormStokMobil()
            formInventaris.Show()
            Me.Hide()
        Else
            MessageBox.Show("Username atau Password salah!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtUsername.Focus()
        End If
    End Sub
End Class