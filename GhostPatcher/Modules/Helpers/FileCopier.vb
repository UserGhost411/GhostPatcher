Option Strict On
Option Explicit On

Imports System.IO

Public Class FileCopier
    Public Delegate Sub ProgressCallback(ByVal bytesCopied As Long, ByVal totalBytes As Long)
    Public Shared Sub CopyFileWithProgress(ByVal sourcePath As String, ByVal destinationPath As String, ByVal progressDelegate As ProgressCallback)
        Dim bufferSize As Integer = 1024 * 64
        Dim buffer(bufferSize - 1) As Byte
        Dim bytesRead As Integer

        Using sourceStream As New FileStream(sourcePath, FileMode.Open, FileAccess.Read)
            Using destStream As New FileStream(destinationPath, FileMode.Create, FileAccess.Write)
                Dim totalBytes As Long = sourceStream.Length
                Dim bytesCopied As Long = 0
                bytesRead = sourceStream.Read(buffer, 0, bufferSize)
                While bytesRead > 0
                    destStream.Write(buffer, 0, bytesRead)
                    bytesCopied += bytesRead
                    If progressDelegate IsNot Nothing Then
                        progressDelegate(bytesCopied, totalBytes)
                    End If
                    bytesRead = sourceStream.Read(buffer, 0, bufferSize)
                End While

            End Using
        End Using
    End Sub

End Class