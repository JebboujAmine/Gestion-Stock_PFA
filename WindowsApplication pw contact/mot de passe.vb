Imports System.Data.OleDb
Public Class mot_de_passe

    Dim db As New OleDbConnection
    
    Sub CONNETCER()
        db.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=stock.mdb"
        db.Open()
        MsgBox("PASSWORD CORRECTE")
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Call CONNETCER()
        Dim tab As OleDb.OleDbCommand
        Dim fiche As OleDb.OleDbDataReader
        Dim trouve As Boolean = False

        tab = db.CreateCommand()
        tab.CommandText = "SELECT * FROM PASSE"
        fiche = tab.ExecuteReader()

        While fiche.Read = True
            If fiche(0) = LG.Text And fiche(1) = PW.Text Then
                trouve = True
            End If
        End While

        If trouve = False Then
            MsgBox("PASSWORD OR LOGIN WAS INCORRECT!!!")
        Else
            MENUP.Show()
        End If
        db.Close()
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub


End Class