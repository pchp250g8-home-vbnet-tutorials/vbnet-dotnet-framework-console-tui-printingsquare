Imports System.Threading

Module Module1

    Sub Main()
        Dim strLine = "Hello,World!!! Printing Square!!!"
        Console.Clear()
        Console.CursorVisible = False
        For i As Integer = 0 To strLine.Length - 1
            Console.SetCursorPosition(10 + i, 10)
            Console.Write(strLine(i) + ChrW(&H2588))
            Thread.Sleep(500)
        Next i
        Console.SetCursorPosition(10, 10)
        Console.Write(strLine & " ")
        Console.ReadKey()
    End Sub

End Module
