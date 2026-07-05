Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Web.Script.Serialization

Public Module PatchManager

    Private ReadOnly Serializer As New JavaScriptSerializer()

    Public Function ParsePatchData(ByVal json As String) As PatchData
        Dim raw As RawPatchData = Serializer.Deserialize(Of RawPatchData)(json)
        Dim result As New PatchData With {.version = raw.version}
        Dim patchList As New List(Of PatchItem)()

        If raw.patches IsNot Nothing Then
            For Each rawItem As RawPatchItem In raw.patches
                Dim item As New PatchItem With {
                    .id = rawItem.id,
                    .app_name = rawItem.app_name,
                    .desc = rawItem.desc,
                    .rules_desc = rawItem.rules_desc,
                    .default_installation_path = rawItem.default_installation_path,
                    .app_signature_rules = New List(Of SignatureRule)(),
                    .patch = New List(Of PatchAction)()
                }

                If rawItem.app_signature_rules IsNot Nothing Then
                    For Each obj As Object In rawItem.app_signature_rules
                        Dim dict As Dictionary(Of String, Object) = DirectCast(obj, Dictionary(Of String, Object))
                        item.app_signature_rules.Add(CreateSignatureRule(dict))
                    Next
                End If

                If rawItem.patch IsNot Nothing Then
                    For Each obj As Object In rawItem.patch
                        Dim dict As Dictionary(Of String, Object) = DirectCast(obj, Dictionary(Of String, Object))
                        item.patch.Add(CreatePatchAction(dict))
                    Next
                End If

                patchList.Add(item)
            Next
        End If

        result.patches = patchList.ToArray()
        Return result
    End Function

    Private Function CreateSignatureRule(ByVal dict As Dictionary(Of String, Object)) As SignatureRule
        Dim typeName As String = GetString(dict, "type").ToLowerInvariant()

        Select Case typeName
            Case "is_writable"
                Return New IsWritableRule With {.filename = GetString(dict, "filename")}
            Case "text_match"
                Return New TextMatchRule With {.filename = GetString(dict, "filename"), .regex = GetString(dict, "regex")}
            Case "filename"
                Return New FilenameRule With {.filename = GetString(dict, "filename"), .matchcase = GetBool(dict, "matchcase")}
            Case "hash"
                Return New HashRule With {.filename = GetString(dict, "filename"), .hash = GetString(dict, "hash"), .algo = GetString(dict, "algo", "CRC32")}
            Case "filesize"
                Return New FilesizeRule With {.filename = GetString(dict, "filename"), .min = GetLong(dict, "min", 0), .max = GetLong(dict, "max", 9999999)}
            Case Else
                Throw New NotSupportedException(String.Format("Unknown SignatureRule type: {0}", typeName))
        End Select
    End Function

    Private Function CreatePatchAction(ByVal dict As Dictionary(Of String, Object)) As PatchAction
        Dim typeName As String = GetString(dict, "type").ToLowerInvariant()

        Select Case typeName
            Case "taskkill"
                Return New Taskkill With {.filename = GetString(dict, "filename"), .force = GetBool(dict, "force"), .required = GetBool(dict, "required")}
            Case "backup"
                Return New BackupPatch With {.files = GetStringArray(dict, "files"), .required = GetBool(dict, "required")}
            Case "mkdir"
                Return New MkdirPatch With {.dir = GetString(dict, "dir"), .required = GetBool(dict, "required")}
            Case "delay"
                Return New DelayPatch With {.delay = GetLong(dict, "delay", 1000), .required = GetBool(dict, "required")}
            Case "overwrite"
                Return New OverwritePatch With {.src = GetString(dict, "src"), .dest = GetString(dict, "dest"), .required = GetBool(dict, "required")}
            Case "copy"
                Return New CopyPatch With {.src = GetString(dict, "src"), .dest = GetString(dict, "dest"), .required = GetBool(dict, "required")}
            Case "execute"
                Return New ExecutePatch With {.wait = GetBool(dict, "wait", False), .admin = GetBool(dict, "admin"), .executable = GetString(dict, "executable"), .args = GetString(dict, "args"), .required = GetBool(dict, "required")}
            Case "delete"
                Return New DeletePatch With {.filename = GetString(dict, "filename"), .force = GetBool(dict, "force"), .required = GetBool(dict, "required", True)}
            Case "rename"
                Return New RenamePatch With {.src = GetString(dict, "src"), .dest = GetString(dict, "dest"), .required = GetBool(dict, "required")}
            Case "create_new"
                Return New CreateNewPatch With {.src = GetString(dict, "src"), .dest = GetString(dict, "dest"), .required = GetBool(dict, "required")}
            Case "append"
                Return New AppendPatch With {.src = GetString(dict, "src"), .dest = GetString(dict, "dest"), .required = GetBool(dict, "required", True)}
            Case "replace_text"
                Return New ReplaceTextPatch With {.dest = GetString(dict, "dest"), .search = GetString(dict, "search"), .replace = GetString(dict, "replace"), .required = GetBool(dict, "required")}
            Case "rmdir"
                Return New RmdirPatch With {.dir = GetString(dict, "dir"), .force = GetBool(dict, "force"), .required = GetBool(dict, "required", True)}
            Case "check"
                Dim checkPatch As New CheckPatch With {.checks = New List(Of SignatureRule)()}
                If dict.ContainsKey("checks") AndAlso TypeOf dict("checks") Is System.Collections.IEnumerable Then
                    For Each checkObj As Object In DirectCast(dict("checks"), System.Collections.IEnumerable)
                        checkPatch.checks.Add(CreateSignatureRule(DirectCast(checkObj, Dictionary(Of String, Object))))
                    Next
                End If
                Return checkPatch
            Case Else
                Throw New NotSupportedException(String.Format("Unknown PatchAction type: {0}", typeName))
        End Select
    End Function
