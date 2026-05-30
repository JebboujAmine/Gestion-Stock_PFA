Imports System.Data.OleDb
Public Class PRODUIT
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
        tab.CommandText = "select* from PRODUIT"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1), fiche(2))
        End While
        db.Close()


    End Sub

    Private Sub ENREGISTRER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENREGISTRER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "insert into PRODUIT values(" & IDP.Text & ",'" & N.Text & "','" & S.Text & "')"
        tab.ExecuteNonQuery()
        MsgBox("PRODUIT BIENT AJOUTER!!.")

        db.Close()
        ACTUALISE()
    End Sub

    
    Private Sub SUPPRIMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUPPRIMER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        tab.CommandText = "DELETE *FROM PRODUIT WHERE IDP=" & IDP.Text
        tab.ExecuteNonQuery()
        MsgBox("PRODUIT BIEN SUPRIME!!.")

        db.Close()
        ACTUALISE()
    End Sub

    Private Sub FERMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FERMER.Click
        Me.Close()
    End Sub

    Private Sub NOUVEAU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOUVEAU.Click
        IDP.Clear()
        N.Clear()
        S.Clear()
    End Sub

    Private Sub RECHERCHER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECHERCHER.Click, RECHERCHER.Click
        Call CONNETCER()

        If IDP.Text <> "" Then
            tab = db.CreateCommand
            tab.CommandText = "Select* from PRODUIT where IDP=" & IDP.Text & ""
            fiche = tab.ExecuteReader
            While fiche.Read = True
                trouve = True
                IDP.Text = fiche(0)
                N.Text = fiche(1)
                S.Text = fiche(2)
            End While
            If trouve = False Then
                MsgBox("CE PRODUIT EST INTROUVABLE!!!.")
            End If
        Else
            MsgBox("TU DOIS SAISIR L'IDENTIFANT DE PRODUIT!!!.")
        End If
        db.Close()

    End Sub

    Private Sub MODIFIER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MODIFIER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        If IDP.Text <> "" Then
            tab.CommandText = "update produit set IDP=" & IDP.Text & ",DESIGNATION='" & N.Text & "',STOCK='" & S.Text & "' WHERE IDP=" & IDP.Text & ""
            tab.ExecuteNonQuery()
            MsgBox("PRODUIT BIEN MODIFIER!!!.")
        ELSE 
            MsgBox("VERIFIER L'IDENTIFANT QUE VOUS AVEZ SAISI!!!.")
        End If
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub ACTUALISER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ACTUALISER.Click
        ACTUALISE()
    End Sub
End Class