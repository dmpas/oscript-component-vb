' This Source Code Form is subject to the terms of the 
' Mozilla Public License, v.2.0. If a copy of the MPL 
' was not distributed with this file, You can obtain one 
' at http://mozilla.org/MPL/2.0/.
Imports OneScript.Contexts
Imports OneScript.StandardLibrary.Collections
Imports ScriptEngine.Machine
Imports ScriptEngine.Machine.Contexts

''' <summary>
''' Производит необходимое вычисление
''' </summary>
<ContextClass("Вычисление")>
Public Class Calculation : Inherits AutoContext(Of Calculation)

    Public Sub New()
        Items = ArrayImpl.Constructor
    End Sub

    ''' <summary>
    ''' Элементы
    ''' </summary>
    <ContextProperty("Элементы")>
    Public ReadOnly Property Items As ArrayImpl

    ''' <summary>
    ''' Вид операции, производимый над элементами
    ''' </summary>
    <ContextProperty("ВидОперации")>
    Public Property OperationType As OperationTypesEnum

    ''' <summary>
    ''' Добавляет новый элемент
    ''' </summary>
    ''' <param name="item">Число</param>
    <ContextMethod("ДобавитьЭлемент")>
    Public Sub AddItem(ByVal Item As IValue)
        Dim ItemToAdd = CalcItem.Constructor(Item)
        Items.Add(ItemToAdd)
    End Sub

    ''' <summary>
    ''' Выполняет вычисление
    ''' </summary>
    ''' <returns>Итог вычисления. Число</returns>
    <ContextMethod("Вычислить")>
    Public Function Calculate() As Decimal
        Dim Result As Decimal = If(OperationType = OperationTypesEnum.Addition, 0, 1)
        For Each Element In Items
            Dim CastedItem = CType(Element, CalcItem)
            If OperationType = OperationTypesEnum.Addition Then
                Result += CastedItem.Value
            Else
                Result *= CastedItem.Value
            End If
        Next

        Return Result

    End Function

    ''' <summary>
    ''' Конструктор по-умолчанию
    ''' </summary>
    ''' <returns>Вычисление</returns>
    <ScriptConstructor>
    Public Shared Function Constructor() As Calculation
        Return New Calculation
    End Function

    ''' <summary>
    ''' На основании Вычисления.
    ''' </summary>
    ''' <param name="calcSource">Копируемое вычисление</param>
    ''' <returns>Вычисление</returns>
    <ScriptConstructor>
    Public Shared Function Constructor(ByVal Source As Calculation) As Calculation

        Dim Result = New Calculation With {
            .OperationType = Source.OperationType
        }

        For Each Element In Source.Items
            Result.AddItem(CType(Element, CalcItem))
        Next

        Return Result

    End Function

End Class
