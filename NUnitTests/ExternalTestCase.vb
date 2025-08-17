' This Source Code Form is subject to the terms of the 
' Mozilla Public License, v.2.0. If a copy of the MPL 
' was not distributed with this file, You can obtain one 
' at http://mozilla.org/MPL/2.0/.
Imports OneScript.Execution

Public Class ExternalTestCase

    Public ReadOnly Test As ExternalTest
    Public ReadOnly TestName As String

    Public Sub New(TestParameter As ExternalTest, TestNameParameter As String)
        Test = TestParameter
        TestName = TestNameParameter
    End Sub

    Public Sub Run(Process As IBslProcess)
        Test.RunTest(TestName, Process)
    End Sub

    Public Overrides Function ToString() As String
        Return TestName
    End Function

End Class
