# Menu, Submenu, dan MDIForm pada Visual Basic

---

## 1. Pendahuluan

### 1.1 Pengertian Menu

Menu adalah daftar perintah yang dikelompokkan secara hierarkis dan ditampilkan pada bagian atas jendela (menu bar) atau muncul ketika pengguna mengklik kanan (menu pop-up). Dengan menu, pengguna dapat mengakses fungsi aplikasi tanpa harus memenuhi form dengan banyak tombol.

Contoh yang paling umum adalah menu **File**, **Edit**, **View**, dan **Help** pada aplikasi Windows.

### 1.2 Istilah Penting

| Istilah | Penjelasan |
|---|---|
| Menu bar | Baris menu utama di bawah title bar |
| Menu title | Menu tingkat pertama, misalnya File, Edit |
| Menu item | Perintah di dalam menu, misalnya Open, Save |
| Submenu | Menu bertingkat yang muncul dari sebuah menu item (ditandai panah) |
| Separator | Garis pemisah antarkelompok menu item |
| Access key | Huruf bergaris bawah untuk akses cepat dengan tombol Alt |
| Shortcut key | Kombinasi tombol (misalnya Ctrl+S) untuk memanggil perintah tanpa membuka menu |
| Pop-up menu | Menu yang muncul di posisi kursor, biasanya dengan klik kanan |

### 1.3 Jenis Form di Visual Basic

Visual Basic menyediakan dua jenis form utama untuk membangun antarmuka:

1. **SDI (Single Document Interface)**: setiap form berdiri sendiri, misalnya aplikasi Notepad.
2. **MDI (Multiple Document Interface)**: satu jendela induk (parent) dapat memuat banyak jendela anak (child), misalnya Microsoft Excel versi lama atau Adobe Photoshop.

---

## 2. Membuat Menu dengan Menu Editor

### 2.1 Membuka Menu Editor

Menu Editor hanya aktif ketika sebuah form sedang dalam mode desain. Ada tiga cara membukanya:

- Pilih menu **Tools > Menu Editor**.
- Tekan **Ctrl + E**.
- Klik ikon Menu Editor pada toolbar.

### 2.2 Bagian-Bagian Menu Editor

| Komponen | Fungsi |
|---|---|
| Caption | Teks yang tampil pada menu |
| Name | Nama objek menu yang dipakai dalam kode |
| Index | Nomor indeks untuk control array menu |
| Shortcut | Daftar tombol pintas |
| HelpContextID | Nomor konteks untuk sistem bantuan |
| NegotiatePosition | Pengaturan posisi menu saat objek OLE aktif |
| Checked | Memberi tanda centang di samping menu |
| Enabled | Mengaktifkan atau menonaktifkan menu |
| Visible | Menampilkan atau menyembunyikan menu |
| WindowList | Menampilkan daftar jendela MDI child yang terbuka |
| Tombol panah kanan/kiri | Menurunkan atau menaikkan level menu (membuat submenu) |
| Tombol panah atas/bawah | Mengubah urutan menu |
| Next, Insert, Delete | Menambah, menyisipkan, dan menghapus item menu |

### 2.3 Langkah Membuat Menu

1. Buka Menu Editor.
2. Isi **Caption** dengan `&File` dan **Name** dengan `mnuFile`, lalu klik **Next**.
3. Isi **Caption** `&Open` dan **Name** `mnuOpen`, lalu klik tombol **panah kanan** agar muncul tanda empat titik (....) yang menandakan item tersebut berada di bawah `mnuFile`.
4. Lanjutkan dengan item lain, misalnya `&Save`, `Save &As`, dan `E&xit`.
5. Klik **OK** untuk menerapkan.

### 2.4 Aturan Penamaan

Agar kode mudah dibaca, gunakan awalan **mnu** diikuti nama menu, misalnya `mnuFile`, `mnuFileOpen`, atau `mnuEditCopy`. Penamaan yang konsisten sangat membantu ketika jumlah menu bertambah banyak.

