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
