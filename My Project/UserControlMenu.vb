Imports System.Drawing

Public Class UserControlMenu
    Private WithEvents RealTimeTimer As New Timer()

    Private Sub UserControlMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup Timer
        RealTimeTimer.Interval = 1000
        RealTimeTimer.Start()

        ' Pengaturan awal Panel Katalog
        flpCatalog.AutoScroll = True
        flpCatalog.WrapContents = True

        ' Lebar tetap 460px biar 2 kolom rapi
        flpCatalog.Width = 460

        DisplayCourseCatalog()
        Me.Focus()
    End Sub

    ' --- NAVIGASI KEYBOARD ---
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.Down
                ScrollKonten(80) ' Scroll ke bawah sedikit lebih cepat
                Return True
            Case Keys.Up
                ScrollKonten(-80)
                Return True
        End Select
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Public Sub ScrollKonten(amount As Integer)
        Dim currentY = Math.Abs(flpCatalog.AutoScrollPosition.Y)
        flpCatalog.AutoScrollPosition = New Point(0, currentY + amount)
    End Sub

    Private Sub RealTimeTimer_Tick(sender As Object, e As EventArgs) Handles RealTimeTimer.Tick
        lblClock.Text = DateTime.Now.ToString("HH:mm:ss")
        lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy")
    End Sub

    ' --- GENERATE CATALOG ---
    Private Sub DisplayCourseCatalog()
        Dim courses = New Dictionary(Of String, String) From {
            {"Bahasa Inggris", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT_DbZhbV6LzJwR4nd-62LPILjowhoBJIkUnA&s"},
            {"Matematika", "https://images.pexels.com/photos/5185093/pexels-photo-5185093.jpeg"},
            {"Teknik Informatika", "https://images.unsplash.com/photo-1517694712202-14dd9538aa97?w=200&h=100&fit=crop"},
            {"Aljabar Linier", "https://images.unsplash.com/photo-1635070041078-e363dbe005cb?w=200&h=100&fit=crop"},
            {"Basis Data", "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=200&h=100&fit=crop"},
            {"Pemrograman VB", "https://images.unsplash.com/photo-1587620962725-abab7fe55159?w=200&h=100&fit=crop"}
        }
        '}

        flpCatalog.Controls.Clear()

        ' Loop buat bikin card kecil 200x180
        For Each course In courses
            Dim pnlCard As New Panel With {
                .Size = New Size(200, 180),
                .BackColor = Color.White,
                .Margin = New Padding(10)
            }

            Dim pbImage As New PictureBox With {
                .Size = New Size(200, 90),
                .Dock = DockStyle.Top,
                .SizeMode = PictureBoxSizeMode.StretchImage,
                .ImageLocation = course.Value
            }

            Dim lblName As New Label With {
                .Text = course.Key,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Font = New Font("Segoe UI Semibold", 9)
            }

            Dim btnJoin As New Button With {
                .Text = "Buka",
                .Dock = DockStyle.Bottom,
                .Height = 35,
                .FlatStyle = FlatStyle.Flat,
                .BackColor = Color.FromArgb(0, 120, 215),
                .ForeColor = Color.White
            }
            btnJoin.FlatAppearance.BorderSize = 0

            pnlCard.Controls.Add(lblName)
            pnlCard.Controls.Add(pbImage)
            pnlCard.Controls.Add(btnJoin)

            flpCatalog.Controls.Add(pnlCard)
        Next

        ' --- DISINI KUNCI BIAR BISA NAIK LAGI ---
        ' Kita tambah panel transparan yang JAUH LEBIH TINGGI (450px)
        ' Ini bakal maksa area scroll jadi sangat panjang ke bawah
        Dim pnlFinalSpacer As New Panel With {
            .Size = New Size(flpCatalog.Width - 40, 350),
            .BackColor = Color.Transparent
        }
        flpCatalog.Controls.Add(pnlFinalSpacer)

    End Sub
End Class