---

## 3. Properti Menu

### 3.1 Caption dan Access Key

Tanda **&** ditempatkan sebelum huruf yang ingin dijadikan access key. Huruf tersebut akan bergaris bawah saat tombol Alt ditekan.

```
Caption: &File     -> diakses dengan Alt + F
Caption: E&xit     -> diakses dengan X ketika menu File terbuka
```

Jika ingin menampilkan karakter "&" itu sendiri, tulis `&&`.

### 3.2 Separator

Garis pemisah dibuat dengan mengisi **Caption** berupa tanda hubung tunggal (`-`) dan memberinya **Name** yang unik, misalnya `mnuSep1`. Separator tidak dapat diklik dan tidak memiliki event.

### 3.3 Shortcut Key

Shortcut dipilih dari daftar pada Menu Editor, misalnya `Ctrl+S` untuk Save. Perlu diperhatikan:

- Shortcut tidak dapat diberikan pada menu tingkat pertama (menu title) yang memiliki submenu.
- Shortcut otomatis ditampilkan di sisi kanan caption.
- Hindari bentrokan dengan shortcut bawaan Windows.

### 3.4 Checked

Properti `Checked` bernilai `True` atau `False` dan menampilkan tanda centang. Sering dipakai untuk opsi yang dapat diaktifkan atau dinonaktifkan, misalnya menu **View > Status Bar**.

```vb
Private Sub mnuStatusBar_Click()
    mnuStatusBar.Checked = Not mnuStatusBar.Checked
    StatusBar1.Visible = mnuStatusBar.Checked
End Sub
```

### 3.5 Enabled dan Visible

| Properti | Nilai False berarti |
|---|---|
| Enabled | Menu tampil dengan warna abu-abu dan tidak dapat diklik |
| Visible | Menu disembunyikan sepenuhnya |

```vb
mnuPaste.Enabled = False      ' menu Paste dinonaktifkan
mnuAdvanced.Visible = False   ' menu Advanced disembunyikan
```

### 3.6 WindowList

Jika properti `WindowList` pada sebuah menu title dicentang, Visual Basic akan menambahkan daftar semua jendela MDI child yang sedang terbuka ke dalam menu tersebut secara otomatis. Properti ini hanya berguna pada aplikasi MDI dan biasanya dipasang pada menu **Window**.

---

## 4. Submenu (Menu Bertingkat)

### 4.1 Konsep Hierarki Menu

Submenu dibuat dengan menurunkan level sebuah item menggunakan tombol panah kanan pada Menu Editor. Visual Basic mendukung hingga **empat tingkat submenu** di bawah menu title. Walaupun demikian, penggunaan lebih dari dua atau tiga tingkat tidak dianjurkan karena membingungkan pengguna.

Contoh struktur:

```
File                 (level 0, menu title)
  New                (level 1)
  Open               (level 1)
  Export             (level 1, memiliki submenu)
      ke PDF         (level 2)
      ke Teks        (level 2)
  ------------       (separator)
  Exit               (level 1)
```

Pada Menu Editor, tingkat menu ditandai dengan jumlah empat titik di depan caption.

### 4.2 Membuat Submenu

1. Buat item induk, misalnya `Export` (Name: `mnuExport`).
2. Tambahkan item baru di bawahnya, lalu klik panah kanan dua kali agar levelnya lebih dalam daripada `Export`.
3. Beri nama `mnuExportPdf` dan `mnuExportTxt`.

### 4.3 Event pada Menu

Menu hanya memiliki satu event, yaitu **Click**. Event ini dipicu ketika pengguna mengklik menu atau menekan shortcut-nya.

```vb
Private Sub mnuExit_Click()
    Unload Me
End Sub

Private Sub mnuExportPdf_Click()
    MsgBox "Dokumen diekspor ke PDF.", vbInformation, "Export"
End Sub
```

Menu title yang hanya berfungsi sebagai pembuka submenu pada umumnya tidak perlu diberi kode.

