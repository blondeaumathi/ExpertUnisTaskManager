using ClosedXML.Excel;
using ExpertUnis.DTOs;
using System.Globalization;

namespace ExpertUnis.Services;

/// <summary>
/// Implémentation du service d'export Excel
/// </summary>
public class ExcelExportService : IExcelExportService
{
    private readonly ILogger<ExcelExportService> _logger;

    public ExcelExportService(ILogger<ExcelExportService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Exporte une liste de tâches en format Excel
    /// </summary>
    public async Task<byte[]> ExportTasksToExcelAsync(List<TacheDto> tasks, string fileName = "Taches.xlsx")
    {
        return await Task.Run(() =>
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Taches");

                    // Headers
                    var headers = new[] 
                    { 
                        "ID", "Titre", "Client", "Service", "Responsable", 
                        "Créée le", "Échéance", "Priorité", "Statut", 
                        "En retard", "Jours restants", "Commentaire"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = worksheet.Cell(1, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

                    // Data
                    for (int row = 0; row < tasks.Count; row++)
                    {
                        var task = tasks[row];
                        var currentRow = row + 2;

                        worksheet.Cell(currentRow, 1).Value = task.Id.ToString();
                        worksheet.Cell(currentRow, 2).Value = task.Title;
                        worksheet.Cell(currentRow, 3).Value = task.ClientName ?? "N/A";
                        worksheet.Cell(currentRow, 4).Value = task.Service;
                        worksheet.Cell(currentRow, 5).Value = task.ResponsibleUserName ?? "N/A";
                        worksheet.Cell(currentRow, 6).Value = task.CreatedAt.ToString("yyyy-MM-dd");
                        worksheet.Cell(currentRow, 7).Value = task.Deadline.ToString("yyyy-MM-dd");
                        worksheet.Cell(currentRow, 8).Value = task.Priority;
                        worksheet.Cell(currentRow, 9).Value = task.Status;
                        worksheet.Cell(currentRow, 10).Value = task.IsOverdue ? "Oui" : "Non";
                        worksheet.Cell(currentRow, 11).Value = task.DaysUntilDeadline;
                        worksheet.Cell(currentRow, 12).Value = task.InternalComment ?? "";

                        // Style
                        if (task.IsOverdue)
                        {
                            worksheet.Row(currentRow).Style.Fill.BackgroundColor = XLColor.LightPink;
                        }
                    }

                    // Autofit columns
                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de l'export des tâches en Excel: {ex.Message}");
                throw;
            }
        });
    }

    /// <summary>
    /// Exporte une liste de clients en format Excel
    /// </summary>
    public async Task<byte[]> ExportClientsToExcelAsync(List<ClientDto> clients, string fileName = "Clients.xlsx")
    {
        return await Task.Run(() =>
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Clients");

                    // Headers
                    var headers = new[] 
                    { 
                        "ID", "Entreprise", "Nom", "Prénom", "Services", 
                        "Responsable", "Créé le", "Modifié le", "Nombre de tâches", "Notes"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = worksheet.Cell(1, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

                    // Data
                    for (int row = 0; row < clients.Count; row++)
                    {
                        var client = clients[row];
                        var currentRow = row + 2;

                        worksheet.Cell(currentRow, 1).Value = client.Id.ToString();
                        worksheet.Cell(currentRow, 2).Value = client.CompanyName;
                        worksheet.Cell(currentRow, 3).Value = client.LastName ?? "";
                        worksheet.Cell(currentRow, 4).Value = client.FirstName ?? "";
                        worksheet.Cell(currentRow, 5).Value = string.Join(", ", client.Services);
                        worksheet.Cell(currentRow, 6).Value = client.ResponsibleUserName ?? "N/A";
                        worksheet.Cell(currentRow, 7).Value = client.CreatedAt.ToString("yyyy-MM-dd");
                        worksheet.Cell(currentRow, 8).Value = client.UpdatedAt?.ToString("yyyy-MM-dd") ?? "";
                        worksheet.Cell(currentRow, 9).Value = client.TaskCount;
                        worksheet.Cell(currentRow, 10).Value = client.Notes ?? "";
                    }

                    // Autofit columns
                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de l'export des clients en Excel: {ex.Message}");
                throw;
            }
        });
    }

    /// <summary>
    /// Exporte les statistiques du dashboard en format Excel
    /// </summary>
    public async Task<byte[]> ExportDashboardToExcelAsync(DashboardStatsDto stats, string fileName = "Dashboard.xlsx")
    {
        return await Task.Run(() =>
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    // Sheet 1: Statistiques globales
                    var statsSheet = workbook.Worksheets.Add("Statistiques");

                    statsSheet.Cell(1, 1).Value = "Statistiques Globales";
                    statsSheet.Cell(1, 1).Style.Font.Bold = true;
                    statsSheet.Cell(1, 1).Style.Font.FontSize = 14;

                    statsSheet.Cell(3, 1).Value = "Tâches en cours:";
                    statsSheet.Cell(3, 2).Value = stats.TotalTasksInProgress;

                    statsSheet.Cell(4, 1).Value = "Tâches en retard:";
                    statsSheet.Cell(4, 2).Value = stats.OverdueTasks;

                    statsSheet.Cell(5, 1).Value = "Tâches dues dans 7 jours:";
                    statsSheet.Cell(5, 2).Value = stats.TasksDueWithin7Days;

                    statsSheet.Cell(6, 1).Value = "Tâches complétées ce mois:";
                    statsSheet.Cell(6, 2).Value = stats.CompletedTasksThisMonth;

                    // Sheet 2: Tâches par service
                    if (stats.TasksByService.Count > 0)
                    {
                        var serviceSheet = workbook.Worksheets.Add("Par service");
                        serviceSheet.Cell(1, 1).Value = "Service";
                        serviceSheet.Cell(1, 2).Value = "Nombre de tâches";
                        serviceSheet.Cell(1, 1).Style.Font.Bold = true;
                        serviceSheet.Cell(1, 2).Style.Font.Bold = true;

                        int row = 2;
                        foreach (var kvp in stats.TasksByService)
                        {
                            serviceSheet.Cell(row, 1).Value = kvp.Key;
                            serviceSheet.Cell(row, 2).Value = kvp.Value;
                            row++;
                        }
                        serviceSheet.Columns().AdjustToContents();
                    }

                    // Sheet 3: Tâches par statut
                    if (stats.TasksByStatus.Count > 0)
                    {
                        var statusSheet = workbook.Worksheets.Add("Par statut");
                        statusSheet.Cell(1, 1).Value = "Statut";
                        statusSheet.Cell(1, 2).Value = "Nombre de tâches";
                        statusSheet.Cell(1, 1).Style.Font.Bold = true;
                        statusSheet.Cell(1, 2).Style.Font.Bold = true;

                        int row = 2;
                        foreach (var kvp in stats.TasksByStatus)
                        {
                            statusSheet.Cell(row, 1).Value = kvp.Key;
                            statusSheet.Cell(row, 2).Value = kvp.Value;
                            row++;
                        }
                        statusSheet.Columns().AdjustToContents();
                    }

                    // Sheet 4: Tâches urgentes
                    if (stats.UrgentTasks.Count > 0)
                    {
                        var urgentSheet = workbook.Worksheets.Add("Tâches urgentes");

                        var headers = new[] { "Titre", "Client", "Échéance", "Priorité", "En retard" };
                        for (int i = 0; i < headers.Length; i++)
                        {
                            var cell = urgentSheet.Cell(1, i + 1);
                            cell.Value = headers[i];
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                        }

                        for (int row = 0; row < stats.UrgentTasks.Count; row++)
                        {
                            var task = stats.UrgentTasks[row];
                            var currentRow = row + 2;

                            urgentSheet.Cell(currentRow, 1).Value = task.Title;
                            urgentSheet.Cell(currentRow, 2).Value = task.ClientName ?? "N/A";
                            urgentSheet.Cell(currentRow, 3).Value = task.Deadline.ToString("yyyy-MM-dd");
                            urgentSheet.Cell(currentRow, 4).Value = task.Priority;
                            urgentSheet.Cell(currentRow, 5).Value = task.IsOverdue ? "Oui" : "Non";

                            if (task.IsOverdue)
                            {
                                urgentSheet.Row(currentRow).Style.Fill.BackgroundColor = XLColor.LightPink;
                            }
                        }

                        urgentSheet.Columns().AdjustToContents();
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de l'export du dashboard en Excel: {ex.Message}");
                throw;
            }
        });
    }
}
