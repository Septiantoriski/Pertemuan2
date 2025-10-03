Imports System

Module Program
    Sub Main()
        ' Input data
        Console.Write("Masukkan Nama: ")
        Dim nama As String = Console.ReadLine()

        Console.Write("Masukkan Program Studi: ")
        Dim prodi As String = Console.ReadLine()

        Console.Write("Masukkan Nama Kampus: ")
        Dim kampus As String = Console.ReadLine()

        Console.Write("Masukkan Hobi: ")
        Dim hobi As String = Console.ReadLine()

        ' Output
        Console.WriteLine()
        Console.WriteLine("Halo, nama saya adalah " & nama)
        Console.WriteLine("Saya kuliah pada jurusan " & prodi & " di " & kampus)
        Console.WriteLine("Saya memiliki hobi " & hobi)

        Console.WriteLine(vbCrLf & "Tekan Enter untuk lanjut ke program operasi bilangan...")
        Console.ReadLine()
        Call OperasiBilangan()
    End Sub

    ' Program untuk operasi bilangan
    Sub OperasiBilangan()
        Console.Clear()
        Console.Write("Masukkan bilangan pertama: ")
        Dim a As Integer = Convert.ToInt32(Console.ReadLine())

        Console.Write("Masukkan bilangan kedua: ")
        Dim b As Integer = Convert.ToInt32(Console.ReadLine())

        ' Supaya hasil tidak minus, kita ambil nilai absolut (Math.Abs)
        Dim penjumlahan As Integer = a + b
        Dim perkalian As Integer = a * b
        Dim pembagian As Double = 0
        Dim modulus As Integer = 0

        ' Cek pembagian biar gak divide by zero
        If b <> 0 Then
            pembagian = Math.Abs(a / b)
            modulus = Math.Abs(a Mod b)
        Else
            Console.WriteLine("Pembagian dan modulus tidak bisa dilakukan karena bilangan kedua = 0")
        End If

        Console.WriteLine(vbCrLf & "Hasil Operasi:")
        Console.WriteLine("Penjumlahan : " & penjumlahan)
        Console.WriteLine("Perkalian   : " & perkalian)
        Console.WriteLine("Pembagian   : " & pembagian)
        Console.WriteLine("Modulus     : " & modulus)

        Console.WriteLine(vbCrLf & "Tekan Enter untuk keluar...")
        Console.ReadLine()
    End Sub
End Module

