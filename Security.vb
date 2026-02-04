Imports System.Security.Cryptography
Imports System.Text

Module Security

    Public Function HashPassword(text As String) As String

        Dim sha = SHA256.Create()
        Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text))

        Dim sb As New StringBuilder()

        For Each b In bytes
            sb.Append(b.ToString("x2"))
        Next

        Return sb.ToString()

    End Function

End Module
