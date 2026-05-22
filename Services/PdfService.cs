using HpMobileApp.Models;
using iText.Kernel.Pdf;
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
            // CREAR CARPETA REPORTES
            // OBTENER RUTA SEGUN PLATAFORMA
            string downloads;

          #if ANDROID

            downloads =
         Path.Combine(
        Android.OS.Environment
        .GetExternalStoragePublicDirectory(
        Android.OS.Environment
        .DirectoryDownloads)
        .AbsolutePath);

          #else

            downloads =
                Environment.GetFolderPath(
                    Environment.SpecialFolder
                    .MyDocuments);

         #endif

            // CARPETA REPORTES
            string carpeta =
                Path.Combine(
                    downloads,

                    "HPMobile",

                    "Reportes");

            // CREAR SI NO EXISTE
            if (!Directory.Exists(
                carpeta))
            {
                Directory.CreateDirectory(
                    carpeta);
            }

            string ruta =
                Path.Combine(
                carpeta,

                $"Reporte_{analisis.PacienteId}_{DateTime.Now
                .ToString(
                "yyyyMMdd_HHmmss")}.pdf");

            using var writer =
                new PdfWriter(
                ruta);

            using var pdf =
                new PdfDocument(
                writer);

            using var documento =
                new Document(
                pdf);

            documento.Add(
                new Paragraph(
                "DIAGNOSTICO H. PYLORI - NDIR"));

            documento.Add(
                new Paragraph(" "));

            documento.Add(
                new Paragraph(
                $"Paciente: {analisis.NombrePaciente}"));

            documento.Add(
                new Paragraph(
                $"ID: {analisis.PacienteId}"));

            documento.Add(
                new Paragraph(
                $"Fecha: {analisis.Fecha}"));

            documento.Add(
                new Paragraph(" "));

            documento.Add(
                new Paragraph(
                $"Muestra basal: {analisis.Basal:F4} V"));

            documento.Add(
                new Paragraph(
                $"Muestra enriquecida: {analisis.Enriquecido:F4} V"));

            documento.Add(
                new Paragraph(
                $"R: {analisis.R:F2}"));

            documento.Add(
                new Paragraph(
                $"Delta: {analisis.Delta:F2}%"));

            documento.Add(
                new Paragraph(
                $"SNR: {analisis.SNR:F2}"));

            documento.Add(
                new Paragraph(
                $"Umbral: {analisis.Umbral:F2}%"));

            documento.Add(
                new Paragraph(
                $"Resultado: {analisis.Resultado}"));

            documento.Flush();

            return ruta;
        }
    }
}