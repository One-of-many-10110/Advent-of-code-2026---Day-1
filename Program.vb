Imports System

Module Program
    Sub Main(args As String())
        Const HowMany As Integer = 2
        Dim FinalAnswer As Integer = 1
        Dim Highests As KeyValuePair(Of String, Integer)() = GetHighest(GetFrequency(GetInput()), HowMany)
        For I As Integer = 0 To HowMany
            Console.WriteLine($"{I + 1}: {Highests(I).Key}, {Highests(I).Value}")
            Console.Write(vbCrLf)
            FinalAnswer *= CType(Highests(I).Key, Integer)
        Next
        Console.WriteLine($"For a final result of {FinalAnswer}.")
        Console.ReadKey()
    End Sub

    Function GetHighest(Freq As Dictionary(Of String, Integer), HowMany As Integer) As KeyValuePair(Of String, Integer)()
        Dim Highests(HowMany) As KeyValuePair(Of String, Integer), OldValue As KeyValuePair(Of String, Integer), OldOldValue As KeyValuePair(Of String, Integer)
        For Each Pair As KeyValuePair(Of String, Integer) In Freq
            For I As Integer = 0 To HowMany
                Try
                    If Highests(I).Value < Pair.Value Then
                        OldValue = Highests(I)
                        Highests(I) = Pair
                        For X As Integer = 1 To HowMany
                            Try
                                OldOldValue = Highests(I + X)
                                Highests(I + X) = OldValue
                                OldValue = OldOldValue
                            Catch ex As Exception
                                Exit For
                            End Try
                        Next
                        Exit For
                    End If
                Catch Ex As Exception
                    Highests(I) = Pair
                End Try
            Next
        Next
        Return Highests
    End Function

    Function GetFrequency(Data As String()) As Dictionary(Of String, Integer)
        Dim Frequency As New Dictionary(Of String, Integer)
        For Each ID As String In Data
            Try
                Frequency(ID) += 1
            Catch ex As Exception
                Frequency.Add(ID, 1)
            End Try
        Next
        Return Frequency
    End Function

    Function GetInput() As String()
        Dim FilePath As String = IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "..\..\..\", "Input.txt")
        Dim FileReader As String() = IO.File.ReadAllText(FilePath).Split(vbCrLf)
        Return FileReader
    End Function
End Module