End Module

#Region "Models"
Public Class RawPatchData
    Public Property version As Integer
    Public Property patches As RawPatchItem()
End Class

Public Class RawPatchItem
    Public Property id As String
    Public Property app_name As String
    Public Property desc As String
    Public Property rules_desc As String()
    Public Property default_installation_path As String()
    Public Property app_signature_rules As Object()
    Public Property patch As Object()
End Class

Public Class PatchData
    Public Property version As Integer
    Public Property patches As PatchItem()
    Public Property _source As String
    Public Property _base As String
End Class

Public Class PatchItem
    Public Property id As String
    Public Property app_name As String
    Public Property desc As String
    Public Property rules_desc As String()
    Public Property default_installation_path As String()
    Public Property app_signature_rules As List(Of SignatureRule)
    Public Property patch As List(Of PatchAction)
    Public Property _source As String
    Public Property _base As String
End Class

Public MustInherit Class SignatureRule
    Public Property type As String
End Class

Public Class IsWritableRule
    Inherits SignatureRule
    Public Property filename As String
    Public Sub New()
        Me.type = "is_writable"
    End Sub
End Class

Public Class TextMatchRule
    Inherits SignatureRule
    Public Property filename As String
    Public Property regex As String
    Public Sub New()
        Me.type = "text_match"
    End Sub
End Class

Public Class FilenameRule
    Inherits SignatureRule
    Public Property filename As String
    Public Property matchcase As Boolean
    Public Sub New()
        Me.type = "filename"
    End Sub
End Class

Public Class HashRule
    Inherits SignatureRule
    Public Property filename As String
    Public Property hash As String
    Public Property algo As String
    Public Sub New()
        Me.type = "hash"
    End Sub
End Class

Public Class FilesizeRule
    Inherits SignatureRule
    Public Property filename As String
    Public Property min As Long
    Public Property max As Long
    Public Sub New()
        Me.type = "filesize"
    End Sub
End Class

Public MustInherit Class PatchAction
    Public Property type As String
End Class

Public Class BackupPatch
    Inherits PatchAction
    Public Property files As String()
    Public Property required As Boolean
    Public Sub New()
        Me.type = "backup"
    End Sub
End Class

Public Class Taskkill
    Inherits PatchAction
    Public Property filename As String
    Public Property force As Boolean
    Public Property required As Boolean
    Public Sub New()
        Me.type = "taskkill"
    End Sub
End Class

Public Class MkdirPatch
    Inherits PatchAction
    Public Property dir As String
    Public Property required As Boolean
    Public Sub New()
        Me.type = "mkdir"
    End Sub
End Class

Public Class OverwritePatch
    Inherits PatchAction
    Public Property src As String
    Public Property dest As String
    Public Property required As Boolean
    Public Sub New()
        Me.type = "overwrite"
    End Sub
End Class

Public Class CopyPatch
    Inherits PatchAction
    Public Property src As String
    Public Property dest As String
    Public Property required As Boolean
    Public Sub New()
        Me.type = "copy"
    End Sub
End Class

Public Class ExecutePatch
    Inherits PatchAction
    Public Property executable As String
    Public Property args As String
    Public Property admin As Boolean
    Public Property wait As Boolean
    Public Property required As Boolean
    Public Sub New()
        Me.type = "execute"
    End Sub
End Class

Public Class DeletePatch
    Inherits PatchAction
    Public Property filename As String
    Public Property force As Boolean
    Public Property required As Boolean
    Public Sub New()
        Me.type = "delete"
    End Sub
End Class

Public Class RenamePatch
    Inherits PatchAction
    Public Property src As String
    Public Property dest As String
    Public Property required As Boolean
    Public Sub New()
        Me.type = "rename"
    End Sub
End Class

Public Class CreateNewPatch
    Inherits PatchAction
    Public Property src As String
    Public Property dest As String
    Public Property required As Boolean
    Public Sub New()
        Me.type = "create_new"
    End Sub
End Class

Public Class AppendPatch
    Inherits PatchAction
    Public Property src As String
    Public Property dest As String
    Public Property required As Boolean
    Public Sub New()
        Me.type = "append"
    End Sub
End Class

Public Class ReplaceTextPatch
    Inherits PatchAction
    Public Property dest As String
    Public Property search As String
    Public Property replace As String
    Public Property required As Boolean
    Public Sub New()
        Me.type = "replace_text"
    End Sub
End Class

Public Class RmdirPatch
    Inherits PatchAction
    Public Property dir As String
    Public Property force As Boolean
    Public Property required As Boolean
    Public Sub New()
        Me.type = "rmdir"
    End Sub
End Class

Public Class CheckPatch
    Inherits PatchAction
    Public Property checks As List(Of SignatureRule)
    Public Sub New()
        Me.type = "check"
    End Sub
End Class

Public Class DelayPatch
    Inherits PatchAction
    Public Property delay As Long
    Public Property required As Boolean
    Public Sub New()
        Me.type = "delay"
    End Sub
End Class
#End Region