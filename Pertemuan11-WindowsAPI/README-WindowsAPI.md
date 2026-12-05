# Pemrograman Visual: Windows API pada Visual Basic 6.0

Materi ini membahas cara memanfaatkan Windows API (Application Programming Interface) dari Visual Basic 6.0. Pembahasan mencakup konsep dasar, cara mendeklarasikan fungsi, pemetaan tipe data, penanganan string dan struktur, pemakaian handle, callback, hingga contoh penerapan dan penanganan kesalahan.

---

## 1. Pendahuluan

### 1.1 Pengertian Windows API

Windows API adalah kumpulan fungsi bawaan sistem operasi Windows yang disimpan dalam berkas pustaka dinamis (DLL, *Dynamic Link Library*). Setiap program Windows, termasuk Visual Basic itu sendiri, pada dasarnya bekerja dengan memanggil fungsi-fungsi ini untuk membuat jendela, menggambar, membaca berkas, memutar suara, dan sebagainya.

Visual Basic menyembunyikan sebagian besar kerumitan tersebut melalui kontrol dan fungsi bawaan. Namun, ada kalanya fitur yang dibutuhkan tidak tersedia di Visual Basic, dan pada saat itulah API digunakan.

### 1.2 Mengapa Perlu Mempelajari API

1. Mengakses fitur sistem yang tidak disediakan Visual Basic, misalnya membuat jendela selalu di atas (*always on top*) atau membaca nama komputer.
2. Meningkatkan kinerja pada proses tertentu, seperti penggambaran grafis dengan `BitBlt`.
3. Mengendalikan jendela dan kontrol secara lebih rinci melalui pesan (*message*).
4. Memahami cara kerja Windows di balik layar.

### 1.3 DLL Utama pada Windows

| DLL | Fungsi utama |
|---|---|
| kernel32.dll | Manajemen memori, proses, berkas, waktu, dan informasi sistem |
| user32.dll | Jendela, menu, pesan, input mouse dan keyboard |
| gdi32.dll | Grafis: gambar, font, brush, device context |
| shell32.dll | Fungsi shell: menjalankan berkas, ikon, ikon di system tray |
| advapi32.dll | Registry, keamanan, nama pengguna |
| winmm.dll | Multimedia: suara, MIDI, timer resolusi tinggi |
| comdlg32.dll | Dialog umum (Open, Save, Color, Font) |

### 1.4 Konvensi Nama Fungsi: Versi A dan W

Fungsi yang menerima string biasanya memiliki dua versi:

- Akhiran **A** (ANSI), misalnya `MessageBoxA`.
- Akhiran **W** (Wide/Unicode), misalnya `MessageBoxW`.

Visual Basic 6.0 secara internal menyimpan string dalam Unicode, tetapi saat memanggil deklarasi `Declare` string dikonversi ke ANSI. Karena itu, pada Visual Basic 6.0 gunakan **versi A**. Nama fungsi tanpa akhiran (misalnya `MessageBox`) sebenarnya hanya nama dalam bahasa C; pada DLL yang ada hanya versi A atau W, sehingga di Visual Basic perlu memakai klausa `Alias`.

---

## 2. Menggunakan API di Visual Basic

### 2.1 Pernyataan Declare

Sebelum dipanggil, fungsi API harus dideklarasikan dengan pernyataan `Declare`.

Fungsi (mengembalikan nilai):

```
[Public | Private] Declare Function NamaFungsi Lib "NamaDLL" [Alias "NamaAsli"] _
    ([daftar parameter]) As TipeData
```

Prosedur (tidak mengembalikan nilai):

```
[Public | Private] Declare Sub NamaProsedur Lib "NamaDLL" [Alias "NamaAsli"] _
    ([daftar parameter])
```

Contoh:

```vb
Private Declare Function GetTickCount Lib "kernel32" () As Long
Private Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Long)
```

### 2.2 Tempat Menulis Deklarasi

| Lokasi | Aturan |
|---|---|
| Module standar (.bas) | Boleh `Public` atau `Private` |
| Form atau class module | Harus `Private` |

Deklarasi ditulis di bagian **(General) (Declarations)**, bukan di dalam prosedur. Jika sebuah fungsi dipakai di banyak form, sebaiknya dideklarasikan sekali sebagai `Public` di module standar.

### 2.3 Klausa Alias

`Alias` dipakai ketika:

