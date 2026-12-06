<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        components = New ComponentModel.Container()
        lblFTI = New Label()
        btnLevizX = New Button()
        btnLevizY = New Button()
        btnRivendos = New Button()
        btnStart = New Button()
        btnStop = New Button()
        nudHapi = New NumericUpDown()
        lblHapi = New Label()
        lblStatusi = New Label()
        timerLevizje = New Timer(components)
        CType(nudHapi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblFTI
        ' 
        lblFTI.AutoSize = True
        lblFTI.Font = New Font("Algerian", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblFTI.Location = New Point(304, 211)
        lblFTI.Name = "lblFTI"
        lblFTI.Size = New Size(49, 26)
        lblFTI.TabIndex = 0
        lblFTI.Text = "FTI"
        ' 
        ' btnLevizX
        ' 
        btnLevizX.BackColor = SystemColors.GradientActiveCaption
        btnLevizX.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnLevizX.Location = New Point(364, 12)
        btnLevizX.Name = "btnLevizX"
        btnLevizX.Size = New Size(86, 36)
        btnLevizX.TabIndex = 1
        btnLevizX.Text = "Lëviz X"
        btnLevizX.UseVisualStyleBackColor = False
        ' 
        ' btnLevizY
        ' 
        btnLevizY.BackColor = SystemColors.GradientInactiveCaption
        btnLevizY.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnLevizY.Location = New Point(466, 12)
        btnLevizY.Name = "btnLevizY"
        btnLevizY.Size = New Size(86, 37)
        btnLevizY.TabIndex = 2
        btnLevizY.Text = "Lëviz Y"
        btnLevizY.UseVisualStyleBackColor = False
        ' 
        ' btnRivendos
        ' 
        btnRivendos.BackColor = Color.Pink
        btnRivendos.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnRivendos.Location = New Point(574, 12)
        btnRivendos.Name = "btnRivendos"
        btnRivendos.Size = New Size(86, 36)
        btnRivendos.TabIndex = 3
        btnRivendos.Text = "Rivendos"
        btnRivendos.UseVisualStyleBackColor = False
        ' 
        ' btnStart
        ' 
        btnStart.BackColor = Color.YellowGreen
        btnStart.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold Or FontStyle.Italic)
        btnStart.Location = New Point(602, 110)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(60, 35)
        btnStart.TabIndex = 4
        btnStart.Text = "Start"
        btnStart.UseVisualStyleBackColor = False
        ' 
        ' btnStop
        ' 
        btnStop.BackColor = Color.Red
        btnStop.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold Or FontStyle.Italic)
        btnStop.Location = New Point(602, 151)
        btnStop.Name = "btnStop"
        btnStop.Size = New Size(60, 35)
        btnStop.TabIndex = 5
        btnStop.Text = "Stop"
        btnStop.UseVisualStyleBackColor = False
        ' 
        ' nudHapi
        ' 
        nudHapi.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        nudHapi.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        nudHapi.Location = New Point(617, 67)
        nudHapi.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        nudHapi.Name = "nudHapi"
        nudHapi.Size = New Size(42, 27)
        nudHapi.TabIndex = 6
        nudHapi.Value = New Decimal(New Integer() {20, 0, 0, 0})
        ' 
        ' lblHapi
        ' 
        lblHapi.AutoSize = True
        lblHapi.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblHapi.Location = New Point(537, 69)
        lblHapi.Name = "lblHapi"
        lblHapi.Size = New Size(74, 20)
        lblHapi.TabIndex = 7
        lblHapi.Text = "Hapi (px):"
        ' 
        ' lblStatusi
        ' 
        lblStatusi.AutoSize = True
        lblStatusi.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStatusi.Location = New Point(429, 417)
        lblStatusi.Name = "lblStatusi"
        lblStatusi.Size = New Size(201, 21)
        lblStatusi.TabIndex = 8
        lblStatusi.Text = "X: 0 | Y: 0 | Ngjyra: #000000"
        ' 
        ' timerLevizje
        ' 
        timerLevizje.Interval = 200
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(684, 461)
        Controls.Add(lblStatusi)
        Controls.Add(lblHapi)
        Controls.Add(nudHapi)
        Controls.Add(btnStop)
        Controls.Add(btnStart)
        Controls.Add(btnRivendos)
        Controls.Add(btnLevizY)
        Controls.Add(btnLevizX)
        Controls.Add(lblFTI)
        KeyPreview = True
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "VB.NET - Levizja e Label-it "
        CType(nudHapi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblFTI As Label
    Friend WithEvents btnLevizX As Button
    Friend WithEvents btnLevizY As Button
    Friend WithEvents btnRivendos As Button
    Friend WithEvents btnStart As Button
    Friend WithEvents btnStop As Button
    Friend WithEvents nudHapi As NumericUpDown
    Friend WithEvents lblHapi As Label
    Friend WithEvents lblStatusi As Label
    Friend WithEvents timerLevizje As Timer

End Class
