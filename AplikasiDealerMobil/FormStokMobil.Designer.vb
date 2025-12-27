<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormStokMobil
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtWarna = New TextBox()
        lblWarna = New Label()
        txtTahun = New TextBox()
        lblTahun = New Label()
        txtTipe = New TextBox()
        lblTipe = New Label()
        btnLogout = New Button()
        lblTotalInfo = New Label()
        dgvStokMobil = New DataGridView()
        btnCari = New Button()
        btnBersih = New Button()
        btnHapus = New Button()
        btnUpdate = New Button()
        btnSimpan = New Button()
        dtpTanggal = New DateTimePicker()
        lblTanggal = New Label()
        numStok = New NumericUpDown()
        lblStok = New Label()
        numHarga = New NumericUpDown()
        lblHarga = New Label()
        cboMerk = New ComboBox()
        lblMerk = New Label()
        txtNama = New TextBox()
        lblNamaMobil = New Label()
        txtKode = New TextBox()
        lblKodeMobil = New Label()
        lblTitle = New Label()
        CType(dgvStokMobil, ComponentModel.ISupportInitialize).BeginInit()
        CType(numStok, ComponentModel.ISupportInitialize).BeginInit()
        CType(numHarga, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtWarna
        ' 
        txtWarna.Location = New Point(203, 540)
        txtWarna.Name = "txtWarna"
        txtWarna.Size = New Size(125, 27)
        txtWarna.TabIndex = 60
        ' 
        ' lblWarna
        ' 
        lblWarna.AutoSize = True
        lblWarna.Location = New Point(200, 518)
        lblWarna.Name = "lblWarna"
        lblWarna.Size = New Size(58, 20)
        lblWarna.TabIndex = 59
        lblWarna.Text = "Warna :"
        ' 
        ' txtTahun
        ' 
        txtTahun.Location = New Point(46, 537)
        txtTahun.Name = "txtTahun"
        txtTahun.Size = New Size(125, 27)
        txtTahun.TabIndex = 58
        ' 
        ' lblTahun
        ' 
        lblTahun.AutoSize = True
        lblTahun.Location = New Point(41, 513)
        lblTahun.Name = "lblTahun"
        lblTahun.Size = New Size(54, 20)
        lblTahun.TabIndex = 57
        lblTahun.Text = "Tahun :"
        ' 
        ' txtTipe
        ' 
        txtTipe.Location = New Point(41, 473)
        txtTipe.Name = "txtTipe"
        txtTipe.Size = New Size(125, 27)
        txtTipe.TabIndex = 56
        ' 
        ' lblTipe
        ' 
        lblTipe.AutoSize = True
        lblTipe.Location = New Point(39, 450)
        lblTipe.Name = "lblTipe"
        lblTipe.Size = New Size(45, 20)
        lblTipe.TabIndex = 55
        lblTipe.Text = "Tipe :"
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.IndianRed
        btnLogout.Location = New Point(1059, 88)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(94, 29)
        btnLogout.TabIndex = 54
        btnLogout.Text = "LOGOUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' lblTotalInfo
        ' 
        lblTotalInfo.AutoSize = True
        lblTotalInfo.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotalInfo.Location = New Point(573, 176)
        lblTotalInfo.Name = "lblTotalInfo"
        lblTotalInfo.Size = New Size(352, 23)
        lblTotalInfo.TabIndex = 53
        lblTotalInfo.Text = "Total Jenis Mobil: X | Total Unit Stok: Y"
        ' 
        ' dgvStokMobil
        ' 
        dgvStokMobil.AllowUserToAddRows = False
        dgvStokMobil.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStokMobil.BackgroundColor = SystemColors.ButtonHighlight
        dgvStokMobil.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStokMobil.Location = New Point(261, 224)
        dgvStokMobil.MultiSelect = False
        dgvStokMobil.Name = "dgvStokMobil"
        dgvStokMobil.ReadOnly = True
        dgvStokMobil.RowHeadersWidth = 51
        dgvStokMobil.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStokMobil.Size = New Size(1090, 276)
        dgvStokMobil.TabIndex = 52
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(324, 123)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(94, 29)
        btnCari.TabIndex = 51
        btnCari.Text = "Cari Mobil"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' btnBersih
        ' 
        btnBersih.Location = New Point(324, 94)
        btnBersih.Name = "btnBersih"
        btnBersih.Size = New Size(94, 29)
        btnBersih.TabIndex = 50
        btnBersih.Text = "Bersihkan"
        btnBersih.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(224, 90)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(94, 29)
        btnHapus.TabIndex = 49
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(224, 158)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(94, 29)
        btnUpdate.TabIndex = 48
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(224, 123)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 47
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' dtpTanggal
        ' 
        dtpTanggal.Format = DateTimePickerFormat.Short
        dtpTanggal.Location = New Point(38, 411)
        dtpTanggal.Name = "dtpTanggal"
        dtpTanggal.Size = New Size(194, 27)
        dtpTanggal.TabIndex = 46
        ' 
        ' lblTanggal
        ' 
        lblTanggal.AutoSize = True
        lblTanggal.Location = New Point(34, 388)
        lblTanggal.Name = "lblTanggal"
        lblTanggal.Size = New Size(114, 20)
        lblTanggal.TabIndex = 45
        lblTanggal.Text = "Tanggal Masuk :"
        ' 
        ' numStok
        ' 
        numStok.Location = New Point(38, 341)
        numStok.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        numStok.Name = "numStok"
        numStok.Size = New Size(150, 27)
        numStok.TabIndex = 44
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Location = New Point(34, 318)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(56, 20)
        lblStok.TabIndex = 43
        lblStok.Text = "Stock : "
        ' 
        ' numHarga
        ' 
        numHarga.Location = New Point(41, 288)
        numHarga.Maximum = New Decimal(New Integer() {999999999, 0, 0, 0})
        numHarga.Name = "numHarga"
        numHarga.Size = New Size(150, 27)
        numHarga.TabIndex = 42
        numHarga.ThousandsSeparator = True
        ' 
        ' lblHarga
        ' 
        lblHarga.AutoSize = True
        lblHarga.Location = New Point(35, 260)
        lblHarga.Name = "lblHarga"
        lblHarga.Size = New Size(57, 20)
        lblHarga.TabIndex = 41
        lblHarga.Text = "Harga :"
        ' 
        ' cboMerk
        ' 
        cboMerk.DropDownStyle = ComboBoxStyle.DropDownList
        cboMerk.FormattingEnabled = True
        cboMerk.Items.AddRange(New Object() {"Toyota", "", "Honda", "Suzuki", "", "Daihatsu", "", "Mitsubish", "", "Nissan", "", "Mazda", "", "Wuling", "", "Hyundai", "", "BMW", "", "Mercedes-Benz"})
        cboMerk.Location = New Point(40, 224)
        cboMerk.Name = "cboMerk"
        cboMerk.Size = New Size(151, 28)
        cboMerk.TabIndex = 40
        ' 
        ' lblMerk
        ' 
        lblMerk.AutoSize = True
        lblMerk.Location = New Point(34, 195)
        lblMerk.Name = "lblMerk"
        lblMerk.Size = New Size(57, 20)
        lblMerk.TabIndex = 39
        lblMerk.Text = "Merek :"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(38, 163)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(125, 27)
        txtNama.TabIndex = 38
        ' 
        ' lblNamaMobil
        ' 
        lblNamaMobil.AutoSize = True
        lblNamaMobil.Location = New Point(28, 129)
        lblNamaMobil.Name = "lblNamaMobil"
        lblNamaMobil.Size = New Size(99, 20)
        lblNamaMobil.TabIndex = 37
        lblNamaMobil.Text = "Nama Mobil :"
        ' 
        ' txtKode
        ' 
        txtKode.Location = New Point(38, 87)
        txtKode.Name = "txtKode"
        txtKode.Size = New Size(125, 27)
        txtKode.TabIndex = 36
        ' 
        ' lblKodeMobil
        ' 
        lblKodeMobil.AutoSize = True
        lblKodeMobil.Location = New Point(28, 64)
        lblKodeMobil.Name = "lblKodeMobil"
        lblKodeMobil.Size = New Size(86, 20)
        lblKodeMobil.TabIndex = 35
        lblKodeMobil.Text = "Kode Unit : "
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Arial Narrow", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(398, 39)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(451, 33)
        lblTitle.TabIndex = 34
        lblTitle.Text = "SISTEM KELOLA STOK DEALER MOBIL"
        ' 
        ' FormStokMobil
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1378, 606)
        Controls.Add(txtWarna)
        Controls.Add(lblWarna)
        Controls.Add(txtTahun)
        Controls.Add(lblTahun)
        Controls.Add(txtTipe)
        Controls.Add(lblTipe)
        Controls.Add(btnLogout)
        Controls.Add(lblTotalInfo)
        Controls.Add(dgvStokMobil)
        Controls.Add(btnCari)
        Controls.Add(btnBersih)
        Controls.Add(btnHapus)
        Controls.Add(btnUpdate)
        Controls.Add(btnSimpan)
        Controls.Add(dtpTanggal)
        Controls.Add(lblTanggal)
        Controls.Add(numStok)
        Controls.Add(lblStok)
        Controls.Add(numHarga)
        Controls.Add(lblHarga)
        Controls.Add(cboMerk)
        Controls.Add(lblMerk)
        Controls.Add(txtNama)
        Controls.Add(lblNamaMobil)
        Controls.Add(txtKode)
        Controls.Add(lblKodeMobil)
        Controls.Add(lblTitle)
        Name = "FormStokMobil"
        Text = "FormStokMobil"
        CType(dgvStokMobil, ComponentModel.ISupportInitialize).EndInit()
        CType(numStok, ComponentModel.ISupportInitialize).EndInit()
        CType(numHarga, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtWarna As TextBox
    Friend WithEvents lblWarna As Label
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents lblTahun As Label
    Friend WithEvents txtTipe As TextBox
    Friend WithEvents lblTipe As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblTotalInfo As Label
    Friend WithEvents dgvStokMobil As DataGridView
    Friend WithEvents btnCari As Button
    Friend WithEvents btnBersih As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents lblTanggal As Label
    Friend WithEvents numStok As NumericUpDown
    Friend WithEvents lblStok As Label
    Friend WithEvents numHarga As NumericUpDown
    Friend WithEvents lblHarga As Label
    Friend WithEvents cboMerk As ComboBox
    Friend WithEvents lblMerk As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents lblNamaMobil As Label
    Friend WithEvents txtKode As TextBox
    Friend WithEvents lblKodeMobil As Label
    Friend WithEvents lblTitle As Label
End Class
