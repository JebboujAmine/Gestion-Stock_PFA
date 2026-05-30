Imports System.Data.OleDb
Public Class FOURNISSEUR
    Dim db As New OleDbConnection
    Dim tab As New OleDbCommand
    Dim fiche As OleDbDataReader
    Dim trouve As Boolean = False

    Sub CONNETCER()
        db.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=stock.mdb"
        db.Open()
    End Sub

    Sub ACTUALISE()
        Call CONNETCER()
        tab = db.CreateCommand
        DataGridView1.Rows.Clear()
        tab.CommandText = "select* from FOURNISSEUR"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1), fiche(2), fiche(3))
        End While
        db.Close()
    End Sub

    Private Sub ENREGISTRER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENREGISTRER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "insert into FOURNISSEUR values('" & IDF.Text & "','" & NP.Text & "','" & AD.Text & "','" & TEL.Text & "')"
        tab.ExecuteNonQuery()
        MsgBox("FOURNISSEUR BIEN AJOUTER!!.")

        db.Close()
    End Sub
 
    Private Sub SUPPRIMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUPPRIMER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        tab.CommandText = "DELETE *FROM FOURNISSEUR WHERE IDF='" & IDF.Text & "'"
        tab.ExecuteNonQuery()
        MsgBox(" FOURNISSEUR BIEN SUPRIME!!.")
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub FERMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FERMER.Click
        Me.Close()
    End Sub

    Private Sub NOUVEAU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOUVEAU.Click
        IDF.Clear()
        NP.Clear()
        AD.Clear()
        TEL.Clear()
        IDF.Select()
    End Sub

    Private Sub MODIFIER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MODIFIER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        If IDF.Text <> "" Then
            tab.CommandText = "update FOURNISSEUR set IDF='" & IDF.Text & "',NP='" & NP.Text & "',ADRESSE='" & AD.Text & "' WHERE IDF='" & IDF.Text & "'"
            tab.ExecuteNonQuery()
            MsgBox("FOURNISSEUR BIEN MODIFIER!!!.")
        Else
            MsgBox("VERIFIER L'IDENTIFANT QUE VOUS AVEZ SAISI!!!.")
        End If
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub ACTUALISER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ACTUALISER.Click
        ACTUALISE()
    End Sub
   
    Private Sub RECHERCHR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECHERCHER.Click

        Call CONNETCER()
        If IDF.Text <> "" Then
            tab = db.CreateCommand
            tab.CommandText = "Select* from FOURNISSEUR where IDF='" & IDF.Text & "'"
            fiche = tab.ExecuteReader
            While fiche.Read = True
                trouve = True
                IDF.Text = fiche(0)
                NP.Text = fiche(1)
                AD.Text = fiche(2)
                TEL.Text = fiche(3)
            End While
            If trouve = False Then
                MsgBox("CE FOURNISSEUR N'EXISTE PAS!!!.")
            End If
        Else
            MsgBox("TU DOIS SAISIR L'IDENTIFANT CORRECTE!!!.")
        End If
        db.Close()
    End Sub
End Class