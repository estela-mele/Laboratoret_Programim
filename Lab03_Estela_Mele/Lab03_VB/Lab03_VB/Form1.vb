Option Strict On

Public Class Form1
    Private ReadOnly _random As New Random()
    Private _drejtimX As Integer = 1
    Private _drejtimY As Integer = 1

    Public Sub New()
        InitializeComponent()
        VendosNeQender()
        PerditesoStatusin()
    End Sub

    Private Sub VendosNeQender()
        Dim x As Integer = (Me.ClientSize.Width - lblFTI.Width) \ 2
        Dim y As Integer = (Me.ClientSize.Height - lblFTI.Height) \ 2
        lblFTI.Location = New Point(x, y)
    End Sub

    Private Function LlogaritPozicionin(pozicioniAktual As Point, dx As Integer, dy As Integer) As Point
        Dim newX As Integer = pozicioniAktual.X + dx
        Dim newY As Integer = pozicioniAktual.Y + dy
        Dim maxX As Integer = Me.ClientSize.Width - lblFTI.Width
        Dim maxY As Integer = Me.ClientSize.Height - lblFTI.Height
        If newX < 0 OrElse newX > maxX Then
            _drejtimX *= -1
            newX = Math.Clamp(newX, 0, maxX)
        End If
        If newY < 0 OrElse newY > maxY Then
            _drejtimY *= -1
            newY = Math.Clamp(newY, 0, maxY)
        End If
        Return New Point(newX, newY)
    End Function

    Private Sub NdryshoNgjyren()
        Dim r As Integer = _random.Next(256)
        Dim g As Integer = _random.Next(256)
        Dim b As Integer = _random.Next(256)
        lblFTI.ForeColor = Color.FromArgb(r, g, b)
    End Sub

    Private Sub PerditesoStatusin()
        Dim ngjyra As Color = lblFTI.ForeColor
        Dim hex As String = $"#{ngjyra.R:X2}{ngjyra.G:X2}{ngjyra.B:X2}"
        lblStatusi.Text = $"X: {lblFTI.Left} | Y: {lblFTI.Top} | Ngjyra: {hex}"
    End Sub

    Private Sub BtnLevizX_Click(sender As Object, e As EventArgs) Handles btnLevizX.Click
        Dim hapi As Integer = Decimal.ToInt32(nudHapi.Value)
        Dim pozicioniRi As Point = LlogaritPozicionin(lblFTI.Location, hapi * _drejtimX, 0)
        lblFTI.Location = pozicioniRi
        NdryshoNgjyren()
        PerditesoStatusin()
    End Sub

    Private Sub BtnLevizY_Click(sender As Object, e As EventArgs) Handles btnLevizY.Click
        Dim hapi As Integer = Decimal.ToInt32(nudHapi.Value)
        Dim pozicioniRi As Point = LlogaritPozicionin(lblFTI.Location, 0, hapi * _drejtimY)
        lblFTI.Location = pozicioniRi
        NdryshoNgjyren()
        PerditesoStatusin()
    End Sub

    Private Sub BtnRivendos_Click(sender As Object, e As EventArgs) Handles btnRivendos.Click
        timerLevizje.Stop()
        VendosNeQender()
        _drejtimX = 1
        _drejtimY = 1
        NdryshoNgjyren()
        PerditesoStatusin()
    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        VendosNeQender()
        PerditesoStatusin()
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Dim hapi As Integer = Decimal.ToInt32(nudHapi.Value)
        Dim x As Integer = lblFTI.Left
        Dim y As Integer = lblFTI.Top
        Select Case e.KeyCode
            Case Keys.Right
                x += hapi
            Case Keys.Left
                x -= hapi
            Case Keys.Down
                y += hapi
            Case Keys.Up
                y -= hapi
            Case Else
                Return
        End Select

        Dim maxX As Integer = Me.ClientSize.Width - lblFTI.Width
        Dim maxY As Integer = Me.ClientSize.Height - lblFTI.Height
        x = Math.Clamp(x, 0, maxX)
        y = Math.Clamp(y, 0, maxY)
        lblFTI.Location = New Point(x, y)
        NdryshoNgjyren()
        PerditesoStatusin()
        e.Handled = True
    End Sub

    Private Sub BtnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        timerLevizje.Start()
    End Sub

    Private Sub BtnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        timerLevizje.Stop()
    End Sub

    Private Sub TimerLevizje_Tick(sender As Object, e As EventArgs) Handles timerLevizje.Tick
        Dim hapi As Integer = Decimal.ToInt32(nudHapi.Value)
        lblFTI.Location = LlogaritPozicionin(lblFTI.Location, hapi * _drejtimX, hapi * _drejtimY)
        NdryshoNgjyren()
        PerditesoStatusin()
    End Sub
End Class
