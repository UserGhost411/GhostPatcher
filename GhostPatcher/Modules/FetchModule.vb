Imports System.Net
Imports System.Text.RegularExpressions
Imports System.Web.Script.Serialization
Imports System.IO
Imports System.Text
Imports System.Net.Cache

Public Class FetchReturn
    Public Property Status As Boolean
    Public Property ErrorMessage As String
    Public Property Type As String ' "local" or "http" or "github"
    Public Property Data As PatchData
End Class



Public Module FetchModule
    Public Sub HttpFetchMetadata(ByVal url As String, ByVal workDir As String, ByVal callback As Action(Of FetchReturn))
        Dim fetchType As String = "http"
        If url.ToLower().Contains("github.com") AndAlso Not url.ToLower().Contains("raw.githubusercontent.com") Then
            Dim rgx As New Regex("github\.com/([^/]+)/([^/]+)", RegexOptions.IgnoreCase)
            Dim match As Match = rgx.Match(url)
            If match.Success Then
                Dim user As String = match.Groups(1).Value
                Dim repo As String = match.Groups(2).Value.Replace(".git", "")
                url = String.Format("https://raw.githubusercontent.com/{0}/{1}/main/patch.json", user, repo)
                fetchType = "github"
            End If
        ElseIf url.ToLower().Contains("raw.githubusercontent.com") Then
            fetchType = "github"
        ElseIf ValidDir(url) Or ValidPatchPath(url) Then
            fetchType = "local"
        End If
        If fetchType = "local" Then
            Dim patchfile As String = If(ValidPatchPath(url), url, Path.Combine(url, "patch.json"))
            ReadAllTextAsync(patchfile, Encoding.UTF8,
                             Sub(patchjson As String)
                                 Dim returnData As New FetchReturn() With {.Type = fetchType}
                                 Try
                                     returnData.Data = ParsePatchData(patchjson)
                                     returnData.Data._source = fetchType
                                     returnData.Data._base = url
                                     returnData.Status = True
                                     returnData.ErrorMessage = Nothing
                                 Catch ex As Exception
                                     returnData.Status = False
                                     returnData.ErrorMessage = "JSON Parse Error: " & ex.Message
                                     returnData.Data = Nothing
                                 End Try
                                 callback.Invoke(returnData)
                             End Sub)
            Exit Sub
        End If
        Dim client As New WebClient()
        Dim policy As New RequestCachePolicy(RequestCacheLevel.NoCacheNoStore)
        client.CachePolicy = policy
        AddHandler client.DownloadStringCompleted,
            Sub(sender As Object, e As DownloadStringCompletedEventArgs)
                Dim returnData As New FetchReturn() With {.Type = fetchType}

                If e.Error IsNot Nothing Then

                    returnData.Status = False
                    returnData.ErrorMessage = "Network Error: " & e.Error.Message
                    returnData.Data = Nothing
                    Dim ex As WebException = TryCast(e.Error, WebException)
                    If ex IsNot Nothing AndAlso ex.Response IsNot Nothing Then
                        Dim resp As HttpWebResponse = CType(ex.Response, HttpWebResponse)
                        If resp.StatusCode = 404 Then
                            Dim uri As New Uri(url)
                            If Not (uri.AbsolutePath.ToLower().EndsWith("patch.json")) Then
                                HttpFetchMetadata(
                                    ReplaceUrlFileName(url, "patch.json"), workDir,
                                    Sub(result As FetchReturn)
                                        callback.Invoke(result)
                                    End Sub)
                                Exit Sub
                            End If
                        End If
                    End If
                Else
                    Try
                        returnData.Data = ParsePatchData(e.Result)
                        returnData.Data._source = fetchType
                        returnData.Data._base = url
                        returnData.Status = True
                        returnData.ErrorMessage = Nothing
                    Catch ex As Exception
                        returnData.Status = False
                        returnData.ErrorMessage = "JSON Parse Error: " & ex.Message
                        returnData.Data = Nothing
                    End Try
                End If

                callback.Invoke(returnData)
                client.Dispose()
            End Sub
        client.DownloadStringAsync(New Uri(url))
    End Sub
End Module