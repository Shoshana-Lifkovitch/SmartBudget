using MailKit.Net.Imap;
using MailKit.Search;
using MailKit;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Service.Interface;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MimeKit;
using Repository.interfaces;
using Microsoft.AspNetCore.Http; // חובה עבור HeaderDictionary ו-FormFile

namespace Service.BackgroundServices
{
    public class EmailInvoiceProcessor : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public EmailInvoiceProcessor(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // לוג התנעה ראשוני
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Background Service: Email Processor started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] --- Starting new global email sync cycle ---");
                    await CheckAndProcessEmails();
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] --- Global sync cycle completed successfully ---");
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] CRITICAL ERROR in Background Service: {ex.Message}");
                    Console.ResetColor();
                }

                // המתנה של 10 דקות (או דקה אחת לבדיקה)
                await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
            }
        }

        private async Task CheckAndProcessEmails()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var userRepo = scope.ServiceProvider.GetRequiredService<IRepository<Repository.Entities.User>>();
                var invoiceService = scope.ServiceProvider.GetRequiredService<IInvoiceService>();

                // הוספת שירות הקונפיגורציה לשליפת המפתח
                var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                string encryptionKey = config["Encryption:Key"];

                var users = userRepo.GetAll().Where(u => u.HasEmailIntegration).ToList();
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Found {users.Count} users with email integration enabled.");

                foreach (var dbUser in users)
                {
                    if (string.IsNullOrEmpty(dbUser.EmailHost) || string.IsNullOrEmpty(dbUser.EmailAppPassword))
                    {
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Skipping user {dbUser.Email}: Missing Host or Password.");
                        continue;
                    }

                    try
                    {
                        // פענוח הסיסמה באמצעות ה-Helper הסטטי שלך
                        string decryptedPassword = EncryptionHelper.Decrypt(dbUser.EmailAppPassword, encryptionKey);

                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Connecting to {dbUser.EmailHost} for user: {dbUser.Email}...");
                        using (var client = new ImapClient())
                        {
                            await client.ConnectAsync(dbUser.EmailHost, dbUser.EmailPort, true);

                            // שימוש בסיסמה המפוענחת במקום בערך המוצפן מה-DB
                            await client.AuthenticateAsync(dbUser.Email, decryptedPassword);

                            var inbox = client.Inbox;
                            await inbox.OpenAsync(FolderAccess.ReadWrite);

                            var uids = await inbox.SearchAsync(SearchQuery.NotSeen);
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Found {uids.Count} unread emails for {dbUser.Email}.");

                            foreach (var uid in uids)
                            {
                                var message = await inbox.GetMessageAsync(uid);
                                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Checking email: '{message.Subject}' from {message.From}");

                                foreach (var attachment in message.Attachments.OfType<MimePart>())
                                {
                                    if (attachment.ContentType.MimeType.StartsWith("image/") ||
                                        attachment.ContentType.MimeType == "application/pdf")
                                    {
                                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Processing attachment: {attachment.FileName}");

                                        using (var stream = new MemoryStream())
                                        {
                                            await attachment.Content.DecodeToAsync(stream);
                                            stream.Position = 0;

                                            var formFile = new FormFile(stream, 0, stream.Length, "file", attachment.FileName)
                                            {
                                                Headers = new HeaderDictionary(),
                                                ContentType = attachment.ContentType.MimeType
                                            };

                                            await invoiceService.ScanInvoice(formFile, dbUser.Id);
                                            Console.ForegroundColor = ConsoleColor.Green;
                                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Successfully processed and scanned: {attachment.FileName}");
                                            Console.ResetColor();
                                        }
                                    }
                                }
                                // סימון כנקרא
                                await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true);
                            }

                            await client.DisconnectAsync(true);
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Disconnected from {dbUser.Email}.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Error for user {dbUser.Email}: {ex.Message}");
                        Console.ResetColor();
                    }
                }
            }
        }
    }
}