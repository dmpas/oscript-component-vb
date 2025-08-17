' This Source Code Form is subject to the terms of the 
' Mozilla Public License, v.2.0. If a copy of the MPL 
' was not distributed with this file, You can obtain one 
' at http://mozilla.org/MPL/2.0/.
Imports Component
Imports OneScript.StandardLibrary
Imports OneScript.StandardLibrary.Collections
Imports ScriptEngine.HostedScript
Imports ScriptEngine.HostedScript.Extensions
Imports ScriptEngine.Hosting

Module Program

    Private SCRIPTTEXT = "// Отладочный скрипт
// в котором уже подключена наша компонента
Слагаемое1 = Новый ЭлементВычисления(5);
Слагаемое2 = Новый ЭлементВычисления(Слагаемое1);

Складыватель = Новый Вычисление;
Складыватель.ДобавитьЭлемент(Слагаемое1);
Складыватель.ДобавитьЭлемент(Слагаемое2);
//Складыватель.ДобавитьЭлемент('20150601');

Сумма = Складыватель.Вычислить();

Сообщить(""Получилось: "" + Сумма);
"


    Public Function StartEngine() As HostedScriptEngine
        Dim Engine = DefaultEngineBuilder.Create().
            SetupConfiguration(Function(provider)
                               End Function).
            SetDefaultOptions().
            UseImports().
            UseNativeRuntime().
            UseFileSystemLibraries().
            Build()

        Engine.AttachAssembly(Reflection.Assembly.GetAssembly(GetType(ArrayImpl)))
        Engine.AttachAssembly(Reflection.Assembly.GetAssembly(GetType(CalcItem)))

        Dim HostedScripEngineInstance = New HostedScriptEngine(Engine)
        HostedScripEngineInstance.Initialize()

        Return HostedScripEngineInstance

    End Function

    Sub Main(args As String())

        Dim Engine = StartEngine()
        Dim Script = Engine.Loader.FromString(SCRIPTTEXT)
        Dim Process = Engine.CreateProcess(New Host(), Script)

        Dim Result = Process.Start()

        Console.WriteLine("Result = {0}", Result)

    End Sub

    Public Class Host : Implements IHostApplication

        Public Sub New()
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

End Module
