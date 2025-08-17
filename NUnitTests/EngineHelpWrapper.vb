' This Source Code Form is subject to the terms of the 
' Mozilla Public License, v.2.0. If a copy of the MPL 
' was not distributed with this file, You can obtain one 
' at http://mozilla.org/MPL/2.0/.
Imports System.IO
Imports Component
Imports OneScript.Execution
Imports OneScript.StandardLibrary
Imports OneScript.StandardLibrary.Collections
Imports ScriptEngine
Imports ScriptEngine.HostedScript
Imports ScriptEngine.HostedScript.Extensions
Imports ScriptEngine.Hosting

Public Class EngineHelpWrapper : Implements IHostApplication

    Private ReadOnly Engine As ScriptingEngine
    Private ReadOnly Hosted As HostedScriptEngine
    Private ReadOnly TestRunner As ExternalTestRunner
    Public ReadOnly Process As IBslProcess

    Public Sub New()
        Engine = DefaultEngineBuilder.Create().
            SetupConfiguration(Function(provider)
                               End Function).
            SetDefaultOptions().
            UseImports().
            UseNativeRuntime().
            UseFileSystemLibraries().
            Build()

        Engine.AttachAssembly(Reflection.Assembly.GetAssembly(GetType(ArrayImpl)))
        Engine.AttachAssembly(Reflection.Assembly.GetAssembly(GetType(CalcItem)))

        Hosted = New HostedScriptEngine(Engine)
        Hosted.Initialize()

        Process = Engine.NewProcess()

        Dim Compiler = Engine.GetCompilerService
        Dim TestRunnerSource = Engine.Loader.FromString(LoadCodeFromAssemblyResource("NUnitTests.testrunner.os"))

        TestRunner = ExternalTestRunner.Create(Compiler, TestRunnerSource, Process)

    End Sub

    Private Shared Function LoadCodeFromAssemblyResource(resourceName As String) As String

        Dim asm = Reflection.Assembly.GetExecutingAssembly()
        Using ResourceStream = asm.GetManifestResourceStream(resourceName)
            Using reader = New StreamReader(ResourceStream)
                Dim codeSource = reader.ReadToEnd()
                Return codeSource
            End Using
        End Using

    End Function

    Public Sub AddTestCases(List As List(Of ExternalTestCase), resourceName As String)
        Dim testSource = Engine.Loader.FromString(LoadCodeFromAssemblyResource(resourceName))
        Dim cs = Engine.GetCompilerService()
        Dim test = ExternalTest.Create(cs, testSource, Process)
        Dim testArray = test.GetTestCases(TestRunner, Process)
        List.AddRange(testArray)
    End Sub


    Public Sub Echo(str As String, Optional status As MessageStatusEnum = MessageStatusEnum.Ordinary) Implements IHostApplication.Echo
        Console.WriteLine(str)
    End Sub

    Public Sub ShowExceptionInfo(exc As Exception) Implements IHostApplication.ShowExceptionInfo
        Console.WriteLine(exc.ToString())
    End Sub

    Public Function InputString(ByRef result As String, prompt As String, maxLen As Integer, multiline As Boolean) As Boolean Implements IHostApplication.InputString
        Throw New NotImplementedException()
    End Function

    Public Function GetCommandLineArguments() As String() Implements IHostApplication.GetCommandLineArguments
        Throw New NotImplementedException()
    End Function

End Class
