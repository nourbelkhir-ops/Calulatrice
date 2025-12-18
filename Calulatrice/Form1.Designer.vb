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
        Label1 = New Label()
        Label2 = New Label()
        btn_plus = New Button()
        btn_moins = New Button()
        btn_egal = New Button()
        btn_reset = New Button()
        txta = New TextBox()
        txtb = New TextBox()
        label3 = New Label()
        lblres = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.Desktop
        Label1.Location = New Point(55, 71)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(26, 31)
        Label1.TabIndex = 0
        Label1.Text = "a"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ActiveCaptionText
        Label2.ImageAlign = ContentAlignment.TopCenter
        Label2.Location = New Point(52, 248)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(28, 31)
        Label2.TabIndex = 1
        Label2.Text = "b"
        ' 
        ' btn_plus
        ' 
        btn_plus.BackColor = SystemColors.Window
        btn_plus.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_plus.ForeColor = Color.Black
        btn_plus.Location = New Point(483, 71)
        btn_plus.Margin = New Padding(4)
        btn_plus.Name = "btn_plus"
        btn_plus.Size = New Size(117, 52)
        btn_plus.TabIndex = 3
        btn_plus.Text = "+"
        btn_plus.UseVisualStyleBackColor = False
        ' 
        ' btn_moins
        ' 
        btn_moins.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btn_moins.ForeColor = Color.Black
        btn_moins.Location = New Point(483, 217)
        btn_moins.Margin = New Padding(4)
        btn_moins.Name = "btn_moins"
        btn_moins.Size = New Size(121, 53)
        btn_moins.TabIndex = 4
        btn_moins.Text = "_"
        btn_moins.UseVisualStyleBackColor = True
        ' 
        ' btn_egal
        ' 
        btn_egal.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_egal.ForeColor = Color.Black
        btn_egal.Location = New Point(483, 398)
        btn_egal.Margin = New Padding(4)
        btn_egal.Name = "btn_egal"
        btn_egal.Size = New Size(121, 58)
        btn_egal.TabIndex = 5
        btn_egal.Text = "="
        btn_egal.UseVisualStyleBackColor = True
        ' 
        ' btn_reset
        ' 
        btn_reset.BackColor = Color.White
        btn_reset.Font = New Font("Segoe UI Black", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btn_reset.ForeColor = Color.Black
        btn_reset.Location = New Point(850, 219)
        btn_reset.Margin = New Padding(4)
        btn_reset.Name = "btn_reset"
        btn_reset.Size = New Size(142, 49)
        btn_reset.TabIndex = 6
        btn_reset.Text = "reset"
        btn_reset.UseVisualStyleBackColor = False
        ' 
        ' txta
        ' 
        txta.BackColor = SystemColors.Window
        txta.ForeColor = SystemColors.MenuText
        txta.Location = New Point(118, 71)
        txta.Margin = New Padding(4)
        txta.Name = "txta"
        txta.Size = New Size(190, 34)
        txta.TabIndex = 7
        ' 
        ' txtb
        ' 
        txtb.Location = New Point(118, 245)
        txtb.Margin = New Padding(4)
        txtb.Name = "txtb"
        txtb.Size = New Size(190, 34)
        txtb.TabIndex = 8
        ' 
        ' label3
        ' 
        label3.AutoSize = True
        label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        label3.ForeColor = SystemColors.ActiveCaptionText
        label3.Location = New Point(52, 417)
        label3.Name = "label3"
        label3.Size = New Size(45, 31)
        label3.TabIndex = 9
        label3.Text = "res"
        ' 
        ' lblres
        ' 
        lblres.Location = New Point(118, 422)
        lblres.Name = "lblres"
        lblres.Size = New Size(175, 34)
        lblres.TabIndex = 10
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(11.0F, 28.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        ClientSize = New Size(1250, 630)
        Controls.Add(lblres)
        Controls.Add(label3)
        Controls.Add(txtb)
        Controls.Add(txta)
        Controls.Add(btn_reset)
        Controls.Add(btn_egal)
        Controls.Add(btn_moins)
        Controls.Add(btn_plus)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ForeColor = SystemColors.ActiveCaption
        Margin = New Padding(4)
        Name = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_plus As Button
    Friend WithEvents btn_moins As Button
    Friend WithEvents btn_egal As Button
    Friend WithEvents btn_reset As Button
    Friend WithEvents txta As TextBox
    Friend WithEvents txtb As TextBox
    Friend WithEvents label3 As Label
    Friend WithEvents lblres As TextBox

End Class