1. Nama fungsi sebenarnya berbeda (misalnya `MessageBoxA`), namun ingin dipanggil dengan nama lebih ringkas.
2. Nama fungsi bentrok dengan kata kunci Visual Basic.
3. Nama fungsi di DLL mengandung karakter yang tidak diperbolehkan di Visual Basic.

```vb
Private Declare Function PesanKotak Lib "user32" Alias "MessageBoxA" _
    (ByVal hwnd As Long, ByVal lpText As String, _
     ByVal lpCaption As String, ByVal wType As Long) As Long
```

Nama fungsi API bersifat **peka huruf besar-kecil** pada bagian setelah `Alias`. Salah satu huruf saja membuat Visual Basic gagal menemukan fungsi (galat 453).

### 2.4 Function atau Sub

Banyak fungsi API mengembalikan nilai (misalnya kode keberhasilan), tetapi nilai itu tidak selalu perlu diperiksa. Cara memanggilnya:

```vb
Dim hasil As Long
hasil = GetTickCount()        ' nilai dipakai

Sleep 500                     ' Sub, tanpa tanda kurung

Call SetCursorPos(100, 100)   ' Function yang nilainya diabaikan
```

### 2.5 API Text Viewer

Visual Basic menyertakan **API Text Viewer** (**Add-Ins > Add-In Manager > VB 6 API Viewer**). Alat ini memuat berkas `WIN32API.TXT` dan membantu menyalin deklarasi fungsi, konstanta, dan struktur ke dalam kode secara akurat. Gunakan alat ini untuk menghindari kesalahan pengetikan. Untuk rujukan lengkap, dokumentasi resmi di situs Microsoft (Win32 API) tetap menjadi sumber utama.

---

## 3. Tipe Data dan Parameter

### 3.1 Pemetaan Tipe Data

Dokumentasi API ditulis untuk bahasa C, sehingga tipe datanya perlu diterjemahkan ke Visual Basic.

| Tipe C / Windows | Tipe Visual Basic |
|---|---|
| BOOL, int, long, DWORD, UINT | Long |
| WORD, short | Integer |
| BYTE, char (angka) | Byte |
| HWND, HDC, HANDLE, HINSTANCE | Long |
| LPSTR, LPCSTR (string) | String (dengan ByVal) |
| LPVOID, pointer umum | Any |
| Pointer ke struktur | Variabel bertipe `Type` (ByRef) |
| NULL (untuk string) | `vbNullString` |
| NULL (untuk pointer lain) | `ByVal 0&` |

Seluruh tipe 32-bit di Windows dipetakan ke `Long`, karena `Long` di Visual Basic berukuran 32 bit.

### 3.2 ByVal dan ByRef

- **ByVal**: nilai disalin ke fungsi. Dipakai untuk angka dan handle.
- **ByRef** (bawaan): alamat variabel dikirim, sehingga fungsi dapat mengubah isi variabel. Dipakai untuk parameter keluaran (*output*) dan struktur.

```vb
' Parameter pertama ByVal (nilai), parameter kedua ByRef (diisi oleh fungsi)
Private Declare Function GetCursorPos Lib "user32" (lpPoint As POINTAPI) As Long
```

Kesalahan memakai ByVal/ByRef adalah penyebab utama program mogok. **Khusus string**, selalu gunakan `ByVal`. Dengan `ByVal`, Visual Basic mengirim penunjuk ke data karakter yang diharapkan oleh API, sedangkan tanpa `ByVal` yang dikirim adalah penunjuk ke objek string milik Visual Basic sehingga memori dapat rusak.

### 3.3 Menangani String sebagai Penyangga (Buffer)

Banyak fungsi API menulis hasil berupa teks ke dalam sebuah buffer yang harus disiapkan terlebih dahulu. Buffer harus **cukup panjang**, dan hasilnya biasanya diakhiri karakter null (`Chr$(0)`).

```vb
Dim buf As String
buf = String$(255, vbNullChar)          ' siapkan buffer 255 karakter
' ... panggil API yang mengisi buf ...
buf = Left$(buf, InStr(buf, vbNullChar) - 1)   ' potong pada karakter null
```

Alternatif yang lebih aman: gunakan panjang yang dikembalikan oleh fungsi (jika tersedia) dengan `Left$(buf, panjang)`.

### 3.4 Parameter As Any

Beberapa fungsi, seperti `SendMessage`, menerima berbagai jenis argumen pada posisi tertentu. Parameter seperti ini dideklarasikan sebagai `As Any`, sehingga pemanggil harus menyertakan `ByVal` atau `ByRef` secara eksplisit dan tepat saat memanggil.

