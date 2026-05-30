Imports System.Data.OleDb
Public Class COMMANDE
    Dim db As New OleDbConnection
    Dim tab As New OleDbCommand
    Dim fiche As OleDbDataReader
    Dim trouve As Boolean = False

    Sub CONNETCER()
        db.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=stock.mdb"
        db.Open()

    End Sub

    Sub CONNECTER()
        Call CONNETCER()
        tab = db.CreateCommand
        DataGridView1.Rows.Clear()
        tab.CommandText = "select* from COMMANDE"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1), fiche(2))
        End While
        db.Close()
    End Sub

    Private Sub ACTUALISER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ACTUALISER.Click
        Call CONNECTER()
    End Sub

    Private Sub RECHERCHER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECHERCHER.Click
        Call CONNETCER()

        If IDC.Text <> "" Then
            trouve = False
            tab = db.CreateCommand
            tab.CommandText = "SELECT * FROM COMMANDE WHERE IDC = '" & IDC.Text
            fiche = tab.ExecuteReader
            While fiche.Read()
                trouve = True
                IDC.Text = fiche(0)
                DateTimePicker1.Text = fiche(1)
                IDCL.Text = fiche(2)
            End While
            fiche.Close()
            If Not trouve Then
                MsgBox("CE COMMANDE EST INTROUVABLE!!!.")
            End If
        Else
            MsgBox("VERIFIER L'IDENTIFIANT QUE VOUS AVEZ SAISI!!!.")
        End If

        db.Close()
    End Sub

    Private Sub ENREGISTRER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENREGISTRER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "INSERT INTO COMMANDE VALUES(" & IDC.Text & ", '" & IDCL.Text & "', #" & DateTimePicker1.Value.ToString("MM/dd/yyyy") & "#)"
        tab.ExecuteNonQuery()
        MsgBox(" COMMANDE BIEN AJOUTER!!!.")
        db.Close()
    End Sub
    Private Sub MODIFIER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MODIFIER.Click

        

        Call CONNETCER()

        tab = db.CreateCommand
        If IDC.Text <> "" Then

            Dim d As Date = Date.Parse(DateTimePicker1.Text)
            Dim dateSQL As String = d.ToString("MM/dd/yyyy")

            tab.CommandText = "update COMMANDE SET IDC=" & IDC.Text & ",IDCL='" & IDCL.Text & "', DATEL=#" & dateSQL & "# WHERE IDC=" & IDC.Text & ""
            tab.ExecuteNonQuery()
            MsgBox("BON LIVRAISON BIEN MODIFIÉ !!!")
        Else
            MsgBox("VERIFIER L'IDENTIFANT QUE VOUS AVEZ SAISI!!!.")
        End If
        db.Close()

        Call CONNECTER()

    End Sub

    Private Sub NOUVEAU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOUVEAU.Click
        IDC.Clear()
        IDCL.Clear()
        IDC.Select()
    End Sub

    Private Sub SUPPRIMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUPPRIMER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "DELETE *FROM COMMANDE WHERE IDC='" & IDC.Text & "'"
        tab.ExecuteNonQuery()
        MsgBox("COMMANDE BIEN SUPRIMER!!.")

        db.Close()
    End Sub

    Private Sub FERMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FERMER.Click
        Me.Close()
    End Sub

End Class