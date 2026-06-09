using HpMobileApp.Models;

using iText.Kernel.Pdf;
using iText.Kernel.Colors;

using iText.Layout;
using iText.Layout.Element;

#if ANDROID
using Android.OS;
#endif

namespace HpMobileApp.Services
{
    public class PdfService
    {
        public async Task<string>
        GenerarReporte(
            Analisis analisis)
        {
            // ==========================
            // RUTA DESCARGAS
            // ==========================

            string downloads;

#if ANDROID

            downloads =
                Path.Combine(
                    Android.OS.Environment
                    .GetExternalStoragePublicDirectory(
                        Android.OS.Environment.DirectoryDownloads)
                    .AbsolutePath);

#else

            downloads =
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments);

#endif

            // ==========================
            // CARPETA REPORTES
            // ==========================

            string carpeta =
                Path.Combine(
                    downloads,
                    "HPMobile",
                    "Reportes");

            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            string ruta =
                Path.Combine(
                    carpeta,
                    $"Reporte_{analisis.PacienteId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

            // ==========================
            // CREAR PDF
            // ==========================

            using var writer =
                new PdfWriter(ruta);

            using var pdf =
                new PdfDocument(writer);

            using var documento =
                new Document(pdf);

            // ==========================
            // ENCABEZADO
            // ==========================

            Paragraph titulo =
                new Paragraph("HSPECTRE-001");

            titulo.SetFontSize(24);

            titulo.SetTextAlignment(
                iText.Layout.Properties.TextAlignment.CENTER);

            documento.Add(titulo);

            Paragraph subtitulo =
                new Paragraph(
                    "Sistema de Espectrofotometría NDIR");

            subtitulo.SetFontSize(12);

            subtitulo.SetFontColor(
                ColorConstants.GRAY);

            subtitulo.SetTextAlignment(
                iText.Layout.Properties.TextAlignment.CENTER);

            documento.Add(subtitulo);

            documento.Add(
                new Paragraph(" "));

            documento.Add(
                new Paragraph(
                    "________________________________________________"));

            documento.Add(
                new Paragraph(" "));

            // ==========================
            // DATOS DEL PACIENTE
            // ==========================

            Paragraph datosTitulo =
                new Paragraph(
                    "DATOS DEL PACIENTE");

            datosTitulo.SetFontSize(14);

            documento.Add(datosTitulo);

            documento.Add(
                new Paragraph(
                    $"Paciente: {analisis.NombrePaciente}"));

            documento.Add(
                new Paragraph(
                    $"ID del paciente: {analisis.PacienteId}"));

            documento.Add(
                new Paragraph(
                    $"Fecha del análisis: {analisis.Fecha}"));

            documento.Add(
                new Paragraph(" "));

            // ==========================
            // TABLA DE RESULTADOS
            // ==========================

            Table tabla =
                new Table(2);

            tabla.UseAllAvailableWidth();

            tabla.AddHeaderCell("Parámetro");
            tabla.AddHeaderCell("Valor");

            tabla.AddCell("Muestra Basal");
            tabla.AddCell(
                $"{analisis.Basal:F4} V");

            tabla.AddCell("Muestra Enriquecida");
            tabla.AddCell(
                $"{analisis.Enriquecido:F4} V");

            tabla.AddCell("Relación R");
            tabla.AddCell(
                $"{analisis.R:F2}");

            tabla.AddCell("Delta (%)");
            tabla.AddCell(
                $"{analisis.Delta:F2}%");

            tabla.AddCell("SNR");
            tabla.AddCell(
                $"{analisis.SNR:F2}");

            tabla.AddCell("Umbral");
            tabla.AddCell(
                $"{analisis.Umbral:F2}%");

            tabla.AddCell("Número de Lecturas");
            tabla.AddCell(
                analisis.NumeroLecturas.ToString());

            documento.Add(tabla);

            documento.Add(
                new Paragraph(" "));

            // ==========================
            // RESULTADO FINAL
            // ==========================

            Paragraph resultado =
                new Paragraph(
                    $"RESULTADO: {analisis.Resultado}");

            resultado.SetFontSize(20);

            resultado.SetTextAlignment(
                iText.Layout.Properties.TextAlignment.CENTER);

            if (analisis.Resultado == "APTO")
            {
                resultado.SetFontColor(
                    ColorConstants.GREEN);
            }
            else
            {
                resultado.SetFontColor(
                    ColorConstants.RED);
            }

            documento.Add(resultado);

            documento.Add(
                new Paragraph(" "));

            // ==========================
            // OBSERVACIONES
            // ==========================

            Paragraph observaciones =
                new Paragraph(
                    "OBSERVACIONES");

            observaciones.SetFontSize(14);

            documento.Add(observaciones);

            documento.Add(

                new Paragraph(
                    "Los resultados fueron obtenidos mediante el sistema HSPECTRE-001 para el análisis de muestras utilizando espectrofotometría infrarroja no dispersiva (NDIR). Las métricas presentadas corresponden a los valores calculados a partir de las mediciones basal y enriquecida registradas durante el procedimiento.")
            );

            documento.Add(
                new Paragraph(" "));

            documento.Add(
                new Paragraph(
                    "________________________________________________"));

            documento.Add(
                new Paragraph(" "));

            // ==========================
            // PIE DE PÁGINA
            // ==========================

            Paragraph pie =
                new Paragraph(
                    $"Reporte generado automáticamente el {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

            pie.SetFontSize(10);

            pie.SetFontColor(
                ColorConstants.GRAY);

            pie.SetTextAlignment(
                iText.Layout.Properties.TextAlignment.RIGHT);

            documento.Add(pie);

            documento.Flush();

            return ruta;
        }
    }
}