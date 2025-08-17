' This Source Code Form is subject to the terms of the 
' Mozilla Public License, v.2.0. If a copy of the MPL 
' was not distributed with this file, You can obtain one 
' at http://mozilla.org/MPL/2.0/.
Imports OneScript.Compilation
Imports OneScript.Contexts
Imports OneScript.Execution
Imports OneScript.Sources
Imports OneScript.StandardLibrary.Collections
Imports ScriptEngine.Machine
Imports ScriptEngine.Machine.Contexts

<ContextClass("ВнешнийТест")>
Public Class ExternalTest : Inherits AutoScriptDrivenObject(Of ExternalTestRunner)

    Public Sub New(ExecutableModule As IExecutableModule)
        MyBase.New(ExecutableModule)
    End Sub

    Public Function GetTestCases(Runner As ExternalTestRunner, Process As IBslProcess) As List(Of ExternalTestCase)

        Dim Result = New List(Of ExternalTestCase)

        Dim methodId = GetMethodNumber("ПолучитьСписокТестов")
        Dim Parameters(0) As IValue
        Parameters(0) = Runner
        Dim IValueResult As IValue = ValueFactory.Create
        CallAsFunction(methodId, Parameters, IValueResult, Process)

        If TypeOf IValueResult Is ArrayImpl Then
            For Each Element In CType(IValueResult, ArrayImpl)
                Result.Add(New ExternalTestCase(Me, Element.ExplicitString()))
            Next
        End If

        Return Result

    End Function

    Public Sub RunTest(TestName As String, Process As IBslProcess)
        Dim MethodId = GetMethodNumber(TestName)
        CallAsProcedure(MethodId, Array.Empty(Of IValue), Process)
    End Sub

    Public Shared Function Create(compiler As ICompilerFrontend, src As SourceCode, process As IBslProcess) As ExternalTest
        Return New ExternalTest(CompileModule(compiler, src, GetType(ExternalTest), process))
    End Function

End Class
