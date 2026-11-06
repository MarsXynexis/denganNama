Public Class HasilFuzzy

    Public Property NilaiPedagogik As Double

    Public Property NilaiProfesional As Double

    Public Property NilaiKepribadian As Double

    Public Property NilaiSosial As Double

    Public Property SkorAkhir As Double

    Public Property Predikat As String

    Public Property Rekomendasi As String

End Class

Public Class FuzzyEngine

    Public Structure AturanFuzzy
        Public P As Integer
        Public Pr As Integer
        Public K As Integer
        Public S As Integer
        Public Z As Double
        Public Predikat As String
        Public Rekomendasi As String

        Public Sub New(ped As Integer, prof As Integer, kep As Integer, sos As Integer, outputZ As Double, pred As String, rek As String)
            P = ped
            Pr = prof
            K = kep
            S = sos
            Z = outputZ
            Predikat = pred
            Rekomendasi = rek
        End Sub
    End Structure

    Private Shared ReadOnly DaftarAturan As List(Of AturanFuzzy) = Inisialisasi81Aturan()

    Public Shared Function MuKurang(x As Double) As Double
        If x <= 2.0 Then
            Return 1.0
        ElseIf x < 3.0 Then
            Return 3.0 - x
        Else
            Return 0.0
        End If
    End Function

    Public Shared Function MuCukup(x As Double) As Double
        If x <= 2.0 OrElse x >= 4.0 Then
            Return 0.0
        ElseIf x <= 3.0 Then
            Return x - 2.0
        Else
            Return 4.0 - x
        End If
    End Function

    Public Shared Function MuBaik(x As Double) As Double
        If x <= 3.0 Then
            Return 0.0
        ElseIf x < 4.0 Then
            Return x - 3.0
        Else
            Return 1.0
        End If
    End Function

    Private Shared Function AmbilDerajat(x As Double, himpunan As Integer) As Double
        Select Case himpunan
            Case 0
                Return MuKurang(x)
            Case 1
                Return MuCukup(x)
            Case 2
                Return MuBaik(x)
            Case Else
                Return 0.0
        End Select
    End Function

    Public Shared Function Hitung(ped As Double, prof As Double, kep As Double, sos As Double) As HasilFuzzy
        Dim pClamped As Double = Math.Max(1.0, Math.Min(5.0, ped))
        Dim prClamped As Double = Math.Max(1.0, Math.Min(5.0, prof))
        Dim kClamped As Double = Math.Max(1.0, Math.Min(5.0, kep))
        Dim sClamped As Double = Math.Max(1.0, Math.Min(5.0, sos))

        Dim sumAlpha As Double = 0.0
        Dim sumAlphaZ As Double = 0.0

        Dim maxAlpha As Double = -1.0
        Dim bestZ As Double = 100.0
        Dim bestRekomendasi As String = "Pertahankan kinerja pengajaran dan lakukan perbaikan berkelanjutan."

        For Each aturan In DaftarAturan
            Dim muP As Double = AmbilDerajat(pClamped, aturan.P)
            Dim muPr As Double = AmbilDerajat(prClamped, aturan.Pr)
            Dim muK As Double = AmbilDerajat(kClamped, aturan.K)
            Dim muS As Double = AmbilDerajat(sClamped, aturan.S)

            Dim alpha As Double = Math.Min(Math.Min(muP, muPr), Math.Min(muK, muS))

            If alpha > 0.0 Then
                sumAlpha += alpha
                sumAlphaZ += (alpha * aturan.Z)

                If alpha > maxAlpha OrElse (Math.Abs(alpha - maxAlpha) < 0.0001 AndAlso aturan.Z < bestZ) Then
                    maxAlpha = alpha
                    bestZ = aturan.Z
                    bestRekomendasi = aturan.Rekomendasi
                End If
            End If
        Next

        Dim skorAkhir As Double = 60.0
        If sumAlpha > 0.0 Then
            skorAkhir = sumAlphaZ / sumAlpha
        End If

        Dim muKKep As Double = MuKurang(kClamped)
        Dim muKSos As Double = MuKurang(sClamped)

        If (muKKep >= 0.5 OrElse muKSos >= 0.5) AndAlso skorAkhir >= 70.0 Then
            skorAkhir = 60.0
        End If

        Dim predikatAkhir As String
        If skorAkhir >= 85.0 Then
            predikatAkhir = "Sangat Baik"
        ElseIf skorAkhir >= 70.0 Then
            predikatAkhir = "Baik"
        ElseIf skorAkhir >= 55.0 Then
            predikatAkhir = "Cukup"
        Else
            predikatAkhir = "Perlu Pembinaan"
        End If

        Dim hasil As New HasilFuzzy With {
            .NilaiPedagogik = pClamped,
            .NilaiProfesional = prClamped,
            .NilaiKepribadian = kClamped,
            .NilaiSosial = sClamped,
            .SkorAkhir = Math.Round(skorAkhir, 2),
            .Predikat = predikatAkhir,
            .Rekomendasi = bestRekomendasi
        }

        Return hasil
    End Function

    Private Shared Function Inisialisasi81Aturan() As List(Of AturanFuzzy)
        Dim list As New List(Of AturanFuzzy)()

        list.Add(New AturanFuzzy(2, 2, 2, 2, 95, "Sangat Baik", "Pertahankan kinerja unggul & direkomendasikan penghargaan"))
        list.Add(New AturanFuzzy(2, 2, 2, 1, 75, "Baik", "Kinerja sangat baik, tingkatkan keterbukaan komunikasi mhs"))
        list.Add(New AturanFuzzy(2, 2, 2, 0, 40, "Perlu Pembinaan", "Wajib pembinaan komunikasi & perlakuan adil ke mhs"))
        list.Add(New AturanFuzzy(2, 2, 1, 2, 75, "Baik", "Pengajaran sangat baik, pertahankan konsistensi sikap & keteladanan"))
        list.Add(New AturanFuzzy(2, 2, 1, 1, 60, "Cukup", "Pengajaran baik, tingkatkan kedisiplinan dan pendekatan sosial"))
        list.Add(New AturanFuzzy(2, 2, 1, 0, 40, "Perlu Pembinaan", "Pengajaran baik namun komunikasi sosial kurang memadai"))
        list.Add(New AturanFuzzy(2, 2, 0, 2, 40, "Perlu Pembinaan", "Pengajaran unggul namun wajib pembinaan kepribadian/etika"))
        list.Add(New AturanFuzzy(2, 2, 0, 1, 40, "Perlu Pembinaan", "Wajib pembinaan kepribadian, ketertiban, dan keteladanan"))
        list.Add(New AturanFuzzy(2, 2, 0, 0, 40, "Perlu Pembinaan", "Wajib konseling intensif etika dan interaksi mahasiswa"))

        list.Add(New AturanFuzzy(2, 1, 2, 2, 75, "Baik", "Pedagogik unggul, perbarui referensi dan kemutakhiran bahan ajar"))
        list.Add(New AturanFuzzy(2, 1, 2, 1, 75, "Baik", "Pertahankan pedagogik, tingkatkan keaktifan riset & materi ajar"))
        list.Add(New AturanFuzzy(2, 1, 2, 0, 40, "Perlu Pembinaan", "Perlu peningkatan materi serta perbaikan komunikasi mhs"))
        list.Add(New AturanFuzzy(2, 1, 1, 2, 60, "Cukup", "Tingkatkan kemutakhiran materi kuliah dan kepribadian dosen"))
        list.Add(New AturanFuzzy(2, 1, 1, 1, 60, "Cukup", "Kinerja standar, ikuti pelatihan pengembangan materi perkuliahan"))
        list.Add(New AturanFuzzy(2, 1, 1, 0, 40, "Perlu Pembinaan", "Perlu pembinaan komunikasi dan pembaruan materi ajar"))
        list.Add(New AturanFuzzy(2, 1, 0, 2, 40, "Perlu Pembinaan", "Wajib pembinaan etika & sikap dosen"))
        list.Add(New AturanFuzzy(2, 1, 0, 1, 40, "Perlu Pembinaan", "Wajib pembinaan kepribadian dan pembaruan materi ajar"))
        list.Add(New AturanFuzzy(2, 1, 0, 0, 40, "Perlu Pembinaan", "Wajib pembinaan etika dan komunikasi sosial"))

        list.Add(New AturanFuzzy(2, 0, 2, 2, 60, "Cukup", "Cara mengajar baik namun bahan ajar kurang relevan/mutakhir"))
        list.Add(New AturanFuzzy(2, 0, 2, 1, 60, "Cukup", "Perlu peningkatan penguasaan materi perkuliahan"))
        list.Add(New AturanFuzzy(2, 0, 2, 0, 40, "Perlu Pembinaan", "Wajib pembinaan materi ajar dan komunikasi mahasiswa"))
        list.Add(New AturanFuzzy(2, 0, 1, 2, 60, "Cukup", "Perlu pendalaman materi bidang studi yang diajarkan"))
        list.Add(New AturanFuzzy(2, 0, 1, 1, 40, "Perlu Pembinaan", "Penguasaan materi kurang, wajib perbaikan silabus & RPS"))
        list.Add(New AturanFuzzy(2, 0, 1, 0, 40, "Perlu Pembinaan", "Pembinaan penguasaan materi dan komunikasi"))
        list.Add(New AturanFuzzy(2, 0, 0, 2, 40, "Perlu Pembinaan", "Wajib pembinaan materi dan etika dosen"))
        list.Add(New AturanFuzzy(2, 0, 0, 1, 40, "Perlu Pembinaan", "Wajib evaluasi materi dan kepribadian mengajar"))
        list.Add(New AturanFuzzy(2, 0, 0, 0, 40, "Perlu Pembinaan", "Evaluasi total materi, sikap, dan komunikasi"))

        list.Add(New AturanFuzzy(1, 2, 2, 2, 75, "Baik", "Materi ajar sangat luas, tingkatkan variasi metode pengajaran"))
        list.Add(New AturanFuzzy(1, 2, 2, 1, 75, "Baik", "Materi bagus, tingkatkan interaktivitas suasana kelas"))
        list.Add(New AturanFuzzy(1, 2, 2, 0, 40, "Perlu Pembinaan", "Materi bagus namun komunikasi sosial perlu dibina"))
        list.Add(New AturanFuzzy(1, 2, 1, 2, 60, "Cukup", "Kinerja cukup, ikuti pelatihan metodologi pengajaran modern"))
        list.Add(New AturanFuzzy(1, 2, 1, 1, 60, "Cukup", "Kinerja standar, tingkatkan teknik pengajaran di kelas"))
        list.Add(New AturanFuzzy(1, 2, 1, 0, 40, "Perlu Pembinaan", "Pembinaan komunikasi dan teknik mengajar"))
        list.Add(New AturanFuzzy(1, 2, 0, 2, 40, "Perlu Pembinaan", "Materi bagus namun wajib pembinaan kepribadian dosen"))
        list.Add(New AturanFuzzy(1, 2, 0, 1, 40, "Perlu Pembinaan", "Wajib pembinaan etika mengajar dan manajemen kelas"))
        list.Add(New AturanFuzzy(1, 2, 0, 0, 40, "Perlu Pembinaan", "Wajib pembinaan etika dosen dan pendekatan mahasiswa"))

        list.Add(New AturanFuzzy(1, 1, 2, 2, 60, "Cukup", "Sikap dan sosial sangat baik, tingkatkan pengajaran dan materi"))
        list.Add(New AturanFuzzy(1, 1, 2, 1, 60, "Cukup", "Hubungan mahasiswa baik, tingkatkan kualitas pengajaran"))
        list.Add(New AturanFuzzy(1, 1, 2, 0, 40, "Perlu Pembinaan", "Perlu peningkatan pengajaran dan komunikasi sosial"))
        list.Add(New AturanFuzzy(1, 1, 1, 2, 60, "Cukup", "Kinerja umum cukup, ikuti pelatihan pedagogik berkala"))
        list.Add(New AturanFuzzy(1, 1, 1, 1, 60, "Cukup", "Kinerja rata-rata standar, perlu peningkatan menyeluruh"))
        list.Add(New AturanFuzzy(1, 1, 1, 0, 40, "Perlu Pembinaan", "Kinerja cukup namun interaksi mahasiswa kurang"))
        list.Add(New AturanFuzzy(1, 1, 0, 2, 40, "Perlu Pembinaan", "Wajib pembinaan kepribadian dan kedisiplinan"))
        list.Add(New AturanFuzzy(1, 1, 0, 1, 40, "Perlu Pembinaan", "Wajib pembinaan kepribadian dan metodologi mengajar"))
        list.Add(New AturanFuzzy(1, 1, 0, 0, 40, "Perlu Pembinaan", "Wajib pembinaan kepribadian dan komunikasi"))

        list.Add(New AturanFuzzy(1, 0, 2, 2, 40, "Perlu Pembinaan", "Penguasaan materi kurang, wajib perbarui bahan kuliah"))
        list.Add(New AturanFuzzy(1, 0, 2, 1, 40, "Perlu Pembinaan", "Wajib pelatihan pengayaan materi mata kuliah"))
        list.Add(New AturanFuzzy(1, 0, 2, 0, 40, "Perlu Pembinaan", "Evaluasi materi ajar dan komunikasi kelas"))
        list.Add(New AturanFuzzy(1, 0, 1, 2, 40, "Perlu Pembinaan", "Wajib pelatihan materi bidang studi"))
        list.Add(New AturanFuzzy(1, 0, 1, 1, 40, "Perlu Pembinaan", "Pembinaan intensif materi dan cara penyampaian"))
        list.Add(New AturanFuzzy(1, 0, 1, 0, 40, "Perlu Pembinaan", "Evaluasi menyeluruh materi dan sikap"))
        list.Add(New AturanFuzzy(1, 0, 0, 2, 40, "Perlu Pembinaan", "Evaluasi materi dan pembinaan kepribadian"))
        list.Add(New AturanFuzzy(1, 0, 0, 1, 40, "Perlu Pembinaan", "Evaluasi materi dan pembinaan etika"))
        list.Add(New AturanFuzzy(1, 0, 0, 0, 40, "Perlu Pembinaan", "Pembinaan intensif akademik dan karakter"))

        list.Add(New AturanFuzzy(0, 2, 2, 2, 60, "Cukup", "Materi unggul namun metode mengajar sangat monoton, wajib pelatihan"))
        list.Add(New AturanFuzzy(0, 2, 2, 1, 60, "Cukup", "Kuasai materi namun perlu kursus teknik mengajar & media"))
        list.Add(New AturanFuzzy(0, 2, 2, 0, 40, "Perlu Pembinaan", "Pelatihan mengajar dan perbaikan komunikasi"))
        list.Add(New AturanFuzzy(0, 2, 1, 2, 40, "Perlu Pembinaan", "Wajib pelatihan penyusunan RPS dan variasi mengajar"))
        list.Add(New AturanFuzzy(0, 2, 1, 1, 40, "Perlu Pembinaan", "Pelatihan pengajaran dan manajemen suasana kelas"))
        list.Add(New AturanFuzzy(0, 2, 1, 0, 40, "Perlu Pembinaan", "Pelatihan pedagogik dan pembinaan komunikasi"))
        list.Add(New AturanFuzzy(0, 2, 0, 2, 40, "Perlu Pembinaan", "Wajib pembinaan etika dan pelatihan pedagogik"))
        list.Add(New AturanFuzzy(0, 2, 0, 1, 40, "Perlu Pembinaan", "Wajib pembinaan karakter dan pedagogik"))
        list.Add(New AturanFuzzy(0, 2, 0, 0, 40, "Perlu Pembinaan", "Evaluasi komprehensif pedagogik dan etika"))

        list.Add(New AturanFuzzy(0, 1, 2, 2, 40, "Perlu Pembinaan", "Hubungan baik namun cara mengajar kurang, wajib pelatihan"))
        list.Add(New AturanFuzzy(0, 1, 2, 1, 40, "Perlu Pembinaan", "Wajib pelatihan metode pengajaran dan RPS"))
        list.Add(New AturanFuzzy(0, 1, 2, 0, 40, "Perlu Pembinaan", "Pembinaan pedagogik dan pendekatan mhs"))
        list.Add(New AturanFuzzy(0, 1, 1, 2, 40, "Perlu Pembinaan", "Wajib bimbingan teknis pembelajaran perguruan tinggi"))
        list.Add(New AturanFuzzy(0, 1, 1, 1, 40, "Perlu Pembinaan", "Wajib pelatihan dasar keterampilan instruksional (PEKERTI)"))
        list.Add(New AturanFuzzy(0, 1, 1, 0, 40, "Perlu Pembinaan", "Pembinaan pedagogik dan etika komunikasi"))
        list.Add(New AturanFuzzy(0, 1, 0, 2, 40, "Perlu Pembinaan", "Wajib pembinaan kepribadian dan pelatihan mengajar"))
        list.Add(New AturanFuzzy(0, 1, 0, 1, 40, "Perlu Pembinaan", "Pembinaan intensif pedagogik dan kepribadian"))
        list.Add(New AturanFuzzy(0, 1, 0, 0, 40, "Perlu Pembinaan", "Pembinaan serius akademik dan karakter"))

        list.Add(New AturanFuzzy(0, 0, 2, 2, 40, "Perlu Pembinaan", "Kepribadian baik namun aspek akademik (pedagogik & materi) kurang"))
        list.Add(New AturanFuzzy(0, 0, 2, 1, 40, "Perlu Pembinaan", "Wajib pelatihan intensif PEKERTI & pendalaman materi"))
        list.Add(New AturanFuzzy(0, 0, 2, 0, 40, "Perlu Pembinaan", "Evaluasi kemampuan akademik dan komunikasi"))
        list.Add(New AturanFuzzy(0, 0, 1, 2, 40, "Perlu Pembinaan", "Wajib pembinaan akademik mendasar"))
        list.Add(New AturanFuzzy(0, 0, 1, 1, 40, "Perlu Pembinaan", "Kinerja di bawah standar, wajib evaluasi penugasan mengajar"))
        list.Add(New AturanFuzzy(0, 0, 1, 0, 40, "Perlu Pembinaan", "Evaluasi beban mengajar dan pembinaan"))
        list.Add(New AturanFuzzy(0, 0, 0, 2, 40, "Perlu Pembinaan", "Evaluasi total akademik dan etika"))
        list.Add(New AturanFuzzy(0, 0, 0, 1, 40, "Perlu Pembinaan", "Evaluasi total kinerja dan kepribadian"))
        list.Add(New AturanFuzzy(0, 0, 0, 0, 40, "Perlu Pembinaan", "Kinerja sangat tidak memuaskan pada seluruh aspek kompetensi"))

        Return list
    End Function

End Class
