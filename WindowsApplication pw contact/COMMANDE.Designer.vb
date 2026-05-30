<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class COMMANDE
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
        Me.IDCL = New System.Windows.Forms.TextBox
        Me.IDC = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.RECHERCHER = New System.Windows.Forms.Button
        Me.ACTUALISER = New System.Windows.Forms.Button
        Me.FERMER = New System.Windows.Forms.Button
        Me.SUPPRIMER = New System.Windows.Forms.Button
        Me.MODIFIER = New System.Windows.Forms.Button
        Me.NOUVEAU = New System.Windows.Forms.Button
        Me.ENREGISTRER = New System.Windows.Forms.Button
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IDCL
        '
        Me.IDCL.Location = New System.Drawing.Point(166, 136)
        Me.IDCL.Name = "IDCL"
        Me.IDCL.Size = New System.Drawing.Size(235, 20)
        Me.IDCL.TabIndex = 60
        '
        'IDC
        '
        Me.IDC.Location = New System.Drawing.Point(166, 29)
        Me.IDC.Name = "IDC"
        Me.IDC.Size = New System.Drawing.Size(235, 20)
        Me.IDC.TabIndex = 58
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 139)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(130, 13)
        Me.Label4.TabIndex = 57
        Me.Label4.Text = "IDENTIFANT DE CLIENT"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 13)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = "DATE DE COMMANDE"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(155, 13)
        Me.Label1.TabIndex = 55
        Me.Label1.Text = "IDENTIFANT DE COMMANDE"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3})
        Me.DataGridView1.Location = New System.Drawing.Point(57, 186)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(344, 182)
        Me.DataGridView1.TabIndex = 68
        '
        'Column1
        '
        Me.Column1.HeaderText = "ID-COMMANDE"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "ID-CLIENT"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.HeaderText = "DATE-COMMANDE"
        Me.Column3.Name = "Column3"
        '
        'RECHERCHER
        '
        Me.RECHERCHER.Location = New System.Drawing.Point(486, 77)
        Me.RECHERCHER.Name = "RECHERCHER"
        Me.RECHERCHER.Size = New System.Drawing.Size(99, 33)
        Me.RECHERCHER.TabIndex = 77
        Me.RECHERCHER.Text = "RECHERCHER"
        Me.RECHERCHER.UseVisualStyleBackColor = True
        '
        'ACTUALISER
        '
        Me.ACTUALISER.Location = New System.Drawing.Point(486, 29)
        Me.ACTUALISER.Name = "ACTUALISER"
        Me.ACTUALISER.Size = New System.Drawing.Size(99, 33)
        Me.ACTUALISER.TabIndex = 76
        Me.ACTUALISER.Text = "ACTUALISSER"
        Me.ACTUALISER.UseVisualStyleBackColor = True
        '
        'FERMER
        '
        Me.FERMER.Location = New System.Drawing.Point(486, 339)
        Me.FERMER.Name = "FERMER"
        Me.FERMER.Size = New System.Drawing.Size(99, 33)
        Me.FERMER.TabIndex = 75
        Me.FERMER.Text = "FERMER"
        Me.FERMER.UseVisualStyleBackColor = True
        '
        'SUPPRIMER
        '
        Me.SUPPRIMER.Location = New System.Drawing.Point(486, 288)
        Me.SUPPRIMER.Name = "SUPPRIMER"
        Me.SUPPRIMER.Size = New System.Drawing.Size(99, 33)
        Me.SUPPRIMER.TabIndex = 74
        Me.SUPPRIMER.Text = "SUPPRIMER"
        Me.SUPPRIMER.UseVisualStyleBackColor = True
        '
        'MODIFIER
        '
        Me.MODIFIER.Location = New System.Drawing.Point(486, 180)
        Me.MODIFIER.Name = "MODIFIER"
        Me.MODIFIER.Size = New System.Drawing.Size(99, 33)
        Me.MODIFIER.TabIndex = 73
        Me.MODIFIER.Text = "MODIFIER"
        Me.MODIFIER.UseVisualStyleBackColor = True
        '
        'NOUVEAU
        '
        Me.NOUVEAU.Location = New System.Drawing.Point(486, 231)
        Me.NOUVEAU.Name = "NOUVEAU"
        Me.NOUVEAU.Size = New System.Drawing.Size(99, 33)
        Me.NOUVEAU.TabIndex = 72
        Me.NOUVEAU.Text = "NOUVEAU"
        Me.NOUVEAU.UseVisualStyleBackColor = True
        '
        'ENREGISTRER
        '
        Me.ENREGISTRER.Location = New System.Drawing.Point(486, 129)
        Me.ENREGISTRER.Name = "ENREGISTRER"
        Me.ENREGISTRER.Size = New System.Drawing.Size(99, 33)
        Me.ENREGISTRER.TabIndex = 71
        Me.ENREGISTRER.Text = "ENREGISTRER"
        Me.ENREGISTRER.UseVisualStyleBackColor = True
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Location = New System.Drawing.Point(169, 88)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(231, 20)
        Me.DateTimePicker1.TabIndex = 78
        '
        'COMMANDE
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 391)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.RECHERCHER)
        Me.Controls.Add(Me.ACTUALISER)
        Me.Controls.Add(Me.FERMER)
        Me.Controls.Add(Me.SUPPRIMER)
        Me.Controls.Add(Me.MODIFIER)
        Me.Controls.Add(Me.NOUVEAU)
        Me.Controls.Add(Me.ENREGISTRER)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.IDCL)
        Me.Controls.Add(Me.IDC)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "COMMANDE"
        Me.Text = "COMMANDE"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents IDCL As System.Windows.Forms.TextBox
    Friend WithEvents IDC As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents RECHERCHER As System.Windows.Forms.Button
    Friend WithEvents ACTUALISER As System.Windows.Forms.Button
    Friend WithEvents FERMER As System.Windows.Forms.Button
    Friend WithEvents SUPPRIMER As System.Windows.Forms.Button
    Friend WithEvents MODIFIER As System.Windows.Forms.Button
    Friend WithEvents NOUVEAU As System.Windows.Forms.Button
    Friend WithEvents ENREGISTRER As System.Windows.Forms.Button
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
