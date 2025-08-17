Imports OneScript.Compilation
Imports OneScript.Contexts
Imports OneScript.Execution
Imports OneScript.Sources
Imports ScriptEngine.Machine.Contexts

<ContextClass("ЗапускательТестов")>
Public Class ExternalTestRunner : Inherits AutoScriptDrivenObject(Of ExternalTestRunner)

    Public Sub New(ExecutableModule As IExecutableModule)
        MyBase.New(ExecutableModule)
    End Sub

    Public Shared Function Create(compiler As ICompilerFrontend, src As SourceCode, process As IBslProcess) As ExternalTestRunner
        Return New ExternalTestRunner(CompileModule(compiler, src, GetType(ExternalTestRunner), process))
    End Function

End Class