```vb
Private Declare Function SendMessage Lib "user32" Alias "SendMessageA" _
    (ByVal hwnd As Long, ByVal wMsg As Long, _
     ByVal wParam As Long, lParam As Any) As Long
```

Untuk mengirim angka pada `lParam`, tulis `ByVal 0&` atau `ByVal nilai`. Untuk mengirim teks, tulis `ByVal teks`.

### 3.5 Konstanta

API sering memakai konstanta bernama (misalnya `SWP_NOMOVE`). Konstanta ini tidak dikenal Visual Basic dan harus dideklarasikan sendiri nilainya.

```vb
Private Const HWND_TOPMOST = -1
Private Const SWP_NOMOVE = &H2
Private Const SWP_NOSIZE = &H1
```

Nilai ditulis dalam heksadesimal dengan awalan `&H`. Nilai gabungan beberapa bendera dibuat dengan operator `Or`:

```vb
bendera = SWP_NOMOVE Or SWP_NOSIZE
```

### 3.6 Struktur (User-Defined Type)

Fungsi yang menerima struktur C dipetakan ke `Type` di Visual Basic. Urutan dan ukuran anggota harus sesuai dengan definisi aslinya.

```vb
Private Type POINTAPI
    X As Long
    Y As Long
End Type

Private Type RECT
    Left As Long
    Top As Long
    Right As Long
    Bottom As Long
End Type
```

Jika struktur memiliki anggota `cbSize` atau sejenisnya, isi anggota itu dengan ukuran struktur menggunakan `Len(variabel)` sebelum memanggil fungsi.

---

## 4. Handle

### 4.1 Pengertian Handle

Handle adalah bilangan (bertipe `Long`) yang dipakai Windows sebagai pengenal sebuah objek: jendela, berkas, bitmap, dan lainnya. Aplikasi tidak mengubah isinya, hanya meneruskannya ke fungsi API.

| Handle | Arti |
|---|---|
| hWnd | Handle jendela |
| hDC | Handle device context (area gambar) |
| hInstance | Handle instance aplikasi |
| hMenu | Handle menu |
| hBitmap | Handle gambar bitmap |

### 4.2 Mengambil Handle dari Objek Visual Basic

- Properti `hWnd` pada form dan banyak kontrol (TextBox, ListBox, PictureBox, dan lainnya).
- Properti `hDC` pada form dan PictureBox.

```vb
Dim h As Long
h = Me.hWnd           ' handle form
h = Text1.hWnd        ' handle TextBox
```

Handle jendela lain, yang bukan milik aplikasi, dapat dicari dengan `FindWindow`.

### 4.3 Siklus Hidup

Handle yang dibuat oleh API (misalnya lewat `CreateCompatibleDC`) harus dibebaskan dengan fungsi pasangannya (`DeleteDC`, `DeleteObject`, dan seterusnya). Jika tidak, terjadi kebocoran sumber daya (*resource leak*).

---

## 5. Contoh: Informasi Sistem

### 5.1 Waktu Berjalan dengan GetTickCount

`GetTickCount` mengembalikan jumlah milidetik sejak Windows dinyalakan. Berguna untuk mengukur lama suatu proses.

```vb
Private Declare Function GetTickCount Lib "kernel32" () As Long

Private Sub cmdUji_Click()
    Dim awal As Long, i As Long
    awal = GetTickCount()
    For i = 1 To 10000000: Next i
    MsgBox "Durasi: " & (GetTickCount() - awal) & " ms"
End Sub
```

### 5.2 Nama Komputer dan Nama Pengguna

```vb
Private Declare Function GetComputerName Lib "kernel32" Alias "GetComputerNameA" _
    (ByVal lpBuffer As String, nSize As Long) As Long
Private Declare Function GetUserName Lib "advapi32.dll" Alias "GetUserNameA" _
    (ByVal lpBuffer As String, nSize As Long) As Long

Private Function NamaKomputer() As String
    Dim buf As String, n As Long
    buf = String$(256, vbNullChar)
    n = Len(buf)
    If GetComputerName(buf, n) <> 0 Then NamaKomputer = Left$(buf, n)
End Function

Private Function NamaPengguna() As String
    Dim buf As String, n As Long
    buf = String$(256, vbNullChar)
    n = Len(buf)
    If GetUserName(buf, n) <> 0 Then NamaPengguna = Left$(buf, n - 1)
End Function
```

