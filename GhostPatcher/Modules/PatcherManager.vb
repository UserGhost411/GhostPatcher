Imports System
Imports System.IO
Imports System.Collections.Generic
Imports System.Text.RegularExpressions
Imports System.Security.Cryptography
Imports System.Net.Cache

Class PatcherManager
    Public Event PatchLog(ByVal filepath As String, ByVal message As String, ByVal isError As Boolean)
    Public Event PatchProgress(ByVal current As Integer, ByVal total As Integer)
    Public Function ApplyPatch(ByVal patch As PatchItem, ByVal workingDir As String) As Boolean
        Dim actions As List(Of PatchAction) = patch.patch

        Dim pSource As String = If(String.IsNullOrEmpty(patch._source), "local", patch._source)
        Dim pBase As String = If(String.IsNullOrEmpty(patch._base), workingDir, patch._base)

        If actions Is Nothing OrElse actions.Count = 0 Then
            RaiseEvent PatchLog("", "No actions to apply.", False)
            Return True
        End If

        Dim totalActions As Integer = actions.Count
        Dim currentAction As Integer = 0

        For Each action As PatchAction In actions
            currentAction += 1
            RaiseEvent PatchProgress(currentAction, totalActions)

            Try
                If TypeOf action Is Taskkill Then
                    ExecuteTaskkill(DirectCast(action, Taskkill))

                ElseIf TypeOf action Is BackupPatch Then
                    ExecuteBackup(DirectCast(action, BackupPatch), workingDir)

                ElseIf TypeOf action Is MkdirPatch Then
                    ExecuteMkdir(DirectCast(action, MkdirPatch), workingDir)

                ElseIf TypeOf action Is OverwritePatch OrElse TypeOf action Is CopyPatch Then
                    Dim rawSrc As String = If(TypeOf action Is OverwritePatch, DirectCast(action, OverwritePatch).src, DirectCast(action, CopyPatch).src)
                    Dim rawDest As String = If(TypeOf action Is OverwritePatch, DirectCast(action, OverwritePatch).dest, DirectCast(action, CopyPatch).dest)
                    Dim resolvedSrc As String = ResolveSourceFile(rawSrc, pSource, pBase, workingDir)
                    ExecuteCopy(resolvedSrc, rawDest, workingDir, True)

                ElseIf TypeOf action Is ExecutePatch Then
                    ExecuteProcess(DirectCast(action, ExecutePatch), workingDir)
                ElseIf TypeOf action Is DelayPatch Then
                    ExecuteDelay(DirectCast(action, DelayPatch))
                ElseIf TypeOf action Is DeletePatch Then
                    ExecuteDelete(DirectCast(action, DeletePatch), workingDir)

                ElseIf TypeOf action Is RenamePatch Then
                    ExecuteRename(DirectCast(action, RenamePatch), workingDir)

                ElseIf TypeOf action Is CreateNewPatch Then
                    Dim rawSrc As String = DirectCast(action, CreateNewPatch).src
                    Dim resolvedSrc As String = ResolveSourceFile(rawSrc, pSource, pBase, workingDir)
                    ExecuteCopy(resolvedSrc, DirectCast(action, CreateNewPatch).dest, workingDir, False)

                ElseIf TypeOf action Is AppendPatch Then
                    Dim rawSrc As String = DirectCast(action, AppendPatch).src
                    Dim resolvedSrc As String = ResolveSourceFile(rawSrc, pSource, pBase, workingDir)
                    ExecuteAppend(resolvedSrc, DirectCast(action, AppendPatch).dest, workingDir)

                ElseIf TypeOf action Is ReplaceTextPatch Then
                    ExecuteReplaceText(DirectCast(action, ReplaceTextPatch), workingDir)

                ElseIf TypeOf action Is RmdirPatch Then
                    ExecuteRmdir(DirectCast(action, RmdirPatch), workingDir)

                ElseIf TypeOf action Is CheckPatch Then
                    Dim chk As CheckPatch = DirectCast(action, CheckPatch)
                    RaiseEvent PatchLog(workingDir, "Running mid-patch checks...", False)
                    If Not AreRulesMet(chk.checks, workingDir) Then
                        Throw New Exception("Mid-patch validation check failed.")
                    End If
                Else
                    RaiseEvent PatchLog(workingDir, String.Format("Warning: Unknown action type '{0}'. Skipping.", action.type), True)
                End If

            Catch ex As Exception
                Dim isRequired As Boolean = True
                If TypeOf action Is DeletePatch Then isRequired = DirectCast(action, DeletePatch).required
                If TypeOf action Is AppendPatch Then isRequired = DirectCast(action, AppendPatch).required
                If TypeOf action Is RmdirPatch Then isRequired = DirectCast(action, RmdirPatch).required

                If isRequired Then
                    RaiseEvent PatchLog(workingDir, String.Format("CRITICAL ERROR in {0}: {1}", action.type, ex.Message), True)
                    Return False
                Else
                    RaiseEvent PatchLog(workingDir, String.Format("Non-critical error in {0} (skipping): {1}", action.type, ex.Message), True)
                End If
            End Try
        Next
        Dim tempDir As String = Path.Combine(workingDir, ".ghost_tmp")
        If Directory.Exists(tempDir) Then
            Try
                Directory.Delete(tempDir, True)
            Catch
            End Try
        End If

        RaiseEvent PatchLog("", "All patch actions applied successfully!", False)
        Return True
    End Function
    Public Function AreRulesMet(ByVal rules As List(Of SignatureRule), ByVal baseDir As String) As Boolean
        If rules Is Nothing OrElse rules.Count = 0 Then Return True

        For Each rule As SignatureRule In rules
            Try
                If TypeOf rule Is IsWritableRule Then
                    If Not CheckIsWritable(DirectCast(rule, IsWritableRule), baseDir) Then Return False

                ElseIf TypeOf rule Is TextMatchRule Then
                    If Not CheckTextMatch(DirectCast(rule, TextMatchRule), baseDir) Then Return False

                ElseIf TypeOf rule Is FilenameRule Then
                    If Not CheckFilename(DirectCast(rule, FilenameRule), baseDir) Then Return False

                ElseIf TypeOf rule Is HashRule Then
                    If Not CheckHash(DirectCast(rule, HashRule), baseDir) Then Return False

                ElseIf TypeOf rule Is FilesizeRule Then
                    If Not CheckFilesize(DirectCast(rule, FilesizeRule), baseDir) Then Return False
                Else
                    Return False
                End If

            Catch ex As Exception
                Console.WriteLine(String.Format("Rule error ({0}): {1}", rule.type, ex.Message))
                Return False
            End Try
        Next
        Return True
    End Function

    Private Function GetCleanBase(ByVal rawBase As String, ByVal isWeb As Boolean) As String
        If String.IsNullOrWhiteSpace(rawBase) Then Return ""

        Dim clean As String = rawBase.Trim()
        If clean.ToLowerInvariant().EndsWith(".json") Then
            Dim lastSlash As Integer = If(isWeb, clean.LastIndexOf("/"c), clean.LastIndexOfAny(New Char() {"\"c, "/"c}))
            If lastSlash >= 0 Then
                clean = clean.Substring(0, lastSlash)
            End If
        End If
        If isWeb Then
            If Not clean.EndsWith("/") Then clean &= "/"
        Else
            If Not clean.EndsWith("\") Then clean &= "\"
        End If

        Return clean
    End Function

    Private Function ResolveSourceFile(ByVal src As String, ByVal pType As String, ByVal pBase As String, ByVal workingDir As String) As String
        Dim isWeb As Boolean = (pType.ToLowerInvariant() = "http" OrElse pType.ToLowerInvariant() = "github")
        Dim cleanBase As String = GetCleanBase(pBase, isWeb)

        If Not isWeb Then
            Return Path.Combine(cleanBase, src)
        End If
        Dim downloadUrl As String = cleanBase & src.Replace("\"c, "/"c)
        Dim tempDir As String = Path.Combine(workingDir, ".ghost_tmp")
        If Not Directory.Exists(tempDir) Then
            Dim di As DirectoryInfo = Directory.CreateDirectory(tempDir)
            di.Attributes = FileAttributes.Directory Or FileAttributes.Hidden
        End If
        Dim tempFile As String = Path.Combine(tempDir, Path.GetFileName(src))

        RaiseEvent PatchLog(src, String.Format("Downloading {0}...", Path.GetFileName(src)), False)
        Dim policy As New RequestCachePolicy(RequestCacheLevel.NoCacheNoStore)
        Try
            Using client As New Net.WebClient()
                client.CachePolicy = policy
                client.DownloadFile(downloadUrl, tempFile)
            End Using
        Catch ex As Exception
            Throw New Exception(String.Format("Failed to download '{0}': {1}", downloadUrl, ex.Message))
        End Try

        Return tempFile
    End Function

#Region "Executor"
    Private Sub ExecuteTaskkill(ByVal action As Taskkill)
        RaiseEvent PatchLog("", String.Format("Attempting to kill process: {0}", action.filename), False)
        Dim procName As String = Path.GetFileNameWithoutExtension(action.filename)
        Dim processes() As Process = Process.GetProcessesByName(procName)

        For Each p As Process In processes
            p.Kill()
            p.WaitForExit(5000)
        Next
    End Sub

    Private Sub ExecuteBackup(ByVal action As BackupPatch, ByVal baseDir As String)
        Dim backupDir As String = Path.Combine(baseDir, "backup_" & DateTime.Now.ToString("yyyyMMdd_HHmmss"))
        Directory.CreateDirectory(backupDir)
        RaiseEvent PatchLog(backupDir, String.Format("Created backup directory: {0}", backupDir), False)

        For Each fileToBackup As String In action.files
            Dim sourceFile As String = Path.Combine(baseDir, fileToBackup)
            If File.Exists(sourceFile) Then
                Dim destFile As String = Path.Combine(backupDir, Path.GetFileName(fileToBackup))
                File.Copy(sourceFile, destFile, True)
                RaiseEvent PatchLog(sourceFile, String.Format("Backed up: {0}", fileToBackup), False)
            End If
        Next
    End Sub

    Private Sub ExecuteMkdir(ByVal action As MkdirPatch, ByVal baseDir As String)
        Dim dirPath As String = Path.Combine(baseDir, action.dir)
        If Not Directory.Exists(dirPath) Then
            Directory.CreateDirectory(dirPath)
            RaiseEvent PatchLog(dirPath, String.Format("Created directory: {0}", action.dir), False)
        End If
    End Sub

    Private Sub ExecuteCopy(ByVal resolvedSrc As String, ByVal dest As String, ByVal workingDir As String, ByVal overwrite As Boolean)
        Dim destFile As String = Path.Combine(workingDir, dest)
        RaiseEvent PatchLog(dest, String.Format("Applying '{0}'...", dest), False)

        Dim destFolder As String = Path.GetDirectoryName(destFile)
        If Not Directory.Exists(destFolder) Then Directory.CreateDirectory(destFolder)

        File.Copy(resolvedSrc, destFile, overwrite)
    End Sub

    Private Sub ExecuteDelay(ByVal action As DelayPatch)
        RaiseEvent PatchLog("", "Waiting for " & (action.delay / 1000).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) & "s", False)
        System.Threading.Thread.Sleep(Integer.Parse(action.delay.ToString))
    End Sub
    Private Sub ExecuteProcess(ByVal action As ExecutePatch, ByVal baseDir As String)
        Dim exeName As String = action.executable.Replace("/", "\")
        Dim exePath As String = Path.Combine(baseDir, exeName)

        If Not File.Exists(exePath) AndAlso Not Path.IsPathRooted(exeName) Then
            exePath = exeName
            If Not exePath.ToLower().EndsWith(".exe") AndAlso Not exePath.ToLower().EndsWith(".cmd") AndAlso Not exePath.ToLower().EndsWith(".bat") Then
                exePath &= ".exe"
            End If
        End If

        RaiseEvent PatchLog(exePath, String.Format("Executing: {0} {1}", exePath, action.args), False)

        Dim info As New ProcessStartInfo(exePath, action.args)
        info.WorkingDirectory = baseDir

        If action.admin Then
            info.UseShellExecute = True
            info.Verb = "runas"
        Else
            info.UseShellExecute = False
            info.CreateNoWindow = True
        End If

        Dim p As Process = Process.Start(info)

        If p IsNot Nothing Then
            If action.wait Then
                Dim pId As Integer = p.Id
                Dim children As New List(Of Process)

                While Not p.HasExited
                    Try
                        Using searcher As New Management.ManagementObjectSearcher("Select * From Win32_Process Where ParentProcessId=" & pId)
                            For Each mo As Management.ManagementObject In searcher.Get()
                                Try
                                    Dim childId As Integer = Convert.ToInt32(mo("ProcessId"))
                                    Dim isTracked As Boolean = False
                                    For Each trackedChild As Process In children
                                        If trackedChild.Id = childId Then
                                            isTracked = True
                                            Exit For
                                        End If
                                    Next
                                    If Not isTracked Then
                                        children.Add(Process.GetProcessById(childId))
                                    End If
                                Catch
                                End Try
                            Next
                        End Using
                    Catch
                    End Try

                    System.Windows.Forms.Application.DoEvents()
                    System.Threading.Thread.Sleep(10)
                End While

                For Each child As Process In children
                    Try
                        While Not child.HasExited
                            System.Windows.Forms.Application.DoEvents()
                            System.Threading.Thread.Sleep(50)
                        End While
                    Catch
                    End Try
                Next
            End If
        End If
    End Sub

    Private Sub ExecuteDelete(ByVal action As DeletePatch, ByVal baseDir As String)
        Dim target As String = Path.Combine(baseDir, action.filename)
        RaiseEvent PatchLog(target, String.Format("Deleting file: {0}", action.filename), False)
        If File.Exists(target) Then
            File.Delete(target)
        ElseIf action.required Then
            Throw New FileNotFoundException(String.Format("File not found to delete: {0}", action.filename))
        End If
    End Sub

    Private Sub ExecuteRename(ByVal action As RenamePatch, ByVal baseDir As String)
        Dim srcFile As String = Path.Combine(baseDir, action.src)
        Dim destFile As String = Path.Combine(baseDir, action.dest)
        RaiseEvent PatchLog(destFile, String.Format("Renaming '{0}' to '{1}'", action.src, action.dest), False)

        If File.Exists(destFile) Then File.Delete(destFile)
        File.Move(srcFile, destFile)
    End Sub

    Private Sub ExecuteAppend(ByVal resolvedSrc As String, ByVal dest As String, ByVal workingDir As String)
        Dim destFile As String = Path.Combine(workingDir, dest)
        RaiseEvent PatchLog(destFile, String.Format("Appending to '{0}'", dest), False)

        Dim content As String = File.ReadAllText(resolvedSrc)
        File.AppendAllText(destFile, content)
    End Sub

    Private Sub ExecuteReplaceText(ByVal action As ReplaceTextPatch, ByVal baseDir As String)
        Dim targetFile As String = Path.Combine(baseDir, action.dest)
        RaiseEvent PatchLog(targetFile, String.Format("Replacing text in '{0}'", action.dest), False)

        Dim content As String = File.ReadAllText(targetFile)
        content = content.Replace(action.search, action.replace)
        File.WriteAllText(targetFile, content)
    End Sub

    Private Sub ExecuteRmdir(ByVal action As RmdirPatch, ByVal baseDir As String)
        Dim targetDir As String = Path.Combine(baseDir, action.dir)
        RaiseEvent PatchLog(targetDir, String.Format("Removing directory: {0}", action.dir), False)

        If Directory.Exists(targetDir) Then
            Directory.Delete(targetDir, action.force)
        ElseIf action.required Then
            Throw New DirectoryNotFoundException(String.Format("Directory not found to delete: {0}", action.dir))
        End If
    End Sub
#End Region
#Region "check Functions"

    Private Function CheckIsWritable(ByVal rule As IsWritableRule, ByVal baseDir As String) As Boolean
        Dim filePath As String = Path.Combine(baseDir, rule.filename)
        If Not File.Exists(filePath) Then Return False
        Dim info As New FileInfo(filePath)
        Return Not info.IsReadOnly
    End Function

    Private Function CheckTextMatch(ByVal rule As TextMatchRule, ByVal baseDir As String) As Boolean
        Dim filePath As String = Path.Combine(baseDir, rule.filename)
        If Not File.Exists(filePath) Then Return False

        Dim content As String = File.ReadAllText(filePath)
        Return Regex.IsMatch(content, rule.regex, RegexOptions.IgnoreCase Or RegexOptions.Multiline)
    End Function

    Private Function CheckFilename(ByVal rule As FilenameRule, ByVal baseDir As String) As Boolean
        Dim filePath As String = Path.Combine(baseDir, rule.filename)
        Return File.Exists(filePath)
    End Function

    Private Function CheckFilesize(ByVal rule As FilesizeRule, ByVal baseDir As String) As Boolean
        Dim filePath As String = Path.Combine(baseDir, rule.filename)
        If Not File.Exists(filePath) Then Return False

        Dim size As Long = New FileInfo(filePath).Length

        If rule.min > 0 AndAlso size < rule.min Then Return False
        If rule.max > 0 AndAlso size > rule.max Then Return False

        Return True
    End Function

    Private Function CheckHash(ByVal rule As HashRule, ByVal baseDir As String) As Boolean
        Dim filePath As String = Path.Combine(baseDir, rule.filename)
        If Not File.Exists(filePath) Then Return False

        Dim computedHash As String = ""
        Dim targetAlgo As String = rule.algo.ToUpper()

        If targetAlgo = "MD5" Then
            computedHash = CryptoHelper.MD5FromFile(filePath)
        ElseIf targetAlgo = "SHA1" Then
            computedHash = CryptoHelper.SHA1FromFile(filePath)
        ElseIf targetAlgo = "CRC32" Then
            computedHash = CryptoHelper.CRC32FromFile(filePath)
        Else
            Return False
        End If

        Return computedHash.Equals(rule.hash.ToLower())
    End Function
#End Region
End Class