### 4.4 Contoh Pemanfaatan Dialog Umum

Menu sering dipadukan dengan CommonDialog (tambahkan komponen *Microsoft Common Dialog Control*).

```vb
Private Sub mnuOpen_Click()
    CommonDialog1.Filter = "Teks (*.txt)|*.txt|Semua (*.*)|*.*"
    CommonDialog1.ShowOpen
    If CommonDialog1.FileName <> "" Then
        Text1.Text = CommonDialog1.FileName
    End If
End Sub
```

---

## 5. Menu Pop-up

### 5.1 Pengertian

Menu pop-up (disebut juga *context menu*) adalah menu yang muncul di dekat kursor, umumnya ketika pengguna menekan tombol kanan mouse. Menu ini dibuat dengan cara yang sama seperti menu biasa di Menu Editor, tetapi caption tingkat pertamanya **tidak ditampilkan pada menu bar** dengan cara mengosongkan centang **Visible**.

### 5.2 Menampilkan Menu Pop-up

Gunakan metode `PopupMenu` pada event `MouseUp` atau `MouseDown`.

Sintaks:

```
Form.PopupMenu NamaMenu, Flags, X, Y, DefaultMenu
```

Contoh:

```vb
Private Sub Text1_MouseUp(Button As Integer, Shift As Integer, _
                          X As Single, Y As Single)
    If Button = vbRightButton Then
        PopupMenu mnuEdit
    End If
End Sub
```

Catatan: bila menu yang dituju bernama `mnuEdit` dan `Visible`-nya dimatikan, menu tersebut tidak muncul pada menu bar tetapi tetap dapat dipanggil lewat `PopupMenu`.

### 5.3 Konstanta Flags

| Konstanta | Fungsi |
|---|---|
| vbPopupMenuLeftAlign | Menu rata kiri terhadap koordinat X (bawaan) |
| vbPopupMenuCenterAlign | Menu berpusat pada koordinat X |
| vbPopupMenuRightAlign | Menu rata kanan terhadap koordinat X |
| vbPopupMenuLeftButton | Item dipilih dengan tombol kiri mouse (bawaan) |
| vbPopupMenuRightButton | Item dapat dipilih dengan tombol kiri maupun kanan |

---

## 6. Control Array Menu dan Menu Dinamis

### 6.1 Control Array Menu

Beberapa item menu dapat dijadikan satu kelompok dengan **Name yang sama** dan **Index yang berbeda** (0, 1, 2, dan seterusnya). Seluruh item tersebut berbagi satu prosedur event Click, dan nomor item dikenali melalui parameter `Index`.

```vb
Private Sub mnuFont_Click(Index As Integer)
    Select Case Index
        Case 0: Text1.FontName = "Arial"
        Case 1: Text1.FontName = "Courier New"
        Case 2: Text1.FontName = "Times New Roman"
    End Select
End Sub
```

### 6.2 Menambah Menu Saat Program Berjalan

Menu dapat ditambahkan secara dinamis dengan perintah `Load`, asalkan sudah ada minimal satu elemen dengan indeks 0 pada control array tersebut. Teknik ini lazim dipakai untuk membuat daftar *recent files*.

```vb
Private Sub TambahRiwayat(ByVal NamaFile As String)
    Dim i As Integer
    i = mnuRecent.UBound + 1       ' indeks berikutnya
    Load mnuRecent(i)
    mnuRecent(i).Caption = NamaFile
    mnuRecent(i).Visible = True
End Sub
```

Untuk menghapus elemen yang ditambahkan secara dinamis:

```vb
Unload mnuRecent(i)
```

Elemen dengan indeks 0 (yang dibuat saat desain) tidak dapat di-`Unload`; sembunyikan dengan `Visible = False`.

---

## 7. MDIForm

### 7.1 Konsep MDI

Pada antarmuka MDI terdapat dua jenis form:

- **MDI Form (parent)**: jendela induk yang menjadi wadah. Hanya boleh ada **satu** MDI Form dalam satu proyek.
- **MDI Child**: form biasa yang properti `MDIChild`-nya diatur `True`; form ini selalu tampil di dalam area MDI Form dan tidak dapat keluar dari batas jendela induk.

Keuntungan MDI antara lain beberapa dokumen dapat dibuka serentak, menu dan toolbar dipakai bersama, dan penataan jendela menjadi lebih rapi.

### 7.2 Membuat MDI Form

1. Pilih menu **Project > Add MDI Form**, lalu klik **Open**.
2. Pada form biasa yang akan dijadikan anak, ubah properti **MDIChild = True**.
3. Atur **Project > Properties > Startup Object** ke nama MDI Form (misalnya `MDIUtama`).

Jika proyek sudah memiliki sebuah MDI Form, menu *Add MDI Form* tidak aktif lagi.

### 7.3 Properti Penting MDIForm

| Properti | Keterangan |
|---|---|
| Caption | Judul jendela induk |
| WindowState | Normal, Minimized, atau Maximized |
| AutoShowChildren | Jika True, child yang di-load otomatis tampil |
| ScrollBars | Jika True, scroll bar muncul bila child melebihi area |
| Picture | Gambar latar area kerja |
| BackColor | Warna latar area kerja |
| Arrange (metode) | Menata jendela child |

Properti `MDIChild` hanya ada pada form biasa dan **tidak dapat diubah saat program berjalan**.

### 7.4 Perilaku Khusus MDIForm dan MDI Child

Beberapa aturan yang perlu diingat:

1. MDI child **di-minimize** ke area MDI Form (bukan ke taskbar), sedangkan child yang di-maximize akan memenuhi area induk dan captionnya digabung dengan judul induk.
2. Jika child memiliki menu, menu tersebut **menggantikan** menu MDI Form ketika child aktif. Karena itu, menu yang dipakai bersama sebaiknya disimpan di MDI Form saja, atau diduplikasi pada child.
3. Child tidak dapat ditampilkan secara modal (`Show vbModal` akan menimbulkan galat).
4. Form biasa (non-child) tetap dapat ditampilkan dari MDI Form, termasuk secara modal; form tersebut tampil di luar area MDI.
5. Saat MDI Form ditutup, seluruh child ikut tertutup.
6. Saat child pertama kali dimuat, MDI Form otomatis ikut dimuat.

### 7.5 Kontrol pada MDIForm

MDI Form tidak dapat memuat sembarang kontrol. Hanya kontrol yang memiliki properti **Align** (misalnya PictureBox, Toolbar, StatusBar, ProgressBar) yang dapat diletakkan langsung. Kontrol lain, misalnya TextBox atau CommandButton, harus ditempatkan di dalam PictureBox atau di dalam child form.

```vb
' Contoh pengaturan PictureBox sebagai panel di bagian atas MDIForm
Picture1.Align = vbAlignTop
```

Jika diperlukan, gunakan **Timer** (tidak memerlukan Align karena tidak tampak saat runtime) atau kontrol tak terlihat lainnya.

---

## 8. Mengelola MDI Child

### 8.1 Menampilkan Child Baru

Satu form child dapat digandakan menjadi banyak jendela menggunakan deklarasi `New`.

```vb
Dim JumlahDokumen As Integer

Private Sub mnuNew_Click()
    Dim frmBaru As New frmDokumen
    JumlahDokumen = JumlahDokumen + 1
    frmBaru.Caption = "Dokumen " & JumlahDokumen
    frmBaru.Show
End Sub
```

Jika hanya ingin satu instance, cukup:

```vb
frmDokumen.Show
```

### 8.2 Menata Jendela dengan Arrange

Metode `Arrange` pada MDI Form menata semua child yang terbuka.

| Konstanta | Nilai | Hasil |
|---|---|---|
| vbCascade | 0 | Jendela ditumpuk bertingkat |
| vbTileHorizontal | 1 | Jendela disusun atas-bawah |
| vbTileVertical | 2 | Jendela disusun kiri-kanan |
| vbArrangeIcons | 3 | Ikon child yang di-minimize dirapikan |