Parameter `nSize` bertindak ganda: sebagai ukuran buffer saat masuk dan sebagai jumlah karakter yang ditulis saat keluar (pada `GetUserName` jumlah ini termasuk karakter null, sehingga dikurangi 1).

### 5.3 Folder Windows

```vb
Private Declare Function GetWindowsDirectory Lib "kernel32" Alias "GetWindowsDirectoryA" _
    (ByVal lpBuffer As String, ByVal nSize As Long) As Long

Private Function FolderWindows() As String
    Dim buf As String, n As Long
    buf = String$(260, vbNullChar)
    n = GetWindowsDirectory(buf, Len(buf))
    FolderWindows = Left$(buf, n)
End Function
```

Pada fungsi ini, nilai kembalian adalah jumlah karakter yang ditulis, sehingga langsung dapat dipakai untuk memotong buffer.

### 5.4 Resolusi Layar

```vb
Private Declare Function GetSystemMetrics Lib "user32" (ByVal nIndex As Long) As Long
Private Const SM_CXSCREEN = 0
Private Const SM_CYSCREEN = 1

Private Sub Form_Load()
    Caption = "Layar: " & GetSystemMetrics(SM_CXSCREEN) & " x " & _
              GetSystemMetrics(SM_CYSCREEN) & " piksel"
End Sub
```

### 5.5 Jenis Drive

```vb
Private Declare Function GetDriveType Lib "kernel32" Alias "GetDriveTypeA" _
    (ByVal nDrive As String) As Long

Private Function JenisDrive(ByVal drv As String) As String
    Select Case GetDriveType(drv)
        Case 2: JenisDrive = "Removable (Flashdisk)"
        Case 3: JenisDrive = "Harddisk"
        Case 4: JenisDrive = "Jaringan"
        Case 5: JenisDrive = "CD-ROM"
        Case 6: JenisDrive = "RAM Disk"
        Case Else: JenisDrive = "Tidak diketahui"
    End Select
End Function
' Pemakaian: JenisDrive("C:\")
```

---

## 6. Contoh: Manipulasi Jendela

### 6.1 Jendela Selalu di Atas (Always On Top)

```vb
Private Declare Function SetWindowPos Lib "user32" _
    (ByVal hwnd As Long, ByVal hWndInsertAfter As Long, _
     ByVal x As Long, ByVal y As Long, _
     ByVal cx As Long, ByVal cy As Long, ByVal wFlags As Long) As Long

Private Const HWND_TOPMOST = -1
Private Const HWND_NOTOPMOST = -2
Private Const SWP_NOMOVE = &H2
Private Const SWP_NOSIZE = &H1

Private Sub chkTop_Click()
    Dim posisi As Long
    posisi = IIf(chkTop.Value = vbChecked, HWND_TOPMOST, HWND_NOTOPMOST)
    SetWindowPos Me.hWnd, posisi, 0, 0, 0, 0, SWP_NOMOVE Or SWP_NOSIZE
End Sub
```

### 6.2 Mencari Jendela dengan FindWindow

`FindWindow` mencari jendela tingkat atas berdasarkan nama kelas dan/atau judul. Gunakan `vbNullString` untuk bagian yang tidak diketahui.

```vb
Private Declare Function FindWindow Lib "user32" Alias "FindWindowA" _
    (ByVal lpClassName As String, ByVal lpWindowName As String) As Long

Private Sub cmdCari_Click()
    Dim h As Long
    h = FindWindow("Notepad", vbNullString)
    If h = 0 Then
        MsgBox "Notepad tidak sedang berjalan."
    Else
        MsgBox "Handle Notepad: " & h
    End If
End Sub
```

Fungsi mengembalikan 0 jika jendela tidak ditemukan.

### 6.3 Mengubah Judul dan Menampilkan/Menyembunyikan Jendela

```vb
Private Declare Function SetWindowText Lib "user32" Alias "SetWindowTextA" _
    (ByVal hwnd As Long, ByVal lpString As String) As Long
Private Declare Function ShowWindow Lib "user32" _
    (ByVal hwnd As Long, ByVal nCmdShow As Long) As Long

Private Const SW_HIDE = 0
Private Const SW_SHOWNORMAL = 1
Private Const SW_MINIMIZE = 6

' Mengubah judul jendela lain
Dim h As Long
h = FindWindow("Notepad", vbNullString)
If h <> 0 Then SetWindowText h, "Diubah oleh program saya"
```

