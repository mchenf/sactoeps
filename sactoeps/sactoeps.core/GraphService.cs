using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;


namespace sactoeps.core
{
    public class GraphService
    {
        private const string SapCrm = "SapCrm";
        private readonly GraphServiceClient _client;
        public GraphService()
        {
            var scopes = new[] { "Mail.Read" };
            var credential = new InteractiveBrowserCredential();
            _client = new GraphServiceClient(credential, scopes);
        }

        public async Task<List<Message>> GetInboxAsync()
        {
            var response = await _client.Me.MailFolders[SapCrm].Messages.GetAsync(
                r =>
                {
                    r.QueryParameters.Select = new[]
                    {
                        "subject",
                        "body",
                        "receivedDateTime"
                    };

                }
             );

            if ( response == null )
            {
                throw new EntryPointNotFoundException("No response");
            }

            if ( response.Value == null )
            {
                throw new EntryPointNotFoundException("No messages");
            }

            return response.Value;
        }

    }
}
