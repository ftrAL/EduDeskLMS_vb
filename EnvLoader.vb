Imports System.IO
Imports System.Text

Module EnvLoader

    Private env As New Dictionary(Of String, String)

    Public Sub LoadEnv()

        Try

            env.Clear()

            Dim filePath As String = System.IO.Path.Combine(Application.StartupPath, ".env")

            If Not File.Exists(filePath) Then
                MessageBox.Show("File .env tidak ada!")
                Exit Sub
            End If

            Dim lines = File.ReadAllLines(filePath, Encoding.UTF8)

            For Each line In lines

                Dim l = line.Trim()

                If l = "" Or l.StartsWith("#") Then Continue For

                If l.Contains("=") Then

                    Dim data = l.Split(New Char() {"="c}, 2)

                    env(data(0).Trim()) = data(1).Trim()

                End If

            Next

        Catch ex As Exception
            MessageBox.Show("ERROR LoadEnv: " & ex.Message)
        End Try

    End Sub



    Public Function GetEnv(key As String) As String

        If env.ContainsKey(key) Then
            Return env(key)
        End If

        Return ""

    End Function

End Module
