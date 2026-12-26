Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Text
Imports System.Text.RegularExpressions

' Các thao tác ghi dùng chung cho khu vực quản trị.
Public Module NewsAdminRepository
    Private Function CreateConnection() As SqlConnection
        Return New SqlConnection(ConfigurationManager.ConnectionStrings("MediaNewsDb").ConnectionString)
    End Function

    Private Function MakeKey(ByVal value As String, ByVal maxLength As Integer) As String
        Dim normalized As String = value.Trim().ToLowerInvariant().Replace("đ", "d").Normalize(NormalizationForm.FormD)
        Dim plain As New StringBuilder()
        For Each ch As Char In normalized
            If CharUnicodeInfo.GetUnicodeCategory(ch) <> UnicodeCategory.NonSpacingMark Then plain.Append(ch)
        Next
        Dim key As String = Regex.Replace(plain.ToString(), "[^a-z0-9]+", "-").Trim("-"c)
        If key.Length = 0 Then key = "tin"
        If key.Length > maxLength Then key = key.Substring(0, maxLength).TrimEnd("-"c)
        Return key
    End Function

    Public Function SaveArticle(ByVal article As NewsArticle) As Integer
        Using connection As SqlConnection = CreateConnection()
            Dim sql As String
            If article.Id = 0 Then
                sql = "INSERT INTO dbo.Articles (Slug, CategoryId, Title, Summary, Body, ImagePath, Published) " &
                    "VALUES (@slug, @categoryId, @title, @summary, @body, @image, @published); " &
                    "SELECT CAST(SCOPE_IDENTITY() AS int);"
            Else
                sql = "UPDATE dbo.Articles SET CategoryId=@categoryId, Title=@title, Summary=@summary, " &
                    "Body=@body, ImagePath=@image, Published=@published WHERE Id=@id;"
            End If
            Using command As New SqlCommand(sql, connection)
                If article.Id = 0 Then
                    Dim slug As String = MakeKey(article.Title, 160) & "-" & Guid.NewGuid().ToString("N").Substring(0, 8)
                    command.Parameters.Add("@slug", SqlDbType.VarChar, 180).Value = slug
                Else
                    command.Parameters.Add("@id", SqlDbType.Int).Value = article.Id
                End If
                command.Parameters.Add("@categoryId", SqlDbType.Int).Value = article.CategoryId
                command.Parameters.Add("@title", SqlDbType.NVarChar, 250).Value = article.Title
                command.Parameters.Add("@summary", SqlDbType.NVarChar, 1000).Value = article.Summary
                command.Parameters.Add("@body", SqlDbType.NVarChar, -1).Value = article.Body
                command.Parameters.Add("@image", SqlDbType.NVarChar, 300).Value = article.ImagePath
                command.Parameters.Add("@published", SqlDbType.DateTime2).Value = article.Published
                connection.Open()
                If article.Id = 0 Then Return CInt(command.ExecuteScalar())
                Return If(command.ExecuteNonQuery() > 0, article.Id, 0)
            End Using
        End Using
    End Function

    Public Function DeleteArticle(ByVal id As Integer) As Boolean
        Using connection As SqlConnection = CreateConnection()
            Using command As New SqlCommand("DELETE FROM dbo.Articles WHERE Id=@id", connection)
                command.Parameters.Add("@id", SqlDbType.Int).Value = id
                connection.Open()
                Return command.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Public Function CategoryNameExists(ByVal name As String, ByVal id As Integer) As Boolean
        Using connection As SqlConnection = CreateConnection()
            Using command As New SqlCommand("SELECT COUNT(*) FROM dbo.Categories WHERE Name=@name AND Id<>@id", connection)
                command.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = name
                command.Parameters.Add("@id", SqlDbType.Int).Value = id
                connection.Open()
                Return CInt(command.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Public Function SaveCategory(ByVal id As Integer, ByVal name As String) As Integer
        Using connection As SqlConnection = CreateConnection()
            Dim sql As String = If(id = 0,
                "INSERT INTO dbo.Categories (Name, CategoryKey) VALUES (@name, @key); SELECT CAST(SCOPE_IDENTITY() AS int);",
                "UPDATE dbo.Categories SET Name=@name WHERE Id=@id;")
            Using command As New SqlCommand(sql, connection)
                command.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = name
                If id = 0 Then
                    command.Parameters.Add("@key", SqlDbType.VarChar, 60).Value = MakeKey(name, 60)
                Else
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id
                End If
                connection.Open()
                If id = 0 Then Return CInt(command.ExecuteScalar())
                Return If(command.ExecuteNonQuery() > 0, id, 0)
            End Using
        End Using
    End Function
End Module