### 6.4 Memindahkan Form Tanpa Title Bar

Pada form dengan `BorderStyle = 0 (None)`, pengguna tidak dapat menyeret jendela karena tidak ada title bar. Triknya, "menipu" Windows seolah-olah pengguna mengklik title bar.

```vb
Private Declare Function ReleaseCapture Lib "user32" () As Long
Private Declare Function SendMessage Lib "user32" Alias "SendMessageA" _
    (ByVal hwnd As Long, ByVal wMsg As Long, _
     ByVal wParam As Long, lParam As Any) As Long

Private Const WM_NCLBUTTONDOWN = &HA1
Private Const HTCAPTION = 2

Private Sub Form_MouseDown(Button As Integer, Shift As Integer, _
                           X As Single, Y As Single)
    If Button = vbLeftButton Then
        ReleaseCapture
        SendMessage Me.hWnd, WM_NCLBUTTONDOWN, HTCAPTION, 0&
    End If
End Sub
```

### 6.5 Form Semi-Transparan

Memakai gaya jendela berlapis (*layered window*), tersedia pada Windows 2000 ke atas.

```vb
Private Declare Function GetWindowLong Lib "user32" Alias "GetWindowLongA" _
    (ByVal hwnd As Long, ByVal nIndex As Long) As Long
Private Declare Function SetWindowLong Lib "user32" Alias "SetWindowLongA" _
    (ByVal hwnd As Long, ByVal nIndex As Long, ByVal dwNewLong As Long) As Long
Private Declare Function SetLayeredWindowAttributes Lib "user32" _
    (ByVal hwnd As Long, ByVal crKey As Long, _
     ByVal bAlpha As Byte, ByVal dwFlags As Long) As Long

Private Const GWL_EXSTYLE = -20
Private Const WS_EX_LAYERED = &H80000
Private Const LWA_ALPHA = &H2

Private Sub Form_Load()
    Dim gaya As Long
    gaya = GetWindowLong(Me.hWnd, GWL_EXSTYLE)
    SetWindowLong Me.hWnd, GWL_EXSTYLE, gaya Or WS_EX_LAYERED
    SetLayeredWindowAttributes Me.hWnd, 0, 150, LWA_ALPHA   ' 0 (bening) - 255 (pekat)
End Sub
```

### 6.6 Posisi Kursor Mouse

```vb
Private Type POINTAPI
    X As Long
    Y As Long
End Type
Private Declare Function GetCursorPos Lib "user32" (lpPoint As POINTAPI) As Long
Private Declare Function SetCursorPos Lib "user32" (ByVal X As Long, ByVal Y As Long) As Long

Private Sub Timer1_Timer()
    Dim p As POINTAPI
    GetCursorPos p
    lblPosisi.Caption = "X = " & p.X & ", Y = " & p.Y   ' koordinat layar (piksel)
End Sub
```

Koordinat yang dihasilkan adalah koordinat layar dalam **piksel**, bukan twip seperti pada properti form di Visual Basic.

---

## 7. Pesan Windows (Message)

### 7.1 Konsep Pesan

Windows berkomunikasi dengan jendela dan kontrol melalui pesan, yaitu bilangan yang menunjukkan suatu perintah atau peristiwa (misalnya `WM_CLOSE` untuk menutup jendela). Fungsi `SendMessage` mengirim pesan ke sebuah handle dan menunggu sampai selesai diproses.

Sintaks umum:

```
hasil = SendMessage(hWnd, Pesan, wParam, lParam)
```

Arti `wParam` dan `lParam` bergantung pada pesan yang dikirim.

### 7.2 Pesan Umum

| Konstanta | Nilai | Kegunaan |
|---|---|---|
| WM_CLOSE | &H10 | Meminta jendela menutup diri |
| WM_SETTEXT | &HC | Mengubah teks jendela/kontrol |
| WM_GETTEXTLENGTH | &HE | Mengambil panjang teks |
| LB_FINDSTRING | &H18F | Mencari item di ListBox |
| LB_SETHORIZONTALEXTENT | &H194 | Mengatur lebar scroll horizontal ListBox |
| EM_UNDO | &HC7 | Membatalkan edit pada TextBox |

### 7.3 Contoh: Menutup Aplikasi Lain

```vb
Private Const WM_CLOSE = &H10

Private Sub cmdTutup_Click()
    Dim h As Long
    h = FindWindow("Notepad", vbNullString)
    If h <> 0 Then SendMessage h, WM_CLOSE, 0&, 0&
End Sub
```

