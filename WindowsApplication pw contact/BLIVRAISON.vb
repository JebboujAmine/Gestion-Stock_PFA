Imports System.Data.OleDb
Public Class BLIVRAISON
    Dim db As New OleDbConnection
    Dim tab As New OleDbCommand
    Dim fiche As OleDbDataReader
    Dim trouve As Boolean


    Sub CONNETCER()
        db.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=stock.mdb"
        db.Open()

    End Sub
    Sub ACTUALISE()
        Call CONNETCER()
        tab = db.CreateCommand
        DataGridView1.Rows.Clear()
        tab.CommandText = "select* from BLIVRAISON"
        fiche = tab.ExecuteReader
        While fiche.Read
            DataGridView1.Rows.Add(fiche(0), fiche(1), fiche(2))
        End While
        db.Close()
    End Sub

    Private Sub ENREGISTRER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENREGISTRER.Click
        Call CONNETCER()
        tab = db.CreateCommand
        tab.CommandText = "INSERT INTO BLIVRAISON VALUES('" & IDB.Text & "', " & IDC.Text & ", #" & DT.Value.ToString("MM/dd/yyyy") & "#)"
        tab.ExecuteNonQuery()
        MsgBox("BON LIVRAISON BIENT AJOUTER!!.")

        db.Close()
    End Sub


    Private Sub SUPPRIMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUPPRIMER.Click
        Call CONNETCER()

        tab = db.CreateCommand
        tab.CommandText = "DELETE *FROM BLIVRAISON WHERE IDB='" & IDB.Text & "'"
        tab.ExecuteNonQuery()
        MsgBox("BON LIVRAISON BIEN SUPRIMER!!.")

        db.Close()
        ACTUALISE()
    End Sub

    Private Sub FERMER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FERMER.Click
        Me.Close()
    End Sub

    Private Sub NOUVEAU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOUVEAU.Click
        IDB.Clear()
        IDC.Clear()
        IDB.Select()

    End Sub

    Private Sub RECHERCHER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECHERCHER.Click, RECHERCHER.Click
        Call CONNETCER()

        If IDB.Text <> "" Then
            trouve = False
            tab = db.CreateCommand
            tab.CommandText = "SELECT * FROM BLIVRAISON WHERE IDB = " & IDB.Text
            fiche = tab.ExecuteReader
            While fiche.Read()
                trouve = True
                IDB.Text = fiche(0)
                IDC.Text = fiche(1)
                DT.Text = fiche(2)
            End While
            fiche.Close()
            If Not trouve Then
                MsgBox("CE BON LIVRAISON EST INTROUVABLE!!!.")
            End If
        Else
            MsgBox("LIDENTIFANT QUE VOUS AVEZ SAISI EST INCORRECT!!!.")
        End If

        db.Close()
    End Sub

   

    Private Sub ACTUALISER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ACTUALISER.Click
        ACTUALISE()
    End Sub

    Private Sub MODIFIER_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MODIFIER.Click
        Call CONNETCER()
        tab = db.CreateCommand()

        If IDB.Text <> "" Then
            Dim d As Date = Date.Parse(DT.Text)
            Dim dateSQL As String = d.ToString("MM/dd/yyyy")

            tab.CommandText = "UPDATE BLIVRAISON SET IDB='" & IDB.Text & "', IDC='" & IDC.Text & "', DATEL=#" & dateSQL & "# WHERE IDB='" & IDB.Text & "'"
            tab.ExecuteNonQuery()
            MsgBox("BON LIVRAISON BIEN MODIFIÉ !!!.")
        Else
            MsgBox("VÉRIFIEZ L'IDENTIFIANT QUE VOUS AVEZ SAISI !!!.")
        End If

        db.Close()
        ACTUALISE()
    End Sub


  
End Class