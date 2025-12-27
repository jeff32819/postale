
var mailboxes =  await PostaleDll.ApiEndpoints.Aliases.GetList();
foreach (var mailbox in mailboxes.results)
{
    Console.WriteLine($"Mailbox Address: {mailbox.address}, Name: {mailbox.name}, Created: {mailbox.created}");
}