### 7.4 Contoh: Pencarian Cepat pada ListBox

```vb
Private Const LB_FINDSTRING = &H18F

Private Sub txtCari_Change()
    Dim idx As Long
    idx = SendMessage(List1.hWnd, LB_FINDSTRING, -1, ByVal txtCari.Text)
    If idx >= 0 Then List1.ListIndex = idx
End Sub
```

Perhatikan `ByVal` pada argumen terakhir agar teks dikirim sebagai penunjuk string yang benar.

### 7.5 SendMessage dan PostMessage

| Fungsi | Perilaku |
|---|---|
| SendMessage | Sinkron: menunggu pesan selesai diproses |
| PostMessage | Asinkron: pesan dimasukkan ke antrean lalu langsung kembali |

---

## 8. Contoh: Shell dan Multimedia

### 8.1 Membuka Berkas dengan ShellExecute

`ShellExecute` membuka berkas, folder, atau alamat web dengan program bawaan yang terkait.

```vb
Private Declare Function ShellExecute Lib "shell32.dll" Alias "ShellExecuteA" _
    (ByVal hwnd As Long, ByVal lpOperation As String, ByVal lpFile As String, _
     ByVal lpParameters As String, ByVal lpDirectory As String, _
     ByVal nShowCmd As Long) As Long

Private Const SW_SHOWNORMAL = 1

Private Sub cmdWeb_Click()
    ShellExecute Me.hWnd, "open", "https://www.example.com", _
                 vbNullString, vbNullString, SW_SHOWNORMAL
End Sub

Private Sub cmdDokumen_Click()
    ShellExecute Me.hWnd, "open", "C:\Laporan\data.xlsx", _
                 vbNullString, vbNullString, SW_SHOWNORMAL
End Sub
```

Nilai kembalian yang lebih dari 32 menandakan keberhasilan; nilai 32 atau kurang adalah kode galat.

### 8.2 Memutar Audio dengan mciSendString

`mciSendString` mengirim perintah berbentuk teks ke Media Control Interface.

```vb
Private Declare Function mciSendString Lib "winmm.dll" Alias "mciSendStringA" _
    (ByVal lpstrCommand As String, ByVal lpstrReturnString As String, _
     ByVal uReturnLength As Long, ByVal hwndCallback As Long) As Long

Private Sub cmdPutar_Click()
    mciSendString "open ""C:\Musik\lagu.mp3"" type mpegvideo alias lagu", "", 0, 0
    mciSendString "play lagu", "", 0, 0
End Sub

Private Sub cmdBerhenti_Click()
    mciSendString "stop lagu", "", 0, 0
    mciSendString "close lagu", "", 0, 0
End Sub
```

Setiap perangkat yang di-`open` harus di-`close` agar sumber dayanya dilepas, misalnya di event `Form_Unload`.

### 8.3 Menampilkan MessageBox Sistem

```vb
Private Declare Function MessageBox Lib "user32" Alias "MessageBoxA" _
    (ByVal hwnd As Long, ByVal lpText As String, _
     ByVal lpCaption As String, ByVal wType As Long) As Long

Private Const MB_YESNO = &H4
Private Const MB_ICONQUESTION = &H20
Private Const IDYES = 6

Private Sub cmdTanya_Click()
    If MessageBox(Me.hWnd, "Lanjutkan?", "Konfirmasi", _
                  MB_YESNO Or MB_ICONQUESTION) = IDYES Then
        ' lanjutkan proses
    End If
End Sub
```

### 8.4 Menyalin Gambar dengan BitBlt

`BitBlt` menyalin blok piksel antar-device context dengan cepat.

```vb
Private Declare Function BitBlt Lib "gdi32" _
    (ByVal hDestDC As Long, ByVal x As Long, ByVal y As Long, _
     ByVal nWidth As Long, ByVal nHeight As Long, _
     ByVal hSrcDC As Long, ByVal xSrc As Long, ByVal ySrc As Long, _
     ByVal dwRop As Long) As Long

Private Const SRCCOPY = &HCC0020

Private Sub cmdSalin_Click()
    ' Syarat: Picture1.ScaleMode = 3 (Pixel), AutoRedraw = True pada kedua kontrol
    BitBlt Picture2.hDC, 0, 0, Picture1.ScaleWidth, Picture1.ScaleHeight, _
           Picture1.hDC, 0, 0, SRCCOPY
    Picture2.Refresh
End Sub
```

