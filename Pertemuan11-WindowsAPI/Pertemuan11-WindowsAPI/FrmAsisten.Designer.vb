<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAsisten
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblJudulForm = New Label()
        lblKeterangan = New Label()
        btnMulai = New Button()
        btnModeRingkas = New Button()
        btnUlangi = New Button()
        chkTetap = New CheckBox()
        lblDurasi = New Label()
        nudMenit = New NumericUpDown()
        nudDetik = New NumericUpDown()
        lblDetik = New Label()
        lblMenit = New Label()
        Panel1 = New Panel()
        lblSiap = New Label()
        lblUlangi = New Label()
        lblMulai = New Label()
        chkBunyi = New CheckBox()
        Panel2 = New Panel()
        lblTimer = New Label()
        Label2 = New Label()
        Label1 = New Label()
        CType(nudMenit, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(27, 21)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(253, 38)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Asisten Presentasi"
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.Location = New Point(27, 74)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(352, 25)
        lblKeterangan.TabIndex = 1
        lblKeterangan.Text = "Jaga durasi tanpa meninggalkan slide anda"
        ' 
        ' btnMulai
        ' 
        btnMulai.BackColor = Color.CornflowerBlue
        btnMulai.BackgroundImageLayout = ImageLayout.Center
        btnMulai.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMulai.ForeColor = SystemColors.ButtonHighlight
        btnMulai.Location = New Point(27, 350)
        btnMulai.Name = "btnMulai"
        btnMulai.Size = New Size(438, 57)
        btnMulai.TabIndex = 2
        btnMulai.Text = "Mulai Presentasi"
        btnMulai.UseVisualStyleBackColor = False
        ' 
        ' btnModeRingkas
        ' 
        btnModeRingkas.Location = New Point(517, 424)
        btnModeRingkas.Name = "btnModeRingkas"
        btnModeRingkas.Size = New Size(149, 57)
        btnModeRingkas.TabIndex = 3
        btnModeRingkas.Text = "Mode Ringkas"
        btnModeRingkas.UseVisualStyleBackColor = True
        ' 
        ' btnUlangi
        ' 
        btnUlangi.Location = New Point(517, 350)
        btnUlangi.Name = "btnUlangi"
        btnUlangi.Size = New Size(149, 57)
        btnUlangi.TabIndex = 4
        btnUlangi.Text = "Ulangi"
        btnUlangi.UseVisualStyleBackColor = True
        ' 
        ' chkTetap
        ' 
        chkTetap.AutoSize = True
        chkTetap.Location = New Point(27, 424)
        chkTetap.Name = "chkTetap"
        chkTetap.Size = New Size(232, 29)
        chkTetap.TabIndex = 5
        chkTetap.Text = "Tetap di atas aplikasi lain"
        chkTetap.UseVisualStyleBackColor = True
        ' 
        ' lblDurasi
        ' 
        lblDurasi.AutoSize = True
        lblDurasi.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDurasi.Location = New Point(19, 19)
        lblDurasi.Name = "lblDurasi"
        lblDurasi.Size = New Size(158, 25)
        lblDurasi.TabIndex = 6
        lblDurasi.Text = "Durasi presentasi"
        ' 
        ' nudMenit
        ' 
        nudMenit.Location = New Point(82, 78)
        nudMenit.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        nudMenit.Name = "nudMenit"
        nudMenit.Size = New Size(102, 31)
        nudMenit.TabIndex = 7
        nudMenit.Tag = ""
        nudMenit.Value = New Decimal(New Integer() {5, 0, 0, 0})
        ' 
        ' nudDetik
        ' 
        nudDetik.Location = New Point(278, 78)
        nudDetik.Maximum = New Decimal(New Integer() {59, 0, 0, 0})
        nudDetik.Name = "nudDetik"
        nudDetik.Size = New Size(102, 31)
        nudDetik.TabIndex = 8
        ' 
        ' lblDetik
        ' 
        lblDetik.AutoSize = True
        lblDetik.Location = New Point(219, 80)
        lblDetik.Name = "lblDetik"
        lblDetik.Size = New Size(53, 25)
        lblDetik.TabIndex = 9
        lblDetik.Text = "Detik"
        ' 
        ' lblMenit
        ' 
        lblMenit.AutoSize = True
        lblMenit.Location = New Point(19, 80)
        lblMenit.Name = "lblMenit"
        lblMenit.Size = New Size(57, 25)
        lblMenit.TabIndex = 10
        lblMenit.Text = "Menit"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(lblSiap)
        Panel1.Controls.Add(lblUlangi)
        Panel1.Controls.Add(lblMulai)
        Panel1.Controls.Add(chkBunyi)
        Panel1.Controls.Add(lblDetik)
        Panel1.Controls.Add(lblMenit)
        Panel1.Controls.Add(lblDurasi)
        Panel1.Controls.Add(nudMenit)
        Panel1.Controls.Add(nudDetik)
        Panel1.Location = New Point(27, 506)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(639, 270)
        Panel1.TabIndex = 11
        ' 
        ' lblSiap
        ' 
        lblSiap.AutoSize = True
        lblSiap.Location = New Point(19, 212)
        lblSiap.Name = "lblSiap"
        lblSiap.Size = New Size(540, 25)
        lblSiap.TabIndex = 14
        lblSiap.Text = "Timer siap. Aktifkan tetap di atas agar terlihat saat berganti aplikasi"
        ' 
        ' lblUlangi
        ' 
        lblUlangi.AutoSize = True
        lblUlangi.Location = New Point(19, 164)
        lblUlangi.Name = "lblUlangi"
        lblUlangi.Size = New Size(429, 25)
        lblUlangi.TabIndex = 13
        lblUlangi.Text = "Ctrl+Alt+F10: ulangi. Tombol tetap dapat digunakan."
        ' 
        ' lblMulai
        ' 
        lblMulai.AutoSize = True
        lblMulai.Location = New Point(19, 139)
        lblMulai.Name = "lblMulai"
        lblMulai.Size = New Size(196, 25)
        lblMulai.TabIndex = 12
        lblMulai.Text = "Ctrl+Alt+F9: mulai/jeda"
        ' 
        ' chkBunyi
        ' 
        chkBunyi.AutoSize = True
        chkBunyi.Checked = True
        chkBunyi.CheckState = CheckState.Checked
        chkBunyi.Location = New Point(424, 80)
        chkBunyi.Name = "chkBunyi"
        chkBunyi.Size = New Size(174, 29)
        chkBunyi.TabIndex = 12
        chkBunyi.Text = "Bunyi saat selesai"
        chkBunyi.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.DimGray
        Panel2.Controls.Add(lblTimer)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(Label1)
        Panel2.Location = New Point(27, 112)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(639, 208)
        Panel2.TabIndex = 12
        ' 
        ' lblTimer
        ' 
        lblTimer.AutoSize = True
        lblTimer.Font = New Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTimer.ForeColor = SystemColors.ButtonFace
        lblTimer.Location = New Point(194, 60)
        lblTimer.Name = "lblTimer"
        lblTimer.Size = New Size(224, 96)
        lblTimer.TabIndex = 2
        lblTimer.Text = "05:00"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(159, 156)
        Label2.Name = "Label2"
        Label2.Size = New Size(315, 25)
        Label2.TabIndex = 1
        Label2.Text = "Atur durasi, lalu mulai ketika anda siap"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(236, 20)
        Label1.Name = "Label1"
        Label1.Size = New Size(130, 25)
        Label1.TabIndex = 0
        Label1.Text = "Siap Presentasi"
        ' 
        ' FrmAsisten
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(696, 801)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(chkTetap)
        Controls.Add(btnUlangi)
        Controls.Add(btnModeRingkas)
        Controls.Add(btnMulai)
        Controls.Add(lblKeterangan)
        Controls.Add(lblJudulForm)
        Name = "FrmAsisten"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Asisten Presentasi"
        CType(nudMenit, ComponentModel.ISupportInitialize).EndInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents btnMulai As Button
    Friend WithEvents btnModeRingkas As Button
    Friend WithEvents btnUlangi As Button
    Friend WithEvents chkTetap As CheckBox
    Friend WithEvents lblDurasi As Label
    Friend WithEvents nudMenit As NumericUpDown
    Friend WithEvents nudDetik As NumericUpDown
    Friend WithEvents lblDetik As Label
    Friend WithEvents lblMenit As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents chkBunyi As CheckBox
    Friend WithEvents lblUlangi As Label
    Friend WithEvents lblMulai As Label
    Friend WithEvents lblSiap As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTimer As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label

End Class
