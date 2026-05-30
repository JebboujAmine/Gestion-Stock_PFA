<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BLIVRAISON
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
        Me.IDC = New System.Windows.Forms.TextBox
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.IDB = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.RECHERCHER = New System.Windows.Forms.Button
        Me.ACTUALISER = New System.Windows.Forms.Button
        Me.FERMER = New System.Windows.Forms.Button
        Me.SUPPRIMER = New System.Windows.Forms.Button
        Me.MODIFIER = New System.Windows.Forms.Button
        Me.NOUVEAU = New System.Windows.Forms.Button
        Me.ENREGISTRER = New System.Windows.Forms.Button
        Me.DT = New System.Windows.Forms.DateTimePicker
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IDC
        '
        Me.IDC.Location = New System.Drawing.Point(124, 93)
        Me.IDC.Name = "IDC"
        Me.IDC.Size = New System.Drawing.Size(273, 20)
        Me.IDC.TabIndex = 44
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3})
        Me.DataGridView1.Location = New System.Drawing.Point(51, 195)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(346, 99)
        Me.DataGridView1.TabIndex = 43
        '
        'Column1
        '
        Me.Column1.HeaderText = "ID-BLIVRAISON"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "ID-COMMANDE"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.HeaderText = "DATE-LIVRAISON"
        Me.Column3.Name = "Column3"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 144)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(102, 13)
        Me.Label2.TabIndex = 42
        Me.Label2.Text = "DATE-LIVRAISON"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 96)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 13)
        Me.Label1.TabIndex = 41
        Me.Label1.Text = "ID-COMMANDE"
        '
        'IDB
        '
        Me.IDB.Location = New System.Drawing.Point(124, 44)
        Me.IDB.Name = "IDB"
        Me.IDB.Size = New System.Drawing.Size(273, 20)
        Me.IDB.TabIndex = 55
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 48)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 13)
        Me.Label3.TabIndex = 54
        Me.Label3.Text = "ID-BLIVRAISON"
        '
        'RECHERCHER
        '
        Me.RECHERCHER.Location = New System.Drawing.Point(432, 76)
        Me.RECHERCHER.Name = "RECHERCHER"
        Me.RECHERCHER.Size = New System.Drawing.Size(99, 33)
        Me.RECHERCHER.TabIndex = 62
        Me.RECHERCHER.Text = "RECHERCHER"
        Me.RECHERCHER.UseVisualStyleBackColor = True
        '
        'ACTUALISER
        '
        Me.ACTUALISER.Location = New System.Drawing.Point(432, 28)
        Me.ACTUALISER.Name = "ACTUALISER"
        Me.ACTUALISER.Size = New System.Drawing.Size(99, 33)
        Me.ACTUALISER.TabIndex = 61
        Me.ACTUALISER.Text = "ACTUALISSER"
        Me.ACTUALISER.UseVisualStyleBackColor = True
        '
        'FERMER
        '
        Me.FERMER.Location = New System.Drawing.Point(432, 187)
        Me.FERMER.Name = "FERMER"
        Me.FERMER.Size = New System.Drawing.Size(214, 41)
        Me.FERMER.TabIndex = 60
        Me.FERMER.Text = "FERMER"
        Me.FERMER.UseVisualStyleBackColor = True
        '
        'SUPPRIMER
        '
        Me.SUPPRIMER.Location = New System.Drawing.Point(547, 129)
        Me.SUPPRIMER.Name = "SUPPRIMER"
        Me.SUPPRIMER.Size = New System.Drawing.Size(99, 33)
        Me.SUPPRIMER.TabIndex = 59
        Me.SUPPRIMER.Text = "SUPPRIMER"
        Me.SUPPRIMER.UseVisualStyleBackColor = True
        '
        'MODIFIER
        '
        Me.MODIFIER.Location = New System.Drawing.Point(547, 28)
        Me.MODIFIER.Name = "MODIFIER"
        Me.MODIFIER.Size = New System.Drawing.Size(99, 33)
        Me.MODIFIER.TabIndex = 58
        Me.MODIFIER.Text = "MODIFIER"
        Me.MODIFIER.UseVisualStyleBackColor = True
        '
        'NOUVEAU
        '
        Me.NOUVEAU.Location = New System.Drawing.Point(547, 76)
        Me.NOUVEAU.Name = "NOUVEAU"
        Me.NOUVEAU.Size = New System.Drawing.Size(99, 33)
        Me.NOUVEAU.TabIndex = 57
        Me.NOUVEAU.Text = "NOUVEAU"
        Me.NOUVEAU.UseVisualStyleBackColor = True
        '
        'ENREGISTRER
        '
        Me.ENREGISTRER.Location = New System.Drawing.Point(432, 128)
        Me.ENREGISTRER.Name = "ENREGISTRER"
        Me.ENREGISTRER.Size = New System.Drawing.Size(99, 33)
        Me.ENREGISTRER.TabIndex = 56
        Me.ENREGISTRER.Text = "ENREGISTRER"
        Me.ENREGISTRER.UseVisualStyleBackColor = True
        '
        'DT
        '
        Me.DT.CustomFormat = "DD/MM/YYYY"
        Me.DT.Location = New System.Drawing.Point(127, 138)
        Me.DT.Name = "DT"
        Me.DT.ShowUpDown = True
        Me.DT.Size = New System.Drawing.Size(273, 20)
        Me.DT.TabIndex = 63
        Me.DT.Value = New Date(2000, 1, 1, 0, 0, 0, 0)
        '
        'BLIVRAISON
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(673, 342)
        Me.Controls.Add(Me.DT)
        Me.Controls.Add(Me.RECHERCHER)
        Me.Controls.Add(Me.ACTUALISER)
        Me.Controls.Add(Me.FERMER)
        Me.Controls.Add(Me.SUPPRIMER)
        Me.Controls.Add(Me.MODIFIER)
        Me.Controls.Add(Me.NOUVEAU)
        Me.Controls.Add(Me.ENREGISTRER)
        Me.Controls.Add(Me.IDB)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.IDC)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "BLIVRAISON"
        Me.Text = "BLIVRAISON"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents IDC As System.Windows.Forms.TextBox
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IDB As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents RECHERCHER As System.Windows.Forms.Button
    Friend WithEvents ACTUALISER As System.Windows.Forms.Button
    Friend WithEvents FERMER As System.Windows.Forms.Button
    Friend WithEvents SUPPRIMER As System.Windows.Forms.Button
    Friend WithEvents MODIFIER As System.Windows.Forms.Button
    Friend WithEvents NOUVEAU As System.Windows.Forms.Button
    Friend WithEvents ENREGISTRER As System.Windows.Forms.Button
    Friend WithEvents DT As System.Windows.Forms.DateTimePicker
End Class