Karena `BitBlt` bekerja dalam piksel, pastikan `ScaleMode` kedua objek adalah `vbPixels`.

---

## 9. Callback dengan AddressOf

### 9.1 Konsep Callback

Sebagian fungsi API tidak mengembalikan hasil sekaligus, tetapi memanggil balik (*callback*) sebuah fungsi milik kita untuk setiap elemen yang ditemukan. Contohnya `EnumWindows` yang memanggil fungsi kita untuk setiap jendela tingkat atas.

Alamat fungsi dikirim dengan operator **AddressOf**. Fungsi callback **harus** berada di module standar (.bas), bukan di form, dan tanda tangannya harus sesuai persis dengan yang diminta API.

### 9.2 Contoh: Menampilkan Daftar Jendela Terbuka

Module standar (`modAPI.bas`):

```vb
Option Explicit

Public Declare Function EnumWindows Lib "user32" _
    (ByVal lpEnumFunc As Long, ByVal lParam As Long) As Long
Public Declare Function GetWindowText Lib "user32" Alias "GetWindowTextA" _
    (ByVal hwnd As Long, ByVal lpString As String, ByVal cch As Long) As Long
Public Declare Function IsWindowVisible Lib "user32" (ByVal hwnd As Long) As Long

Public Function EnumProc(ByVal hwnd As Long, ByVal lParam As Long) As Long
    Dim buf As String, n As Long
    buf = String$(256, vbNullChar)
    n = GetWindowText(hwnd, buf, Len(buf))
    If n > 0 And IsWindowVisible(hwnd) <> 0 Then
        frmUtama.List1.AddItem Left$(buf, n)
    End If
    EnumProc = 1          ' 1 = lanjutkan, 0 = berhenti
End Function
```

Form (`frmUtama`):

```vb
Private Sub cmdDaftar_Click()
    List1.Clear
    EnumWindows AddressOf EnumProc, 0
End Sub
```

### 9.3 Catatan Penting tentang Callback

1. Nilai kembalian callback menentukan apakah penelusuran dilanjutkan.
2. Kesalahan pada callback (parameter salah atau galat yang tidak tertangani) dapat membuat seluruh IDE Visual Basic tertutup tiba-tiba.
3. Jangan menekan tombol **Stop** atau **End** di IDE saat callback aktif, karena dapat menyebabkan crash.

---

## 10. Penanganan Kesalahan

### 10.1 Galat Saat Menjalankan Program

| Galat | Pesan | Penyebab umum |
|---|---|---|
| 48 | Error in loading DLL | DLL tidak ditemukan atau rusak |
| 49 | Bad DLL calling convention | Jumlah atau jenis argumen tidak cocok (ByVal/ByRef keliru) |
| 453 | Specified DLL function not found | Nama fungsi atau Alias salah ketik |

Pesan galat 49 sangat sering muncul ketika jumlah byte parameter yang dikirim tidak sama dengan yang diharapkan fungsi.

### 10.2 Memeriksa Nilai Kembalian

Hampir seluruh fungsi API mengembalikan nilai yang menunjukkan keberhasilan. Umumnya nol berarti gagal, tetapi hal ini berbeda-beda; periksa dokumentasi fungsi yang bersangkutan.

### 10.3 Err.LastDLLError

Untuk mengetahui penyebab kegagalan, gunakan `Err.LastDLLError`, yang menyimpan kode galat Windows dari pemanggilan API terakhir. Jangan memakai `GetLastError` secara langsung karena nilainya dapat tertimpa oleh Visual Basic.

```vb
If SetWindowText(h, "Judul") = 0 Then
    MsgBox "API gagal. Kode galat: " & Err.LastDLLError
End If
```

### 10.4 Menjalankan Kode Secara Aman

```vb
On Error GoTo Galat
    ' ... pemanggilan API ...
    Exit Sub
Galat:
    MsgBox "Terjadi galat " & Err.Number & ": " & Err.Description
```

Perlu dicatat bahwa `On Error` hanya menangkap galat Visual Basic. Kesalahan fatal di dalam API (pelanggaran akses memori) tidak dapat ditangkap dan akan menutup program atau IDE.

---

## 11. Kesalahan Umum dan Tips

### 11.1 Kesalahan yang Sering Terjadi

