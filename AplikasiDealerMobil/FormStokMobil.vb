Public Class FormStokMobil
    Private dataTable As New DataTable()
    Private selectedIndex As Integer = -1

    Private Sub FormStokMobil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize DataTable dengan kolom-kolom untuk dealer mobil
        dataTable.Columns.Add("No", GetType(Integer))
        dataTable.Columns.Add("Kode Mobil", GetType(String))
        dataTable.Columns.Add("Nama Mobil", GetType(String))
        dataTable.Columns.Add("Merk", GetType(String))
        dataTable.Columns.Add("Tipe", GetType(String))
        dataTable.Columns.Add("Tahun", GetType(String))
        dataTable.Columns.Add("Warna", GetType(String))
        dataTable.Columns.Add("Harga", GetType(String))
        dataTable.Columns.Add("Stok", GetType(Integer))
        dataTable.Columns.Add("Tanggal Masuk", GetType(String))

        ' Set DataGridView data source
        dgvStokMobil.DataSource = dataTable

        ' Set tanggal default ke hari ini
        dtpTanggal.Value = DateTime.Now

        ' Update info awal
        UpdateTotalInfo()
    End Sub

    ' Button Simpan - Menyimpan data mobil baru
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        ' Validasi input
        If txtKode.Text = "" Then
            MessageBox.Show("Kode mobil harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKode.Focus()
            Return
        End If

        If txtNama.Text = "" Then
            MessageBox.Show("Nama mobil harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNama.Focus()
            Return
        End If

        If cboMerk.SelectedIndex = -1 Then
            MessageBox.Show("Merk harus dipilih!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboMerk.Focus()
            Return
        End If

        If txtTipe.Text = "" Then
            MessageBox.Show("Tipe mobil harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTipe.Focus()
            Return
        End If

        If txtTahun.Text = "" Then
            MessageBox.Show("Tahun mobil harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTahun.Focus()
            Return
        End If

        If txtWarna.Text = "" Then
            MessageBox.Show("Warna mobil harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtWarna.Focus()
            Return
        End If

        If numHarga.Value = 0 Then
            MessageBox.Show("Harga mobil harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            numHarga.Focus()
            Return
        End If

        ' Cek duplikasi kode mobil
        For Each row As DataRow In dataTable.Rows
            If row("Kode Mobil").ToString() = txtKode.Text Then
                MessageBox.Show("Kode mobil sudah ada! Gunakan kode yang berbeda.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtKode.Focus()
                Return
            End If
        Next

        ' Tambah data ke DataTable
        Dim newRow As DataRow = dataTable.NewRow()
        newRow("No") = dataTable.Rows.Count + 1
        newRow("Kode Mobil") = txtKode.Text.ToUpper()
        newRow("Nama Mobil") = txtNama.Text
        newRow("Merk") = cboMerk.Text
        newRow("Tipe") = txtTipe.Text
        newRow("Tahun") = txtTahun.Text
        newRow("Warna") = txtWarna.Text
        newRow("Harga") = "Rp " & numHarga.Value.ToString("N0")
        newRow("Stok") = numStok.Value
        newRow("Tanggal Masuk") = dtpTanggal.Value.ToString("dd/MM/yyyy")
        dataTable.Rows.Add(newRow)

        MessageBox.Show("Data mobil berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Update info dan bersihkan form
        UpdateTotalInfo()
        ClearForm()
    End Sub

    ' Button Update - Mengupdate data mobil yang dipilih
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedIndex = -1 Then
            MessageBox.Show("Pilih data yang ingin diupdate dari tabel!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validasi input
        If txtKode.Text = "" Or txtNama.Text = "" Or cboMerk.SelectedIndex = -1 Or txtTipe.Text = "" Or txtTahun.Text = "" Or txtWarna.Text = "" Or numHarga.Value = 0 Then
            MessageBox.Show("Semua data harus diisi dengan lengkap!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Cek duplikasi kode mobil (kecuali data yang sedang diedit)
        For i As Integer = 0 To dataTable.Rows.Count - 1
            If i <> selectedIndex AndAlso dataTable.Rows(i)("Kode Mobil").ToString() = txtKode.Text Then
                MessageBox.Show("Kode mobil sudah digunakan oleh mobil lain!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtKode.Focus()
                Return
            End If
        Next

        ' Update data
        dataTable.Rows(selectedIndex)("Kode Mobil") = txtKode.Text.ToUpper()
        dataTable.Rows(selectedIndex)("Nama Mobil") = txtNama.Text
        dataTable.Rows(selectedIndex)("Merk") = cboMerk.Text
        dataTable.Rows(selectedIndex)("Tipe") = txtTipe.Text
        dataTable.Rows(selectedIndex)("Tahun") = txtTahun.Text
        dataTable.Rows(selectedIndex)("Warna") = txtWarna.Text
        dataTable.Rows(selectedIndex)("Harga") = "Rp " & numHarga.Value.ToString("N0")
        dataTable.Rows(selectedIndex)("Stok") = numStok.Value
        dataTable.Rows(selectedIndex)("Tanggal Masuk") = dtpTanggal.Value.ToString("dd/MM/yyyy")

        MessageBox.Show("Data mobil berhasil diupdate!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        UpdateTotalInfo()
        ClearForm()
        selectedIndex = -1
    End Sub

    ' Button Hapus - Menghapus data mobil yang dipilih
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If selectedIndex = -1 Then
            MessageBox.Show("Pilih data yang ingin dihapus dari tabel!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim namaMobil As String = dataTable.Rows(selectedIndex)("Nama Mobil").ToString()
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus mobil '" & namaMobil & "'?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            dataTable.Rows.RemoveAt(selectedIndex)
            MessageBox.Show("Data mobil berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Update nomor urut
            UpdateRowNumbers()
            UpdateTotalInfo()

            ClearForm()
            selectedIndex = -1
        End If
    End Sub

    ' Button Bersihkan - Membersihkan semua input
    Private Sub btnBersih_Click(sender As Object, e As EventArgs) Handles btnBersih.Click
        ClearForm()
        selectedIndex = -1
    End Sub

    ' Button Cari - Mencari mobil berdasarkan kode atau nama
    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        Dim keyword As String = InputBox("Masukkan Kode atau Nama Mobil yang dicari:", "Cari Mobil")

        If keyword = "" Then
            Return
        End If

        Dim found As Boolean = False

        For i As Integer = 0 To dataTable.Rows.Count - 1
            Dim kode As String = dataTable.Rows(i)("Kode Mobil").ToString().ToLower()
            Dim nama As String = dataTable.Rows(i)("Nama Mobil").ToString().ToLower()

            If kode.Contains(keyword.ToLower()) Or nama.Contains(keyword.ToLower()) Then
                ' Highlight row yang ditemukan
                dgvStokMobil.ClearSelection()
                dgvStokMobil.Rows(i).Selected = True
                dgvStokMobil.FirstDisplayedScrollingRowIndex = i

                ' Load data ke form
                selectedIndex = i
                LoadDataToForm(i)

                found = True
                MessageBox.Show("Mobil ditemukan!", "Hasil Pencarian", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit For
            End If
        Next

        If Not found Then
            MessageBox.Show("Mobil dengan kata kunci '" & keyword & "' tidak ditemukan!", "Hasil Pencarian", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' DataGridView Cell Click - Mengisi form saat data diklik
    Private Sub dgvStokMobil_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStokMobil.CellClick
        If e.RowIndex >= 0 Then
            selectedIndex = e.RowIndex
            LoadDataToForm(e.RowIndex)
        End If
    End Sub

    ' Button Logout - Kembali ke halaman login
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Dim formLogin As New FormLogin()
            formLogin.Show()
            Me.Close()
        End If
    End Sub

    ' Fungsi untuk load data dari tabel ke form
    Private Sub LoadDataToForm(rowIndex As Integer)
        Dim row As DataRow = dataTable.Rows(rowIndex)

        txtKode.Text = row("Kode Mobil").ToString()
        txtNama.Text = row("Nama Mobil").ToString()
        cboMerk.Text = row("Merk").ToString()
        txtTipe.Text = row("Tipe").ToString()
        txtTahun.Text = row("Tahun").ToString()
        txtWarna.Text = row("Warna").ToString()

        ' Parse harga (hilangkan "Rp" dan ".")
        Dim hargaStr As String = row("Harga").ToString().Replace("Rp ", "").Replace(".", "")
        numHarga.Value = CDec(hargaStr)

        numStok.Value = CInt(row("Stok"))

        ' Parse tanggal
        Dim tanggalStr As String = row("Tanggal Masuk").ToString()
        dtpTanggal.Value = DateTime.ParseExact(tanggalStr, "dd/MM/yyyy", Nothing)
    End Sub

    ' Fungsi untuk membersihkan form
    Private Sub ClearForm()
        txtKode.Clear()
        txtNama.Clear()
        cboMerk.SelectedIndex = -1
        txtTipe.Clear()
        txtTahun.Clear()
        txtWarna.Clear()
        numHarga.Value = 0
        numStok.Value = 0
        dtpTanggal.Value = DateTime.Now
        dgvStokMobil.ClearSelection()
    End Sub

    ' Fungsi untuk update nomor urut setelah hapus
    Private Sub UpdateRowNumbers()
        For i As Integer = 0 To dataTable.Rows.Count - 1
            dataTable.Rows(i)("No") = i + 1
        Next
    End Sub

    ' Fungsi untuk update info total mobil dan total stok
    Private Sub UpdateTotalInfo()
        Dim totalMobil As Integer = dataTable.Rows.Count
        Dim totalStok As Integer = 0

        For Each row As DataRow In dataTable.Rows
            totalStok += CInt(row("Stok"))
        Next

        lblTotalInfo.Text = "Total Jenis Mobil: " & totalMobil & " | Total Unit Stok: " & totalStok
    End Sub

    Private Sub lblTitle_Click(sender As Object, e As EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub txtKode_TextChanged(sender As Object, e As EventArgs) Handles txtKode.TextChanged

    End Sub
End Class