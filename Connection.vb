Imports MySql.Data.MySqlClient

Module Koneksi

    Public conn As MySqlConnection

    Public Function ConnectionDB() As Boolean

        Try

            EnvLoader.LoadEnv()

            Dim server = EnvLoader.GetEnv("DB_SERVER")
            Dim user = EnvLoader.GetEnv("DB_USER")
            Dim pass = EnvLoader.GetEnv("DB_PASS")
            Dim db = EnvLoader.GetEnv("DB_NAME")

            Dim str = $"server={server};user={user};password={pass};database={db};"

            conn = New MySqlConnection(str)
            conn.Open()

            Return True

        Catch ex As Exception

            MessageBox.Show("DB ERROR: " & ex.Message)
            Return False

        End Try

    End Function
End Module