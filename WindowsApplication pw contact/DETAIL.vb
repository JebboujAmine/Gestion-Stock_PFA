Imports System.Data.OleDb
Public Class DETAIL
    Dim db As New OleDbConnection
    Dim tab As New OleDbCommand
    Dim fiche As OleDbDataReader
    Dim trouve As Boolean = False

    Sub CONNETCER()
        db.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=stock.mdb"
        db.Open()
        MsgBox("ok")
    End Sub
    Sub ACTUALISE()
        Call CONNETCER()
        tab = db.CreateCommand
        DataGridView1.Rows.Clear()
        tab.CommandText = "select* from DETAIL"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1), fiche(2), fiche(3))
        End While
        db.Close()


    End Sub

    Private Sub ACTUALISER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ACTUALISER.Click
        Call ACTUALISE()
    End Sub

    Private Sub RECHERCHER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECHERCHER.Click
        Call CONNETCER()
        If IDC.Text <> "" And IDP.Text <> "" Then
            tab = db.CreateCommand
            tab.CommandText = "Select* from DETAIL"
            fiche = tab.ExecuteReader
            While fiche.Read = True
                If fiche(0) = IDC.Text And fiche(1) = IDP.Text Then
                    trouve = True
                    IDC.Text = fiche(0)
                    IDP.Text = fiche(1)
                    QTEC.Text = fiche(2)
                    P.Text = fiche(3)
                End If
            End While
            If trouve = False Then
                MsgBox("CES DETAILS DE COMMANDE EST INTROUVABLE!!!.")
            End If
        Else
            MsgBox("la saisie de IDC et IDP obligatoire!!.")
        End If
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub ENREGISTRER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENREGISTRER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "INSERT INTO DETAIL values('" & IDC.Text & "','" & IDP.Text & "'," & QTEC.Text & "," & P.Text & ")"
        tab.ExecuteNonQuery()
        MsgBox(" LES DETAILS DE COMMANDE BIEN AJOUTER!!!.")
        db.Close()
        ACTUALISE()

    End Sub

    Private Sub MODIFIER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MODIFIER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        If IDP.Text <> "" Then
            tab.CommandText = "update DETAIL set IDC=" & IDC.Text & ",IDP=" & IDP.Text & ",QTEC=" & QTEC.Text & ",PRIX=" & P.Text & " WHERE IDC=" & IDC.Text
            tab.ExecuteNonQuery()
            MsgBox("DETAIL DE COMMANDE BIEN MODIFIER!!!.")
        Else
            MsgBox("VERIFIER L'IDENTIFANT QUE VOUS AVEZ SAISI!!!.")
        End If
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub SUPPRIMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUPPRIMER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "DELETE *FROM DETAIL WHERE IDC=" & IDC.Text
        tab.ExecuteNonQuery()
        MsgBox("LES DETAILS DE COMMANDE BIEN SUPRIME!!.")
        db.Close()
        ACTUALISE()
    End Sub

    Private Sub NOUVEAU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOUVEAU.Click
        IDC.Clear()
        IDP.Clear()
        QTEC.Clear()
        P.Clear()
        IDC.Select()
    End Sub

    Private Sub FERMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FERMER.Click
        Me.Close()
    End Sub

    Private Sub IDC_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IDC.TextChanged

    End Sub
End Class