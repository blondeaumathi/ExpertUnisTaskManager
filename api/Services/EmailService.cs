using System.Net;
using System.Net.Mail;
using System.Text;
using ExpertUnis.Models;

namespace ExpertUnis.Services;

/// <summary>
/// Interface pour le service d'email
/// </summary>
public interface IEmailService
{
    Task<bool> SendTaskAlertAsync(Tache task, string recipientEmail, string alertType);
    Task<bool> SendBulkTaskAlertsAsync(List<Tache> tasks, Dictionary<string, string> recipientEmails, string alertType);
}

/// <summary>
/// Implémentation du service d'email SMTP
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Envoie une alerte de tâche
    /// </summary>
    public async Task<bool> SendTaskAlertAsync(Tache task, string recipientEmail, string alertType)
    {
        try
        {
            var subject = GetAlertSubject(alertType);
            var body = BuildTaskAlertHtml(task, alertType);

            return await SendEmailAsync(recipientEmail, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de l'envoi de l'alerte: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Envoie des alertes en masse
    /// </summary>
    public async Task<bool> SendBulkTaskAlertsAsync(List<Tache> tasks, Dictionary<string, string> recipientEmails, string alertType)
    {
        try
        {
            var subject = GetAlertSubject(alertType);
            var body = BuildBulkTaskAlertsHtml(tasks, alertType);

            var tasks_list = recipientEmails
                .Select(kvp => SendEmailAsync(kvp.Key, subject, body))
                .ToList();

            var results = await Task.WhenAll(tasks_list);
            return results.All(r => r);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de l'envoi des alertes en masse: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Envoie un email
    /// </summary>
    private async Task<bool> SendEmailAsync(string recipientEmail, string subject, string body)
    {
        try
        {
            var smtpSettings = _configuration.GetSection("Smtp");
            
            using (var client = new SmtpClient(smtpSettings["Host"], int.Parse(smtpSettings["Port"])))
            {
                client.EnableSsl = bool.Parse(smtpSettings["EnableSSL"]);
                client.Credentials = new NetworkCredential(
                    smtpSettings["Username"],
                    smtpSettings["Password"]
                );

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(smtpSettings["FromAddress"], smtpSettings["FromName"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(new MailAddress(recipientEmail));

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation($"Email envoyé avec succès à {recipientEmail}");
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur SMTP: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Récupère le sujet de l'alerte
    /// </summary>
    private string GetAlertSubject(string alertType)
    {
        return alertType switch
        {
            "Overdue" => "⚠️ ExpertUnis - Tâche en RETARD",
            "Due7Days" => "📅 ExpertUnis - Tâche due dans 7 jours",
            "Due3Days" => "🔔 ExpertUnis - Tâche due dans 3 jours",
            _ => "📢 ExpertUnis - Nouvelle Alerte"
        };
    }

    /// <summary>
    /// Construit le HTML d'alerte pour une tâche
    /// </summary>
    private string BuildTaskAlertHtml(Tache task, string alertType)
    {
        var urgencyClass = alertType switch
        {
            "Overdue" => "danger",
            "Due3Days" => "warning",
            "Due7Days" => "info",
            _ => "secondary"
        };

        var urgencyText = alertType switch
        {
            "Overdue" => "Cette tâche est EN RETARD",
            "Due3Days" => "Cette tâche est due dans 3 jours",
            "Due7Days" => "Cette tâche est due dans 7 jours",
            _ => "Nouvelle alerte"
        };

        var html = $@"
<!DOCTYPE html>
<html dir='ltr' lang='fr-FR'>
<head>
    <meta charset='UTF-8' />
    <meta name='viewport' content='width=device-width, initial-scale=1.0' />
    <title>Alerte de Tâche - ExpertUnis</title>
    <style>
        body {{ font-family: Arial, sans-serif; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #2c3e50; color: white; padding: 20px; border-radius: 5px; margin-bottom: 20px; }}
        .alert {{ border-left: 4px solid; padding: 15px; margin: 20px 0; border-radius: 3px; }}
        .alert-danger {{ background-color: #f8d7da; border-color: #f5c6cb; color: #721c24; }}
        .alert-warning {{ background-color: #fff3cd; border-color: #ffeaa7; color: #856404; }}
        .alert-info {{ background-color: #d1ecf1; border-color: #bee5eb; color: #0c5460; }}
        .task-details {{ background-color: #f9f9f9; padding: 15px; border-radius: 3px; margin: 20px 0; }}
        .task-item {{ margin: 10px 0; padding: 10px; border-bottom: 1px solid #ddd; }}
        .label {{ font-weight: bold; color: #2c3e50; }}
        .footer {{ font-size: 12px; color: #999; margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd; }}
        .btn {{ display: inline-block; padding: 10px 20px; background-color: #3498db; color: white; text-decoration: none; border-radius: 3px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1 style='margin: 0;'>🎯 ExpertUnis - Gestion des Tâches</h1>
            <p style='margin: 5px 0 0 0;'>Alerte de Tâche</p>
        </div>

        <div class='alert alert-{urgencyClass}'>
            <strong>{urgencyText}</strong>
        </div>

        <h2>Détails de la Tâche</h2>
        <div class='task-details'>
            <div class='task-item'>
                <span class='label'>Titre:</span> {task.Titre}
            </div>
            <div class='task-item'>
                <span class='label'>Services:</span> {string.Join(", ", task.TacheServices.Select(ts => ts.Service?.Nom ?? ts.ServiceId.ToString()))}
            </div>
            <div class='task-item'>
                <span class='label'>Priorité:</span> {task.Priorite}
            </div>
            <div class='task-item'>
                <span class='label'>Date limite:</span> {task.Deadline:dd/MM/yyyy HH:mm}
            </div>
            <div class='task-item'>
                <span class='label'>Statut:</span> {task.Statut}
            </div>
            {(!string.IsNullOrEmpty(task.CommentaireInterne) ? $"<div class='task-item'><span class='label'>Commentaire:</span> {task.CommentaireInterne}</div>" : "")}
        </div>

        <p>Veuillez vous connecter à l'application pour plus de détails et pour mettre à jour le statut de la tâche.</p>

        <div class='footer'>
            <p>Cet email a été généré automatiquement par le système ExpertUnis.</p>
            <p>Merci de faire connaître tout souci avec le système.</p>
        </div>
    </div>
</body>
</html>
";
        return html;
    }

    /// <summary>
    /// Construit le HTML d'alerte pour plusieurs tâches
    /// </summary>
    private string BuildBulkTaskAlertsHtml(List<Tache> tasks, string alertType)
    {
        var tasksHtml = string.Join("", tasks.Select(t => $@"
        <tr>
            <td style='padding: 8px; border: 1px solid #ddd;'>{t.Titre}</td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{string.Join(", ", t.TacheServices.Select(ts => ts.Service?.Nom ?? ts.ServiceId.ToString()))}</td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{t.Deadline:dd/MM/yyyy}</td>
            <td style='padding: 8px; border: 1px solid #ddd;'>{t.Priorite}</td>
        </tr>
"));

        var html = $@"
<!DOCTYPE html>
<html dir='ltr' lang='fr-FR'>
<head>
    <meta charset='UTF-8' />
    <meta name='viewport' content='width=device-width, initial-scale=1.0' />
    <title>Alertes de Tâches - ExpertUnis</title>
    <style>
        body {{ font-family: Arial, sans-serif; color: #333; }}
        .container {{ max-width: 800px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #2c3e50; color: white; padding: 20px; border-radius: 5px; margin-bottom: 20px; }}
        table {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
        th {{ background-color: #34495e; color: white; padding: 10px; text-align: left; }}
        .footer {{ font-size: 12px; color: #999; margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1 style='margin: 0;'>🎯 ExpertUnis - Gestion des Tâches</h1>
            <p style='margin: 5px 0 0 0;'>Résumé des Alertes</p>
        </div>

        <h2>Tâches attendant votre attention ({tasks.Count})</h2>
        
        <table>
            <thead>
                <tr>
                    <th>Titre</th>
                    <th>Service</th>
                    <th>Date limite</th>
                    <th>Priorité</th>
                </tr>
            </thead>
            <tbody>
                {tasksHtml}
            </tbody>
        </table>

        <p>Connectez-vous à l'application pour voir les détails complets et mettre à jour vos tâches.</p>

        <div class='footer'>
            <p>Cet email a été généré automatiquement par le système ExpertUnis.</p>
        </div>
    </div>
</body>
</html>
";
        return html;
    }
}