| Masalah | Penyebab | Solusi |
|---|---|---|
| IDE tertutup mendadak | Parameter salah, buffer terlalu kecil, atau callback keliru | Periksa deklarasi dan ukuran buffer |
| Teks hasil API berisi karakter aneh | Buffer tidak dipotong pada karakter null | Gunakan `Left$` dengan `InStr` atau nilai panjang |
| Galat 453 | Penulisan nama fungsi tidak sama (huruf besar-kecil) | Salin nama dari API Viewer |
| Hasil tidak sesuai | Mencampur satuan twip dan piksel | Atur `ScaleMode` ke `vbPixels` atau konversi |
| Fungsi tidak berpengaruh | Handle bernilai 0 atau handle jendela salah | Periksa hasil `FindWindow` sebelum dipakai |
| Teks tidak terkirim lewat SendMessage | `ByVal` terlupa pada parameter `As Any` | Tulis `ByVal` secara eksplisit |

### 11.2 Praktik yang Dianjurkan

1. **Simpan proyek sebelum menjalankan** kode yang memakai API, karena kesalahan dapat menutup IDE tanpa peringatan.
2. Deklarasikan semua API di satu module agar mudah dikelola, dan tambahkan `Option Explicit`.
3. Bungkus pemanggilan API dalam fungsi Visual Basic sendiri (*wrapper*) agar kode lebih bersih dan aman.
4. Selalu siapkan buffer string dengan panjang yang memadai (umumnya 256 hingga 260 karakter).
5. Bebaskan sumber daya yang dibuat API (handle, DC, perangkat MCI) setelah selesai dipakai.
6. Uji pada sistem operasi yang akan dipakai, karena sebagian fungsi hanya tersedia pada versi Windows tertentu.
7. Visual Basic 6.0 adalah aplikasi 32-bit. Pada sistem 64-bit program tetap berjalan melalui WOW64, tetapi hanya dapat memanggil DLL 32-bit. Kata kunci `PtrSafe` hanya berlaku pada VBA 7 ke atas (misalnya Office 2010 atau lebih baru) dan tidak dikenal di Visual Basic 6.0.

---

## 12. Ringkasan

- **Windows API** adalah kumpulan fungsi sistem operasi yang berada di DLL seperti `kernel32`, `user32`, `gdi32`, `shell32`, dan `winmm`.
- Fungsi dipanggil setelah dideklarasikan dengan `Declare Function` atau `Declare Sub`; gunakan `Alias` bila nama berbeda dan pilih versi **A** untuk fungsi berstring.
- Tipe data C dipetakan ke Visual Basic: sebagian besar menjadi `Long`, string menjadi `ByVal String`, pointer umum menjadi `Any`, dan struktur menjadi `Type`.
- Parameter keluaran dan struktur dikirim **ByRef**, nilai dan handle dikirim **ByVal**, sedangkan string selalu **ByVal**.
- **Handle** (`hWnd`, `hDC`) adalah pengenal objek Windows yang dapat diambil dari properti objek atau dicari dengan `FindWindow`.
- `SendMessage` dipakai untuk mengendalikan jendela dan kontrol melalui pesan Windows.
- **Callback** memakai `AddressOf` dan fungsinya harus berada di module standar.
- Periksa kegagalan dengan nilai kembalian dan `Err.LastDLLError`, serta selalu simpan proyek sebelum menguji kode API.

---

## 13. Latihan

1. Buat program yang menampilkan nama komputer, nama pengguna, folder Windows, dan resolusi layar pada beberapa label.
2. Buat CheckBox yang membuat form selalu berada di atas jendela lain menggunakan `SetWindowPos`.
3. Buat form tanpa title bar yang dapat dipindahkan dengan cara menyeret mouse di mana saja, dengan `ReleaseCapture` dan `SendMessage`.
4. Buat tombol yang mencari jendela Calculator dengan `FindWindow` dan mengubah judulnya, serta menampilkan pesan jika jendela tidak ditemukan.
5. Buat program pencari cepat pada ListBox memakai `LB_FINDSTRING` yang bereaksi setiap pengguna mengetik di TextBox.
6. Buat pemutar musik sederhana dengan `mciSendString` yang memiliki tombol Play, Pause, dan Stop.
7. Gunakan `EnumWindows` untuk menampilkan seluruh jendela yang terlihat dalam ListBox, lalu tambahkan tombol untuk menutup jendela yang dipilih dengan `PostMessage` dan `WM_CLOSE`.
8. Buat form semi-transparan dengan TrackBar (atau ScrollBar) yang mengatur tingkat transparansinya.
