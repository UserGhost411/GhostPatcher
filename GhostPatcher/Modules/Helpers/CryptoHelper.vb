Option Strict On

Imports System
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Public NotInheritable Class CryptoHelper

    Private Sub New()
    End Sub

#Region "CRC32"

    Private Shared ReadOnly CrcTable As UInteger() = CreateCrc32Table()

    Private Shared Function CreateCrc32Table() As UInteger()

        Dim table(255) As UInteger
        Const polynomial As UInteger = &HEDB88320UI

        For i As Integer = 0 To 255

            Dim crc As UInteger = CUInt(i)

            For j As Integer = 0 To 7

                If (crc And 1UI) <> 0UI Then
                    crc = (crc >> 1) Xor polynomial
                Else
                    crc >>= 1
                End If

            Next

            table(i) = crc

        Next

        Return table

    End Function

    Private Shared Function ComputeCRC32(ByVal data() As Byte) As String

        Dim crc As UInteger = &HFFFFFFFFUI

        For Each b As Byte In data

            Dim index As Integer = CInt((crc Xor b) And &HFFUI)
            crc = (crc >> 8) Xor CrcTable(index)

        Next

        crc = Not crc

        Return crc.ToString("X8")

    End Function

#End Region

#Region "String"

    Public Shared Function CRC32FromString(ByVal text As String) As String

        Dim bytes() As Byte = Encoding.UTF8.GetBytes(text)
        Return ComputeCRC32(bytes)

    End Function

    Public Shared Function MD5FromString(ByVal text As String) As String

        Dim bytes() As Byte = Encoding.UTF8.GetBytes(text)

        Using md5 As MD5 = MD5.Create()

            Dim hash() As Byte = md5.ComputeHash(bytes)
            Return BytesToHex(hash)

        End Using

    End Function

    Public Shared Function SHA1FromString(ByVal text As String) As String

        Dim bytes() As Byte = Encoding.UTF8.GetBytes(text)

        Using sha As SHA1 = SHA1.Create()

            Dim hash() As Byte = sha.ComputeHash(bytes)
            Return BytesToHex(hash)

        End Using

    End Function

#End Region

#Region "File"

    Public Shared Function CRC32FromFile(ByVal fileName As String) As String

        Dim bytes() As Byte = File.ReadAllBytes(fileName)
        Return ComputeCRC32(bytes)

    End Function

    Public Shared Function MD5FromFile(ByVal fileName As String) As String

        Using fs As FileStream = File.OpenRead(fileName)

            Using md5 As MD5 = MD5.Create()

                Dim hash() As Byte = md5.ComputeHash(fs)
                Return BytesToHex(hash)

            End Using

        End Using

    End Function

    Public Shared Function SHA1FromFile(ByVal fileName As String) As String

        Using fs As FileStream = File.OpenRead(fileName)

            Using sha As SHA1 = SHA1.Create()

                Dim hash() As Byte = sha.ComputeHash(fs)
                Return BytesToHex(hash)

            End Using

        End Using

    End Function

#End Region

#Region "Helper"

    Private Shared Function BytesToHex(ByVal data() As Byte) As String

        Dim sb As New StringBuilder(data.Length * 2)

        For Each b As Byte In data
            sb.Append(b.ToString("x2"))
        Next

        Return sb.ToString()

    End Function

#End Region

End Class