```vb
Private Sub mnuCascade_Click()
    Me.Arrange vbCascade
End Sub

Private Sub mnuTileH_Click()
    Me.Arrange vbTileHorizontal
End Sub

Private Sub mnuTileV_Click()
    Me.Arrange vbTileVertical
End Sub

Private Sub mnuIcons_Click()
    Me.Arrange vbArrangeIcons
End Sub
```

### 8.3 ActiveForm dan ActiveControl

Pada MDI Form tersedia dua properti untuk mengakses child yang sedang aktif:

- `ActiveForm`: merujuk ke child yang sedang aktif.
- `ActiveControl`: merujuk ke kontrol yang sedang fokus pada child aktif.

Properti ini berguna ketika menu di MDI Form harus bekerja pada dokumen yang sedang dibuka.

```vb
Private Sub mnuCopy_Click()
    If Not Me.ActiveForm Is Nothing Then
        Clipboard.Clear
        Clipboard.SetText Me.ActiveForm.ActiveControl.SelText
    End If
End Sub
```

Pengecekan `Is Nothing` penting agar tidak terjadi galat saat belum ada child yang terbuka.

### 8.4 Menutup Child dan Aplikasi

```vb
' Pada MDI Form: menutup jendela child yang aktif
Private Sub mnuClose_Click()
    If Not Me.ActiveForm Is Nothing Then
        Unload Me.ActiveForm
    End If
End Sub

' Keluar dari aplikasi
Private Sub mnuExit_Click()
    Unload Me
End Sub
```

### 8.5 Event QueryUnload

Event `QueryUnload` dipakai untuk menanyakan konfirmasi sebelum form ditutup, misalnya untuk menyimpan perubahan.

```vb
Private Sub MDIForm_QueryUnload(Cancel As Integer, UnloadMode As Integer)
    If MsgBox("Keluar dari aplikasi?", vbYesNo + vbQuestion) = vbNo Then
        Cancel = True   ' batalkan penutupan
    End If
End Sub
```

Nilai `UnloadMode` menunjukkan penyebab penutupan, antara lain `vbFormControlMenu` (pengguna menutup lewat tombol X) dan `vbFormCode` (ditutup lewat kode `Unload`).

### 8.6 Menandai Child yang Belum Disimpan

Variabel tingkat form dapat dipakai untuk menandai status dokumen.

```vb
' Pada form child
Public Modified As Boolean

Private Sub Text1_Change()
    Modified = True
End Sub
```

---

## 9. Menu pada Aplikasi MDI

### 9.1 Menu pada MDIForm dan Child

Aplikasi MDI umumnya memiliki dua set menu:

1. **Menu MDI Form**: tampil saat belum ada child terbuka (misalnya File > New, Open, Exit).
2. **Menu Child**: tampil saat child aktif, dan menggantikan menu MDI Form (misalnya File, Edit, Format, Window, Help).

Karena penggantian ini, menu pada child perlu mencakup seluruh perintah yang dibutuhkan, termasuk menu Window.

### 9.2 Menu Window

Menu Window umumnya berisi perintah penataan jendela dan daftar dokumen yang terbuka.

| Name | Caption |
|---|---|
| mnuWindow | &Window (centang **WindowList**) |
| mnuCascade | &Cascade |
| mnuTileH | Tile &Horizontally |
| mnuTileV | Tile &Vertically |
| mnuArrange | &Arrange Icons |

Setelah `WindowList` dicentang, Visual Basic akan menambahkan nama (caption) setiap child yang terbuka di bagian bawah menu. Jendela yang sedang aktif diberi tanda centang secara otomatis.

### 9.3 Menu yang Menyesuaikan Kondisi

Item menu dapat diaktifkan atau dinonaktifkan sesuai keadaan aplikasi.

