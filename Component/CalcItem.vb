' This Source Code Form is subject to the terms of the 
' Mozilla Public License, v.2.0. If a copy of the MPL 
' was not distributed with this file, You can obtain one 
' at http://mozilla.org/MPL/2.0/.
Imports OneScript.Contexts
Imports OneScript.Exceptions
Imports OneScript.Execution
Imports OneScript.Values
Imports ScriptEngine.Machine
Imports ScriptEngine.Machine.Contexts

''' <summary>
''' Определяет объект слагаемого в многочлене
''' </summary>
<ContextClass("ЭлементВычисления")>
Public Class CalcItem : Inherits AutoContext(Of CalcItem)

    Public Sub New(Value As Decimal)
        Me.Value = Value
    End Sub

    ''' <summary>
    ''' Значение элемента. Число
    ''' </summary>
    <ContextProperty("Значение")>
    Public ReadOnly Property Value As Decimal

    Public Overrides Function ToString(process As IBslProcess) As String
        Return ToString()
    End Function

    Public Overrides Function ToString() As String
        Return String.Format("[Слагаемое: Значение={0}]", Value)
    End Function

    ''' <summary>
    ''' По значению.
    ''' </summary>
    ''' <param name="value">Значение элемента. Число</param>
    ''' <returns>ЭлементВычисления</returns>
    ''' <exception cref="RuntimeException"></exception>
    <ScriptConstructor>
    Public Shared Function Constructor(ByVal Value As IValue) As CalcItem

        If TypeOf Value Is BslNumericValue Then
            Return New CalcItem(Value.AsNumber())
        End If

        If TypeOf Value Is CalcItem Then
            Dim ValueAsCalcItem = CType(Value, CalcItem)
            Return New CalcItem(ValueAsCalcItem.Value)
        End If

        Throw RuntimeException.InvalidArgumentType("Value")

    End Function

End Class
