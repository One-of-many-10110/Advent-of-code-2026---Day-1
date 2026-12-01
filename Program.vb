Imports System

Module Program
    Sub Main(args As String())
        Const HowMany As Integer = 2
        Dim FinalAnswer As Integer = 1
        Dim Inp As String() = GetInput(), Freq As Dictionary(Of String, Integer) = GetFrequency(Inp), Highests(HowMany) As KeyValuePair(Of String, Integer), Lowests(HowMany) As KeyValuePair(Of String, Integer)
        GetExtremes(Highests, Lowests, Freq, HowMany)
        Console.WriteLine("Highests:")
        For I As Integer = 0 To HowMany
            Console.WriteLine($"{I + 1}: {Highests(I).Key}, {Highests(I).Value}{vbCrLf}")
            FinalAnswer *= CType(Highests(I).Key, Integer)
        Next
        Console.WriteLine($"For a final result of {FinalAnswer}.")
        FinalAnswer = 1
        Console.WriteLine($"{vbCrLf}Lowests:")
        For I As Integer = 0 To HowMany
            Console.WriteLine($"{I + 1}: {Lowests(I).Key}, {Lowests(I).Value}{vbCrLf}")
            FinalAnswer *= CType(Lowests(I).Key, Integer)
        Next
        Console.WriteLine($"For a final answer of {FinalAnswer}.")
        Console.ReadKey()
    End Sub

    Sub GetExtremes(ByRef Highests As KeyValuePair(Of String, Integer)(), ByRef Lowests As KeyValuePair(Of String, Integer)(), Freq As Dictionary(Of String, Integer), HowMany As Integer)
        Dim OldValue As KeyValuePair(Of String, Integer), OldOldValue As KeyValuePair(Of String, Integer)

        For Each Pair As KeyValuePair(Of String, Integer) In Freq
            For I As Integer = 0 To HowMany
                If Highests(I).Key = Nothing Then
                    Highests(I) = Pair
                    Exit For
                ElseIf Highests(I).Value < Pair.Value Then
                    OldValue = Highests(I)
                    Highests(I) = Pair
                    For X As Integer = 1 To HowMany
                        Try
                            OldOldValue = Highests(I + X)
                            Highests(I + X) = OldValue
                            If OldOldValue.Key = Nothing Then
                                Exit For
                            End If
                            OldValue = OldOldValue
                        Catch ex As Exception
                            Exit For
                        End Try
                    Next
                    Exit For
                End If

                If Lowests(I).Key = Nothing Then
                    Lowests(I) = Pair
                    Exit For
                ElseIf Lowests(I).Value > Pair.Value Then
                    OldValue = Lowests(I)
                    Lowests(I) = Pair
                    For X As Integer = 1 To HowMany
                        Try
                            OldOldValue = Lowests(I + X)
                            Lowests(I + X) = OldValue
                            If OldOldValue.Key = Nothing Then
                                Exit For
                            End If
                            OldValue = OldOldValue
                        Catch ex As Exception
                            Exit For
                        End Try
                    Next
                    Exit For
                End If
            Next
        Next
    End Sub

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
