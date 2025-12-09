using GSB_2.DAO;
using GSB_2.Models;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
// iText 9
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace GSB_2.Utils
{
    /// <summary>
    /// Provides utilities for exporting various documents to PDF format.
    /// </summary>
    public static class PdfExporter
    {
        public static void ExportPrescription(
            Prescription presc,
            Patient patient,
            User doctor,
            List<Liaison> meds)
        {
            try
            {
                // SAVE FILE DIALOG
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Title = "Enregistrer l'ordonnance";
                dialog.Filter = "PDF (*.pdf)|*.pdf";
                dialog.FileName = $"Ordonnance_{(patient.Name ?? "Patient")}_{(patient.Firstname ?? "")}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string filePath = dialog.FileName;

                // SAFE DATE PARSING
                DateTime parsedDate = presc.Validity;

                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                using (PdfWriter writer = new PdfWriter(filePath))
                using (PdfDocument pdf = new PdfDocument(writer))
                using (Document doc = new Document(pdf))
                {
                    // TITLE
                    doc.Add(new Paragraph("Ordonnance médicale")
                        .SetFont(boldFont)
                        .SetFontSize(22)
                        .SetTextAlignment(TextAlignment.CENTER));

                    doc.Add(new Paragraph("\n"));

                    // PATIENT & DOCTOR INFO
                    string patientName = (patient?.Name ?? "[Nom inconnu]") + " " + (patient?.Firstname ?? "");
                    string doctorName = (doctor?.Name ?? "[Médecin]") + " " + (doctor?.Firstname ?? "");

                    doc.Add(new Paragraph($"Patient : {patientName}"));
                    doc.Add(new Paragraph($"Médecin : Dr {doctorName}"));
                    doc.Add(new Paragraph($"Validité : {parsedDate:dd/MM/yyyy}"));

                    doc.Add(new Paragraph("\n"));

                    // TABLE
                    float[] widths = { 4, 1 };
                    Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                    table.AddHeaderCell(new Cell().Add(new Paragraph("Médicament")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("Quantité")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));

                    foreach (var entry in meds)
                    {
                        int medId = entry.MedicineId;

                        MedicineDAO medicineDAO = new MedicineDAO();
                        Medicine med = medicineDAO.GetMedicineById(medId);

                        int qty = entry.Quantity;

                        string medNameSafe = med?.Name ?? "[Nom manquant]";
                        int dosageSafe = med?.Dosage ?? 0;
                        string display = $"{medNameSafe} {dosageSafe} mg".Trim();

                        table.AddCell(new Cell().Add(new Paragraph(display)));
                        table.AddCell(new Cell().Add(new Paragraph(qty.ToString())));
                    }

                    doc.Add(table);

                    doc.Add(new Paragraph("\n\nSignature du médecin :\n\n"));

                    doc.Close();
                }

                // OPEN THE FILE
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la génération du PDF :\n" + ex.Message,
                    "Erreur PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Console.WriteLine("PDF Export Error: " + ex.ToString());
            }
        }
    }
}