```vb
Private Sub MDIForm_Activate()
    Dim ada As Boolean
    ada = Not (Me.ActiveForm Is Nothing)
    mnuSave.Enabled = ada
    mnuClose.Enabled = ada
End Sub
```

---

## 10. Contoh Proyek Mini: Editor Teks MDI

### 10.1 Rancangan

| Objek | Properti utama |
|---|---|
| MDIForm `MDIUtama` | Caption = "Editor MDI" |
| Form `frmDokumen` | MDIChild = True |
| TextBox `txtIsi` pada frmDokumen | MultiLine = True, ScrollBars = 2 (Vertical) |
| CommonDialog `dlg` pada MDIUtama | Untuk Open dan Save |

Menu pada `MDIUtama`:

```
&File      -> &New, &Open..., &Save, ------, E&xit
&Window    -> &Cascade, Tile &Horizontally, Tile &Vertically (WindowList dicentang)
&Help      -> &About
```

### 10.2 Kode MDIUtama

```vb
Dim Nomor As Integer

Private Sub mnuNew_Click()
    Dim f As New frmDokumen
    Nomor = Nomor + 1
    f.Caption = "Tanpa Judul " & Nomor
    f.Show
End Sub

Private Sub mnuOpen_Click()
    Dim f As New frmDokumen
    Dim ff As Integer, baris As String

    dlg.Filter = "Teks (*.txt)|*.txt"
    dlg.ShowOpen
    If dlg.FileName = "" Then Exit Sub

    ff = FreeFile
    Open dlg.FileName For Input As #ff
        f.txtIsi.Text = Input(LOF(ff), #ff)
    Close #ff

    f.Caption = dlg.FileName
    f.Show
End Sub

Private Sub mnuSave_Click()
    Dim ff As Integer
    If Me.ActiveForm Is Nothing Then Exit Sub

    dlg.Filter = "Teks (*.txt)|*.txt"
    dlg.ShowSave
    If dlg.FileName = "" Then Exit Sub

    ff = FreeFile
    Open dlg.FileName For Output As #ff
        Print #ff, Me.ActiveForm.txtIsi.Text;
    Close #ff

    Me.ActiveForm.Caption = dlg.FileName
End Sub

Private Sub mnuCascade_Click()
    Me.Arrange vbCascade
End Sub

Private Sub mnuTileH_Click()
    Me.Arrange vbTileHorizontal
End Sub

Private Sub mnuTileV_Click()
    Me.Arrange vbTileVertical
End Sub

Private Sub mnuAbout_Click()
    MsgBox "Editor MDI sederhana" & vbCrLf & "Pemrograman Visual", _
           vbInformation, "Tentang"
End Sub

Private Sub mnuExit_Click()
    Unload Me
End Sub
```

### 10.3 Kode frmDokumen

```vb
Private Sub Form_Resize()
    If Me.WindowState <> vbMinimized Then
        txtIsi.Move 0, 0, Me.ScaleWidth, Me.ScaleHeight
    End If
End Sub
```

Kode di atas menjaga agar TextBox selalu memenuhi area child saat ukuran jendela diubah.

---

## 11. Kesalahan Umum dan Tips

| Masalah | Penyebab | Solusi |
|---|---|---|
| Menu tidak muncul di MDI Form | Menu child menggantikan menu induk | Buat menu pada child atau tutup child |
| "Non-MDI child form cannot be shown modally" | Memanggil `Show vbModal` pada child | Ubah child menjadi form biasa atau tampilkan tanpa modal |
| Galat saat memakai `ActiveForm` | Belum ada child yang terbuka | Periksa dengan `Is Nothing` |
| Menu dinamis gagal di-`Load` | Belum ada elemen indeks 0 | Buat dulu satu item dengan Index = 0 |
| Kontrol tidak bisa diletakkan di MDIForm | Kontrol tidak memiliki properti Align | Letakkan di dalam PictureBox |
| Separator tidak bisa dibuat | Name sama atau kosong | Beri Name unik, misalnya mnuSep1 |

---
