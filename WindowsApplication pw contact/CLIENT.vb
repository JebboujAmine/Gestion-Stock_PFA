Imports System.Data.OleDb
Public Class CLIENT
    Dim db As New OleDbConnection
    Dim tab As New OleDbCommand
    Dim fiche As OleDbDataReader
    Dim GENRE As String
    Dim trouve As Boolean = False

    Sub CONNETCER()
        db.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=stock.mdb"
        db.Open()
    End Sub

    Sub ACTUALISE()
        Call CONNETCER()
        tab = db.CreateCommand
        DataGridView1.Rows.Clear()
        tab.CommandText = "select* from CLIENT"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1), fiche(2), fiche(3), fiche(4), fiche(5), fiche(6))
        End While
        db.Close()


    End Sub

    Private Sub RECHERCHER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECHERCHER.Click
        Call CONNETCER()
        If IDCL.Text <> "" Then
            tab = db.CreateCommand
            tab.CommandText = "Select* from CLIENT where IDCL='" & IDCL.Text & "'"
            fiche = tab.ExecuteReader
            While fiche.Read = True
                trouve = True
                IDCL.Text = fiche(0)
                NP.Text = fiche(1)
                GR.Text = fiche(2)
                AD.Text = fiche(3)
                P.Text = fiche(4)
                V.Text = fiche(5)
                T.Text = fiche(6)

            End While
            If trouve = False Then
                MsgBox("CE CLIENT EST INTROUVABLE!!!.")
            End If
        Else
            MsgBox("TU DOIS SAISIR L'IDENTIFANT DE CORRECTE!!!.")
        End If
        db.Close()
    End Sub

    Private Sub ENREGISTRER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENREGISTRER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        tab.CommandText = "insert into CLIENT values('" & IDCL.Text & "','" & NP.Text & "','" & GR.Text & "','" & AD.Text & "','" & P.Text & "','" & V.Text & "','" & T.Text & "')"
        tab.ExecuteNonQuery()
        MsgBox(" CLIEN BIEN AJOUTER!!!.")
        db.Close()
        ACTUALISE()
    End Sub


    Private Sub MODIFIER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MODIFIER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        If IDCL.Text <> "" Then
            tab.CommandText = "update CLIENT set IDCL='" & IDCL.Text & "',NP='" & NP.Text & "',GENRE='" & GR.Text & "',AD='" & AD.Text & "',P='" & P.Text & "',V='" & V.Text & "',T='" & T.Text & "' WHERE IDCL= '" & IDCL.Text & "'"
            tab.ExecuteNonQuery()
            MsgBox("CLIENT BIEN MODIFIER!!!.")
        Else
            MsgBox("VERIFIER L'IDENTIFANT QUE VOUS AVEZ SAISI!!!.")
        End If
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub NOUVEAU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOUVEAU.Click
        IDCL.Clear()
        NP.Clear()
        AD.Clear()
        GR.Items.Clear()
        P.Clear()
        V.CLEAR()
        T.CLEAR()
    End Sub

    Private Sub SUPPRIMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUPPRIMER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        tab.CommandText = "DELETE *FROM CLIENT WHERE IDCL='" & IDCL.Text & "'"
        tab.ExecuteNonQuery()
        MsgBox("CLIENT BIEN SUPRIMER!!.")

        db.Close()
    End Sub

    Private Sub FERMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FERMER.Click
        Me.Close()
    End Sub

    Private Sub ACTUALISER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ACTUALISER.Click
        ACTUALISE()
    End Sub


End Class