<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FOURNISSEUR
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
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.RECHERCHER = New System.Windows.Forms.Button
        Me.ACTUALISER = New System.Windows.Forms.Button
        Me.FERMER = New System.Windows.Forms.Button
        Me.SUPPRIMER = New System.Windows.Forms.Button
        Me.MODIFIER = New System.Windows.Forms.Button
        Me.NOUVEAU = New System.Windows.Forms.Button
        Me.ENREGISTRER = New System.Windows.Forms.Button
        Me.TEL = New System.Windows.Forms.TextBox
        Me.AD = New System.Windows.Forms.TextBox
        Me.NP = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.IDF = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4})
        Me.DataGridView1.Location = New System.Drawing.Point(12, 239)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(444, 128)
        Me.DataGridView1.TabIndex = 68
        '
        'Column1
        '
        Me.Column1.HeaderText = "ID-FOURNISSEUR"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "NOM ET PRENOM"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.HeaderText = "ADRESSE"
        Me.Column3.Name = "Column3"
        '
        'Column4
        '
        Me.Column4.HeaderText = "TELEPHONE"
        Me.Column4.Name = "Column4"
        '
        'RECHERCHER
        '
        Me.RECHERCHER.Location = New System.Drawing.Point(467, 85)
        Me.RECHERCHER.Name = "RECHERCHER"
        Me.RECHERCHER.Size = New System.Drawing.Size(99, 33)
        Me.RECHERCHER.TabIndex = 67
        Me.RECHERCHER.Text = "RECHERCHER"
        Me.RECHERCHER.UseVisualStyleBackColor = True
        '
        'ACTUALISER
        '
        Me.ACTUALISER.Location = New System.Drawing.Point(467, 37)
        Me.ACTUALISER.Name = "ACTUALISER"
        Me.ACTUALISER.Size = New System.Drawing.Size(99, 33)
        Me.ACTUALISER.TabIndex = 66
        Me.ACTUALISER.Text = "ACTUALISSER"
        Me.ACTUALISER.UseVisualStyleBackColor = True
        '
        'FERMER
        '
        Me.FERMER.Location = New System.Drawing.Point(467, 347)
        Me.FERMER.Name = "FERMER"
        Me.FERMER.Size = New System.Drawing.Size(99, 33)
        Me.FERMER.TabIndex = 65
        Me.FERMER.Text = "FERMER"
        Me.FERMER.UseVisualStyleBackColor = True
        '
        'SUPPRIMER
        '
        Me.SUPPRIMER.Location = New System.Drawing.Point(467, 296)
        Me.SUPPRIMER.Name = "SUPPRIMER"
        Me.SUPPRIMER.Size = New System.Drawing.Size(99, 33)
        Me.SUPPRIMER.TabIndex = 64
        Me.SUPPRIMER.Text = "SUPPRIMER"
        Me.SUPPRIMER.UseVisualStyleBackColor = True
        '
        'MODIFIER
        '
        Me.MODIFIER.Location = New System.Drawing.Point(467, 188)
        Me.MODIFIER.Name = "MODIFIER"
        Me.MODIFIER.Size = New System.Drawing.Size(99, 33)
        Me.MODIFIER.TabIndex = 63
        Me.MODIFIER.Text = "MODIFIER"
        Me.MODIFIER.UseVisualStyleBackColor = True
        '
        'NOUVEAU
        '
        Me.NOUVEAU.Location = New System.Drawing.Point(467, 239)
        Me.NOUVEAU.Name = "NOUVEAU"
        Me.NOUVEAU.Size = New System.Drawing.Size(99, 33)
        Me.NOUVEAU.TabIndex = 62
        Me.NOUVEAU.Text = "NOUVEAU"
        Me.NOUVEAU.UseVisualStyleBackColor = True
        '
        'ENREGISTRER
        '
        Me.ENREGISTRER.Location = New System.Drawing.Point(467, 137)
        Me.ENREGISTRER.Name = "ENREGISTRER"
        Me.ENREGISTRER.Size = New System.Drawing.Size(99, 33)
        Me.ENREGISTRER.TabIndex = 61
        Me.ENREGISTRER.Text = "ENREGISTRER"
        Me.ENREGISTRER.UseVisualStyleBackColor = True
        '
        'TEL
        '
        Me.TEL.Location = New System.Drawing.Point(156, 188)
        Me.TEL.Name = "TEL"
        Me.TEL.Size = New System.Drawing.Size(235, 20)
        Me.TEL.TabIndex = 60
        '
        'AD
        '
        Me.AD.Location = New System.Drawing.Point(156, 137)
        Me.AD.Name = "AD"
        Me.AD.Size = New System.Drawing.Size(235, 20)
        Me.AD.TabIndex = 59
        '
        'NP
        '
        Me.NP.Location = New System.Drawing.Point(156, 85)
        Me.NP.Name = "NP"
        Me.NP.Size = New System.Drawing.Size(235, 20)
        Me.NP.TabIndex = 58
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(21, 188)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 13)
        Me.Label4.TabIndex = 57
        Me.Label4.Text = "TELEPHONE"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(21, 144)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = "ADRESSE"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(21, 92)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 13)
        Me.Label1.TabIndex = 55
        Me.Label1.Text = "NOM ET PRENOM"
        '
        'IDF
        '
        Me.IDF.Location = New System.Drawing.Point(156, 37)
        Me.IDF.Name = "IDF"
        Me.IDF.Size = New System.Drawing.Size(235, 20)
        Me.IDF.TabIndex = 70
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(21, 44)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(117, 13)
        Me.Label3.TabIndex = 69
        Me.Label3.Text = "ID DE FOURNISSEUR"
        '
        'FOURNISSEUR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(582, 416)
        Me.Controls.Add(Me.IDF)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.RECHERCHER)
        Me.Controls.Add(Me.ACTUALISER)
        Me.Controls.Add(Me.FERMER)
        Me.Controls.Add(Me.SUPPRIMER)
        Me.Controls.Add(Me.MODIFIER)
        Me.Controls.Add(Me.NOUVEAU)
        Me.Controls.Add(Me.ENREGISTRER)
        Me.Controls.Add(Me.TEL)
        Me.Controls.Add(Me.AD)
        Me.Controls.Add(Me.NP)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FOURNISSEUR"
        Me.Text = "FOURNISSEUR"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents RECHERCHER As System.Windows.Forms.Button
    Friend WithEvents ACTUALISER As System.Windows.Forms.Button
    Friend WithEvents FERMER As System.Windows.Forms.Button
    Friend WithEvents SUPPRIMER As System.Windows.Forms.Button
    Friend WithEvents MODIFIER As System.Windows.Forms.Button
    Friend WithEvents NOUVEAU As System.Windows.Forms.Button
    Friend WithEvents ENREGISTRER As System.Windows.Forms.Button
    Friend WithEvents TEL As System.Windows.Forms.TextBox
    Friend WithEvents AD As System.Windows.Forms.TextBox
    Friend WithEvents NP As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents IDF As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
