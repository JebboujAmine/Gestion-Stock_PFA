<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PRODUIT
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
        Me.ACTUALISER = New System.Windows.Forms.Button
        Me.FERMER = New System.Windows.Forms.Button
        Me.SUPPRIMER = New System.Windows.Forms.Button
        Me.MODIFIER = New System.Windows.Forms.Button
        Me.NOUVEAU = New System.Windows.Forms.Button
        Me.ENREGISTRER = New System.Windows.Forms.Button
        Me.S = New System.Windows.Forms.TextBox
        Me.N = New System.Windows.Forms.TextBox
        Me.IDP = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.RECHERCHER = New System.Windows.Forms.Button
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ACTUALISER
        '
        Me.ACTUALISER.Location = New System.Drawing.Point(462, 28)
        Me.ACTUALISER.Name = "ACTUALISER"
        Me.ACTUALISER.Size = New System.Drawing.Size(99, 33)
        Me.ACTUALISER.TabIndex = 52
        Me.ACTUALISER.Text = "ACTUALISSER"
        Me.ACTUALISER.UseVisualStyleBackColor = True
        '
        'FERMER
        '
        Me.FERMER.Location = New System.Drawing.Point(462, 338)
        Me.FERMER.Name = "FERMER"
        Me.FERMER.Size = New System.Drawing.Size(99, 33)
        Me.FERMER.TabIndex = 51
        Me.FERMER.Text = "FERMER"
        Me.FERMER.UseVisualStyleBackColor = True
        '
        'SUPPRIMER
        '
        Me.SUPPRIMER.Location = New System.Drawing.Point(462, 287)
        Me.SUPPRIMER.Name = "SUPPRIMER"
        Me.SUPPRIMER.Size = New System.Drawing.Size(99, 33)
        Me.SUPPRIMER.TabIndex = 50
        Me.SUPPRIMER.Text = "SUPPRIMER"
        Me.SUPPRIMER.UseVisualStyleBackColor = True
        '
        'MODIFIER
        '
        Me.MODIFIER.Location = New System.Drawing.Point(462, 179)
        Me.MODIFIER.Name = "MODIFIER"
        Me.MODIFIER.Size = New System.Drawing.Size(99, 33)
        Me.MODIFIER.TabIndex = 49
        Me.MODIFIER.Text = "MODIFIER"
        Me.MODIFIER.UseVisualStyleBackColor = True
        '
        'NOUVEAU
        '
        Me.NOUVEAU.Location = New System.Drawing.Point(462, 230)
        Me.NOUVEAU.Name = "NOUVEAU"
        Me.NOUVEAU.Size = New System.Drawing.Size(99, 33)
        Me.NOUVEAU.TabIndex = 48
        Me.NOUVEAU.Text = "NOUVEAU"
        Me.NOUVEAU.UseVisualStyleBackColor = True
        '
        'ENREGISTRER
        '
        Me.ENREGISTRER.Location = New System.Drawing.Point(462, 128)
        Me.ENREGISTRER.Name = "ENREGISTRER"
        Me.ENREGISTRER.Size = New System.Drawing.Size(99, 33)
        Me.ENREGISTRER.TabIndex = 47
        Me.ENREGISTRER.Text = "ENREGISTRER"
        Me.ENREGISTRER.UseVisualStyleBackColor = True
        '
        'S
        '
        Me.S.Location = New System.Drawing.Point(151, 139)
        Me.S.Name = "S"
        Me.S.Size = New System.Drawing.Size(235, 20)
        Me.S.TabIndex = 44
        '
        'N
        '
        Me.N.Location = New System.Drawing.Point(151, 90)
        Me.N.Name = "N"
        Me.N.Size = New System.Drawing.Size(235, 20)
        Me.N.TabIndex = 42
        '
        'IDP
        '
        Me.IDP.Location = New System.Drawing.Point(151, 32)
        Me.IDP.Name = "IDP"
        Me.IDP.Size = New System.Drawing.Size(235, 20)
        Me.IDP.TabIndex = 41
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(16, 139)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(43, 13)
        Me.Label4.TabIndex = 39
        Me.Label4.Text = "STOCK"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 87)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(32, 13)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "NOM"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 13)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "ID DE PRODUIT"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3})
        Me.DataGridView1.Location = New System.Drawing.Point(12, 193)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(359, 128)
        Me.DataGridView1.TabIndex = 54
        '
        'Column1
        '
        Me.Column1.HeaderText = "ID_PRODUIT"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "NOM"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.HeaderText = "STOCK"
        Me.Column3.Name = "Column3"
        '
        'RECHERCHER
        '
        Me.RECHERCHER.Location = New System.Drawing.Point(462, 76)
        Me.RECHERCHER.Name = "RECHERCHER"
        Me.RECHERCHER.Size = New System.Drawing.Size(99, 33)
        Me.RECHERCHER.TabIndex = 53
        Me.RECHERCHER.Text = "RECHERCHER"
        Me.RECHERCHER.UseVisualStyleBackColor = True
        '
        'PRODUIT
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(591, 380)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.RECHERCHER)
        Me.Controls.Add(Me.ACTUALISER)
        Me.Controls.Add(Me.FERMER)
        Me.Controls.Add(Me.SUPPRIMER)
        Me.Controls.Add(Me.MODIFIER)
        Me.Controls.Add(Me.NOUVEAU)
        Me.Controls.Add(Me.ENREGISTRER)
        Me.Controls.Add(Me.S)
        Me.Controls.Add(Me.N)
        Me.Controls.Add(Me.IDP)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "PRODUIT"
        Me.Text = "PRODUIT"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ACTUALISER As System.Windows.Forms.Button
    Friend WithEvents FERMER As System.Windows.Forms.Button
    Friend WithEvents SUPPRIMER As System.Windows.Forms.Button
    Friend WithEvents MODIFIER As System.Windows.Forms.Button
    Friend WithEvents NOUVEAU As System.Windows.Forms.Button
    Friend WithEvents ENREGISTRER As System.Windows.Forms.Button
    Friend WithEvents S As System.Windows.Forms.TextBox
    Friend WithEvents N As System.Windows.Forms.TextBox
    Friend WithEvents IDP As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RECHERCHER As System.Windows.Forms.Button
End Class
