Imports System.Data.OleDb
Public Class FOURNIR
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
        tab.CommandText = "select* from FOURNIR"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1))
        End While
        db.Close()


    End Sub

    Private Sub ENREGISTRER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENREGISTRER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "insert into FOURNIR values(" & IDP.Text & ",'" & IDF.Text & "')"
        tab.ExecuteNonQuery()
        MsgBox("FOURNISSEUR BIENT AJOUTER!!.")

        db.Close()
        ACTUALISE()
    End Sub


    Private Sub SUPPRIMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUPPRIMER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        tab.CommandText = "DELETE *FROM FOURNIR WHERE IDP=" & IDP.Text
        tab.ExecuteNonQuery()
        MsgBox(" FOURNISSEUR BIEN SUPRIME!!.")

        db.Close()
        ACTUALISE()
    End Sub

    Private Sub FERMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FERMER.Click
        Me.Close()
    End Sub

    Private Sub NOUVEAU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOUVEAU.Click
        IDP.Clear()
        IDF.Clear()
        IDP.Select()
    End Sub

    Private Sub RECHERCHER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECHERCHER.Click, RECHERCHER.Click
        Call CONNETCER()

        If IDP.Text <> "" Then
            tab = db.CreateCommand
            tab.CommandText = "Select* from FOURNIR where IDP=" & IDP.Text & ""
            fiche = tab.ExecuteReader
            While fiche.Read = True
                trouve = True
                IDP.Text = fiche(0)
                IDF.Text = fiche(1)
            End While
            If trouve = False Then
                MsgBox("CE PRODUIT EST PAS FOURNIT!!!.")
            End If
        Else
            MsgBox("VERIFIER L'IDENTIFANT QUE VOUS AVEZ SAISI!!!.")
        End If
        db.Close()
        ACTUALISE()

    End Sub

    Private Sub MODIFIER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MODIFIER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        If IDP.Text <> "" Then
            tab.CommandText = "update FOURNIR set IDP= " & IDP.Text & ",IDF= '" & IDF.Text & "' WHERE IDP= " & IDP.Text & ""
            tab.ExecuteNonQuery()
            MsgBox("PRODUIT FOURNIT BIEN MODIFIER!!!.")
        Else
            MsgBox("VERIFIER L'IDENTIFANT QUE VOUS AVEZ SAISI!!!.")
        End If
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub ACTUALISER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ACTUALISER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        DataGridView1.Rows.Clear()
        tab.CommandText = "select* from FOURNIR"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1))
        End While
        db.Close()
    End Sub
End Class
