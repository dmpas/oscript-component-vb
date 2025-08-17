' This Source Code Form is subject to the terms of the 
' Mozilla Public License, v.2.0. If a copy of the MPL 
' was not distributed with this file, You can obtain one 
' at http://mozilla.org/MPL/2.0/.
Imports Component
Imports NUnit.Framework

Namespace NUnitTests

    Public Class MainTestClass

		Public Shared ReadOnly Host As EngineHelpWrapper = New EngineHelpWrapper()

		<SetUp>
        Public Sub Setup()
        End Sub

		<Test>
		Public Sub TestAsInternalObject()

			Dim item1 = New CalcItem(1)
			Dim item2 = New CalcItem(2)
			Dim sum = New Calculation()

			sum.AddItem(item1)
			sum.AddItem(item2)

			Assert.AreEqual(sum.Calculate(), 3)

			sum.AddItem(New CalcItem(3))
			Assert.AreEqual(sum.Calculate(), 6)

			sum.AddItem(New CalcItem(-1))
			Assert.AreEqual(sum.Calculate(), 5)

		End Sub

		<Test, TestCaseSource("GetExternalTests")>
		Public Sub TestAsExternalObjects(TestCase As ExternalTestCase)
			TestCase.Run(Host.Process)
		End Sub

		Public Shared Function GetExternalTests() As ExternalTestCase()

			Dim Result = New List(Of ExternalTestCase)
			Host.AddTestCases(Result, "NUnitTests.external.os")
			Return Result.ToArray()

		End Function

	End Class

End Namespace