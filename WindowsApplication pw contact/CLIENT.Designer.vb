<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CLIENT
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
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.IDCL = New System.Windows.Forms.TextBox
        Me.NP = New System.Windows.Forms.TextBox
        Me.AD = New System.Windows.Forms.TextBox
        Me.T = New System.Windows.Forms.TextBox
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.V = New System.Windows.Forms.TextBox
        Me.P = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.RECHERCHER = New System.Windows.Forms.Button
        Me.ACTUALISER = New System.Windows.Forms.Button
        Me.FERMER = New System.Windows.Forms.Button
        Me.SUPPRIMER = New System.Windows.Forms.Button
        Me.MODIFIER = New System.Windows.Forms.Button
        Me.NOUVEAU = New System.Windows.Forms.Button
        Me.ENREGISTRER = New System.Windows.Forms.Button
        Me.GR = New System.Windows.Forms.ComboBox
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(37, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID DE CLIENT"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(40, 80)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(99, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "NOM ET PRENOM"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(37, 183)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "ADRESSE"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(37, 237)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(118, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "NUM DE TELEPHONE"
        '
        'IDCL
        '
        Me.IDCL.Location = New System.Drawing.Point(172, 25)
        Me.IDCL.Name = "IDCL"
        Me.IDCL.Size = New System.Drawing.Size(235, 20)
        Me.IDCL.TabIndex = 5
        '
        'NP
        '
        Me.NP.Location = New System.Drawing.Point(175, 73)
        Me.NP.Name = "NP"
        Me.NP.Size = New System.Drawing.Size(235, 20)
        Me.NP.TabIndex = 7
        '
        'AD
        '
        Me.AD.Location = New System.Drawing.Point(175, 176)
        Me.AD.Name = "AD"
        Me.AD.Size = New System.Drawing.Size(235, 20)
        Me.AD.TabIndex = 8
        '
        'T
        '
        Me.T.Location = New System.Drawing.Point(175, 234)
        Me.T.Name = "T"
        Me.T.Size = New System.Drawing.Size(235, 20)
        Me.T.TabIndex = 9
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToOrderColumns = True
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column7, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6})
        Me.DataGridView1.Location = New System.Drawing.Point(12, 361)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(746, 116)
        Me.DataGridView1.TabIndex = 19
        '
        'Column1
        '
        Me.Column1.HeaderText = "ID-CLIENT"
        Me.Column1.Name = "Column1"
        '
        'Column7
        '
        Me.Column7.HeaderText = "GERE-C"
        Me.Column7.Name = "Column7"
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
        Me.Column4.HeaderText = "N-TELEPHONE"
        Me.Column4.Name = "Column4"
        '
        'Column5
        '
        Me.Column5.HeaderText = "PAYS"
        Me.Column5.Name = "Column5"
        '
        'Column6
        '
        Me.Column6.HeaderText = "VILLE"
        Me.Column6.Name = "Column6"
        '
        'V
        '
        Me.V.Location = New System.Drawing.Point(175, 328)
        Me.V.Name = "V"
        Me.V.Size = New System.Drawing.Size(235, 20)
        Me.V.TabIndex = 23
        '
        'P
        '
        Me.P.Location = New System.Drawing.Point(175, 280)
        Me.P.Name = "P"
        Me.P.Size = New System.Drawing.Size(235, 20)
        Me.P.TabIndex = 22
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(40, 333)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(36, 13)
        Me.Label6.TabIndex = 21
        Me.Label6.Text = "VILLE"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(40, 287)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(35, 13)
        Me.Label7.TabIndex = 20
        Me.Label7.Text = "PAYS"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(40, 132)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "GENRE DE CLIENT"
        '
        'RECHERCHER
        '
        Me.RECHERCHER.Location = New System.Drawing.Point(487, 60)
        Me.RECHERCHER.Name = "RECHERCHER"
        Me.RECHERCHER.Size = New System.Drawing.Size(99, 33)
        Me.RECHERCHER.TabIndex = 84
        Me.RECHERCHER.Text = "RECHERCHER"
        Me.RECHERCHER.UseVisualStyleBackColor = True
        '
        'ACTUALISER
        '
        Me.ACTUALISER.Location = New System.Drawing.Point(487, 12)
        Me.ACTUALISER.Name = "ACTUALISER"
        Me.ACTUALISER.Size = New System.Drawing.Size(99, 33)
        Me.ACTUALISER.TabIndex = 83
        Me.ACTUALISER.Text = "ACTUALISSER"
        Me.ACTUALISER.UseVisualStyleBackColor = True
        '
        'FERMER
        '
        Me.FERMER.Location = New System.Drawing.Point(487, 322)
        Me.FERMER.Name = "FERMER"
        Me.FERMER.Size = New System.Drawing.Size(99, 33)
        Me.FERMER.TabIndex = 82
        Me.FERMER.Text = "FERMER"
        Me.FERMER.UseVisualStyleBackColor = True
        '
        'SUPPRIMER
        '
        Me.SUPPRIMER.Location = New System.Drawing.Point(487, 271)
        Me.SUPPRIMER.Name = "SUPPRIMER"
        Me.SUPPRIMER.Size = New System.Drawing.Size(99, 33)
        Me.SUPPRIMER.TabIndex = 81
        Me.SUPPRIMER.Text = "SUPPRIMER"
        Me.SUPPRIMER.UseVisualStyleBackColor = True
        '
        'MODIFIER
        '
        Me.MODIFIER.Location = New System.Drawing.Point(487, 163)
        Me.MODIFIER.Name = "MODIFIER"
        Me.MODIFIER.Size = New System.Drawing.Size(99, 33)
        Me.MODIFIER.TabIndex = 80
        Me.MODIFIER.Text = "MODIFIER"
        Me.MODIFIER.UseVisualStyleBackColor = True
        '
        'NOUVEAU
        '
        Me.NOUVEAU.Location = New System.Drawing.Point(487, 214)
        Me.NOUVEAU.Name = "NOUVEAU"
        Me.NOUVEAU.Size = New System.Drawing.Size(99, 33)
        Me.NOUVEAU.TabIndex = 79
        Me.NOUVEAU.Text = "NOUVEAU"
        Me.NOUVEAU.UseVisualStyleBackColor = True
        '
        'ENREGISTRER
        '
        Me.ENREGISTRER.Location = New System.Drawing.Point(487, 112)
        Me.ENREGISTRER.Name = "ENREGISTRER"
        Me.ENREGISTRER.Size = New System.Drawing.Size(99, 33)
        Me.ENREGISTRER.TabIndex = 78
        Me.ENREGISTRER.Text = "ENREGISTRER"
        Me.ENREGISTRER.UseVisualStyleBackColor = True
        '
        'GR
        '
        Me.GR.FormattingEnabled = True
        Me.GR.Items.AddRange(New Object() {"HOMME", "FEMME"})
        Me.GR.Location = New System.Drawing.Point(172, 126)
        Me.GR.Name = "GR"
        Me.GR.Size = New System.Drawing.Size(234, 21)
        Me.GR.TabIndex = 85
        '
        'CLIENT
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(790, 504)
        Me.Controls.Add(Me.GR)
        Me.Controls.Add(Me.RECHERCHER)
        Me.Controls.Add(Me.ACTUALISER)
        Me.Controls.Add(Me.FERMER)
        Me.Controls.Add(Me.SUPPRIMER)
        Me.Controls.Add(Me.MODIFIER)
        Me.Controls.Add(Me.NOUVEAU)
        Me.Controls.Add(Me.ENREGISTRER)
        Me.Controls.Add(Me.V)
        Me.Controls.Add(Me.P)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.T)
        Me.Controls.Add(Me.AD)
        Me.Controls.Add(Me.NP)
        Me.Controls.Add(Me.IDCL)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "CLIENT"
        Me.Text = "CLIENT"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents IDCL As System.Windows.Forms.TextBox
    Friend WithEvents NP As System.Windows.Forms.TextBox
    Friend WithEvents AD As System.Windows.Forms.TextBox
    Friend WithEvents T As System.Windows.Forms.TextBox
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents V As System.Windows.Forms.TextBox
    Friend WithEvents P As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RECHERCHER As System.Windows.Forms.Button
    Friend WithEvents ACTUALISER As System.Windows.Forms.Button
    Friend WithEvents FERMER As System.Windows.Forms.Button
    Friend WithEvents SUPPRIMER As System.Windows.Forms.Button
    Friend WithEvents MODIFIER As System.Windows.Forms.Button
    Friend WithEvents NOUVEAU As System.Windows.Forms.Button
    Friend WithEvents ENREGISTRER As System.Windows.Forms.Button
    Friend WithEvents GR As System.Windows.Forms.ComboBox
End Class
