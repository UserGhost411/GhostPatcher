
Imports System.IO
Imports System.Text
Imports System.Management
Imports System.Runtime.InteropServices
Imports System.Net
Imports System.Xml.Serialization
Imports System.Threading.Tasks

Module Utils
    <DllImport("user32.dll", CharSet:=CharSet.Auto)> _
    Private Function SendMessage(ByVal hWnd As IntPtr, ByVal msg As Integer, ByVal wParam As Integer, <MarshalAs(UnmanagedType.LPWStr)> ByVal lParam As String) As Int32
    End Function

    Private Const EM_SETCUEBANNER As Integer = &H1501
    Public logWriter As StreamWriter
    Public Function ValidDir(ByVal dirPath As String) As Boolean
        If String.IsNullOrWhiteSpace(dirPath) Then Return False
        Try

            If dirPath.IndexOfAny(Path.GetInvalidPathChars()) >= 0 Then Return False
            Return Directory.Exists(Path.GetFullPath(dirPath))
        Catch
            Return False
        End Try
    End Function
    Public Function ValidPatchPath(ByVal PatchPath As String) As Boolean
        If String.IsNullOrWhiteSpace(PatchPath) Then Return False
        Try
            If PatchPath.IndexOfAny(Path.GetInvalidPathChars()) >= 0 Then Return False
            Return File.Exists(PatchPath) And Path.GetFileName(PatchPath).ToLower() = "patch.json"
        Catch
            Return False
        End Try
    End Function
    Public Function ReplaceUrlFileName(ByVal url As String, ByVal newFileName As String) As String
        Dim ub As New UriBuilder(url)
        Dim path As String = ub.Path
        If path.EndsWith("/") Then
            path &= newFileName
        Else
            Dim lastSlash As Integer = path.LastIndexOf("/"c)
            If lastSlash >= 0 Then
                path = path.Substring(0, lastSlash + 1) & newFileName
            Else
                path = "/" & newFileName
            End If
        End If
        ub.Path = path
        Return ub.Uri.ToString()
    End Function
    Private Delegate Function ReadAllTextDelegate(ByVal path As String, ByVal encoding As Encoding) As String
    Public Sub ReadAllTextAsync(ByVal path As String, ByVal encoding As Encoding, ByVal callback As Action(Of String))
        Dim reader As New ReadAllTextDelegate(AddressOf File.ReadAllText)
        reader.BeginInvoke(path, encoding, AddressOf ReadCallback, Tuple.Create(reader, callback))
    End Sub

    Private Sub ReadCallback(ByVal ar As IAsyncResult)
        Dim state As Tuple(Of ReadAllTextDelegate, Action(Of String)) = CType(ar.AsyncState, Tuple(Of ReadAllTextDelegate, Action(Of String)))
        Dim reader As ReadAllTextDelegate = state.Item1
        Dim callback As Action(Of String) = state.Item2
        Dim fileContent As String = reader.EndInvoke(ar)
        If callback IsNot Nothing Then
            callback(fileContent)
        End If
    End Sub
   
    Public Sub SetPlaceholder(ByVal txt As TextBox, ByVal text As String)
        SendMessage(txt.Handle, EM_SETCUEBANNER, 1, text)
    End Sub
    Public Function GenerateRandomString(ByVal length As Integer) As String
        Const allowedChars As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"
        Dim rand As New Random()
        Dim sb As New StringBuilder(length)
        For i As Integer = 1 To length
            Dim idx As Integer = rand.Next(0, allowedChars.Length)
            sb.Append(allowedChars(idx))
        Next
        Return sb.ToString()
    End Function
    Public Sub ScanAndApplyPlaceholders(ByVal parent As Control)
        For Each c As Control In parent.Controls
            If TypeOf c Is TextBox Then
                Dim txt As TextBox = DirectCast(c, TextBox)
                If txt.Tag IsNot Nothing AndAlso TypeOf txt.Tag Is String Then
                    Dim placeholderText As String = txt.Tag.ToString()
                    If Not String.IsNullOrEmpty(placeholderText) Then
                        SetPlaceholder(txt, placeholderText)
                    End If
                End If

            End If
            If c.HasChildren Then
                ScanAndApplyPlaceholders(c)
            End If
        Next
    End Sub
    Public Function FormatBytes(ByVal bytes As Long) As String

        Dim sizes() As String = {"B", "KB", "MB", "GB", "TB"}
        Dim len As Double = bytes
        Dim order As Integer = 0

        While len >= 1024 AndAlso order < sizes.Length - 1
            order += 1
            len /= 1024
        End While

        Return String.Format("{0:0.##} {1}", len, sizes(order))

    End Function

    Public Function FormatBytesSpeed(ByVal bytes As Long) As String
        Dim sizes() As String = {"bps", "kbps", "Mbps", "Gbps", "Tbps"}
        Dim len As Double = bytes * 8
        Dim order As Integer = 0

        While len >= 1024 AndAlso order < sizes.Length - 1
            order += 1
            len /= 1024
        End While

        Return String.Format("{0:0.##} {1}", len, sizes(order))
    End Function

    Public Function GetString(ByVal dict As Dictionary(Of String, Object), ByVal key As String, Optional ByVal defaultVal As String = "") As String
        If dict.ContainsKey(key) AndAlso dict(key) IsNot Nothing Then
            Return dict(key).ToString()
        End If
        Return defaultVal
    End Function

    Public Function GetBool(ByVal dict As Dictionary(Of String, Object), ByVal key As String, Optional ByVal defaultVal As Boolean = False) As Boolean
        If dict.ContainsKey(key) AndAlso dict(key) IsNot Nothing Then
            Dim val As Boolean
            If Boolean.TryParse(dict(key).ToString(), val) Then
                Return val
            End If
        End If
        Return defaultVal
    End Function

    Public Function GetLong(ByVal dict As Dictionary(Of String, Object), ByVal key As String, Optional ByVal defaultVal As Long = 0) As Long
        If dict.ContainsKey(key) AndAlso dict(key) IsNot Nothing Then
            Dim val As Long
            If Long.TryParse(dict(key).ToString(), val) Then
                Return val
            End If
        End If
        Return defaultVal
    End Function

    Public Function GetStringArray(ByVal dict As Dictionary(Of String, Object), ByVal key As String) As String()
        If dict.ContainsKey(key) AndAlso TypeOf dict(key) Is System.Collections.IEnumerable Then
            Dim strList As New List(Of String)()
            For Each obj As Object In DirectCast(dict(key), System.Collections.IEnumerable)
                If obj IsNot Nothing Then
                    strList.Add(obj.ToString())
                End If
            Next
            Return strList.ToArray()
        End If
        Return New String() {}
    End Function
End Module
