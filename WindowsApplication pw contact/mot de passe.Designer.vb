<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mot_de_passe
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Button2 = New System.Windows.Forms.Button
        Me.PW = New System.Windows.Forms.TextBox
        Me.LG = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Button1 = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(138, 221)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(243, 45)
        Me.Button2.TabIndex = 0
        Me.Button2.Text = "FERMER"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'PW
        '
        Me.PW.Location = New System.Drawing.Point(149, 102)
        Me.PW.Name = "PW"
        Me.PW.Size = New System.Drawing.Size(235, 20)
        Me.PW.TabIndex = 11
        '
        'LG
        '
        Me.LG.Location = New System.Drawing.Point(146, 54)
        Me.LG.Name = "LG"
        Me.LG.Size = New System.Drawing.Size(235, 20)
        Me.LG.TabIndex = 10
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(73, 13)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "PASS WORD"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(11, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "LOGIN"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(138, 160)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(243, 45)
        Me.Button1.TabIndex = 12
        Me.Button1.Text = "VALIDER"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'mot_de_passe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(475, 291)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.PW)
        Me.Controls.Add(Me.LG)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button2)
        Me.Name = "mot_de_passe"
        Me.Text = "mot_de_passe"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents PW As System.Windows.Forms.TextBox
    Friend WithEvents LG As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
