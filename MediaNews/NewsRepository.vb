Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Linq

Public Class NewsArticle
    Public Property Id As Integer
    Public Property CategoryId As Integer
    Public Property Category As String
    Public Property CategoryKey As String
    Public Property Title As String
    Public Property Summary As String
    Public Property Body As String
    Public Property ImagePath As String
    Public Property Published As DateTime

    Public ReadOnly Property DateText As String
        Get
            Return Published.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        End Get
    End Property
End Class

Public Class NewsCategory
    Public Property Id As Integer
    Public Property Name As String
    Public Property CategoryKey As String
End Class

' Đọc bài viết từ SQL Server. Các trang dùng chung các hàm này.
Public Module NewsRepository
    Private Const ArticleFields As String =
        "a.Id, a.CategoryId, a.Title, a.Summary, a.Body, a.ImagePath, a.Published, " &
        "c.Name AS Category, c.CategoryKey " &
        "FROM dbo.Articles AS a INNER JOIN dbo.Categories AS c ON c.Id = a.CategoryId "
    Private Const ArticleSelect As String = "SELECT " & ArticleFields
    Private Const NewestFirst As String = " ORDER BY a.Published DESC, a.Id DESC"

    Public Function GetAll() As List(Of NewsArticle)
        Return ReadArticles(ArticleSelect & NewestFirst)
    End Function

    Public Function GetCategories() As List(Of NewsCategory)
        Dim categories As New List(Of NewsCategory)()
        Using connection As New SqlConnection(ConfigurationManager.ConnectionStrings("MediaNewsDb").ConnectionString)
            Using command As New SqlCommand("SELECT Id, Name, CategoryKey FROM dbo.Categories ORDER BY Id", connection)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        categories.Add(New NewsCategory With {
                            .Id = CInt(reader("Id")),
                            .Name = CStr(reader("Name")),
                            .CategoryKey = CStr(reader("CategoryKey"))
                        })
                    End While
                End Using
            End Using
        End Using
        Return categories
    End Function

    Public Function FindById(ByVal id As Integer) As NewsArticle
        Return ReadArticles(ArticleSelect & "WHERE a.Id = @id", "@id", id, SqlDbType.Int).FirstOrDefault()
    End Function

    Public Function ByCategory(ByVal key As String) As List(Of NewsArticle)
        Return ReadArticles(ArticleSelect & "WHERE c.CategoryKey = @key" & NewestFirst,
                            "@key", key, SqlDbType.VarChar, 60)
    End Function

    Public Function RelatedTo(ByVal id As Integer) As List(Of NewsArticle)
        Dim sql As String = "SELECT TOP (3) " & ArticleFields &
            "WHERE a.Id <> @id ORDER BY CASE WHEN a.CategoryId = " &
            "(SELECT CategoryId FROM dbo.Articles WHERE Id = @id) THEN 0 ELSE 1 END, " &
            "a.Published DESC, a.Id DESC"
        Return ReadArticles(sql, "@id", id, SqlDbType.Int)
    End Function

    Public Function Search(ByVal keyword As String) As List(Of NewsArticle)
        Dim term As String = If(keyword, "").Trim().Replace("đ", "d").Replace("Đ", "D")
        If term.Length = 0 Then Return New List(Of NewsArticle)()
        If term.Length > 100 Then term = term.Substring(0, 100)
        ' So sánh không phân biệt dấu. CHARINDEX tìm chuỗi theo nghĩa đen.
        Dim sql As String = ArticleSelect &
            "WHERE CHARINDEX(@keyword, REPLACE(" &
            "CONCAT(a.Title, N' ', a.Summary, N' ', c.Name) COLLATE Latin1_General_100_CI_AI, " &
            "N'đ', N'd') COLLATE Latin1_General_100_CI_AI) > 0" & NewestFirst
        Return ReadArticles(sql, "@keyword", term, SqlDbType.NVarChar, 100)
    End Function

    Private Function ReadArticles(ByVal sql As String,
                                  Optional ByVal parameterName As String = Nothing,
                                  Optional ByVal value As Object = Nothing,
                                  Optional ByVal parameterType As SqlDbType = SqlDbType.NVarChar,
                                  Optional ByVal size As Integer = 0) As List(Of NewsArticle)
        Dim articles As New List(Of NewsArticle)()
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("MediaNewsDb").ConnectionString
        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(sql, connection)
                If parameterName IsNot Nothing Then
                    Dim parameter As SqlParameter
                    If size > 0 Then
                        parameter = command.Parameters.Add(parameterName, parameterType, size)
                    Else
                        parameter = command.Parameters.Add(parameterName, parameterType)
                    End If
                    parameter.Value = value
                End If
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        articles.Add(New NewsArticle With {
                            .Id = CInt(reader("Id")),
                            .CategoryId = CInt(reader("CategoryId")),
                            .Category = CStr(reader("Category")),
                            .CategoryKey = CStr(reader("CategoryKey")),
                            .Title = CStr(reader("Title")),
                            .Summary = CStr(reader("Summary")),
                            .Body = CStr(reader("Body")),
                            .ImagePath = CStr(reader("ImagePath")),
                            .Published = CDate(reader("Published"))
                        })
                    End While
                End Using
            End Using
        End Using
        Return articles
    End Function
End Module
